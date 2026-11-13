; ModuleID = 'rust_codegen.76b92c83c05a4f8-cgu.0'
source_filename = "rust_codegen.76b92c83c05a4f8-cgu.0"
target datalayout = "e-m:e-p270:32:32-p271:32:32-p272:64:64-i64:64-i128:128-f80:128-n8:16:32:64-S128"
target triple = "x86_64-unknown-linux-gnu"

@alloc_efe182b2b27fc02a94384dfe43eb45e5 = private unnamed_addr constant [29 x i8] c"assertion failed: divisor > 0", align 1, !guid !0
@alloc_0d85542a54912a9f11a64acbee056aa3 = private unnamed_addr constant [68 x i8] c"/workspace/strength-reduce-csharp/vendor/strength-reduce/src/lib.rs\00", align 1, !guid !1
@alloc_2d38ba92a3818ac1d462b283accba31f = private unnamed_addr constant <{ ptr, [16 x i8] }> <{ ptr @alloc_0d85542a54912a9f11a64acbee056aa3, [16 x i8] c"C\00\00\00\00\00\00\00\D4\01\00\00\01\00\00\00" }>, align 8, !guid !2

; rust_codegen::divide64
; Function Attrs: noinline nonlazybind uwtable
define noundef i64 @_RNvCsDuQKXc1jV4_12rust_codegen8divide64(i64 noundef %numerator, i64 noundef %divisor) unnamed_addr #0 !guid !7 {
start:
  %_3.not = icmp eq i64 %divisor, 0
  br i1 %_3.not, label %bb2, label %bb1, !prof !8

bb2:                                              ; preds = %start
; call core::panicking::panic
  tail call void @_RNvNtCs8uuN1nrGffB_4core9panicking5panic(ptr noalias nofree noundef nonnull readonly captures(address, read_provenance) @alloc_efe182b2b27fc02a94384dfe43eb45e5, i64 noundef 29, ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24) @alloc_2d38ba92a3818ac1d462b283accba31f) #6
  unreachable

bb1:                                              ; preds = %start
  %0 = tail call range(i64 1, 65) i64 @llvm.ctpop.i64(i64 %divisor)
  %_5 = icmp eq i64 %0, 1
  br i1 %_5, label %bb8, label %bb4

bb4:                                              ; preds = %bb1
; call strength_reduce::long_division::divide_128_max_by_64
  %_6 = tail call noundef i128 @_RNvNtCsfuV8dcNo0QB_15strength_reduce13long_division20divide_128_max_by_64(i64 noundef %divisor)
  %_7 = add i128 %_6, 1
  %1 = icmp eq i128 %_7, 0
  br i1 %1, label %bb8, label %bb9

bb8:                                              ; preds = %bb1, %bb4
  %2 = tail call range(i64 0, 65) i64 @llvm.cttz.i64(i64 %divisor, i1 true)
  %3 = lshr i64 %numerator, %2
  br label %bb7

bb9:                                              ; preds = %bb4
  %_10 = zext i64 %numerator to i128
  %_12 = lshr i128 %_7, 64
  %_11 = mul nuw i128 %_12, %_10
  %_15 = and i128 %_7, 18446744073709551615
  %_14 = mul nuw i128 %_15, %_10
  %_13 = lshr i128 %_14, 64
  %_18 = add nuw i128 %_13, %_11
  %_17 = lshr i128 %_18, 64
  %4 = trunc nuw i128 %_17 to i64
  br label %bb7

bb7:                                              ; preds = %bb8, %bb9
  %_0.sroa.0.0 = phi i64 [ %3, %bb8 ], [ %4, %bb9 ]
  ret i64 %_0.sroa.0.0
}

; rust_codegen::shift128
; Function Attrs: mustprogress nofree noinline norecurse nosync nounwind nonlazybind willreturn memory(none) uwtable
define noundef i128 @_RNvCsDuQKXc1jV4_12rust_codegen8shift128(i128 noundef %value, i32 noundef %count) unnamed_addr #1 !guid !9 {
start:
  %0 = and i32 %count, 127
  %1 = zext nneg i32 %0 to i128
  %_0 = lshr i128 %value, %1
  ret i128 %_0
}

; core::panicking::panic
; Function Attrs: cold noinline noreturn nonlazybind uwtable
declare void @_RNvNtCs8uuN1nrGffB_4core9panicking5panic(ptr noalias nofree noundef nonnull readonly captures(address, read_provenance), i64 noundef, ptr noalias nofree noundef readonly align 8 captures(address, read_provenance) dereferenceable(24)) unnamed_addr #2

; Function Attrs: mustprogress nocallback nocreateundeforpoison nofree nosync nounwind speculatable willreturn memory(none)
declare i64 @llvm.ctpop.i64(i64) #3

; strength_reduce::long_division::divide_128_max_by_64
; Function Attrs: nonlazybind uwtable
declare noundef i128 @_RNvNtCsfuV8dcNo0QB_15strength_reduce13long_division20divide_128_max_by_64(i64 noundef) unnamed_addr #4

; Function Attrs: mustprogress nocallback nofree nosync nounwind speculatable willreturn memory(none)
declare i64 @llvm.cttz.i64(i64, i1 immarg) #5

attributes #0 = { noinline nonlazybind uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #1 = { mustprogress nofree noinline norecurse nosync nounwind nonlazybind willreturn memory(none) uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #2 = { cold noinline noreturn nonlazybind uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #3 = { mustprogress nocallback nocreateundeforpoison nofree nosync nounwind speculatable willreturn memory(none) }
attributes #4 = { nonlazybind uwtable "probe-stack"="inline-asm" "target-cpu"="x86-64" }
attributes #5 = { mustprogress nocallback nofree nosync nounwind speculatable willreturn memory(none) }
attributes #6 = { noreturn }

!llvm.module.flags = !{!3, !4, !5}
!llvm.ident = !{!6}

!0 = !{i64 -5733672454550440801}
!1 = !{i64 -8453843653330985854}
!2 = !{i64 2267850905198185999}
!3 = !{i32 8, !"PIC Level", i32 2}
!4 = !{i32 2, !"RtLibUseGOT", i32 1}
!5 = !{i32 7, !"uwtable", i32 2}
!6 = !{!"rustc version 1.100.0 (0ef1bc386 2026-11-09)"}
!7 = !{i64 -8453494334819982729}
!8 = !{!"branch_weights", !"expected", i32 1, i32 2000}
!9 = !{i64 646468432395930986}
