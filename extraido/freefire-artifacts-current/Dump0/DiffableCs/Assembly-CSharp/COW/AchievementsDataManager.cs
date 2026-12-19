// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AchievementsDataManager : SingletonModule<AchievementsDataManager> // TypeDefIndex: 24644
{

	// Fields
	private Dictionary<int, AchievementData> m_AchievementsDict; // 0x18

	// Methods

	// RVA: 0x448EE00 Offset: 0x448EE00 VA: 0x448EE00 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x448F068 Offset: 0x448F068 VA: 0x448F068 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x448F12C Offset: 0x448F12C VA: 0x448F12C
	public AchievementData FindAchievementDataByID(int id) { }

	// RVA: 0x448F20C Offset: 0x448F20C VA: 0x448F20C
	public AchievementData GetTopPriorityAchievementData(uint[] achievementList) { }

	// RVA: 0x448F32C Offset: 0x448F32C VA: 0x448F32C
	public void .ctor() { }
}
