// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorUnlockData : CSVBaseData // TypeDefIndex: 25060
{

	// Fields
	public uint TailorID; // 0x10
	public uint UnlockIndex; // 0x14
	public UnLockType UnlockType; // 0x18
	public uint UnlockItemID; // 0x1C

	// Methods

	// RVA: 0x4591C40 Offset: 0x4591C40 VA: 0x4591C40 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4591CA4 Offset: 0x4591CA4 VA: 0x4591CA4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4591E3C Offset: 0x4591E3C VA: 0x4591E3C
	public void .ctor() { }

	// RVA: 0x4591EC4 Offset: 0x4591EC4 VA: 0x4591EC4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4591F10 Offset: 0x4591F10 VA: 0x4591F10
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
