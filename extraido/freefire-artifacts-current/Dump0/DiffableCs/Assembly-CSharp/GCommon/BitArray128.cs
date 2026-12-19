// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class BitArray128 // TypeDefIndex: 38846
{

	// Fields
	public static readonly UInt128 NONE; // 0x0
	public static readonly UInt128 FULL; // 0x10
	protected UInt128 m_Value; // 0x10

	// Methods

	// RVA: 0x71722D8 Offset: 0x71722D8 VA: 0x71722D8
	public static bool HasFlag(UInt128 value, UInt128 flags) { }

	// RVA: 0x71722F0 Offset: 0x71722F0 VA: 0x71722F0
	public static bool HasFlagByPos(UInt128 value, uint pos) { }

	// RVA: 0x717234C Offset: 0x717234C VA: 0x717234C
	public static UInt128 AddFlag(UInt128 value, UInt128 flags) { }

	// RVA: 0x7172358 Offset: 0x7172358 VA: 0x7172358
	public static UInt128 AddFlagByPos(UInt128 value, uint pos) { }

	// RVA: 0x71723A0 Offset: 0x71723A0 VA: 0x71723A0
	public static UInt128 RemoveFlag(UInt128 value, UInt128 flags) { }

	// RVA: 0x71723AC Offset: 0x71723AC VA: 0x71723AC
	public static UInt128 RemoveFlagByPos(UInt128 value, uint pos) { }

	// RVA: 0x71723F8 Offset: 0x71723F8 VA: 0x71723F8
	public void .ctor() { }

	// RVA: 0x7172420 Offset: 0x7172420 VA: 0x7172420
	public void .ctor(UInt128 value) { }

	// RVA: 0x7172458 Offset: 0x7172458 VA: 0x7172458
	public bool HasFlag(UInt128 flags) { }

	// RVA: 0x71724DC Offset: 0x71724DC VA: 0x71724DC
	public bool OnlyHasFlag(UInt128 flags) { }

	// RVA: 0x71725D0 Offset: 0x71725D0 VA: 0x71725D0
	public bool HasFlagByPos(uint pos) { }

	// RVA: 0x71726B0 Offset: 0x71726B0 VA: 0x71726B0
	public void AddFlag(UInt128 flags) { }

	// RVA: 0x717272C Offset: 0x717272C VA: 0x717272C
	public void AddFlagByPos(uint pos) { }

	// RVA: 0x7172810 Offset: 0x7172810 VA: 0x7172810
	public void RemoveFlag(UInt128 flags) { }

	// RVA: 0x7172824 Offset: 0x7172824 VA: 0x7172824
	public void RemoveFlagByPos(uint pos) { }

	// RVA: 0x717290C Offset: 0x717290C VA: 0x717290C
	public UInt128 GetValue() { }

	// RVA: 0x7172918 Offset: 0x7172918 VA: 0x7172918
	public void SetValue(UInt128 value) { }

	// RVA: 0x7172920 Offset: 0x7172920 VA: 0x7172920
	public void ResetValue() { }

	// RVA: 0x7172928 Offset: 0x7172928 VA: 0x7172928
	public bool Equals(BitArray128 ba) { }

	// RVA: 0x7172950 Offset: 0x7172950 VA: 0x7172950 Slot: 0
	public override bool Equals(object ba) { }

	// RVA: 0x7172A7C Offset: 0x7172A7C VA: 0x7172A7C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x7172AB8 Offset: 0x7172AB8 VA: 0x7172AB8 Slot: 3
	public override string ToString() { }

	// RVA: 0x7172AC0 Offset: 0x7172AC0 VA: 0x7172AC0
	private static void .cctor() { }
}
