// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialManager : SingletonModule<UGCTutorialManager> // TypeDefIndex: 33238
{

	// Fields
	private const string PREFS_KEY_SEQUENCE_ID = "UGCTutorial_SequenceId";
	private const string PREFS_KEY_LEVEL_INDEX = "UGCTutorial_LevelIndex";
	private const string PREFS_KEY_TASK_INDEX = "UGCTutorial_TaskIndex";
	private string m_CurrentSequenceId; // 0x18
	private int m_SavedLevelIndex; // 0x20
	private int m_SavedTaskIndex; // 0x24
	private Dictionary<string, UGCTutorialSequenceData> m_SequenceCache; // 0x28
	private Dictionary<int, UGCTutorialLevelConfig> m_LevelConfigById; // 0x30
	private Dictionary<int, UGCTutorialLevelConfig> m_LevelConfigByLevelId; // 0x38

	// Properties
	public string CurrentSequenceId { get; }
	public int SavedLevelIndex { get; }
	public int SavedTaskIndex { get; }

	// Methods

	// RVA: 0x58D1894 Offset: 0x58D1894 VA: 0x58D1894
	public string get_CurrentSequenceId() { }

	// RVA: 0x58D18F4 Offset: 0x58D18F4 VA: 0x58D18F4
	public int get_SavedLevelIndex() { }

	// RVA: 0x58D1954 Offset: 0x58D1954 VA: 0x58D1954
	public int get_SavedTaskIndex() { }

	// RVA: 0x58D19B4 Offset: 0x58D19B4 VA: 0x58D19B4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x58D2090 Offset: 0x58D2090 VA: 0x58D2090 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x58D21D0 Offset: 0x58D21D0 VA: 0x58D21D0
	public UGCTutorialSequenceData GetSequenceData(string sequenceId) { }

	// RVA: 0x58D2314 Offset: 0x58D2314 VA: 0x58D2314
	public UGCTutorialSequenceData GetCurrentSequence() { }

	// RVA: 0x58D2370 Offset: 0x58D2370 VA: 0x58D2370
	public UGCTutorialLevelConfig GetLevelConfigByLevelId(int levelId) { }

	// RVA: 0x58D244C Offset: 0x58D244C VA: 0x58D244C
	public UGCTutorialLevelConfig GetLevelConfigByRawLevelId(string rawLevelId) { }

	// RVA: 0x58D26C8 Offset: 0x58D26C8 VA: 0x58D26C8
	public UGCTutorialLevelConfig GetCurrentLevelConfig() { }

	// RVA: 0x58D28E8 Offset: 0x58D28E8 VA: 0x58D28E8
	public void SaveProgress(int levelIndex, int taskIndex) { }

	// RVA: 0x58D1FA8 Offset: 0x58D1FA8 VA: 0x58D1FA8
	public void ResetProgress() { }

	// RVA: 0x58D2B48 Offset: 0x58D2B48 VA: 0x58D2B48
	public bool IsSequenceCompleted() { }

	// RVA: 0x58D1B28 Offset: 0x58D1B28 VA: 0x58D1B28
	private void LoadLevelConfigs() { }

	// RVA: 0x58D25C8 Offset: 0x58D25C8 VA: 0x58D25C8
	private bool TryParseLevelId(string rawLevelId, out int levelId) { }

	// RVA: 0x58D2C30 Offset: 0x58D2C30 VA: 0x58D2C30
	public void .ctor() { }
}
