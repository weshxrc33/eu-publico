// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TeamGatherSkinData : CSVBaseData, IGetId // TypeDefIndex: 11931
{

	// Fields
	public ResourceID HudResID; // 0x10
	public ResourceID UsingVfxResID_Enemy; // 0x14
	public ResourceID UsingVfxResID; // 0x18
	public ResourceID ModelVfxResID; // 0x1C
	public ResourceID LogicResID; // 0x20
	public ResourceID ModelResID; // 0x24
	public uint id; // 0x28

	// Methods

	// RVA: 0x50D1250 Offset: 0x50D1250 VA: 0x50D1250 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D12AC Offset: 0x50D12AC VA: 0x50D12AC Slot: 14
	public uint GetId() { }

	// RVA: 0x50D1304 Offset: 0x50D1304 VA: 0x50D1304 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D135C Offset: 0x50D135C VA: 0x50D135C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D13B4 Offset: 0x50D13B4 VA: 0x50D13B4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D1550 Offset: 0x50D1550 VA: 0x50D1550
	public void .ctor() { }

	// RVA: 0x50D15D8 Offset: 0x50D15D8 VA: 0x50D15D8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D1624 Offset: 0x50D1624 VA: 0x50D1624
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D162C Offset: 0x50D162C VA: 0x50D162C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D1634 Offset: 0x50D1634 VA: 0x50D1634
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
