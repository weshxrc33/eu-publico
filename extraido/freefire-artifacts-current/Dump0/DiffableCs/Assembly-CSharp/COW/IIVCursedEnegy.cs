// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IIVCursedEnegy : CSVBaseData, IGetId // TypeDefIndex: 11541
{

	// Fields
	public ResourceID[] UnlockHudEffect; // 0x10
	public string[] DescTipsLong; // 0x18
	public string[] Icon; // 0x20
	public string[] Name; // 0x28
	public uint[] UpgradeItemIDs; // 0x30
	public uint[] UpgradePrice; // 0x38
	public string[] DescTips; // 0x40
	public uint ID; // 0x48
	public uint ItemID; // 0x4C
	public ResourceID NormalEffect; // 0x50
	public ResourceID UnlockEffect; // 0x54
	public uint UnlockPrice; // 0x58

	// Methods

	// RVA: 0x49C3094 Offset: 0x49C3094 VA: 0x49C3094 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C30F0 Offset: 0x49C30F0 VA: 0x49C30F0 Slot: 14
	public uint GetId() { }

	// RVA: 0x49C3148 Offset: 0x49C3148 VA: 0x49C3148 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49C31A0 Offset: 0x49C31A0 VA: 0x49C31A0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49C31F8 Offset: 0x49C31F8 VA: 0x49C31F8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49C3444 Offset: 0x49C3444 VA: 0x49C3444
	public void .ctor() { }

	// RVA: 0x49C34CC Offset: 0x49C34CC VA: 0x49C34CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C3518 Offset: 0x49C3518 VA: 0x49C3518
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49C3520 Offset: 0x49C3520 VA: 0x49C3520
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49C3528 Offset: 0x49C3528 VA: 0x49C3528
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
