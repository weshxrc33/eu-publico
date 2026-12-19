// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TrainingMiniGameDataManager : SingletonModule<TrainingMiniGameDataManager> // TypeDefIndex: 27776
{

	// Fields
	private TrainingShootingGameData m_ShootingGameData; // 0x18
	private TrainingIceWallPracticeData m_IceWallPracticeData; // 0x20
	private TrainingGrenadePracticeData m_GrenadePracticeData; // 0x28
	private Dictionary<uint, ServerMiniGameData> m_ServerMiniGameDataDict; // 0x30
	private TrainingBillBoardData m_BillBoardData; // 0x38

	// Methods

	// RVA: 0x4F61A5C Offset: 0x4F61A5C VA: 0x4F61A5C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4F61AEC Offset: 0x4F61AEC VA: 0x4F61AEC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4F61FC4 Offset: 0x4F61FC4 VA: 0x4F61FC4
	public TrainingBillBoardData GetBillBoardData() { }

	// RVA: 0x4F62024 Offset: 0x4F62024 VA: 0x4F62024
	public TrainingShootingGameData GetShootingGameData() { }

	// RVA: 0x4F62084 Offset: 0x4F62084 VA: 0x4F62084
	public TrainingIceWallPracticeData GetIceWallPracticeData() { }

	// RVA: 0x4F620E4 Offset: 0x4F620E4 VA: 0x4F620E4
	public TrainingGrenadePracticeData GetGrenadePracticeData() { }

	// RVA: 0x4F62144 Offset: 0x4F62144 VA: 0x4F62144
	public ServerMiniGameData GetMiniGameDataByGameType(GELGJDDLGMN gameType) { }

	// RVA: 0x4F62208 Offset: 0x4F62208 VA: 0x4F62208
	public ResourceID GetMiniGameEffectRes(GELGJDDLGMN gameType, int effectId) { }

	// RVA: 0x4F6232C Offset: 0x4F6232C VA: 0x4F6232C
	public void .ctor() { }
}
