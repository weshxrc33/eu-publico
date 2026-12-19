// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public struct UInt128 // TypeDefIndex: 38845
{

	// Fields
	private ulong low; // 0x0
	private ulong high; // 0x8

	// Properties
	public static UInt128 Zero { get; }
	public static UInt128 MaxValue { get; }

	// Methods

	// RVA: 0x7171EC0 Offset: 0x7171EC0 VA: 0x7171EC0
	public void .ctor(ulong high, ulong low) { }

	// RVA: 0x7171ED0 Offset: 0x7171ED0 VA: 0x7171ED0
	public void .ctor(ulong value) { }

	// RVA: 0x7171EE0 Offset: 0x7171EE0 VA: 0x7171EE0
	public ulong GetHigh() { }

	// RVA: 0x7171EF0 Offset: 0x7171EF0 VA: 0x7171EF0
	public ulong GetLow() { }

	// RVA: 0x7171F00 Offset: 0x7171F00 VA: 0x7171F00
	public ulong SplitNum(out byte sort) { }

	// RVA: 0x7171F3C Offset: 0x7171F3C VA: 0x7171F3C
	public static UInt128 get_Zero() { }

	// RVA: 0x7171F48 Offset: 0x7171F48 VA: 0x7171F48
	public static UInt128 get_MaxValue() { }

	// RVA: 0x7171F54 Offset: 0x7171F54 VA: 0x7171F54
	public static UInt128 op_BitwiseAnd(UInt128 a, UInt128 b) { }

	// RVA: 0x7171F60 Offset: 0x7171F60 VA: 0x7171F60
	public static UInt128 op_BitwiseOr(UInt128 a, UInt128 b) { }

	// RVA: 0x7171F6C Offset: 0x7171F6C VA: 0x7171F6C
	public static UInt128 op_ExclusiveOr(UInt128 a, UInt128 b) { }

	// RVA: 0x7171F78 Offset: 0x7171F78 VA: 0x7171F78
	public static UInt128 op_OnesComplement(UInt128 a) { }

	// RVA: 0x7171F84 Offset: 0x7171F84 VA: 0x7171F84
	public static UInt128 op_LeftShift(UInt128 a, int shift) { }

	// RVA: 0x7171FC4 Offset: 0x7171FC4 VA: 0x7171FC4
	public static UInt128 op_RightShift(UInt128 a, int shift) { }

	// RVA: 0x7172004 Offset: 0x7172004 VA: 0x7172004
	public static bool op_Equality(UInt128 a, UInt128 b) { }

	// RVA: 0x7172014 Offset: 0x7172014 VA: 0x7172014
	public static bool op_Inequality(UInt128 a, UInt128 b) { }

	// RVA: 0x7172024 Offset: 0x7172024 VA: 0x7172024 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x717217C Offset: 0x717217C VA: 0x717217C
	public static UInt128 op_Implicit(ulong value) { }

	// RVA: 0x7172184 Offset: 0x7172184 VA: 0x7172184
	public static UInt128 op_Implicit(int value) { }

	// RVA: 0x7172190 Offset: 0x7172190 VA: 0x7172190 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x7172208 Offset: 0x7172208 VA: 0x7172208 Slot: 3
	public override string ToString() { }
}
