// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class BitArray // TypeDefIndex: 38847
{

	// Fields
	public const uint NONE = 0;
	public const uint FULL = 520093696;
	protected uint m_Value; // 0x10

	// Methods

	// RVA: 0x7172B14 Offset: 0x7172B14 VA: 0x7172B14
	public static bool HasFlag(uint value, uint flags) { }

	// RVA: 0x7172B20 Offset: 0x7172B20 VA: 0x7172B20
	public static bool HasFlagByPos(uint value, uint pos) { }

	// RVA: 0x7172B34 Offset: 0x7172B34 VA: 0x7172B34
	public static uint AddFlag(uint value, uint flags) { }

	// RVA: 0x7172B3C Offset: 0x7172B3C VA: 0x7172B3C
	public static uint AddFlagByPos(uint value, uint pos) { }

	// RVA: 0x7172B54 Offset: 0x7172B54 VA: 0x7172B54
	public static uint RemoveFlag(uint value, uint flags) { }

	// RVA: 0x7172B5C Offset: 0x7172B5C VA: 0x7172B5C
	public static uint RemoveFlagByPos(uint value, uint pos) { }

	// RVA: 0x7172B78 Offset: 0x7172B78 VA: 0x7172B78
	public static uint GetValueByRange(uint value, uint start, uint end) { }

	// RVA: 0x7172BAC Offset: 0x7172BAC VA: 0x7172BAC
	public void .ctor() { }

	// RVA: 0x7172BD4 Offset: 0x7172BD4 VA: 0x7172BD4
	public bool HasFlag(uint flags) { }

	// RVA: 0x7172BE4 Offset: 0x7172BE4 VA: 0x7172BE4
	public bool OnlyHasFlag(uint flags) { }

	// RVA: 0x7172BFC Offset: 0x7172BFC VA: 0x7172BFC
	public bool HasFlagByPos(uint pos) { }

	// RVA: 0x7172C1C Offset: 0x7172C1C VA: 0x7172C1C
	public void AddFlag(uint flags) { }

	// RVA: 0x7172C2C Offset: 0x7172C2C VA: 0x7172C2C
	public void AddFlagByPos(uint pos) { }

	// RVA: 0x7172C4C Offset: 0x7172C4C VA: 0x7172C4C
	public void RemoveFlag(uint flags) { }

	// RVA: 0x7172C5C Offset: 0x7172C5C VA: 0x7172C5C
	public void RemoveFlagByPos(uint pos) { }

	// RVA: 0x7172C80 Offset: 0x7172C80 VA: 0x7172C80
	public uint GetValue() { }

	// RVA: 0x7172C88 Offset: 0x7172C88 VA: 0x7172C88
	public void SetValue(uint value) { }

	// RVA: 0x7172C90 Offset: 0x7172C90 VA: 0x7172C90
	public bool Equals(BitArray ba) { }

	// RVA: 0x7172CB4 Offset: 0x7172CB4 VA: 0x7172CB4 Slot: 0
	public override bool Equals(object ba) { }
}
