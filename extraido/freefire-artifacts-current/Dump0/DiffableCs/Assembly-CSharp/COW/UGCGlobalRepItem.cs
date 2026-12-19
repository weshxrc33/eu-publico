// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGlobalRepItem // TypeDefIndex: 13983
{

	// Fields
	public const int PROP_ID_ISINVALIDMATCH = -11000;
	public const int PROP_ID_GAMETIMEMS = -11001;
	public const int PROP_ID_CURROUNDINDEX = -11002;
	public const int PROP_ID_CURPHASEINDEX = -11003;
	public const int PROP_ID_MODETEMPLATEID = -11004;
	public const int PROP_ID_HUMANCANREVIVE = -11005;
	public const int PROP_ID_BOTCANREVIVE = -11006;
	public const int PROP_ID_REVIVECDTIME = -11007;
	public const int PROP_ID_TEAMNUM = -11008;
	public const int PROP_ID_TEAMMEMBERNUM = -11009;
	public const int PROP_ID_RESETEQUIPMENT = -11010;
	public const int PROP_ID_SAFEZONEENABLED = -11011;
	public const int PROP_ID_SAFEZONESIZE = -11012;
	public const int PROP_ID_SAFEZONESTARTTIME = -11013;
	public const int PROP_ID_SAFEZONESHRINKTIME = -11014;
	public const int PROP_ID_SAFEZONEDAMAGE = -11015;
	public const int PROP_ID_TARGETSCORE = -11016;
	public const int PROP_ID_KILLINGSCORE = -11017;
	public const int PROP_ID_REVIVERULE = -11018;
	public const int PROP_ID_PLAYERROUNDRANKINGRULESCORETYPE = -11019;
	public const int PROP_ID_PLAYERROUNDRANKINGRULESORTTYPE = -11020;
	public const int PROP_ID_TEAMROUNDRANKINGRULESCORETYPE = -11021;
	public const int PROP_ID_TEAMROUNDRANKINGRULESORTTYPE = -11022;
	public const int PROP_ID_MVPRULESCORETYPE = -11023;
	public const int PROP_ID_MVPRULESCOREWEIGHT = -11024;
	public const int PROP_ID_ROUNDRANKTOSCOREMAP = -11025;
	public const int PROP_ID_SCORETYPETOSHOWRESULT = -11026;
	public const int PROP_ID_SUMROUNDCOUNT = -11027;
	public const int PROP_ID_TEAMRANKACCUMULATESCORETYPE = -11028;
	public const int PROP_ID_TEAMRANKACCUMULATESCOREORDER = -11029;
	public const int PROP_ID_PLAYERRANKACCUMULATESCORETYPE = -11030;
	public const int PROP_ID_PLAYERRANKACCUMULATESCOREORDER = -11031;
	public const int PROP_ID_ECOROUNDMONEY = -11032;
	public const int PROP_ID_ECOKILLMONEY = -11033;
	public const int PROP_ID_ECOWINMONEY = -11034;
	public const int PROP_ID_COINHUDSHOW = -11035;
	public const int PROP_ID_SKYBOXENV = -11036;
	public const int PROP_ID_FRAMECOUNT = -11037;
	public const int PROP_ID_MATCHCANMOVE = -11038;
	public const int PROP_ID_CUSTOMMATCHRESULT = -11039;
	public const int PROP_ID_ENABLEHALFWAYJOIN = -11040;
	public const int PROP_ID_ENABLEENERGYSAVINGMODE = -11041;
	public const int PROP_ID_DELTATIME = -11042;
	public const int PROP_ID_FIXEDDELTATIME = -11043;
	public const int PROP_ID_DISTANCEVOLUMES = -11044;
	public const int PROP_ID_FILTER = -11045;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnCurRoundIndexChangeEvent; // 0x18
	public Action<int> OnCurPhaseIndexChangeEvent; // 0x20
	public Action<int> OnModeTemplateIDChangeEvent; // 0x28
	public Action<bool> OnHumanCanReviveChangeEvent; // 0x30
	public Action<bool> OnBotCanReviveChangeEvent; // 0x38
	public Action<int> OnReviveCDTimeChangeEvent; // 0x40
	public Action<int> OnTeamNumChangeEvent; // 0x48
	public Action<int> OnTeamMemberNumChangeEvent; // 0x50
	public Action<bool> OnResetEquipmentChangeEvent; // 0x58
	public Action<bool> OnSafeZoneEnabledChangeEvent; // 0x60
	public Action<float> OnSafeZoneSizeChangeEvent; // 0x68
	public Action<float> OnSafeZoneStartTimeChangeEvent; // 0x70
	public Action<float> OnSafeZoneShrinkTimeChangeEvent; // 0x78
	public Action<float> OnSafeZoneDamageChangeEvent; // 0x80
	public Action<int> OnTargetScoreChangeEvent; // 0x88
	public Action<int> OnKillingScoreChangeEvent; // 0x90
	public Action<int> OnReviveRuleChangeEvent; // 0x98
	public Action<List<object>> OnPlayerRoundRankingRuleScoreTypeChangeEvent; // 0xA0
	public Action<List<object>> OnPlayerRoundRankingRuleSortTypeChangeEvent; // 0xA8
	public Action<List<object>> OnTeamRoundRankingRuleScoreTypeChangeEvent; // 0xB0
	public Action<List<object>> OnTeamRoundRankingRuleSortTypeChangeEvent; // 0xB8
	public Action<List<object>> OnMVPRuleScoreTypeChangeEvent; // 0xC0
	public Action<List<object>> OnMVPRuleScoreWeightChangeEvent; // 0xC8
	public Action<List<object>> OnRoundRankToScoreMapChangeEvent; // 0xD0
	public Action<List<object>> OnScoreTypeToShowResultChangeEvent; // 0xD8
	public Action<int> OnSumRoundCountChangeEvent; // 0xE0
	public Action<int> OnTeamRankAccumulateScoreTypeChangeEvent; // 0xE8
	public Action<int> OnTeamRankAccumulateScoreOrderChangeEvent; // 0xF0
	public Action<int> OnPlayerRankAccumulateScoreTypeChangeEvent; // 0xF8
	public Action<int> OnPlayerRankAccumulateScoreOrderChangeEvent; // 0x100
	public Action<int> OnEcoRoundMoneyChangeEvent; // 0x108
	public Action<int> OnEcoKillMoneyChangeEvent; // 0x110
	public Action<int> OnEcoWinMoneyChangeEvent; // 0x118
	public Action<bool> OnCoinHudShowChangeEvent; // 0x120
	public Action<string> OnSkyboxEnvChangeEvent; // 0x128
	public Action<bool> OnMatchCanMoveChangeEvent; // 0x130
	public Action<bool> OnCustomMatchResultChangeEvent; // 0x138
	public Action<bool> OnEnableHalfwayJoinChangeEvent; // 0x140
	public Action<bool> OnEnableEnergySavingModeChangeEvent; // 0x148
	public Action<string> OnDistanceVolumesChangeEvent; // 0x150
	public Action<string> OnFilterChangeEvent; // 0x158
	[CompilerGenerated]
	private int <CurRoundIndex>k__BackingField; // 0x160
	[CompilerGenerated]
	private int <CurPhaseIndex>k__BackingField; // 0x164
	[CompilerGenerated]
	private int <ModeTemplateID>k__BackingField; // 0x168
	[CompilerGenerated]
	private bool <HumanCanRevive>k__BackingField; // 0x16C
	[CompilerGenerated]
	private bool <BotCanRevive>k__BackingField; // 0x16D
	[CompilerGenerated]
	private int <ReviveCDTime>k__BackingField; // 0x170
	[CompilerGenerated]
	private int <TeamNum>k__BackingField; // 0x174
	[CompilerGenerated]
	private int <TeamMemberNum>k__BackingField; // 0x178
	[CompilerGenerated]
	private bool <ResetEquipment>k__BackingField; // 0x17C
	[CompilerGenerated]
	private bool <SafeZoneEnabled>k__BackingField; // 0x17D
	[CompilerGenerated]
	private float <SafeZoneSize>k__BackingField; // 0x180
	[CompilerGenerated]
	private float <SafeZoneStartTime>k__BackingField; // 0x184
	[CompilerGenerated]
	private float <SafeZoneShrinkTime>k__BackingField; // 0x188
	[CompilerGenerated]
	private float <SafeZoneDamage>k__BackingField; // 0x18C
	[CompilerGenerated]
	private int <TargetScore>k__BackingField; // 0x190
	[CompilerGenerated]
	private int <KillingScore>k__BackingField; // 0x194
	[CompilerGenerated]
	private int <ReviveRule>k__BackingField; // 0x198
	[CompilerGenerated]
	private List<object> <PlayerRoundRankingRuleScoreType>k__BackingField; // 0x1A0
	[CompilerGenerated]
	private List<object> <PlayerRoundRankingRuleSortType>k__BackingField; // 0x1A8
	[CompilerGenerated]
	private List<object> <TeamRoundRankingRuleScoreType>k__BackingField; // 0x1B0
	[CompilerGenerated]
	private List<object> <TeamRoundRankingRuleSortType>k__BackingField; // 0x1B8
	[CompilerGenerated]
	private List<object> <MVPRuleScoreType>k__BackingField; // 0x1C0
	[CompilerGenerated]
	private List<object> <MVPRuleScoreWeight>k__BackingField; // 0x1C8
	[CompilerGenerated]
	private List<object> <RoundRankToScoreMap>k__BackingField; // 0x1D0
	[CompilerGenerated]
	private List<object> <ScoreTypeToShowResult>k__BackingField; // 0x1D8
	[CompilerGenerated]
	private int <SumRoundCount>k__BackingField; // 0x1E0
	[CompilerGenerated]
	private int <TeamRankAccumulateScoreType>k__BackingField; // 0x1E4
	[CompilerGenerated]
	private int <TeamRankAccumulateScoreOrder>k__BackingField; // 0x1E8
	[CompilerGenerated]
	private int <PlayerRankAccumulateScoreType>k__BackingField; // 0x1EC
	[CompilerGenerated]
	private int <PlayerRankAccumulateScoreOrder>k__BackingField; // 0x1F0
	[CompilerGenerated]
	private int <EcoRoundMoney>k__BackingField; // 0x1F4
	[CompilerGenerated]
	private int <EcoKillMoney>k__BackingField; // 0x1F8
	[CompilerGenerated]
	private int <EcoWinMoney>k__BackingField; // 0x1FC
	[CompilerGenerated]
	private bool <CoinHudShow>k__BackingField; // 0x200
	[CompilerGenerated]
	private string <SkyboxEnv>k__BackingField; // 0x208
	[CompilerGenerated]
	private bool <MatchCanMove>k__BackingField; // 0x210
	[CompilerGenerated]
	private bool <CustomMatchResult>k__BackingField; // 0x211
	[CompilerGenerated]
	private bool <EnableHalfwayJoin>k__BackingField; // 0x212
	[CompilerGenerated]
	private bool <EnableEnergySavingMode>k__BackingField; // 0x213
	[CompilerGenerated]
	private string <DistanceVolumes>k__BackingField; // 0x218
	[CompilerGenerated]
	private string <Filter>k__BackingField; // 0x220
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x228

	// Properties
	public int CurRoundIndex { get; set; }
	public int CurPhaseIndex { get; set; }
	public int ModeTemplateID { get; set; }
	public bool HumanCanRevive { get; set; }
	public bool BotCanRevive { get; set; }
	public int ReviveCDTime { get; set; }
	public int TeamNum { get; set; }
	public int TeamMemberNum { get; set; }
	public bool ResetEquipment { get; set; }
	public bool SafeZoneEnabled { get; set; }
	public float SafeZoneSize { get; set; }
	public float SafeZoneStartTime { get; set; }
	public float SafeZoneShrinkTime { get; set; }
	public float SafeZoneDamage { get; set; }
	public int TargetScore { get; set; }
	public int KillingScore { get; set; }
	public int ReviveRule { get; set; }
	public List<object> PlayerRoundRankingRuleScoreType { get; set; }
	public List<object> PlayerRoundRankingRuleSortType { get; set; }
	public List<object> TeamRoundRankingRuleScoreType { get; set; }
	public List<object> TeamRoundRankingRuleSortType { get; set; }
	public List<object> MVPRuleScoreType { get; set; }
	public List<object> MVPRuleScoreWeight { get; set; }
	public List<object> RoundRankToScoreMap { get; set; }
	public List<object> ScoreTypeToShowResult { get; set; }
	public int SumRoundCount { get; set; }
	public int TeamRankAccumulateScoreType { get; set; }
	public int TeamRankAccumulateScoreOrder { get; set; }
	public int PlayerRankAccumulateScoreType { get; set; }
	public int PlayerRankAccumulateScoreOrder { get; set; }
	public int EcoRoundMoney { get; set; }
	public int EcoKillMoney { get; set; }
	public int EcoWinMoney { get; set; }
	public bool CoinHudShow { get; set; }
	public string SkyboxEnv { get; set; }
	public bool MatchCanMove { get; set; }
	public bool CustomMatchResult { get; set; }
	public bool EnableHalfwayJoin { get; set; }
	public bool EnableEnergySavingMode { get; set; }
	public string DistanceVolumes { get; set; }
	public string Filter { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCE1F4 Offset: 0x6FCE1F4 VA: 0x6FCE1F4
	public int get_CurRoundIndex() { }

	[CompilerGenerated]
	// RVA: 0x6FCE1FC Offset: 0x6FCE1FC VA: 0x6FCE1FC
	private void set_CurRoundIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE204 Offset: 0x6FCE204 VA: 0x6FCE204
	public int get_CurPhaseIndex() { }

	[CompilerGenerated]
	// RVA: 0x6FCE20C Offset: 0x6FCE20C VA: 0x6FCE20C
	private void set_CurPhaseIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE214 Offset: 0x6FCE214 VA: 0x6FCE214
	public int get_ModeTemplateID() { }

	[CompilerGenerated]
	// RVA: 0x6FCE21C Offset: 0x6FCE21C VA: 0x6FCE21C
	private void set_ModeTemplateID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE224 Offset: 0x6FCE224 VA: 0x6FCE224
	public bool get_HumanCanRevive() { }

	[CompilerGenerated]
	// RVA: 0x6FCE22C Offset: 0x6FCE22C VA: 0x6FCE22C
	private void set_HumanCanRevive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE234 Offset: 0x6FCE234 VA: 0x6FCE234
	public bool get_BotCanRevive() { }

	[CompilerGenerated]
	// RVA: 0x6FCE23C Offset: 0x6FCE23C VA: 0x6FCE23C
	private void set_BotCanRevive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE244 Offset: 0x6FCE244 VA: 0x6FCE244
	public int get_ReviveCDTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCE24C Offset: 0x6FCE24C VA: 0x6FCE24C
	private void set_ReviveCDTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE254 Offset: 0x6FCE254 VA: 0x6FCE254
	public int get_TeamNum() { }

	[CompilerGenerated]
	// RVA: 0x6FCE25C Offset: 0x6FCE25C VA: 0x6FCE25C
	private void set_TeamNum(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE264 Offset: 0x6FCE264 VA: 0x6FCE264
	public int get_TeamMemberNum() { }

	[CompilerGenerated]
	// RVA: 0x6FCE26C Offset: 0x6FCE26C VA: 0x6FCE26C
	private void set_TeamMemberNum(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE274 Offset: 0x6FCE274 VA: 0x6FCE274
	public bool get_ResetEquipment() { }

	[CompilerGenerated]
	// RVA: 0x6FCE27C Offset: 0x6FCE27C VA: 0x6FCE27C
	private void set_ResetEquipment(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE284 Offset: 0x6FCE284 VA: 0x6FCE284
	public bool get_SafeZoneEnabled() { }

	[CompilerGenerated]
	// RVA: 0x6FCE28C Offset: 0x6FCE28C VA: 0x6FCE28C
	private void set_SafeZoneEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE294 Offset: 0x6FCE294 VA: 0x6FCE294
	public float get_SafeZoneSize() { }

	[CompilerGenerated]
	// RVA: 0x6FCE29C Offset: 0x6FCE29C VA: 0x6FCE29C
	private void set_SafeZoneSize(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE2A4 Offset: 0x6FCE2A4 VA: 0x6FCE2A4
	public float get_SafeZoneStartTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCE2AC Offset: 0x6FCE2AC VA: 0x6FCE2AC
	private void set_SafeZoneStartTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE2B4 Offset: 0x6FCE2B4 VA: 0x6FCE2B4
	public float get_SafeZoneShrinkTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCE2BC Offset: 0x6FCE2BC VA: 0x6FCE2BC
	private void set_SafeZoneShrinkTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE2C4 Offset: 0x6FCE2C4 VA: 0x6FCE2C4
	public float get_SafeZoneDamage() { }

	[CompilerGenerated]
	// RVA: 0x6FCE2CC Offset: 0x6FCE2CC VA: 0x6FCE2CC
	private void set_SafeZoneDamage(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE2D4 Offset: 0x6FCE2D4 VA: 0x6FCE2D4
	public int get_TargetScore() { }

	[CompilerGenerated]
	// RVA: 0x6FCE2DC Offset: 0x6FCE2DC VA: 0x6FCE2DC
	private void set_TargetScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE2E4 Offset: 0x6FCE2E4 VA: 0x6FCE2E4
	public int get_KillingScore() { }

	[CompilerGenerated]
	// RVA: 0x6FCE2EC Offset: 0x6FCE2EC VA: 0x6FCE2EC
	private void set_KillingScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE2F4 Offset: 0x6FCE2F4 VA: 0x6FCE2F4
	public int get_ReviveRule() { }

	[CompilerGenerated]
	// RVA: 0x6FCE2FC Offset: 0x6FCE2FC VA: 0x6FCE2FC
	private void set_ReviveRule(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE304 Offset: 0x6FCE304 VA: 0x6FCE304
	public List<object> get_PlayerRoundRankingRuleScoreType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE30C Offset: 0x6FCE30C VA: 0x6FCE30C
	private void set_PlayerRoundRankingRuleScoreType(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE318 Offset: 0x6FCE318 VA: 0x6FCE318
	public List<object> get_PlayerRoundRankingRuleSortType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE320 Offset: 0x6FCE320 VA: 0x6FCE320
	private void set_PlayerRoundRankingRuleSortType(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE32C Offset: 0x6FCE32C VA: 0x6FCE32C
	public List<object> get_TeamRoundRankingRuleScoreType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE334 Offset: 0x6FCE334 VA: 0x6FCE334
	private void set_TeamRoundRankingRuleScoreType(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE340 Offset: 0x6FCE340 VA: 0x6FCE340
	public List<object> get_TeamRoundRankingRuleSortType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE348 Offset: 0x6FCE348 VA: 0x6FCE348
	private void set_TeamRoundRankingRuleSortType(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE354 Offset: 0x6FCE354 VA: 0x6FCE354
	public List<object> get_MVPRuleScoreType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE35C Offset: 0x6FCE35C VA: 0x6FCE35C
	private void set_MVPRuleScoreType(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE368 Offset: 0x6FCE368 VA: 0x6FCE368
	public List<object> get_MVPRuleScoreWeight() { }

	[CompilerGenerated]
	// RVA: 0x6FCE370 Offset: 0x6FCE370 VA: 0x6FCE370
	private void set_MVPRuleScoreWeight(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE37C Offset: 0x6FCE37C VA: 0x6FCE37C
	public List<object> get_RoundRankToScoreMap() { }

	[CompilerGenerated]
	// RVA: 0x6FCE384 Offset: 0x6FCE384 VA: 0x6FCE384
	private void set_RoundRankToScoreMap(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE390 Offset: 0x6FCE390 VA: 0x6FCE390
	public List<object> get_ScoreTypeToShowResult() { }

	[CompilerGenerated]
	// RVA: 0x6FCE398 Offset: 0x6FCE398 VA: 0x6FCE398
	private void set_ScoreTypeToShowResult(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE3A4 Offset: 0x6FCE3A4 VA: 0x6FCE3A4
	public int get_SumRoundCount() { }

	[CompilerGenerated]
	// RVA: 0x6FCE3AC Offset: 0x6FCE3AC VA: 0x6FCE3AC
	private void set_SumRoundCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE3B4 Offset: 0x6FCE3B4 VA: 0x6FCE3B4
	public int get_TeamRankAccumulateScoreType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE3BC Offset: 0x6FCE3BC VA: 0x6FCE3BC
	private void set_TeamRankAccumulateScoreType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE3C4 Offset: 0x6FCE3C4 VA: 0x6FCE3C4
	public int get_TeamRankAccumulateScoreOrder() { }

	[CompilerGenerated]
	// RVA: 0x6FCE3CC Offset: 0x6FCE3CC VA: 0x6FCE3CC
	private void set_TeamRankAccumulateScoreOrder(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE3D4 Offset: 0x6FCE3D4 VA: 0x6FCE3D4
	public int get_PlayerRankAccumulateScoreType() { }

	[CompilerGenerated]
	// RVA: 0x6FCE3DC Offset: 0x6FCE3DC VA: 0x6FCE3DC
	private void set_PlayerRankAccumulateScoreType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE3E4 Offset: 0x6FCE3E4 VA: 0x6FCE3E4
	public int get_PlayerRankAccumulateScoreOrder() { }

	[CompilerGenerated]
	// RVA: 0x6FCE3EC Offset: 0x6FCE3EC VA: 0x6FCE3EC
	private void set_PlayerRankAccumulateScoreOrder(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE3F4 Offset: 0x6FCE3F4 VA: 0x6FCE3F4
	public int get_EcoRoundMoney() { }

	[CompilerGenerated]
	// RVA: 0x6FCE3FC Offset: 0x6FCE3FC VA: 0x6FCE3FC
	private void set_EcoRoundMoney(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE404 Offset: 0x6FCE404 VA: 0x6FCE404
	public int get_EcoKillMoney() { }

	[CompilerGenerated]
	// RVA: 0x6FCE40C Offset: 0x6FCE40C VA: 0x6FCE40C
	private void set_EcoKillMoney(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE414 Offset: 0x6FCE414 VA: 0x6FCE414
	public int get_EcoWinMoney() { }

	[CompilerGenerated]
	// RVA: 0x6FCE41C Offset: 0x6FCE41C VA: 0x6FCE41C
	private void set_EcoWinMoney(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE424 Offset: 0x6FCE424 VA: 0x6FCE424
	public bool get_CoinHudShow() { }

	[CompilerGenerated]
	// RVA: 0x6FCE42C Offset: 0x6FCE42C VA: 0x6FCE42C
	private void set_CoinHudShow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE434 Offset: 0x6FCE434 VA: 0x6FCE434
	public string get_SkyboxEnv() { }

	[CompilerGenerated]
	// RVA: 0x6FCE43C Offset: 0x6FCE43C VA: 0x6FCE43C
	private void set_SkyboxEnv(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE448 Offset: 0x6FCE448 VA: 0x6FCE448
	public bool get_MatchCanMove() { }

	[CompilerGenerated]
	// RVA: 0x6FCE450 Offset: 0x6FCE450 VA: 0x6FCE450
	private void set_MatchCanMove(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE458 Offset: 0x6FCE458 VA: 0x6FCE458
	public bool get_CustomMatchResult() { }

	[CompilerGenerated]
	// RVA: 0x6FCE460 Offset: 0x6FCE460 VA: 0x6FCE460
	private void set_CustomMatchResult(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE468 Offset: 0x6FCE468 VA: 0x6FCE468
	public bool get_EnableHalfwayJoin() { }

	[CompilerGenerated]
	// RVA: 0x6FCE470 Offset: 0x6FCE470 VA: 0x6FCE470
	private void set_EnableHalfwayJoin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE478 Offset: 0x6FCE478 VA: 0x6FCE478
	public bool get_EnableEnergySavingMode() { }

	[CompilerGenerated]
	// RVA: 0x6FCE480 Offset: 0x6FCE480 VA: 0x6FCE480
	private void set_EnableEnergySavingMode(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE488 Offset: 0x6FCE488 VA: 0x6FCE488
	public string get_DistanceVolumes() { }

	[CompilerGenerated]
	// RVA: 0x6FCE490 Offset: 0x6FCE490 VA: 0x6FCE490
	private void set_DistanceVolumes(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE49C Offset: 0x6FCE49C VA: 0x6FCE49C
	public string get_Filter() { }

	[CompilerGenerated]
	// RVA: 0x6FCE4A4 Offset: 0x6FCE4A4 VA: 0x6FCE4A4
	private void set_Filter(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCE4B0 Offset: 0x6FCE4B0 VA: 0x6FCE4B0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCE4B8 Offset: 0x6FCE4B8 VA: 0x6FCE4B8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCE4C4 Offset: 0x6FCE4C4 VA: 0x6FCE4C4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCEC58 Offset: 0x6FCEC58 VA: 0x6FCEC58
	public void OnDestroy() { }

	// RVA: 0x6FCEFD0 Offset: 0x6FCEFD0 VA: 0x6FCEFD0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
