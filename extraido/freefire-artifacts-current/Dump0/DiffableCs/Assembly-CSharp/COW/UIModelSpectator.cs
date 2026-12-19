// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelSpectator : UIBaseModel // TypeDefIndex: 27212
{

	// Fields
	[CompilerGenerated]
	private UIModelSpectator.InfoTab <CurrentInfoTab>k__BackingField; // 0x1C
	private List<byte> m_TeamList; // 0x20
	private Dictionary<byte, List<PlayerData>> m_TeamPlayerDic; // 0x28
	private Dictionary<HMGPJFPFGNN, PlayerData> m_PlayerDic; // 0x30
	private List<TeamData> m_TeamDataList; // 0x38
	public Dictionary<HMGPJFPFGNN, PlayerHudOperate> PlayerHudOperateDic; // 0x40
	private List<RankingTeamData> m_RankingTeamDataList; // 0x48
	private List<AccTeamData> m_AccTeamDataList; // 0x50
	private Dictionary<int, UIModelSpectator.TeamWinInfo> m_RoundResult; // 0x58
	private Dictionary<HMGPJFPFGNN, List<PlayerKillInfo>> m_PlayerKillInfoList; // 0x60
	private Dictionary<HMGPJFPFGNN, List<PlayerBestStatsData>> m_PlayerOutStandingStats; // 0x68
	private Dictionary<HMGPJFPFGNN, Dictionary<string, HudConfigItem>> m_PlayerHudSetting; // 0x70
	private Dictionary<HMGPJFPFGNN, PlayerSyncSetting> m_PlayerOtherSetting; // 0x78
	public const uint PropID_PlayerAdded = 2;
	public const uint PropID_AirDropChanged = 4;
	public const uint PropID_PlayerDeleted = 8;
	public const uint PropID_PlayerKillCountChanged = 16;
	public const uint PropID_PlayerRemainingCountChanged = 32;
	public const uint PropID_SpectatorRejoin = 128;
	public const uint PropID_SafeZoneChanged = 256;
	public const uint PropID_TeamAce = 512;
	public const uint PropID_GameAchievement = 1024;
	public const uint PropID_ScoreChanged = 2048;
	public const uint PropID_PlayerRankGet = 4096;
	public const uint PropID_CombatLevelUpdated = 8192;
	public const uint PropID_PlayerDeadCountChanged = 16384;
	public const uint PropID_PlayerAssistCountChanged = 32768;
	public const uint PropID_LiveCountChanged = 65536;
	public const uint PropID_ReviveChanged = 131072;
	public const uint PropID_TeamWinRateChange = 262144;
	public const uint PropID_PCGameAchievement = 524288;
	public bool HasPlayerDead; // 0x80
	private Dictionary<uint, AirdropInfo> m_Airdrops; // 0x88
	private Dictionary<uint, Vector3> m_AirdopsPos; // 0x90
	public List<AirdropInfo> m_AirDropsList; // 0x98
	private List<PlayerData> m_DeadOrderList; // 0xA0
	private List<ResultTeamData> m_MatchResult; // 0xA8
	private ResultMVPInfo m_MVPInfo; // 0xB0
	[CompilerGenerated]
	private bool <IsHonorChallengeResultValid>k__BackingField; // 0xB8
	private int m_RemainingPlayerCount; // 0xBC
	[CompilerGenerated]
	private bool <GroupIconEnabled>k__BackingField; // 0xC0
	private HMGPJFPFGNN m_currentKillLeaderPlayerID; // 0xC8
	[CompilerGenerated]
	private HMGPJFPFGNN <CurrentKillLeaderPlayerID>k__BackingField; // 0xE0
	[CompilerGenerated]
	private bool <PetSkillVisible>k__BackingField; // 0xF8
	public int FirstPerspective; // 0xFC
	public int WatchBattlePerspective; // 0x100
	public float UI_PLAYER_ITEM_HEIGHT; // 0x104
	private bool m_ShowTargetPlayerHud; // 0x108
	private List<HMGPJFPFGNN> m_KingOfKiller_Player; // 0x110
	private byte m_KingOfKiller_Team; // 0x118
	private float m_BattleCheckedTime; // 0x11C
	private HashSet<byte> m_InBattleTeams; // 0x120
	private List<ReplayEvent> m_ReplayEventList; // 0x128
	private BitArrayBoolean m_InputBlock; // 0x130
	public const uint INPUT_BLCOK_VIDEO_UI_FOUCUSED = 1;
	public const uint INPUT_BLOCK_CHAT = 2;

	// Properties
	public UIModelSpectator.InfoTab CurrentInfoTab { get; set; }
	public List<byte> TeamList { get; }
	public Dictionary<HMGPJFPFGNN, PlayerData> PlayerDic { get; }
	public List<TeamData> TeamDataList { get; }
	public List<RankingTeamData> RankingTeamDataListByLiving { get; }
	public List<RankingTeamData> RankingTeamDataByCombatLevel { get; }
	public List<AccTeamData> AccTeamDataList { get; }
	public Dictionary<int, UIModelSpectator.TeamWinInfo> RoundResult { get; }
	public Dictionary<uint, AirdropInfo> Airdrops { get; }
	public List<AirdropInfo> AirdropsList { get; }
	public bool IsHonorChallengeResultValid { get; set; }
	public List<ResultTeamData> MatchResult { get; }
	public int RemainPlayer { get; }
	public bool GroupIconEnabled { get; set; }
	public HMGPJFPFGNN CurrentKillLeaderPlayerID { get; set; }
	public bool PetSkillVisible { get; set; }
	public bool ShowTargetPlayerHud { get; set; }
	public List<HMGPJFPFGNN> KingOfKiller_Player { get; }
	public byte KingOfKiller_Team { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4D27750 Offset: 0x4D27750 VA: 0x4D27750
	public UIModelSpectator.InfoTab get_CurrentInfoTab() { }

	[CompilerGenerated]
	// RVA: 0x4D27758 Offset: 0x4D27758 VA: 0x4D27758
	public void set_CurrentInfoTab(UIModelSpectator.InfoTab value) { }

	// RVA: 0x4D27760 Offset: 0x4D27760 VA: 0x4D27760
	public List<byte> get_TeamList() { }

	// RVA: 0x4D277C0 Offset: 0x4D277C0 VA: 0x4D277C0
	public Dictionary<HMGPJFPFGNN, PlayerData> get_PlayerDic() { }

	// RVA: 0x4D27820 Offset: 0x4D27820 VA: 0x4D27820
	public List<TeamData> get_TeamDataList() { }

	// RVA: 0x4D27878 Offset: 0x4D27878 VA: 0x4D27878
	public List<RankingTeamData> get_RankingTeamDataListByLiving() { }

	// RVA: 0x4D27A38 Offset: 0x4D27A38 VA: 0x4D27A38
	public List<RankingTeamData> get_RankingTeamDataByCombatLevel() { }

	// RVA: 0x4D27BF8 Offset: 0x4D27BF8 VA: 0x4D27BF8
	public List<AccTeamData> get_AccTeamDataList() { }

	// RVA: 0x4D27C58 Offset: 0x4D27C58 VA: 0x4D27C58
	public Dictionary<int, UIModelSpectator.TeamWinInfo> get_RoundResult() { }

	// RVA: 0x4D27CB0 Offset: 0x4D27CB0 VA: 0x4D27CB0
	public void AddRoundResult(int round, byte winTeamId, byte winReason) { }

	// RVA: 0x4D27EE8 Offset: 0x4D27EE8 VA: 0x4D27EE8
	public List<PlayerKillInfo> GetPlayerKillInfo(HMGPJFPFGNN id) { }

	// RVA: 0x4D28018 Offset: 0x4D28018 VA: 0x4D28018
	public List<PlayerBestStatsData> GetPlayerOutStandingStats(HMGPJFPFGNN pId) { }

	// RVA: 0x4D28148 Offset: 0x4D28148 VA: 0x4D28148
	public void SetPlayerOutStandingStats(HMGPJFPFGNN pId, List<ECDMIBEEGNL> gsStats) { }

	// RVA: 0x4D2841C Offset: 0x4D2841C VA: 0x4D2841C
	public Dictionary<uint, AirdropInfo> get_Airdrops() { }

	// RVA: 0x4D2847C Offset: 0x4D2847C VA: 0x4D2847C
	public List<AirdropInfo> get_AirdropsList() { }

	[CompilerGenerated]
	// RVA: 0x4D284DC Offset: 0x4D284DC VA: 0x4D284DC
	public bool get_IsHonorChallengeResultValid() { }

	[CompilerGenerated]
	// RVA: 0x4D284E4 Offset: 0x4D284E4 VA: 0x4D284E4
	private void set_IsHonorChallengeResultValid(bool value) { }

	// RVA: 0x4D284EC Offset: 0x4D284EC VA: 0x4D284EC
	public List<ResultTeamData> get_MatchResult() { }

	// RVA: 0x4D2854C Offset: 0x4D2854C VA: 0x4D2854C
	public int get_RemainPlayer() { }

	[CompilerGenerated]
	// RVA: 0x4D285AC Offset: 0x4D285AC VA: 0x4D285AC
	public bool get_GroupIconEnabled() { }

	[CompilerGenerated]
	// RVA: 0x4D285B4 Offset: 0x4D285B4 VA: 0x4D285B4
	public void set_GroupIconEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4D285BC Offset: 0x4D285BC VA: 0x4D285BC
	public HMGPJFPFGNN get_CurrentKillLeaderPlayerID() { }

	[CompilerGenerated]
	// RVA: 0x4D285D0 Offset: 0x4D285D0 VA: 0x4D285D0
	public void set_CurrentKillLeaderPlayerID(HMGPJFPFGNN value) { }

	// RVA: 0x4D285E4 Offset: 0x4D285E4 VA: 0x4D285E4 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x4D28644 Offset: 0x4D28644 VA: 0x4D28644
	public bool get_PetSkillVisible() { }

	[CompilerGenerated]
	// RVA: 0x4D2864C Offset: 0x4D2864C VA: 0x4D2864C
	public void set_PetSkillVisible(bool value) { }

	// RVA: 0x4D28654 Offset: 0x4D28654 VA: 0x4D28654
	public bool get_ShowTargetPlayerHud() { }

	// RVA: 0x4D28714 Offset: 0x4D28714 VA: 0x4D28714
	public void set_ShowTargetPlayerHud(bool value) { }

	// RVA: 0x4D2877C Offset: 0x4D2877C VA: 0x4D2877C
	public void StartMatch() { }

	// RVA: 0x4D28B1C Offset: 0x4D28B1C VA: 0x4D28B1C
	public void OnAddPlayer(Player player) { }

	// RVA: 0x4D29F40 Offset: 0x4D29F40 VA: 0x4D29F40
	public void OnDelPlayer(HMGPJFPFGNN id, HMGPJFPFGNN killerId, Vector3 last_position, Vector3 last_forward, bool pendingRevive) { }

	// RVA: 0x4D2A19C Offset: 0x4D2A19C VA: 0x4D2A19C
	public void UpdateReviveInfo(Player p) { }

	// RVA: 0x4D2A254 Offset: 0x4D2A254 VA: 0x4D2A254
	public void OnHandlePlayerKillInfo(HMGPJFPFGNN bekillid, HMGPJFPFGNN damager, int weaponID) { }

	// RVA: 0x4D29D44 Offset: 0x4D29D44 VA: 0x4D29D44
	public void SortTeams() { }

	// RVA: 0x4D2A5D0 Offset: 0x4D2A5D0 VA: 0x4D2A5D0
	private bool IsTeamDead(TeamData team) { }

	// RVA: 0x4D2A77C Offset: 0x4D2A77C VA: 0x4D2A77C
	public void OnAlivePlayerCountChanged(int remainingPlayers) { }

	// RVA: 0x4D2A840 Offset: 0x4D2A840 VA: 0x4D2A840
	public void UpdatePlayerHudOperate(List<OCMHCLNHFHG> list) { }

	// RVA: 0x4D2AB5C Offset: 0x4D2AB5C VA: 0x4D2AB5C
	public void UpdatePlayerHudSetting(HMGPJFPFGNN pid, byte[] bytes, uint hudIndex, bool leftFire, float notchSize) { }

	// RVA: 0x4D2ADCC Offset: 0x4D2ADCC VA: 0x4D2ADCC
	public Dictionary<HMGPJFPFGNN, Dictionary<string, HudConfigItem>> GetTargetPlayerHudData() { }

	// RVA: 0x4D2AE2C Offset: 0x4D2AE2C VA: 0x4D2AE2C
	public PlayerSyncSetting GetTargetPlayerOtherSetting() { }

	// RVA: 0x4D2B004 Offset: 0x4D2B004 VA: 0x4D2B004
	public void OnUpdatePlayerKillCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2B1D8 Offset: 0x4D2B1D8 VA: 0x4D2B1D8
	public void OnUpdatePlayerDeadCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2B3C4 Offset: 0x4D2B3C4 VA: 0x4D2B3C4
	public void OnUpdatePlayerAssistCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2B5B0 Offset: 0x4D2B5B0 VA: 0x4D2B5B0
	public void OnUpdatePlayerTotalDamage(HMGPJFPFGNN id, uint oldValue, uint newValue) { }

	// RVA: 0x4D2B6EC Offset: 0x4D2B6EC VA: 0x4D2B6EC
	public void OnUpdatePlayerFactionID(HMGPJFPFGNN id, int factionID) { }

	// RVA: 0x4D2B814 Offset: 0x4D2B814 VA: 0x4D2B814
	public void OnUpdatePlayerKnockDownCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2B924 Offset: 0x4D2B924 VA: 0x4D2B924
	public void OnUpdatePlayerHealingAmount(HMGPJFPFGNN id, uint oldValue, uint newValue) { }

	// RVA: 0x4D2BA34 Offset: 0x4D2BA34 VA: 0x4D2BA34
	public void OnUpdatePlayerResurrectTeammateCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2BB44 Offset: 0x4D2BB44 VA: 0x4D2BB44
	public void OnUpdatePlayerRevivalCount(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2BC54 Offset: 0x4D2BC54 VA: 0x4D2BC54
	public void OnUpdateKnockDownRealDamage(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2BD64 Offset: 0x4D2BD64 VA: 0x4D2BD64
	public void OnUpdatePlayerHeadShootKill(HMGPJFPFGNN id, byte oldValue, byte newValue) { }

	// RVA: 0x4D2BE74 Offset: 0x4D2BE74 VA: 0x4D2BE74
	public void OnUpdatePlayerCSRatingPoint(HMGPJFPFGNN id, float oldValue, float newValue) { }

	// RVA: 0x4D2BF84 Offset: 0x4D2BF84 VA: 0x4D2BF84
	public void OnUpdatePlayerIsTeamMVP(HMGPJFPFGNN id, bool oldValue, bool newValue) { }

	// RVA: 0x4D2C094 Offset: 0x4D2C094 VA: 0x4D2C094
	public void UpdatePlayerTokenCount(HMGPJFPFGNN id, int oldValue, int newValue) { }

	// RVA: 0x4D2C1A4 Offset: 0x4D2C1A4 VA: 0x4D2C1A4
	public int GetPlayerTokenCount(HMGPJFPFGNN id) { }

	[IDTag(0)]
	// RVA: 0x4D2C298 Offset: 0x4D2C298 VA: 0x4D2C298
	public void OnUpdateTeamWinNum(byte teamID, uint newValue) { }

	[IDTag(1)]
	// RVA: 0x4D2C3AC Offset: 0x4D2C3AC VA: 0x4D2C3AC
	public void OnUpdateTeamWinNum(HMGPJFPFGNN id, uint newValue) { }

	// RVA: 0x4D2C554 Offset: 0x4D2C554 VA: 0x4D2C554
	public Player GetNextLivePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x4D2C884 Offset: 0x4D2C884 VA: 0x4D2C884
	public Player GetPrevLivePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x4D2CBB4 Offset: 0x4D2CBB4 VA: 0x4D2CBB4
	public Player GetTeamNextLivePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x4D2CDC4 Offset: 0x4D2CDC4 VA: 0x4D2CDC4
	public Player GetTeamPrevLivePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x4D2CFD0 Offset: 0x4D2CFD0 VA: 0x4D2CFD0
	public Player GetNextTeamLivePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x4D2D1F0 Offset: 0x4D2D1F0 VA: 0x4D2D1F0
	public Player GetPrevTeamLivePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x4D2D418 Offset: 0x4D2D418 VA: 0x4D2D418
	public Player GetRandomPlayer() { }

	// RVA: 0x4D2D5AC Offset: 0x4D2D5AC VA: 0x4D2D5AC
	public Player GetFirtstLivePlayerByTeamId(int teamId) { }

	// RVA: 0x4D2D790 Offset: 0x4D2D790 VA: 0x4D2D790
	public Player GetLivePlayerByTeamIdAndPlayerIndex(int teamId, int playerIndex) { }

	// RVA: 0x4D2D8F0 Offset: 0x4D2D8F0 VA: 0x4D2D8F0
	public Player GetPlayerByTeamIdAndPlayerIndexStrict(int teamId, int playerIndex) { }

	// RVA: 0x4D2D6CC Offset: 0x4D2D6CC VA: 0x4D2D6CC
	public List<PlayerData> GetPlayerListFromTeamId(byte team) { }

	// RVA: 0x4D298E0 Offset: 0x4D298E0 VA: 0x4D298E0
	public PlayerData GetPlayerData(HMGPJFPFGNN id) { }

	// RVA: 0x4D2DA3C Offset: 0x4D2DA3C VA: 0x4D2DA3C
	public PlayerData GetPlayerDataByUserId(ulong userId) { }

	// RVA: 0x4D2DC4C Offset: 0x4D2DC4C VA: 0x4D2DC4C
	public bool IsCSTeamOnLeft(HMGPJFPFGNN id) { }

	// RVA: 0x4D2DD0C Offset: 0x4D2DD0C VA: 0x4D2DD0C
	public int GetPlayerCount() { }

	[IDTag(0)]
	// RVA: 0x4D2DD94 Offset: 0x4D2DD94 VA: 0x4D2DD94
	public uint GetTeamKillCount(HMGPJFPFGNN player) { }

	[IDTag(1)]
	// RVA: 0x4D2DF10 Offset: 0x4D2DF10 VA: 0x4D2DF10
	public uint GetTeamKillCount(AccTeamData team) { }

	// RVA: 0x4D2E050 Offset: 0x4D2E050 VA: 0x4D2E050
	public List<HMGPJFPFGNN> get_KingOfKiller_Player() { }

	// RVA: 0x4D2E0B0 Offset: 0x4D2E0B0 VA: 0x4D2E0B0
	public byte get_KingOfKiller_Team() { }

	// RVA: 0x4D2E110 Offset: 0x4D2E110 VA: 0x4D2E110
	public void OnGameAchievementNotify(HMGPJFPFGNN killerId, HMGPJFPFGNN beKilledId, int weaponDataId, List<uint> type) { }

	// RVA: 0x4D2E808 Offset: 0x4D2E808 VA: 0x4D2E808
	public void OnPCGameAchievementNotify(List<FCJMCKKIPCL> detail) { }

	// RVA: 0x4D2E910 Offset: 0x4D2E910 VA: 0x4D2E910
	public void OnWinRateNotify(List<PJEMMCIPPPH> teamWinRate) { }

	// RVA: 0x4D2EA18 Offset: 0x4D2EA18 VA: 0x4D2EA18
	public bool IsKingofKillPlayer(HMGPJFPFGNN pid) { }

	// RVA: 0x4D2EB78 Offset: 0x4D2EB78 VA: 0x4D2EB78
	public void OnAddRejoinDeadPlayer(List<ADBLECMECJE> deadPlayerInfos) { }

	// RVA: 0x4D2F8A0 Offset: 0x4D2F8A0 VA: 0x4D2F8A0
	public void AddPickup(uint objID, BJIJPAFGAEG pickup, Vector3 position) { }

	// RVA: 0x4D2FDF8 Offset: 0x4D2FDF8 VA: 0x4D2FDF8
	public void DelPickup(uint objID, BJIJPAFGAEG pickup) { }

	// RVA: 0x4D2FF40 Offset: 0x4D2FF40 VA: 0x4D2FF40
	public Vector3 GetPickupPositionByIndex(int index) { }

	// RVA: 0x4D2FFFC Offset: 0x4D2FFFC VA: 0x4D2FFFC
	public int GetPickupCount() { }

	// RVA: 0x4D30084 Offset: 0x4D30084 VA: 0x4D30084
	public int GetRandomPickupIndex() { }

	// RVA: 0x4D30114 Offset: 0x4D30114 VA: 0x4D30114
	public void AddAirdrop(uint objID, Vector3 position) { }

	// RVA: 0x4D3023C Offset: 0x4D3023C VA: 0x4D3023C
	public uint CalculateTriggerContainerID(Vector3 position) { }

	// RVA: 0x4D299C8 Offset: 0x4D299C8 VA: 0x4D299C8
	private Dictionary<uint, int> ConstructItemDic() { }

	// RVA: 0x4D30430 Offset: 0x4D30430 VA: 0x4D30430
	public void ChangePlayerItem(HMGPJFPFGNN id, JDNKNHFCKOP type, int count) { }

	// RVA: 0x4D30940 Offset: 0x4D30940 VA: 0x4D30940
	public void SpectatorJoinChangePlayerItem(GHHDAMNCJKA msg) { }

	// RVA: 0x4D30D5C Offset: 0x4D30D5C VA: 0x4D30D5C
	public void GenerateSpectatorMatchResult(NAJBCFONMGE msg) { }

	// RVA: 0x4D317DC Offset: 0x4D317DC VA: 0x4D317DC
	public List<PlayerData> GetMatchWinnerPlayerData() { }

	// RVA: 0x4D31B80 Offset: 0x4D31B80 VA: 0x4D31B80
	public List<ResultTeamData> GenerateResult() { }

	// RVA: 0x4D32600 Offset: 0x4D32600 VA: 0x4D32600
	public int SortNormalMatchTeammateData(ResultPlayerData player1, ResultPlayerData player2) { }

	// RVA: 0x4D32748 Offset: 0x4D32748 VA: 0x4D32748
	public ResultMVPInfo GetMatchMvpInfo() { }

	// RVA: 0x4D315B4 Offset: 0x4D315B4 VA: 0x4D315B4
	private void GenerateTeamWinNum() { }

	// RVA: 0x4D327B0 Offset: 0x4D327B0 VA: 0x4D327B0
	public void OnTeamScoreInited(List<DCHECDCAMDD> teams) { }

	// RVA: 0x4D32BD8 Offset: 0x4D32BD8 VA: 0x4D32BD8
	public void OnTeamScoreChanged(List<CCNIKDMEIBH> teams) { }

	// RVA: 0x4D33150 Offset: 0x4D33150 VA: 0x4D33150
	public void OnPlayerRankGet(NNMEJMADGEN msg) { }

	// RVA: 0x4D33440 Offset: 0x4D33440 VA: 0x4D33440
	public void UpdateCombatLevelInfo(DHIHAJLEHDC msg) { }

	// RVA: 0x4D33984 Offset: 0x4D33984 VA: 0x4D33984
	public void OnBattleDetected(HMGPJFPFGNN damager, HMGPJFPFGNN beDamaged, KDDNKHOINLM.ALBGDHKOKGK type) { }

	// RVA: 0x4D33E50 Offset: 0x4D33E50 VA: 0x4D33E50
	private bool IsValidDamage(HMGPJFPFGNN damager, HMGPJFPFGNN beDamaged, KDDNKHOINLM.ALBGDHKOKGK type) { }

	// RVA: 0x4D34064 Offset: 0x4D34064 VA: 0x4D34064
	public void RecordMatchInfo() { }

	// RVA: 0x4D34148 Offset: 0x4D34148 VA: 0x4D34148
	private void LogToFile() { }

	// RVA: 0x4D34998 Offset: 0x4D34998 VA: 0x4D34998
	public void LogReplayEvent(ODCCOPHDCLB evt, HMGPJFPFGNN id, float time = 0, float fparam = 0, string sparam = "") { }

	// RVA: 0x4D34D6C Offset: 0x4D34D6C VA: 0x4D34D6C
	public List<ReplayEvent> GetReplayEvents() { }

	// RVA: 0x4D34DC4 Offset: 0x4D34DC4 VA: 0x4D34DC4
	private Color GetCurrentTeamColor(byte id) { }

	// RVA: 0x4D278E0 Offset: 0x4D278E0 VA: 0x4D278E0
	private void SortRankingTeamListByLiving() { }

	// RVA: 0x4D27AA0 Offset: 0x4D27AA0 VA: 0x4D27AA0
	private void SortRankingTeamListByCombatLevel() { }

	// RVA: 0x4D34E80 Offset: 0x4D34E80 VA: 0x4D34E80
	private void CalculateTeamScore() { }

	// RVA: 0x4D350E4 Offset: 0x4D350E4 VA: 0x4D350E4
	public bool LoadDirectoryBGImage(UITexture bgTexture) { }

	// RVA: 0x4D351A0 Offset: 0x4D351A0 VA: 0x4D351A0
	public bool LoadPCTextures(UITexture texture, string dirName, string picName) { }

	// RVA: 0x4D35464 Offset: 0x4D35464 VA: 0x4D35464
	public void SetInputBlockValue(uint flag, bool val) { }

	// RVA: 0x4D354F0 Offset: 0x4D354F0 VA: 0x4D354F0
	public bool IsInputBlock() { }

	// RVA: 0x4D35558 Offset: 0x4D35558 VA: 0x4D35558
	public void PlayerInShopBuySyncToSpectator(HMGPJFPFGNN id, List<uint> itemIds) { }

	// RVA: 0x4D35780 Offset: 0x4D35780 VA: 0x4D35780
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4D35DC4 Offset: 0x4D35DC4 VA: 0x4D35DC4
	private int <SortTeams>b__100_0(TeamData a, TeamData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InfoTab // TypeDefIndex: 27200
{

	// Fields
	public int value__; // 0x0
	public const UIModelSpectator.InfoTab Player = 0;
	public const UIModelSpectator.InfoTab AirDrop = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeamWinInfo // TypeDefIndex: 27201
{

	// Fields
	public byte teamID; // 0x10
	public byte winReason; // 0x11

	// Methods

	// RVA: 0x4D27EAC Offset: 0x4D27EAC VA: 0x4D27EAC
	public void .ctor(byte teamID, byte winReason) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayerInShopBuySyncToSpectatorEvt : GEvent // TypeDefIndex: 27202
{

	// Fields
	public HMGPJFPFGNN id; // 0x10
	public List<uint> itemIds; // 0x28

	// Methods

	// RVA: 0x4D35778 Offset: 0x4D35778 VA: 0x4D35778
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27203
{

	// Fields
	public static readonly UIModelSpectator.<>c <>9; // 0x0
	public static Comparison<PlayerData> <>9__96_0; // 0x8
	public static Func<TeamData, byte> <>9__100_1; // 0x10
	public static Comparison<PlayerData> <>9__151_0; // 0x18
	public static Comparison<ResultTeamData> <>9__162_0; // 0x20
	public static Comparison<ResultTeamData> <>9__164_0; // 0x28
	public static Comparison<AccTeamData> <>9__169_0; // 0x30
	public static Comparison<RankingTeamData> <>9__182_0; // 0x38
	public static Comparison<RankingTeamData> <>9__183_0; // 0x40

	// Methods

	// RVA: 0x4D35E4C Offset: 0x4D35E4C VA: 0x4D35E4C
	private static void .cctor() { }

	// RVA: 0x4D35EB0 Offset: 0x4D35EB0 VA: 0x4D35EB0
	public void .ctor() { }

	// RVA: 0x4D35EB8 Offset: 0x4D35EB8 VA: 0x4D35EB8
	internal int <OnAddPlayer>b__96_0(PlayerData a, PlayerData b) { }

	// RVA: 0x4D35EE4 Offset: 0x4D35EE4 VA: 0x4D35EE4
	internal byte <SortTeams>b__100_1(TeamData a) { }

	// RVA: 0x4D35EFC Offset: 0x4D35EFC VA: 0x4D35EFC
	internal int <OnAddRejoinDeadPlayer>b__151_0(PlayerData a, PlayerData b) { }

	// RVA: 0x4D35F28 Offset: 0x4D35F28 VA: 0x4D35F28
	internal int <GenerateSpectatorMatchResult>b__162_0(ResultTeamData a, ResultTeamData b) { }

	// RVA: 0x4D35F54 Offset: 0x4D35F54 VA: 0x4D35F54
	internal int <GenerateResult>b__164_0(ResultTeamData a, ResultTeamData b) { }

	// RVA: 0x4D35F80 Offset: 0x4D35F80 VA: 0x4D35F80
	internal int <OnTeamScoreChanged>b__169_0(AccTeamData a, AccTeamData b) { }

	// RVA: 0x4D35FAC Offset: 0x4D35FAC VA: 0x4D35FAC
	internal int <SortRankingTeamListByLiving>b__182_0(RankingTeamData a, RankingTeamData b) { }

	// RVA: 0x4D36018 Offset: 0x4D36018 VA: 0x4D36018
	internal int <SortRankingTeamListByCombatLevel>b__183_0(RankingTeamData a, RankingTeamData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 27204
{

	// Fields
	public PlayerData data; // 0x10

	// Methods

	// RVA: 0x4D2DF08 Offset: 0x4D2DF08 VA: 0x4D2DF08
	public void .ctor() { }

	// RVA: 0x4D36098 Offset: 0x4D36098 VA: 0x4D36098
	internal bool <GetTeamKillCount>b__0(RankingTeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass140_0 // TypeDefIndex: 27205
{

	// Fields
	public AccTeamData team; // 0x10

	// Methods

	// RVA: 0x4D2E048 Offset: 0x4D2E048 VA: 0x4D2E048
	public void .ctor() { }

	// RVA: 0x4D360C8 Offset: 0x4D360C8 VA: 0x4D360C8
	internal bool <GetTeamKillCount>b__0(RankingTeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass164_0 // TypeDefIndex: 27206
{

	// Fields
	public PlayerData data; // 0x10

	// Methods

	// RVA: 0x4D325B8 Offset: 0x4D325B8 VA: 0x4D325B8
	public void .ctor() { }

	// RVA: 0x4D360F8 Offset: 0x4D360F8 VA: 0x4D360F8
	internal bool <GenerateResult>b__1(ResultTeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 27207
{

	// Fields
	public UIModelSpectator <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<ResultTeamData> <>9__0; // 0x20

	// Methods

	// RVA: 0x4D327A8 Offset: 0x4D327A8 VA: 0x4D327A8
	public void .ctor() { }

	// RVA: 0x4D36128 Offset: 0x4D36128 VA: 0x4D36128
	internal bool <GenerateTeamWinNum>b__0(ResultTeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass168_0 // TypeDefIndex: 27208
{

	// Fields
	public AccTeamData data; // 0x10

	// Methods

	// RVA: 0x4D32BD0 Offset: 0x4D32BD0 VA: 0x4D32BD0
	public void .ctor() { }

	// RVA: 0x4D361E0 Offset: 0x4D361E0 VA: 0x4D361E0
	internal bool <OnTeamScoreInited>b__0(RankingTeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass169_0 // TypeDefIndex: 27209
{

	// Fields
	public CCNIKDMEIBH team; // 0x10

	// Methods

	// RVA: 0x4D33148 Offset: 0x4D33148 VA: 0x4D33148
	public void .ctor() { }

	// RVA: 0x4D36210 Offset: 0x4D36210 VA: 0x4D36210
	internal bool <OnTeamScoreChanged>b__1(AccTeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass171_0 // TypeDefIndex: 27210
{

	// Fields
	public KLPMFMDJMMK teams; // 0x10

	// Methods

	// RVA: 0x4D33934 Offset: 0x4D33934 VA: 0x4D33934
	public void .ctor() { }

	// RVA: 0x4D36240 Offset: 0x4D36240 VA: 0x4D36240
	internal bool <UpdateCombatLevelInfo>b__0(TeamData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass171_1 // TypeDefIndex: 27211
{

	// Fields
	public TeamData team; // 0x10

	// Methods

	// RVA: 0x4D3393C Offset: 0x4D3393C VA: 0x4D3393C
	public void .ctor() { }

	// RVA: 0x4D36270 Offset: 0x4D36270 VA: 0x4D36270
	internal bool <UpdateCombatLevelInfo>b__1(RankingTeamData a) { }
}
