// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerSevenDaysAwardData : CSVBaseData // TypeDefIndex: 11710
{

	// Fields
	public uint achievementId; // 0x10
	public uint mustDoTask; // 0x14
	public uint dayID; // 0x18
	public string dayTitleKey; // 0x20
	public int achievementCount; // 0x28
	public uint[] achievementIDArray; // 0x30
	public AwardDesc award; // 0x38

	// Methods

	// RVA: 0x4DDFD2C Offset: 0x4DDFD2C VA: 0x4DDFD2C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDFD88 Offset: 0x4DDFD88 VA: 0x4DDFD88 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DE00F4 Offset: 0x4DE00F4 VA: 0x4DE00F4
	public void .ctor() { }

	// RVA: 0x4DE017C Offset: 0x4DE017C VA: 0x4DE017C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE01C8 Offset: 0x4DE01C8 VA: 0x4DE01C8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
