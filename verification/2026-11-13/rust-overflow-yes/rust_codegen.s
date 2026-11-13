	.att_syntax
	.file	"rust_codegen.76b92c83c05a4f8-cgu.0"
	.section	.text._RNvCsDuQKXc1jV4_12rust_codegen8divide64,"ax",@progbits
	.globl	_RNvCsDuQKXc1jV4_12rust_codegen8divide64
	.prefalign	4, .Lfunc_end0, nop
	.type	_RNvCsDuQKXc1jV4_12rust_codegen8divide64,@function
_RNvCsDuQKXc1jV4_12rust_codegen8divide64:
	.cfi_startproc
	pushq	%rbx
	.cfi_def_cfa_offset 16
	.cfi_offset %rbx, -16
	testq	%rsi, %rsi
	je	.LBB0_7
	movq	%rdi, %rbx
	leaq	-1(%rsi), %rax
	testq	%rax, %rsi
	je	.LBB0_4
	movq	%rsi, %rdi
	callq	*_RNvNtCsfuV8dcNo0QB_15strength_reduce13long_division20divide_128_max_by_64@GOTPCREL(%rip)
	movq	%rax, %rcx
	andq	%rdx, %rcx
	cmpq	$-1, %rcx
	je	.LBB0_3
	addq	$1, %rax
	adcq	$0, %rdx
	movq	%rax, %rcx
	movq	%rdx, %rax
	mulq	%rbx
	movq	%rdx, %rsi
	movq	%rax, %rdi
	movq	%rcx, %rax
	mulq	%rbx
	addq	%rdi, %rdx
	adcq	$0, %rsi
	movq	%rsi, %rbx
	movq	%rbx, %rax
	popq	%rbx
	.cfi_def_cfa_offset 8
	retq
.LBB0_4:
	.cfi_def_cfa_offset 16
	rep		bsfq	%rsi, %rcx
	shrq	%cl, %rbx
	movq	%rbx, %rax
	popq	%rbx
	.cfi_def_cfa_offset 8
	retq
.LBB0_7:
	.cfi_def_cfa_offset 16
	leaq	.Lalloc_efe182b2b27fc02a94384dfe43eb45e5(%rip), %rdi
	leaq	.Lalloc_2d38ba92a3818ac1d462b283accba31f(%rip), %rdx
	movl	$29, %esi
	callq	*_RNvNtCs8uuN1nrGffB_4core9panicking5panic@GOTPCREL(%rip)
.LBB0_3:
	leaq	.Lalloc_2d38ba92a3818ac1d462b283accba31f(%rip), %rdi
	callq	*_RNvNtNtCs8uuN1nrGffB_4core9panicking11panic_const24panic_const_add_overflow@GOTPCREL(%rip)
.Lfunc_end0:
	.size	_RNvCsDuQKXc1jV4_12rust_codegen8divide64, .Lfunc_end0-_RNvCsDuQKXc1jV4_12rust_codegen8divide64
	.cfi_endproc

	.section	.text._RNvCsDuQKXc1jV4_12rust_codegen8shift128,"ax",@progbits
	.globl	_RNvCsDuQKXc1jV4_12rust_codegen8shift128
	.prefalign	4, .Lfunc_end1, nop
	.type	_RNvCsDuQKXc1jV4_12rust_codegen8shift128,@function
_RNvCsDuQKXc1jV4_12rust_codegen8shift128:
	.cfi_startproc
	cmpl	$127, %edx
	ja	.LBB1_2
	movl	%edx, %ecx
	shrdq	%cl, %rsi, %rdi
	shrq	%cl, %rsi
	xorl	%edx, %edx
	testb	$64, %cl
	cmovneq	%rsi, %rdi
	cmoveq	%rsi, %rdx
	movq	%rdi, %rax
	retq
.LBB1_2:
	pushq	%rax
	.cfi_def_cfa_offset 16
	leaq	.Lalloc_82074013f85da887b666c1c96bc3c840(%rip), %rdi
	callq	*_RNvNtNtCs8uuN1nrGffB_4core9panicking11panic_const24panic_const_shr_overflow@GOTPCREL(%rip)
.Lfunc_end1:
	.size	_RNvCsDuQKXc1jV4_12rust_codegen8shift128, .Lfunc_end1-_RNvCsDuQKXc1jV4_12rust_codegen8shift128
	.cfi_endproc

	.type	.Lalloc_9e70bac051bc5b0bdf643fa4b69bfff9,@object
	.section	.rodata.str1.1,"aMS",@progbits,1
.Lalloc_9e70bac051bc5b0bdf643fa4b69bfff9:
	.asciz	"/workspace/strength-reduce-csharp/tests~/rust_codegen.rs"
	.size	.Lalloc_9e70bac051bc5b0bdf643fa4b69bfff9, 57

	.type	.Lalloc_82074013f85da887b666c1c96bc3c840,@object
	.section	.data.rel.ro..Lalloc_82074013f85da887b666c1c96bc3c840,"aw",@progbits
	.p2align	3, 0x0
.Lalloc_82074013f85da887b666c1c96bc3c840:
	.quad	.Lalloc_9e70bac051bc5b0bdf643fa4b69bfff9
	.asciz	"8\000\000\000\000\000\000\000\017\000\000\000\005\000\000"
	.size	.Lalloc_82074013f85da887b666c1c96bc3c840, 24

	.type	.Lalloc_efe182b2b27fc02a94384dfe43eb45e5,@object
	.section	.rodata..Lalloc_efe182b2b27fc02a94384dfe43eb45e5,"a",@progbits
.Lalloc_efe182b2b27fc02a94384dfe43eb45e5:
	.ascii	"assertion failed: divisor > 0"
	.size	.Lalloc_efe182b2b27fc02a94384dfe43eb45e5, 29

	.type	.Lalloc_0d85542a54912a9f11a64acbee056aa3,@object
	.section	.rodata.str1.1,"aMS",@progbits,1
.Lalloc_0d85542a54912a9f11a64acbee056aa3:
	.asciz	"/workspace/strength-reduce-csharp/vendor/strength-reduce/src/lib.rs"
	.size	.Lalloc_0d85542a54912a9f11a64acbee056aa3, 68

	.type	.Lalloc_2d38ba92a3818ac1d462b283accba31f,@object
	.section	.data.rel.ro..Lalloc_2d38ba92a3818ac1d462b283accba31f,"aw",@progbits
	.p2align	3, 0x0
.Lalloc_2d38ba92a3818ac1d462b283accba31f:
	.quad	.Lalloc_0d85542a54912a9f11a64acbee056aa3
	.asciz	"C\000\000\000\000\000\000\000\324\001\000\000\001\000\000"
	.size	.Lalloc_2d38ba92a3818ac1d462b283accba31f, 24

	.ident	"rustc version 1.100.0 (0ef1bc386 2026-11-09)"
	.section	".note.GNU-stack","",@progbits
