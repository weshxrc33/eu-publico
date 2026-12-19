// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameModeStatsConfigManager : SingletonModule<GameModeStatsConfigManager> // TypeDefIndex: 24870
{

	// Fields
	private Dictionary<uint, GameModeStatsConfigManager.GameModeStatsConfig> m_GameModeToGameModeStatsConfigDic; // 0x18

	// Methods

	// RVA: 0x453BE3C Offset: 0x453BE3C VA: 0x453BE3C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x453BECC Offset: 0x453BECC VA: 0x453BECC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x453BF5C Offset: 0x453BF5C VA: 0x453BF5C
	public GameModeStatsConfigManager.GameModeStatsConfig FindGameModeStatsConfigByModeID(uint mode) { }

	// RVA: 0x453C018 Offset: 0x453C018 VA: 0x453C018
	public List<uint> GetAllOpenLeaderboardGameMode() { }

	// RVA: 0x453C2F8 Offset: 0x453C2F8 VA: 0x453C2F8
	public bool IsGameModeStatsEnabled(uint mode) { }

	// RVA: 0x453C398 Offset: 0x453C398 VA: 0x453C398
	public void OnGameModeStatsGet(CSGetModeStatsConfigRes data) { }

	// RVA: 0x453C784 Offset: 0x453C784 VA: 0x453C784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESortOrder // TypeDefIndex: 24868
{

	// Fields
	public int value__; // 0x0
	public const GameModeStatsConfigManager.ESortOrder None = 0;
	public const GameModeStatsConfigManager.ESortOrder KillAsc = 1;
	public const GameModeStatsConfigManager.ESortOrder KillDesc = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GameModeStatsConfig // TypeDefIndex: 24869
{

	// Fields
	public uint SeasonID; // 0x10
	public uint GameMode; // 0x14
	public bool CSRankDisplay; // 0x18
	public bool BrRankDisplay; // 0x19
	public bool KillDisplay; // 0x1A
	public bool DeathDisplay; // 0x1B
	public bool AssistDisplay; // 0x1C
	public bool KDADisplay; // 0x1D
	public bool MatchDisplay; // 0x1E
	public uint GoPos; // 0x20
	public string SubGopos; // 0x28
	public GameModeStatsConfigManager.ESortOrder Order; // 0x30
	public long StartTime; // 0x38
	public long EndTime; // 0x40
	public bool OpenLimitedTimeRankLeaderboard; // 0x48
	public int LeaderboardMainType; // 0x4C

	// Methods

	// RVA: 0x453C640 Offset: 0x453C640 VA: 0x453C640
	public static GameModeStatsConfigManager.GameModeStatsConfig op_Implicit(ModeStatsConfigDesc data) { }

	// RVA: 0x453C82C Offset: 0x453C82C VA: 0x453C82C
	public void .ctor() { }
}
