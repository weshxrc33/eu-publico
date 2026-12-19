// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class BitArrayRich // TypeDefIndex: 38851
{

	// Fields
	private byte[] data_array; // 0x10
	private uint m_FlagCount; // 0x18

	// Methods

	// RVA: 0x71733C4 Offset: 0x71733C4 VA: 0x71733C4
	public void .ctor(uint length) { }

	// RVA: 0x717345C Offset: 0x717345C VA: 0x717345C
	public void .ctor(byte[] data) { }

	// RVA: 0x7173498 Offset: 0x7173498 VA: 0x7173498
	public bool HasFlagByPos(uint pos) { }

	// RVA: 0x7173508 Offset: 0x7173508 VA: 0x7173508
	public void AddFlagByPos(uint pos) { }

	// RVA: 0x7173584 Offset: 0x7173584 VA: 0x7173584
	public void RemoveFlagByPos(uint pos) { }

	// RVA: 0x71735E4 Offset: 0x71735E4 VA: 0x71735E4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x71736AC Offset: 0x71736AC VA: 0x71736AC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x71734E0 Offset: 0x71734E0 VA: 0x71734E0
	private int GetValueIndexByPos(uint pos) { }

	// RVA: 0x71736E4 Offset: 0x71736E4 VA: 0x71736E4
	public byte[] GetValue() { }

	// RVA: 0x7173768 Offset: 0x7173768 VA: 0x7173768
	public byte[] GetValueOptimize() { }

	// RVA: 0x7173770 Offset: 0x7173770 VA: 0x7173770
	public int GetValueLength() { }

	// RVA: 0x717378C Offset: 0x717378C VA: 0x717378C
	public void SetValue(byte[] value) { }

	// RVA: 0x7173E10 Offset: 0x7173E10 VA: 0x7173E10
	public void SetFull() { }

	// RVA: 0x7173EAC Offset: 0x7173EAC VA: 0x7173EAC
	public static byte BitCount(byte n) { }

	// RVA: 0x7173ED8 Offset: 0x7173ED8 VA: 0x7173ED8
	public uint GetFlagCount() { }

	// RVA: 0x7173AEC Offset: 0x7173AEC VA: 0x7173AEC
	private void UpdateFlagCount() { }
}
