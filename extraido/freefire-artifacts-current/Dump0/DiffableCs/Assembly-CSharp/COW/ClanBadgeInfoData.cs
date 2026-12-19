// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanBadgeInfoData : CSVBaseData, IGetId // TypeDefIndex: 11315
{

	// Fields
	public uint BadgeId; // 0x10
	public uint BadgeType; // 0x14
	public string BadgeName; // 0x18
	public string BadgeGetWay; // 0x20
	public string ResourceId; // 0x28
	public string SmallResourceId; // 0x30
	public string IngameResourceId; // 0x38
	public string SmallIngameResourceId; // 0x40
	public uint IsDefault; // 0x48
	public uint UnlockCdt; // 0x4C
	public uint UnlockCdtValue; // 0x50
	public uint FrameReplaceId; // 0x54
	public uint IsNew; // 0x58

	// Methods

	// RVA: 0x4518DA4 Offset: 0x4518DA4 VA: 0x4518DA4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4518E00 Offset: 0x4518E00 VA: 0x4518E00 Slot: 14
	public uint GetId() { }

	// RVA: 0x4518E58 Offset: 0x4518E58 VA: 0x4518E58 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4518EB0 Offset: 0x4518EB0 VA: 0x4518EB0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4518F08 Offset: 0x4518F08 VA: 0x4518F08 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4519150 Offset: 0x4519150 VA: 0x4519150
	public void .ctor() { }

	// RVA: 0x45191D8 Offset: 0x45191D8 VA: 0x45191D8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4519224 Offset: 0x4519224 VA: 0x4519224
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451922C Offset: 0x451922C VA: 0x451922C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4519234 Offset: 0x4519234 VA: 0x4519234
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
