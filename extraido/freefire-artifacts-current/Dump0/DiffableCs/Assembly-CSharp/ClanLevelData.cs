// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClanLevelData : CSVBaseData // TypeDefIndex: 15
{

	// Fields
	public int Level; // 0x10
	public int MinHonor; // 0x14
	public int ExpBuffFactor; // 0x18
	public int GoldBuffFactor; // 0x1C
	public int SizeImproved; // 0x20
	public int GoldLimitImproved; // 0x24
	public int AwardType1; // 0x28
	public int AwardId1; // 0x2C
	public int AwardNum1; // 0x30
	public int AwardMaxNum1; // 0x34
	public int AwardType2; // 0x38
	public int AwardId2; // 0x3C
	public int AwardNum2; // 0x40
	public int AwardMaxNum2; // 0x44
	public int MinClanActiveness; // 0x48
	public int MaxClanActiveness; // 0x4C
	public int RepairClanActiveness; // 0x50
	public int MaxLevelProgressShowActiveness; // 0x54
	public string LevelIcon; // 0x58

	// Methods

	// RVA: 0x15398FC Offset: 0x15398FC VA: 0x15398FC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x1539908 Offset: 0x1539908 VA: 0x1539908 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x1539D28 Offset: 0x1539D28 VA: 0x1539D28
	public void .ctor() { }
}
