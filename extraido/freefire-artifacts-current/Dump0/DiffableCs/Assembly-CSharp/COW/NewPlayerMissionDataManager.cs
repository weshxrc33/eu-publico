// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerMissionDataManager : SingletonModule<NewPlayerMissionDataManager> // TypeDefIndex: 24921
{

	// Fields
	private const int NEW_PLAYER_EVENT_DAYS = 7;
	private List<NewPlayerSevenDaysData> missionTable; // 0x18
	private List<NewPlayerSevenDaysAwardData> awardTable; // 0x20
	private Dictionary<uint, uint[]> achievementId2SubMissionsDict; // 0x28

	// Methods

	// RVA: 0x455541C Offset: 0x455541C VA: 0x455541C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4555508 Offset: 0x4555508 VA: 0x4555508 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45556A0 Offset: 0x45556A0 VA: 0x45556A0
	public uint[] GetSubMissionsById(uint id) { }

	// RVA: 0x4555954 Offset: 0x4555954 VA: 0x4555954
	public NewPlayerSevenDaysAwardData GetMissionTodayById(uint id) { }

	// RVA: 0x4555B1C Offset: 0x4555B1C VA: 0x4555B1C
	public NewPlayerSevenDaysData GetMissionById(uint id) { }

	// RVA: 0x4555D28 Offset: 0x4555D28 VA: 0x4555D28
	public void .ctor() { }
}
