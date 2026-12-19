// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LeaderBoardRankConditionManager : SingletonModule<LeaderBoardRankConditionManager> // TypeDefIndex: 24895
{

	// Fields
	private Dictionary<int, LeaderboardRankingCdtDesc> m_LeaderBoardRankCdtDict; // 0x18
	private bool m_IsInWhiteList; // 0x20

	// Methods

	// RVA: 0x454C8E4 Offset: 0x454C8E4 VA: 0x454C8E4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x454C940 Offset: 0x454C940 VA: 0x454C940
	public void ProcessData(List<LeaderboardRankingCdtDesc> cdtList) { }

	// RVA: 0x454CB78 Offset: 0x454CB78 VA: 0x454CB78 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x454CC08 Offset: 0x454CC08 VA: 0x454CC08
	public void SetIsInWhiteList(bool isInWhiteList) { }

	// RVA: 0x454CC70 Offset: 0x454CC70 VA: 0x454CC70
	public LeaderboardRankingCdtDesc GetLeaderBoardRankCdt(int boardID) { }

	// RVA: 0x454CD34 Offset: 0x454CD34 VA: 0x454CD34
	public LeaderBoardRankConditionManager.ELeaderBoardRankCdtType CheckLeaderBoardListRule(int boardID, LeaderBoardInfo playerInfo, LeaderBoardRankConditionManager.ELeaderboardRankType rankType, uint weaponID = 0, ulong leaderBoardID = 0) { }

	// RVA: 0x454D4A4 Offset: 0x454D4A4 VA: 0x454D4A4
	private uint GetMinScoreInLeaderBoard(List<LeaderBoardInfo> list) { }

	// RVA: 0x454D590 Offset: 0x454D590 VA: 0x454D590
	private uint GetMinCSScoreInLeaderBoard(List<LeaderBoardInfo> list) { }

	// RVA: 0x454D66C Offset: 0x454D66C VA: 0x454D66C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELeaderBoardRankCdtType // TypeDefIndex: 24893
{

	// Fields
	public int value__; // 0x0
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType NONE = 0;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType LEVEL = 1;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType RANK = 2;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType KILL = 3;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType MATCH = 4;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType KD = 5;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType HEADSHOTKILL = 6;
	public const LeaderBoardRankConditionManager.ELeaderBoardRankCdtType HEADSHOT = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELeaderboardRankType // TypeDefIndex: 24894
{

	// Fields
	public int value__; // 0x0
	public const LeaderBoardRankConditionManager.ELeaderboardRankType BRRank = 0;
	public const LeaderBoardRankConditionManager.ELeaderboardRankType CSRank = 1;
	public const LeaderBoardRankConditionManager.ELeaderboardRankType Other = 2;
}
