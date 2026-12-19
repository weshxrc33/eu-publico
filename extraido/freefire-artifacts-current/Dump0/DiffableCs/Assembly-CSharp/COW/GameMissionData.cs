// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameMissionData : CSVBaseData, IGetId // TypeDefIndex: 11494
{

	// Fields
	public int HippoCrisisCount; // 0x10
	public int CoinCount; // 0x14
	public bool ShowCountdown; // 0x18
	public string Description; // 0x20
	public string TypeName; // 0x28
	public string Parameters; // 0x30
	public string TypeColor; // 0x38
	public string[] group_mode; // 0x40
	public string reward_description; // 0x48
	public string[] Rewards; // 0x50
	public string MachineDescription; // 0x58
	public ResourceID FailureEffect; // 0x60
	public ResourceID ActivationSound; // 0x64
	public float Param2; // 0x68
	public float Param1; // 0x6C
	public uint Type; // 0x70
	public uint ID; // 0x74
	public float TimeLimit; // 0x78
	public float StartTime; // 0x7C
	public ResourceID FailureSound; // 0x80
	public ResourceID IconRes; // 0x84
	public ResourceID VictorySound; // 0x88
	public ResourceID ActivationEffect; // 0x8C
	public ResourceID VictoryEffect; // 0x90
	public bool HideCountdown; // 0x94
	public bool ShowInPC; // 0x95

	// Methods

	// RVA: 0x49B4B78 Offset: 0x49B4B78 VA: 0x49B4B78 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x49B4DFC Offset: 0x49B4DFC VA: 0x49B4DFC
	private int GetCount(string[] infos) { }

	// RVA: 0x49B4EA8 Offset: 0x49B4EA8 VA: 0x49B4EA8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49B4F04 Offset: 0x49B4F04 VA: 0x49B4F04 Slot: 14
	public uint GetId() { }

	// RVA: 0x49B4F5C Offset: 0x49B4F5C VA: 0x49B4F5C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49B4FB4 Offset: 0x49B4FB4 VA: 0x49B4FB4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49B500C Offset: 0x49B500C VA: 0x49B500C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49B53D8 Offset: 0x49B53D8 VA: 0x49B53D8
	public void .ctor() { }

	// RVA: 0x49B5470 Offset: 0x49B5470 VA: 0x49B5470
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x49B5478 Offset: 0x49B5478 VA: 0x49B5478
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49B54C4 Offset: 0x49B54C4 VA: 0x49B54C4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49B54CC Offset: 0x49B54CC VA: 0x49B54CC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49B54D4 Offset: 0x49B54D4 VA: 0x49B54D4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
