// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerSevenDaysData : CSVBaseData // TypeDefIndex: 11711
{

	// Fields
	public int achievementID; // 0x10
	public string achievementIntro; // 0x18
	public string ahievemtnDetailKey; // 0x20
	public bool haveGoto; // 0x28
	public int gotoGuideID; // 0x2C
	public int CdtValue; // 0x30
	public AwardDesc award; // 0x38
	public int PreCdtValue; // 0x40
	public uint Gopos; // 0x44
	public string SubGopos; // 0x48

	// Methods

	// RVA: 0x4DE01D0 Offset: 0x4DE01D0 VA: 0x4DE01D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DE022C Offset: 0x4DE022C VA: 0x4DE022C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DE0640 Offset: 0x4DE0640 VA: 0x4DE0640
	public void .ctor() { }

	// RVA: 0x4DE06C8 Offset: 0x4DE06C8 VA: 0x4DE06C8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE0714 Offset: 0x4DE0714 VA: 0x4DE0714
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
