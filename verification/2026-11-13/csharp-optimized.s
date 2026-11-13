; Assembly listing for method StrengthReduce.StrengthReducedU64:Divide(ulong):ulong:this (FullOpts)
; Emitting BLENDED_CODE for generic X64 + VEX + EVEX on Unix
; FullOpts code
; optimized code
; rbp based frame
; fully interruptible
; No PGO data
; 0 inlinees with PGO data; 9 single block inlinees; 1 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       push     r15
       push     r14
       push     r13
       push     rbx
       lea      rbp, [rsp+0x20]
       mov      rbx, rdi
       mov      r15, rsi
 
G_M000_IG02:                ;; offset=0x0013
       cmp      qword ptr [rbx+0x10], 0
       je       SHORT G_M000_IG07
       mov      rsi, qword ptr [rbx]
       mov      rdi, rsi
       or       rdi, qword ptr [rbx+0x08]
       je       SHORT G_M000_IG05
 
G_M000_IG03:                ;; offset=0x0026
       mov      rdi, r15
       call     [StrengthReduce.WideMath:Multiply64(ulong,ulong):StrengthReduce.UInt128]
       mov      r14, rax
       mov      r13, rdx
       mov      rsi, qword ptr [rbx+0x08]
       mov      rdi, r15
       call     [StrengthReduce.WideMath:Multiply64(ulong,ulong):StrengthReduce.UInt128]
       mov      rdi, r14
       mov      rsi, r13
       xor      edx, edx
       mov      rcx, rax
       call     [StrengthReduce.WideMath:Add128(StrengthReduce.UInt128,StrengthReduce.UInt128):StrengthReduce.UInt128]
       nop      
 
G_M000_IG04:                ;; offset=0x0054
       pop      rbx
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       ret      
 
G_M000_IG05:                ;; offset=0x005D
       mov      esi, dword ptr [rbx+0x18]
       mov      rdi, r15
 
G_M000_IG06:                ;; offset=0x0063
       pop      rbx
       pop      r13
       pop      r14
       pop      r15
       pop      rbp
       tail.jmp [StrengthReduce.WideMath:ShiftRight64(ulong,int):ulong]
 
G_M000_IG07:                ;; offset=0x0071
       mov      rdi, 0x7F2E401B1300
       call     CORINFO_HELP_NEWSFAST
       mov      rbx, rax
       mov      edi, 227
       mov      rsi, 0x7F2E40068F68
       call     CORINFO_HELP_STRCNS
       mov      rsi, rax
       mov      rdi, rbx
       call     [System.InvalidOperationException:.ctor(System.String):this]
       mov      rdi, rbx
       call     CORINFO_HELP_THROW
       int3     
 
; Total bytes of code 172

; Assembly listing for method StrengthReduce.WideMath:ShiftRight128(StrengthReduce.UInt128,int):StrengthReduce.UInt128 (FullOpts)
; Emitting BLENDED_CODE for generic X64 + VEX + EVEX on Unix
; FullOpts code
; optimized code
; rbp based frame
; partially interruptible
; No PGO data
; 0 inlinees with PGO data; 7 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rbp
       push     rbx
       push     rax
       lea      rbp, [rsp+0x10]
 
G_M000_IG02:                ;; offset=0x0008
       cmp      edx, 127
       ja       SHORT G_M000_IG09
       test     edx, edx
       je       SHORT G_M000_IG07
 
G_M000_IG03:                ;; offset=0x0011
       cmp      edx, 64
       jge      SHORT G_M000_IG05
       mov      eax, edx
       and      eax, 63
       shrx     rcx, rdi, rax
       shrx     rax, rsi, rax
       neg      edx
       add      edx, 64
       shlx     rdx, rdi, rdx
       or       rdx, rax
       mov      rax, rcx
 
G_M000_IG04:                ;; offset=0x0035
       add      rsp, 8
       pop      rbx
       pop      rbp
       ret      
 
G_M000_IG05:                ;; offset=0x003C
       add      edx, -64
       shrx     rdx, rdi, rdx
       xor      eax, eax
 
G_M000_IG06:                ;; offset=0x0046
       add      rsp, 8
       pop      rbx
       pop      rbp
       ret      
 
G_M000_IG07:                ;; offset=0x004D
       mov      rax, rdi
       mov      rdx, rsi
 
G_M000_IG08:                ;; offset=0x0053
       add      rsp, 8
       pop      rbx
       pop      rbp
       ret      
 
G_M000_IG09:                ;; offset=0x005A
       mov      rdi, 0x7F2E401B1B68
       call     CORINFO_HELP_NEWSFAST
       mov      rbx, rax
       mov      edi, 493
       mov      rsi, 0x7F2E40068F68
       call     CORINFO_HELP_STRCNS
       mov      rsi, rax
       mov      rdi, rbx
       call     [System.ArgumentOutOfRangeException:.ctor(System.String):this]
       mov      rdi, rbx
       call     CORINFO_HELP_THROW
       int3     
 
; Total bytes of code 149

; Assembly listing for method Program:Probe64(ulong,StrengthReduce.StrengthReducedU64):ulong (FullOpts)
; Emitting BLENDED_CODE for generic X64 + VEX + EVEX on Unix
; FullOpts code
; optimized code
; rsp based frame
; partially interruptible
; No PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rax
       mov      rsi, rdi
 
G_M000_IG02:                ;; offset=0x0004
       lea      rdi, [rsp+0x10]
       call     [StrengthReduce.StrengthReducedU64:Divide(ulong):ulong:this]
       nop      
 
G_M000_IG03:                ;; offset=0x0010
       add      rsp, 8
       ret      
 
; Total bytes of code 21

; Assembly listing for method Program:ProbeShift(StrengthReduce.UInt128,int):StrengthReduce.UInt128 (FullOpts)
; Emitting BLENDED_CODE for generic X64 + VEX + EVEX on Unix
; FullOpts code
; optimized code
; rsp based frame
; partially interruptible
; No PGO data
; 0 inlinees with PGO data; 1 single block inlinees; 0 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       push     rax
 
G_M000_IG02:                ;; offset=0x0001
       call     [StrengthReduce.WideMath:ShiftRight128(StrengthReduce.UInt128,int):StrengthReduce.UInt128]
       nop      
 
G_M000_IG03:                ;; offset=0x0008
       add      rsp, 8
       ret      
 
; Total bytes of code 13

