// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.IO;
using System.Text;
using StrengthReduce;

internal static class IlChecks
{
    internal static void Dump(string path)
    {
        Dictionary<int, OpCode> opcodes = Opcodes();
        var text = new StringBuilder();
        foreach (Type type in typeof(StrengthReducedU64).Assembly.GetTypes())
        {
            if (type.Namespace != "StrengthReduce") { continue; }
            foreach (MethodBase method in Methods(type))
            {
                text.AppendLine(type.FullName + "." + method);
                byte[]? bytes = method.GetMethodBody()?.GetILAsByteArray();
                if (bytes != null) { text.AppendLine(Convert.ToHexString(bytes)); }
                foreach ((OpCode opcode, int token) in Instructions(method, opcodes))
                {
                    text.Append("  ").Append(opcode.Name);
                    if (opcode.OperandType == OperandType.InlineMethod)
                    {
                        text.Append(' ').Append(method.Module.ResolveMethod(token));
                    }

                    text.AppendLine();
                }
            }
        }

        File.WriteAllText(path, text.ToString());
    }

    internal static void Run(Action<bool, string> check)
    {
        Assembly assembly = typeof(StrengthReducedU64).Assembly;
        Dictionary<int, OpCode> opcodes = Opcodes();
        int methods = 0;
        int guards = 0;
        foreach (Type type in assembly.GetTypes())
        {
            if (type.Namespace != "StrengthReduce") { continue; }
            foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            {
                check(field.IsInitOnly || field.IsLiteral, "runtime fields are immutable");
                check(!field.FieldType.IsPointer && !field.FieldType.IsArray, "runtime has no pointer or array fields");
            }

            foreach (MethodBase method in Methods(type))
            {
                methods++;
                check((method.Attributes & MethodAttributes.PinvokeImpl) == 0, "runtime has no native imports");
                foreach (ParameterInfo parameter in method.GetParameters())
                {
                    check(!parameter.ParameterType.IsPointer, "runtime has no pointer parameters");
                }

                foreach ((OpCode opcode, int _) in Instructions(method, opcodes))
                {
                    string name = opcode.Name ?? string.Empty;
                    check(name != "calli" && name != "localloc" && name != "cpblk" && name != "initblk"
                        && !name.StartsWith("ldelem", StringComparison.Ordinal)
                        && !name.StartsWith("stelem", StringComparison.Ordinal)
                        && !name.StartsWith("ldind", StringComparison.Ordinal)
                        && !name.StartsWith("stind", StringComparison.Ordinal), "runtime IL avoids unsafe memory and indexing: " + type.Name + "." + method.Name + " " + name);
                }

                bool consuming = method.IsConstructor || method.Name == "Get" || method.Name == "Divide"
                    || method.Name == "Remainder" || method.Name == "DivRem"
                    || method.Name == "op_Division" || method.Name == "op_Modulus";
                if (type.Name.StartsWith("StrengthReduced", StringComparison.Ordinal) && method.IsPublic && consuming)
                {
                    string expected = method.IsConstructor ? "RequireNonzero" : "RequireInitialized";
                    check(Reaches(method, expected, assembly, opcodes, new HashSet<MethodBase>()), "public API reaches explicit guard: " + type.Name + "." + method.Name);
                    guards++;
                }
            }
        }

        check(methods > 80 && guards >= 48, "IL scan covers runtime APIs");
        Console.WriteLine("PASS IL methods=" + methods + " guarded_public_entries=" + guards);
    }

    private static IEnumerable<MethodBase> Methods(Type type)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly;
        foreach (ConstructorInfo constructor in type.GetConstructors(flags)) { yield return constructor; }
        foreach (MethodInfo method in type.GetMethods(flags)) { yield return method; }
    }

    private static Dictionary<int, OpCode> Opcodes()
    {
        var result = new Dictionary<int, OpCode>();
        foreach (FieldInfo field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.GetValue(null) is OpCode opcode)
            {
                int key = opcode.Value < 0 ? 65536 + opcode.Value : opcode.Value;
                result.Add(key, opcode);
            }
        }

        return result;
    }

    private static bool Reaches(MethodBase method, string target, Assembly assembly, Dictionary<int, OpCode> opcodes, HashSet<MethodBase> visited)
    {
        if (!visited.Add(method)) { return false; }
        foreach ((OpCode opcode, int token) in Instructions(method, opcodes))
        {
            if (opcode.OperandType != OperandType.InlineMethod) { continue; }
            MethodBase? called = method.Module.ResolveMethod(token);
            if (called == null || called.Module.Assembly != assembly) { continue; }
            if (called.DeclaringType?.Name == "WideMath" && called.Name == target) { return true; }
            if (Reaches(called, target, assembly, opcodes, visited)) { return true; }
        }

        return false;
    }

    private static IEnumerable<(OpCode Opcode, int Token)> Instructions(MethodBase method, Dictionary<int, OpCode> opcodes)
    {
        byte[]? bytes = method.GetMethodBody()?.GetILAsByteArray();
        if (bytes == null) { yield break; }
        int position = 0;
        while (position < bytes.Length)
        {
            int key = bytes[position++];
            if (key == 0xfe)
            {
                if (position >= bytes.Length) { throw new InvalidOperationException("Truncated IL opcode."); }
                key = 0xfe00 | bytes[position++];
            }

            if (!opcodes.TryGetValue(key, out OpCode opcode)) { throw new InvalidOperationException("Unknown IL opcode."); }
            int size;
            switch (opcode.OperandType)
            {
                case OperandType.InlineNone: size = 0; break;
                case OperandType.ShortInlineBrTarget:
                case OperandType.ShortInlineI:
                case OperandType.ShortInlineVar: size = 1; break;
                case OperandType.InlineVar: size = 2; break;
                case OperandType.InlineI8:
                case OperandType.InlineR: size = 8; break;
                case OperandType.InlineSwitch:
                    if (position + 4 > bytes.Length) { throw new InvalidOperationException("Truncated IL switch."); }
                    int count = BitConverter.ToInt32(bytes, position);
                    if (count < 0 || count > (bytes.Length - position - 4) / 4) { throw new InvalidOperationException("Invalid IL switch."); }
                    size = 4 + count * 4;
                    break;
                default: size = 4; break;
            }

            if (size > bytes.Length - position) { throw new InvalidOperationException("Truncated IL operand."); }
            int token = opcode.OperandType == OperandType.InlineMethod ? BitConverter.ToInt32(bytes, position) : 0;
            yield return (opcode, token);
            position += size;
        }
    }
}
