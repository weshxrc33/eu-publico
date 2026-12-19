// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class BitArray64 // TypeDefIndex: 38848
{

	// Fields
	public const ulong NONE = 0;
	public const ulong FULL = 18446744073709551615;
	protected ulong m_Value; // 0x10

	// Methods

	// RVA: 0x7172DDC Offset: 0x7172DDC VA: 0x7172DDC
	public static bool HasFlag(ulong value, ulong flags) { }

	// RVA: 0x7172DE8 Offset: 0x7172DE8 VA: 0x7172DE8
	public static bool HasFlagByPos(ulong value, uint pos) { }

	// RVA: 0x7172E04 Offset: 0x7172E04 VA: 0x7172E04
	public static ulong AddFlag(ulong value, ulong flags) { }

	// RVA: 0x7172E0C Offset: 0x7172E0C VA: 0x7172E0C
	public static ulong AddFlagByPos(ulong value, uint pos) { }

	// RVA: 0x7172E24 Offset: 0x7172E24 VA: 0x7172E24
	public static ulong RemoveFlag(ulong value, ulong flags) { }

	// RVA: 0x7172E2C Offset: 0x7172E2C VA: 0x7172E2C
	public static ulong RemoveFlagByPos(ulong value, ulong pos) { }

	// RVA: 0x7172E48 Offset: 0x7172E48 VA: 0x7172E48
	public void .ctor() { }

	// RVA: 0x7172E70 Offset: 0x7172E70 VA: 0x7172E70
	public bool HasFlag(ulong flags) { }

	// RVA: 0x7172E80 Offset: 0x7172E80 VA: 0x7172E80
	public bool HasFlagByPos(uint pos) { }

	// RVA: 0x7172EA0 Offset: 0x7172EA0 VA: 0x7172EA0
	public void AddFlag(ulong flags) { }

	// RVA: 0x7172EB0 Offset: 0x7172EB0 VA: 0x7172EB0
	public void AddFlagByPos(uint pos) { }

	// RVA: 0x7172ED0 Offset: 0x7172ED0 VA: 0x7172ED0
	public void RemoveFlag(ulong flags) { }

	// RVA: 0x7172EE0 Offset: 0x7172EE0 VA: 0x7172EE0
	public void RemoveFlagByPos(uint pos) { }

	// RVA: 0x7172F04 Offset: 0x7172F04 VA: 0x7172F04
	public ulong GetValue() { }

	// RVA: 0x7172F0C Offset: 0x7172F0C VA: 0x7172F0C
	public void ResetValue() { }

	// RVA: 0x7172F14 Offset: 0x7172F14 VA: 0x7172F14
	public bool Equals(BitArray64 ba) { }

	// RVA: 0x7172F38 Offset: 0x7172F38 VA: 0x7172F38 Slot: 0
	public override bool Equals(object ba) { }
}
