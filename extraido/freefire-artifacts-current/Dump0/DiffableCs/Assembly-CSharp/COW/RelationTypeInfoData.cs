// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RelationTypeInfoData : CSVBaseData // TypeDefIndex: 11832
{

	// Fields
	public uint RelationType; // 0x10
	public string RelationName; // 0x18
	public ResourceID RelationBrokenBadgeIcon; // 0x20
	public string RelationBgUrl; // 0x28
	public string RelationLetterUrl; // 0x30
	public uint RelationFriendMax; // 0x38
	public uint RelationItem; // 0x3C
	public uint RejectCountDown; // 0x40
	public uint RelationBreakUpCD; // 0x44
	public uint RelationBreakUpCountDown; // 0x48

	// Methods

	// RVA: 0x4F35374 Offset: 0x4F35374 VA: 0x4F35374 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F353D0 Offset: 0x4F353D0 VA: 0x4F353D0
	public void SetServerData(RelationTypeInfoDesc res) { }

	// RVA: 0x4F35440 Offset: 0x4F35440 VA: 0x4F35440 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F356A4 Offset: 0x4F356A4 VA: 0x4F356A4
	public void .ctor() { }

	// RVA: 0x4F3572C Offset: 0x4F3572C VA: 0x4F3572C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F35778 Offset: 0x4F35778 VA: 0x4F35778
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
