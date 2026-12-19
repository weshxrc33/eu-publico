// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionLoadingCardData : CSVBaseData, IGetId // TypeDefIndex: 11369
{

	// Fields
	public uint ItemID; // 0x10
	public uint SortID; // 0x14
	public string Name; // 0x18
	public ResourceID BaseResID; // 0x20
	public uint IsHide; // 0x24

	// Methods

	// RVA: 0x4639DE0 Offset: 0x4639DE0 VA: 0x4639DE0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4639E3C Offset: 0x4639E3C VA: 0x4639E3C Slot: 14
	public uint GetId() { }

	// RVA: 0x4639E94 Offset: 0x4639E94 VA: 0x4639E94 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4639EEC Offset: 0x4639EEC VA: 0x4639EEC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4639F44 Offset: 0x4639F44 VA: 0x4639F44 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x463A0AC Offset: 0x463A0AC VA: 0x463A0AC
	public void .ctor() { }

	// RVA: 0x463A134 Offset: 0x463A134 VA: 0x463A134
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x463A180 Offset: 0x463A180 VA: 0x463A180
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x463A188 Offset: 0x463A188 VA: 0x463A188
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x463A190 Offset: 0x463A190 VA: 0x463A190
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
