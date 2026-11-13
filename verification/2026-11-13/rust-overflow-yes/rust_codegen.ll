; ModuleID = 'rust_codegen.76b92c83c05a4f8-cgu.0'
source_filename = "rust_codegen.76b92c83c05a4f8-cgu.0"
target datalayout = "e-m:e-p270:32:32-p271:32:32-p272:64:64-i64:64-i128:128-f80:128-n8:16:32:64-S128"
target triple = "x86_64-unknown-linux-gnu"

@alloc_9e70bac051bc5b0bdf643fa4b69bfff9 = private unnamed_addr constant [57 x i8] c"/workspace/strength-reduce-csharp/tests~/rust_codegen.rs\00", align 1, !guid !0
@alloc_82074013f85da887b666c1c96bc3c840 = private unnamed_addr constant <{ ptr, [16 x i8] }> <{ ptr @alloc_9e70bac051bc5b0bdf643fa4b69bfff9, [16 x i8] c"8\00\00\00\00\00\00\00\0F\00\00\00\05\00\00\00" }>, align 8, !guid !1
@alloc_efe182b2b27fc02a94384dfe43eb45e5 = private unnamed_addr constant [29 x i8] c"assertion failed: divisor > 0", align 1, !guid !2
@alloc_0d85542a54912a9f11a64acbee056aa3 = private unnamed_addr constant [68 x i8] c"/workspace/strength-reduce-csharp/vendor/strength-reduce/src/lib.rs\00", align 1, !guid !3
@alloc_2d38ba92a3818ac1d462b283accba31f = private unnamed_addr constant <{ ptr, [16 x i8] }> <{ ptr @alloc_0d85542a54912a9f11a64acbee056aa3, [16 x i8] c"C\00\00\00\00\00\00\00\D4\01\00\00\01\00\00\00" }>, align 8, !guid !4

; rust_codegen::divide64
; Function Attrs: noinline nonlazybind uwtable
define noundef i64 @_RNvCsDuQKXc1jV4_12rust_codegen8divide64(i64 noundef %numerator, i64 noundef %divisor) unnamed_addr #0 !guid !9 {
start:
  %_2.not.i = icmp eq i64 %divisor, 0
  br i1 %_2.not.i, label %bb2.i, label %bb1.i, !prof !10

bb2.i:                                            ; preds = %start
; call core::panicking::panic
  tail call void @_RNvNtCs8uuN1nrGffB_4core9panicking5panic(ptr noalias nofree noundef nonnull readonly captures(address, read_provenance) @alloc_efe182b2b27fc02a94384dfe43eb45e5, i64 noundef 29, ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24) @alloc_2d38ba92a3818ac1d462b283accba31f) #5, !noalias !11
  unreachable

bb1.i:                                            ; preds = %start
  %0 = tail call range(i64 1, 65) i64 @llvm.ctpop.i64(i64 %divisor)
  %_4.i = icmp eq i64 %0, 1
  br i1 %_4.i, label %bb1.i1, label %bb4.i

bb4.i:                                            ; preds = %bb1.i
; call strength_reduce::long_division::divide_128_max_by_64
  %quotient.i = tail call noundef i128 @_RNvNtCsfuV8dcNo0QB_15strength_reduce13long_division20divide_128_max_by_64(i64 noundef %divisor), !noalias !11
  %_7.1.i = icmp eq i128 %quotient.i, -1
  br i1 %_7.1.i, label %panic.i, label %bb3.i

panic.i:                                          ; preds = %bb4.i
; call core::panicking::panic_const::panic_const_add_overflow
  tail call void @_RNvNtNtCs8uuN1nrGffB_4core9panicking11panic_const24panic_const_add_overflow(ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24) @alloc_2d38ba92a3818ac1d462b283accba31f) #5, !noalias !11
  unreachable

bb1.i1:                                           ; preds = %bb1.i
  %1 = tail call range(i64 0, 65) i64 @llvm.cttz.i64(i64 %divisor, i1 true)
  %2 = lshr i64 %numerator, %1
  br label %_RNvXsr_CsfuV8dcNo0QB_15strength_reduceyINtNtNtCs8uuN1nrGffB_4core3ops5arith3DivNtB5_18StrengthReducedU64E3div.exit

bb3.i:                                            ; preds = %bb4.i
  %_7.0.i = add nuw i128 %quotient.i, 1
  %numerator.i = zext i64 %numerator to i128
  %_9.i = lshr i128 %_7.0.i, 64
  %3 = mul nuw i128 %_9.i, %numerator.i
  %_13.i = and i128 %_7.0.i, 18446744073709551615
  %4 = mul nuw i128 %_13.i, %numerator.i
  %multiplied_lo.i = lshr i128 %4, 64
  %_18.0.i = add nuw i128 %multiplied_lo.i, %3
  %_16.i = lshr i128 %_18.0.i, 64
  %5 = trunc nuw i128 %_16.i to i64
  br label %_RNvXsr_CsfuV8dcNo0QB_15strength_reduceyINtNtNtCs8uuN1nrGffB_4core3ops5arith3DivNtB5_18StrengthReducedU64E3div.exit

_RNvXsr_CsfuV8dcNo0QB_15strength_reduceyINtNtNtCs8uuN1nrGffB_4core3ops5arith3DivNtB5_18StrengthReducedU64E3div.exit: ; preds = %bb3.i, %bb1.i1
  %_0.sroa.0.0.i = phi i64 [ %2, %bb1.i1 ], [ %5, %bb3.i ]
  ret i64 %_0.sroa.0.0.i
}

; rust_codegen::shift128
; Function Attrs: noinline nonlazybind uwtable
define noundef i128 @_RNvCsDuQKXc1jV4_12rust_codegen8shift128(i128 noundef %value, i32 noundef %count) unnamed_addr #0 !guid !14 {
start:
  %_3 = icmp ult i32 %count, 128
  br i1 %_3, label %bb1, label %panic

bb1:                                              ; preds = %start
  %0 = zext nneg i32 %count to i128
  %_0 = lshr i128 %value, %0
  ret i128 %_0

panic:                                            ; preds = %start
; call core::panicking::panic_const::panic_const_shr_overflow
  tail call void @_RNvNtNtCs8uuN1nrGffB_4core9panicking11panic_const24panic_const_shr_overflow(ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24) @alloc_82074013f85da887b666c1c96bc3c840) #5
  unreachable
}

; core::panicking::panic_const::panic_const_shr_overflow
; Function Attrs: cold noinline noreturn nonlazybind uwtable
declare void @_RNvNtNtCs8uuN1nrGffB_4core9panicking11panic_const24panic_const_shr_overflow(ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24)) unnamed_addr #1

; core::panicking::panic
; Function Attrs: cold noinline noreturn nonlazybind uwtable
declare void @_RNvNtCs8uuN1nrGffB_4core9panicking5panic(ptr noalias nofree noundef nonnull readonly captures(address, read_provenance), i64 noundef, ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24)) unnamed_addr #1

; Function Attrs: mustprogress nocallback nocreateundeforpoison nofree nosync nounwind speculatable willreturn memory(none)
declare i64 @llvm.ctpop.i64(i64) #2

; strength_reduce::long_division::divide_128_max_by_64
; Function Attrs: nonlazybind uwtable
declare noundef i128 @_RNvNtCsfuV8dcNo0QB_15strength_reduce13long_division20divide_128_max_by_64(i64 noundef) unnamed_addr #3

; core::panicking::panic_const::panic_const_add_overflow
; Function Attrs: cold noinline noreturn nonlazybind uwtable
declare void @_RNvNtNtCs8uuN1nrGffB_4core9panicking11panic_const24panic_const_add_overflow(ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24)) unnamed_addr #1

; Function Attrs: mustprogress nocallback nofree nosync nounwind speculatable willreturn memory(none)
declare i64 @llvm.cttz.i64(i64, i1 immarg) #4

attributes #0 = { noinline nonlazybind uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #1 = { cold noinline noreturn nonlazybind uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #2 = { mustprogress nocallback nocreateundeforpoison nofree nosync nounwind speculatable willreturn memory(none) }
attributes #3 = { nonlazybind uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #4 = { mustprogress nocallback nofree nosync nounwind speculatable willreturn memory(none) }
attributes #5 = { noreturn }

!llvm.module.flags = !{!5, !6, !7}
!llvm.ident = !{!8}

!0 = !{i64 5411135037023698708}
!1 = !{i64 5233214745716810379}
!2 = !{i64 -5733672454550440801}
!3 = !{i64 -8453843653330985854}
!4 = !{i64 2267850905198185999}
!5 = !{i32 8, !"PIC Level", i32 2}
!6 = !{i32 2, !"RtLibUseGOT", i32 1}
!7 = !{i32 7, !"uwtable", i32 2}
!8 = !{!"rustc version 1.100.0 (0ef1bc386 2026-11-09)"}
!9 = !{i64 -8453494334819982729}
!10 = !{!"branch_weights", !"expected", i32 1, i32 2000}
!11 = !{!12}
!12 = distinct !{!12, !13, !"_RNvMsq_CsfuV8dcNo0QB_15strength_reduceNtB5_18StrengthReducedU643new: %_0"}
!13 = distinct !{!13, !"_RNvMsq_CsfuV8dcNo0QB_15strength_reduceNtB5_18StrengthReducedU643new"}
!14 = !{i64 646468432395930986}
