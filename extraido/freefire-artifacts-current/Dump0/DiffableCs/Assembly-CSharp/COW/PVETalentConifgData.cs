// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PVETalentConifgData : CSVBaseData // TypeDefIndex: 11811
{

	// Fields
	public uint TalentId; // 0x10
	public uint TalentGroup; // 0x14
	public string TalentName; // 0x18
	public string TalentSummary; // 0x20
	public uint TalentLevel; // 0x28
	public ResourceID TalentIcon; // 0x2C
	public string[] DescParams; // 0x30
	public uint UpgradePrice; // 0x38
	public uint UpgradeItem; // 0x3C
	public uint ReplaceID; // 0x40

	// Methods

	// RVA: 0x4F2FF6C Offset: 0x4F2FF6C VA: 0x4F2FF6C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2FFC8 Offset: 0x4F2FFC8 VA: 0x4F2FFC8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F30324 Offset: 0x4F30324 VA: 0x4F30324
	public void .ctor() { }

	// RVA: 0x4F303AC Offset: 0x4F303AC VA: 0x4F303AC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F303F8 Offset: 0x4F303F8 VA: 0x4F303F8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
