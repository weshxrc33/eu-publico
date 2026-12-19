// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HuntingGroundRoundInfoData : CSVBaseData // TypeDefIndex: 11532
{

	// Fields
	public int ID; // 0x10
	public int RoundID; // 0x14
	public int Difficulty; // 0x18
	public DHBCHKFPFLF RoundTargetType; // 0x1C
	public string RoundTitleName; // 0x20
	public string StageName; // 0x28
	public string RoundName; // 0x30
	public string[] RoundNameParam; // 0x38
	public string MissonName; // 0x40
	public string[] MissonNameParam; // 0x48
	public int RoundTime; // 0x50
	public int ZombieNum; // 0x54
	public bool IsBossRound; // 0x58
	public bool NeedInitDragonHeadType; // 0x59
	public int BossHPLayerCount; // 0x5C
	public int EnterCutSceneIndex; // 0x60
	public int LeaveCutSceneIndex; // 0x64
	public int LevelID; // 0x68

	// Methods

	// RVA: 0x49C0460 Offset: 0x49C0460 VA: 0x49C0460 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C04BC Offset: 0x49C04BC VA: 0x49C04BC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49C0A48 Offset: 0x49C0A48 VA: 0x49C0A48
	public void .ctor() { }

	// RVA: 0x49C0AD0 Offset: 0x49C0AD0 VA: 0x49C0AD0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C0B1C Offset: 0x49C0B1C VA: 0x49C0B1C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
