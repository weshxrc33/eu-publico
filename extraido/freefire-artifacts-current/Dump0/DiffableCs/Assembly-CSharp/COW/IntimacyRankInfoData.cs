// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IntimacyRankInfoData : CSVBaseData // TypeDefIndex: 11595
{

	// Fields
	public uint RelationType; // 0x10
	public uint IntimacyRank; // 0x14
	public uint LowerBound; // 0x18
	public uint UpperBound; // 0x1C
	public ResourceID RelationBadgeIcon; // 0x20
	public ResourceID ProfileIcon; // 0x24

	// Methods

	// RVA: 0x4B442A0 Offset: 0x4B442A0 VA: 0x4B442A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B44358 Offset: 0x4B44358 VA: 0x4B44358
	public static string GeneratePrimaryKey(uint relationType, uint IntimacyRank) { }

	// RVA: 0x4B443D8 Offset: 0x4B443D8 VA: 0x4B443D8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4B44630 Offset: 0x4B44630 VA: 0x4B44630
	public void .ctor() { }

	// RVA: 0x4B446B8 Offset: 0x4B446B8 VA: 0x4B446B8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B44704 Offset: 0x4B44704 VA: 0x4B44704
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
