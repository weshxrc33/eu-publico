// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopLevelExp : CSVBaseData // TypeDefIndex: 12101
{

	// Fields
	public uint Level; // 0x10
	public uint Exp; // 0x14
	public string Name; // 0x18
	public string Icon; // 0x20
	public uint MaxCost; // 0x28
	public string explain; // 0x30
	public uint RewardType1; // 0x38
	public uint RewardId1; // 0x3C
	public uint RewardCnt1; // 0x40
	public uint RewardType2; // 0x44
	public uint RewardId2; // 0x48
	public uint RewardCnt2; // 0x4C
	public uint RewardType3; // 0x50
	public uint RewardId3; // 0x54
	public uint RewardCnt3; // 0x58
	public uint Subscriptions; // 0x5C
	public uint FollowLimit; // 0x60

	// Methods

	// RVA: 0x51AE9B0 Offset: 0x51AE9B0 VA: 0x51AE9B0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51AEA0C Offset: 0x51AEA0C VA: 0x51AEA0C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51AEE60 Offset: 0x51AEE60 VA: 0x51AEE60
	public List<BaseItemInfo> GetAwardList() { }

	// RVA: 0x51AF18C Offset: 0x51AF18C VA: 0x51AF18C
	public void .ctor() { }

	// RVA: 0x51AF214 Offset: 0x51AF214 VA: 0x51AF214
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51AF260 Offset: 0x51AF260 VA: 0x51AF260
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
