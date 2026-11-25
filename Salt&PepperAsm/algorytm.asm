SORT2 macro regA, regB
	movaps xmm9, regA
	pminub regA, regB
	pmaxub regB, xmm9
endm

.code

GenerateNoiseAsm proc
	push rbx
	push rsi
	push rdi
	push r12
	push r13
	push r14
	push r15

	mov rsi, rcx
	mov r12d, edx
	mov r13d, r8d
	mov r14d, r9d

	mov eax, dword ptr [rsp + 96]
	mov r15d, dword ptr [rsp + 104]

	
	test r14d, r14d
	jle proc_end

loop_y:
	cmp eax, r15d
	jge proc_end
	
	mov rdx, rax
	imul rdx, r13
	lea rdi, [rsi + rdx]

	xor ecx, ecx

loop_x:
	cmp ecx, r12d
	jge next_row

random:
	rdrand r8d
	jnc random

	mov r9d, eax 
	mov eax, r8d
	xor edx, edx
	mov r10d, 100
	div r10d
	mov eax, r9d

	cmp edx, r14d
	jge next_pixel

	xor bl, bl
	test r8d, 80000000h
	jz generate_noise
	mov bl, 255

generate_noise:
	mov byte ptr [rdi], bl
	mov byte ptr [rdi + 1], bl
	mov byte ptr [rdi + 2], bl

next_pixel:
	add rdi, 3
	inc ecx
	jmp loop_x

next_row:
	inc eax
	jmp loop_y

proc_end:
	pop r15
	pop r14
	pop r13
	pop r12
	pop rdi
	pop rsi
	pop rbx
	ret
GenerateNoiseAsm endp

ReduceNoiseAsm proc
	push rbx
	push rsi
	push rdi
	push r12
	push r13
	push r14
	push r15

	sub rsp, 64
	movdqu xmmword ptr [rsp], xmm6
	movdqu xmmword ptr [rsp + 16], xmm7
	movdqu xmmword ptr [rsp + 32], xmm8
	movdqu xmmword ptr [rsp + 48], xmm9

	mov rsi, rcx 
	mov rdi, rdx
	mov r12d, r8d
	mov r13d, r9d
	
	movsxd r14, dword ptr [rsp + 160]
	mov eax, dword ptr [rsp + 168]
	mov r15d, dword ptr [rsp + 176]

	cmp eax, 1
	jge check_low
	mov eax, 1
check_low:
	dec r13d
	cmp r15d,r13d
	jle calc_bytes_range
	mov r15d, r13d
calc_bytes_range:
	mov ebx, eax
	mov eax, r12d
	dec eax
	imul eax, 3
	mov r12d, eax
	mov eax, ebx

	mov r13, r14
	neg r13

loop_y_med:
	cmp eax, r15d
	jge median_end

	mov r8, rax
	imul r8, r14
	lea r9, [rsi + r8]
	lea r10, [rdi + r8]

	mov ecx, 3
loop_x_simd:
	mov edx, ecx
	add edx, 16
	cmp edx, r12d
	jg loop_x_tail

	lea r11, [r9 + rcx]

	movdqu xmm0, xmmword ptr [r11 + r13 - 3]
	movdqu xmm1, xmmword ptr [r11 + r13]
	movdqu xmm2, xmmword ptr [r11 + r13 + 3]

	movdqu xmm3, xmmword ptr [r11 - 3]
	movdqu xmm4, xmmword ptr [r11]
	movdqu xmm5, xmmword ptr [r11 + 3]

	movdqu xmm6, xmmword ptr [r11 + r14 - 3]
	movdqu xmm7, xmmword ptr [r11 + r14]
	movdqu xmm8, xmmword ptr [r11 + r14 + 3]

	SORT2 xmm1, xmm2
	SORT2 xmm4, xmm5
	SORT2 xmm7, xmm8

	SORT2 xmm0, xmm1
	SORT2 xmm3, xmm4
	SORT2 xmm6, xmm7

	SORT2 xmm1, xmm2
	SORT2 xmm4, xmm5
	SORT2 xmm7, xmm8

	SORT2 xmm0, xmm3
	SORT2 xmm5, xmm8
	SORT2 xmm4, xmm7

	SORT2 xmm3, xmm6
	SORT2 xmm1, xmm4
	SORT2 xmm2, xmm5

	SORT2 xmm4, xmm7
	SORT2 xmm4, xmm2
	SORT2 xmm6, xmm4
	SORT2 xmm4, xmm2

	movdqu xmmword ptr [r10 + rcx], xmm4
	add ecx, 16
	jmp loop_x_simd
loop_x_tail:
	cmp ecx, r12d
	jge next_row_med
	
	lea r11, [r9 + rcx]

	movzx edx, byte ptr [r11 + r13 - 3]
	movd xmm0, edx
	movzx edx, byte ptr [r11 + r13]
	movd xmm1, edx
	movzx edx, byte ptr [r11 + r13 + 3]
	movd xmm2, edx

	movzx edx, byte ptr[r11 - 3]
	movd xmm3, edx
	movzx edx, byte ptr [r11]
	movd xmm4, edx
	movzx edx, byte ptr[r11 + 3]
	movd xmm5, edx

	movzx edx, byte ptr [r11 + r14 - 3]
	movd xmm6, edx
	movzx edx, byte ptr [r11 + r14]
	movd xmm7, edx
	movzx edx, byte ptr [r11 + r14 + 3]
	movd xmm8, edx
	
	SORT2 xmm1, xmm2
    SORT2 xmm4, xmm5
    SORT2 xmm7, xmm8
    SORT2 xmm0, xmm1
    SORT2 xmm3, xmm4
    SORT2 xmm6, xmm7
    SORT2 xmm1, xmm2
    SORT2 xmm4, xmm5
    SORT2 xmm7, xmm8
    SORT2 xmm0, xmm3
    SORT2 xmm5, xmm8
    SORT2 xmm4, xmm7
    SORT2 xmm3, xmm6
    SORT2 xmm1, xmm4
    SORT2 xmm2, xmm5
    SORT2 xmm4, xmm7
    SORT2 xmm4, xmm2
    SORT2 xmm6, xmm4
    SORT2 xmm4, xmm2

	movd edx, xmm4
	mov byte ptr [r10 + rcx], dl

	inc ecx
	jmp loop_x_tail
next_row_med:
	inc eax
	jmp loop_y_med
median_end:
	movdqu xmm6, xmmword ptr [rsp]
	movdqu xmm7, xmmword ptr [rsp + 16]
	movdqu xmm8, xmmword ptr [rsp + 32]
	movdqu xmm9, xmmword ptr [rsp + 48]
	add rsp, 64

	pop r15
	pop r14
	pop r13
	pop r12
	pop rdi
	pop rsi
	pop rbx
	ret
ReduceNoiseAsm endp
end
