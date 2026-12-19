// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelSeasonReplay : UIBaseModel // TypeDefIndex: 27128
{

	// Fields
	private CSGetCSRankingMatchSeasonReplayRes m_CSRankingMatchSeasonReplayData; // 0x20
	private CSGetBRRankingMatchSeasonReplayRes m_BRRankingMatchSeasonReplayData; // 0x28
	private CSBattleStypeMapData m_BattleStyleCSData; // 0x30
	private BRBattleStypeMapData m_BattleStyleBRData; // 0x38
	public const int BattleStyleMapNum = 5;
	public static string[] CSFieldName; // 0x0
	public static string[] BRFieldName; // 0x8
	public Dictionary<uint, string> m_SeasonReplayUpwardDataTypeKey; // 0x40
	public Dictionary<uint, int> m_SeasonReplayShowOccupationOrder; // 0x48
	private bool m_RequestingBRReplayData; // 0x50
	private bool m_RequestingCSReplayData; // 0x51
	private uint m_BRReplayRankingSeasonID; // 0x54
	private uint m_CSReplayRankingSeasonID; // 0x58
	private float[] m_BattleStyleMapDataBR; // 0x60
	private float[] m_BattleStyleMapDataCS; // 0x68
	private int[] m_ExceedPercentageBR; // 0x70
	private int[] m_ExceedPercentageCS; // 0x78
	public uint CSSeasonID; // 0x80
	public int CSRank; // 0x84
	public uint CS_Rank_Master_Level; // 0x88
	public uint CS_Peak_Rank_Pos; // 0x8C
	public uint BRSeasonID; // 0x90
	public int BRRank; // 0x94
	public uint BR_Rank_Master_Level; // 0x98
	public uint BR_Peak_Rank_Pos; // 0x9C
	public uint ShareActivityId; // 0xA0
	public const uint PropID_SeasonReplayDataReadyCS = 2;
	public const uint PropID_SeasonReplayDataReadyBR = 4;
	[CompilerGenerated]
	private bool <AllowBRLadderMatchEntrance>k__BackingField; // 0xA4
	[CompilerGenerated]
	private bool <AllowCSLadderMatchEntrance>k__BackingField; // 0xA5
	[CompilerGenerated]
	private bool <AllowBRSplashEntrance>k__BackingField; // 0xA6
	[CompilerGenerated]
	private bool <AllowCSSplashEntrance>k__BackingField; // 0xA7
	[CompilerGenerated]
	private bool <HasShownBRSplash>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <HasShownCSSplash>k__BackingField; // 0xA9
	[CompilerGenerated]
	private EDestinyWeaponType <BRDestinyWeaponType>k__BackingField; // 0xAC
	[CompilerGenerated]
	private EDestinyWeaponType <CSDestinyWeaponType>k__BackingField; // 0xB0
	private List<SeasonReplayFriendData> m_FriendDataListBR; // 0xB8
	private bool m_IsLoneWolfBR; // 0xC0
	private Dictionary<ulong, List<SeasonReplayFriendData>> m_AccountId2BRSocialFriendShowDataDic; // 0xC8
	private Dictionary<uint, List<SeasonReplayFriendData>> m_Tag2BRSocialFriendDataDic; // 0xD0
	private Dictionary<uint, List<List<SeasonReplayFriendData>>> m_Tag2BRSocialFriendShowDataDic; // 0xD8
	private List<SeasonReplayFriendData> m_FriendDataListCS; // 0xE0
	private bool m_IsLoneWolfCS; // 0xE8
	private Dictionary<ulong, List<SeasonReplayFriendData>> m_AccountId2CSSocialFriendShowDataDic; // 0xF0
	private Dictionary<uint, List<SeasonReplayFriendData>> m_Tag2CSSocialFriendDataDic; // 0xF8
	private Dictionary<uint, List<List<SeasonReplayFriendData>>> m_Tag2CSSocialFriendShowDataDic; // 0x100
	private SeasonReplayFriendData FirstShowSocialFriend; // 0x108

	// Properties
	public string SeasonReplayRedPointKeyBR { get; }
	public string SeasonReplayRedPointKeyCS { get; }
	private bool AllowBRLadderMatchEntrance { get; set; }
	private bool AllowCSLadderMatchEntrance { get; set; }
	public bool AllowBRSplashEntrance { get; set; }
	public bool AllowCSSplashEntrance { get; set; }
	public bool HasShownBRSplash { get; set; }
	public bool HasShownCSSplash { get; set; }
	public bool ShowBRSeasonReplayRedTip { get; }
	public bool ShowCSSeasonReplayRedTip { get; }
	public bool IsShowBRLadderMatchEntrance { get; }
	public bool IsShowCSLadderMatchEntrance { get; }
	public bool IsShowBRSplashEntrance { get; }
	public bool IsShowCSSplashEntrance { get; }
	public bool CanShowBRSplashEntrance { get; }
	public bool CanShowCSSplashEntrance { get; }
	public EDestinyWeaponType BRDestinyWeaponType { get; set; }
	public EDestinyWeaponType CSDestinyWeaponType { get; set; }
	public bool IsCanShareAward { get; }

	// Methods

	// RVA: 0x4CE075C Offset: 0x4CE075C VA: 0x4CE075C
	public string get_SeasonReplayRedPointKeyBR() { }

	// RVA: 0x4CE081C Offset: 0x4CE081C VA: 0x4CE081C
	public string get_SeasonReplayRedPointKeyCS() { }

	[CompilerGenerated]
	// RVA: 0x4CE08DC Offset: 0x4CE08DC VA: 0x4CE08DC
	private bool get_AllowBRLadderMatchEntrance() { }

	[CompilerGenerated]
	// RVA: 0x4CE08E4 Offset: 0x4CE08E4 VA: 0x4CE08E4
	public void set_AllowBRLadderMatchEntrance(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4CE08EC Offset: 0x4CE08EC VA: 0x4CE08EC
	private bool get_AllowCSLadderMatchEntrance() { }

	[CompilerGenerated]
	// RVA: 0x4CE08F4 Offset: 0x4CE08F4 VA: 0x4CE08F4
	public void set_AllowCSLadderMatchEntrance(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4CE08FC Offset: 0x4CE08FC VA: 0x4CE08FC
	public bool get_AllowBRSplashEntrance() { }

	[CompilerGenerated]
	// RVA: 0x4CE0904 Offset: 0x4CE0904 VA: 0x4CE0904
	public void set_AllowBRSplashEntrance(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4CE090C Offset: 0x4CE090C VA: 0x4CE090C
	public bool get_AllowCSSplashEntrance() { }

	[CompilerGenerated]
	// RVA: 0x4CE0914 Offset: 0x4CE0914 VA: 0x4CE0914
	public void set_AllowCSSplashEntrance(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4CE091C Offset: 0x4CE091C VA: 0x4CE091C
	public bool get_HasShownBRSplash() { }

	[CompilerGenerated]
	// RVA: 0x4CE0924 Offset: 0x4CE0924 VA: 0x4CE0924
	public void set_HasShownBRSplash(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4CE092C Offset: 0x4CE092C VA: 0x4CE092C
	public bool get_HasShownCSSplash() { }

	[CompilerGenerated]
	// RVA: 0x4CE0934 Offset: 0x4CE0934 VA: 0x4CE0934
	public void set_HasShownCSSplash(bool value) { }

	// RVA: 0x4CE093C Offset: 0x4CE093C VA: 0x4CE093C
	public void UpdateBRSeasonReplay(uint rankingSeasonID, bool allowEntrance, bool allowSplash) { }

	// RVA: 0x4CE0D48 Offset: 0x4CE0D48 VA: 0x4CE0D48
	private bool IsBRReplaySeasonOpen() { }

	// RVA: 0x4CE0E80 Offset: 0x4CE0E80 VA: 0x4CE0E80
	public void UpdateCSSeasonReplay(uint rankingSeasonID, bool allowEntrance, bool allowSplash) { }

	// RVA: 0x4CE1290 Offset: 0x4CE1290 VA: 0x4CE1290
	private bool IsCSReplaySeasonOpen() { }

	// RVA: 0x4CE13C8 Offset: 0x4CE13C8 VA: 0x4CE13C8
	public bool get_ShowBRSeasonReplayRedTip() { }

	// RVA: 0x4CE14FC Offset: 0x4CE14FC VA: 0x4CE14FC
	public bool get_ShowCSSeasonReplayRedTip() { }

	// RVA: 0x4CE1630 Offset: 0x4CE1630 VA: 0x4CE1630
	public bool get_IsShowBRLadderMatchEntrance() { }

	// RVA: 0x4CE16EC Offset: 0x4CE16EC VA: 0x4CE16EC
	public bool get_IsShowCSLadderMatchEntrance() { }

	// RVA: 0x4CE17A8 Offset: 0x4CE17A8 VA: 0x4CE17A8
	public bool get_IsShowBRSplashEntrance() { }

	// RVA: 0x4CE185C Offset: 0x4CE185C VA: 0x4CE185C
	public bool get_IsShowCSSplashEntrance() { }

	// RVA: 0x4CE1910 Offset: 0x4CE1910 VA: 0x4CE1910
	public bool get_CanShowBRSplashEntrance() { }

	// RVA: 0x4CE1998 Offset: 0x4CE1998 VA: 0x4CE1998
	public bool get_CanShowCSSplashEntrance() { }

	[CompilerGenerated]
	// RVA: 0x4CE1A20 Offset: 0x4CE1A20 VA: 0x4CE1A20
	public EDestinyWeaponType get_BRDestinyWeaponType() { }

	[CompilerGenerated]
	// RVA: 0x4CE1A28 Offset: 0x4CE1A28 VA: 0x4CE1A28
	private void set_BRDestinyWeaponType(EDestinyWeaponType value) { }

	[CompilerGenerated]
	// RVA: 0x4CE1A30 Offset: 0x4CE1A30 VA: 0x4CE1A30
	public EDestinyWeaponType get_CSDestinyWeaponType() { }

	[CompilerGenerated]
	// RVA: 0x4CE1A38 Offset: 0x4CE1A38 VA: 0x4CE1A38
	private void set_CSDestinyWeaponType(EDestinyWeaponType value) { }

	// RVA: 0x4CE1A40 Offset: 0x4CE1A40 VA: 0x4CE1A40 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CE1AA0 Offset: 0x4CE1AA0 VA: 0x4CE1AA0
	public bool get_IsCanShareAward() { }

	// RVA: 0x4CE1044 Offset: 0x4CE1044 VA: 0x4CE1044
	public void RequestGetCSRankingMatchSeasonReplay() { }

	// RVA: 0x4CE1C04 Offset: 0x4CE1C04 VA: 0x4CE1C04
	private void CalculateDestinyWeaponType(bool isBR) { }

	// RVA: 0x4CE1F08 Offset: 0x4CE1F08 VA: 0x4CE1F08
	private CSBattleStypeMapData CalcCSBattleStyleMapData(AccountInfoWithTCStats oriData) { }

	// RVA: 0x4CE0AFC Offset: 0x4CE0AFC VA: 0x4CE0AFC
	public void RequestGetBRRankingMatchSeasonReplay(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4CE2200 Offset: 0x4CE2200 VA: 0x4CE2200
	private BRBattleStypeMapData CalcBRBattleStyleMapData(AccountInfoWithStatsToClient oriData) { }

	// RVA: 0x4CE2628 Offset: 0x4CE2628 VA: 0x4CE2628
	public List<OccupationHistory> GetBRSeasonReplayRole() { }

	// RVA: 0x4CE26F8 Offset: 0x4CE26F8 VA: 0x4CE26F8
	public List<OccupationHistory> GetCSSeasonReplayRole() { }

	// RVA: 0x4CE27C8 Offset: 0x4CE27C8 VA: 0x4CE27C8
	public List<SeasonReplayUpwardData> GetCSSeasonReplayUpwardData() { }

	// RVA: 0x4CE3230 Offset: 0x4CE3230 VA: 0x4CE3230
	public List<SeasonReplayUpwardData> GetBRSeasonReplayUpwardData() { }

	[IDTag(0)]
	// RVA: 0x4CE2D9C Offset: 0x4CE2D9C VA: 0x4CE2D9C
	private void ConstructorUpwardData(List<SeasonReplayUpwardData> list, SeasonReplayUpwardDataType type, uint preValue, uint curValue, bool isPercent = false) { }

	[IDTag(1)]
	// RVA: 0x4CE2FE0 Offset: 0x4CE2FE0 VA: 0x4CE2FE0
	private void ConstructorUpwardData(List<SeasonReplayUpwardData> list, SeasonReplayUpwardDataType type, float preValue, float curValue, bool isPercent = false, string specifyKey = "") { }

	// RVA: 0x4CE37A8 Offset: 0x4CE37A8 VA: 0x4CE37A8
	private int SeasonReplayUpwardDataSort(SeasonReplayUpwardData data1, SeasonReplayUpwardData data2) { }

	// RVA: 0x4CE38D4 Offset: 0x4CE38D4 VA: 0x4CE38D4
	public bool IsDestinyWeaponShow(JAOINJHFCPM matchMode) { }

	// RVA: 0x4CE39B8 Offset: 0x4CE39B8 VA: 0x4CE39B8
	public List<WeaponPowerTitleInfo> GetWeaponLeaderboardInfos(bool isBR) { }

	// RVA: 0x4CE3A44 Offset: 0x4CE3A44 VA: 0x4CE3A44
	public List<RankingSeasonLeaderboardInfo> GetRankingSeasonLeaderboardInfos(bool isBR) { }

	// RVA: 0x4CE3AD0 Offset: 0x4CE3AD0 VA: 0x4CE3AD0
	public bool IsSocialShow(JAOINJHFCPM matchMode) { }

	// RVA: 0x4CE3BFC Offset: 0x4CE3BFC VA: 0x4CE3BFC
	public List<RankingSeasonRankRecord> GetRankData(bool isBR) { }

	// RVA: 0x4CE4208 Offset: 0x4CE4208 VA: 0x4CE4208
	public List<RankingSeasonReplayEvent> GetHighlightData(bool isBR) { }

	// RVA: 0x4CE4A10 Offset: 0x4CE4A10 VA: 0x4CE4A10
	public List<DestinyWeaponData> GetDestinyWeaponData(bool isBR) { }

	// RVA: 0x4CE5640 Offset: 0x4CE5640 VA: 0x4CE5640
	public List<ulong> GetReplaySocialNeedAvatarProfileId(bool isBR) { }

	// RVA: 0x4CE6438 Offset: 0x4CE6438 VA: 0x4CE6438
	public bool IsAvatarProfileReadyByTag(bool isBR, ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x4CE65EC Offset: 0x4CE65EC VA: 0x4CE65EC
	public uint GetReplaySocialTemplateId(ESeasonReplaySocialRelationTag tag, int personCount) { }

	// RVA: 0x4CE675C Offset: 0x4CE675C VA: 0x4CE675C
	public bool IsSeasonReplayPoseReadyByTag(bool isBR, ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x4CE6CE8 Offset: 0x4CE6CE8 VA: 0x4CE6CE8
	public List<ResourceID> GetNeedDownloadResForReplaySocial(bool isBR) { }

	// RVA: 0x4CE6828 Offset: 0x4CE6828 VA: 0x4CE6828
	public List<ResourceID> GetNeedDownloadResForReplaySocialByTag(bool isBR, ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x4CE5B8C Offset: 0x4CE5B8C VA: 0x4CE5B8C
	public List<List<SeasonReplayFriendData>> GetFriendListShowDataByTag(bool isBr, ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x4CE85C0 Offset: 0x4CE85C0 VA: 0x4CE85C0
	public List<SeasonReplayFriendData> GetFriendListShowDataByTagAndAccountID(bool isBr, ESeasonReplaySocialRelationTag tag, ulong accountId) { }

	// RVA: 0x4CE773C Offset: 0x4CE773C VA: 0x4CE773C
	public bool IsSocialLoneWolfBR() { }

	// RVA: 0x4CE77E4 Offset: 0x4CE77E4 VA: 0x4CE77E4
	public bool IsSocialLoneWolfCS() { }

	// RVA: 0x4CE87CC Offset: 0x4CE87CC VA: 0x4CE87CC
	public List<SeasonReplayFriendData> GetScoialFriendListDataBR(ref bool isLoneWolf) { }

	// RVA: 0x4CE9364 Offset: 0x4CE9364 VA: 0x4CE9364
	private uint ProcessDataValue(RankingSeasonFriendStats stats) { }

	// RVA: 0x4CE95E4 Offset: 0x4CE95E4 VA: 0x4CE95E4
	public Dictionary<ulong, List<SeasonReplayFriendData>> GetAccountId2BRSocialFriendDataDic() { }

	// RVA: 0x4CE9BE8 Offset: 0x4CE9BE8 VA: 0x4CE9BE8
	public List<SeasonReplayFriendData> GetBRSocialFriendListDataByAccountId(ulong accountId) { }

	// RVA: 0x4CE964C Offset: 0x4CE964C VA: 0x4CE964C
	private void ProcessAccountId2BRSocialFriendDataDic() { }

	// RVA: 0x4CE7F10 Offset: 0x4CE7F10 VA: 0x4CE7F10
	public List<SeasonReplayFriendData> GetBRSocialFriendListDataByTag(ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x4CE9CD8 Offset: 0x4CE9CD8 VA: 0x4CE9CD8
	public List<SeasonReplayFriendData> GetScoialFriendListDataCS(ref bool isLoneWolf) { }

	// RVA: 0x4CEA9F8 Offset: 0x4CEA9F8 VA: 0x4CEA9F8
	public Dictionary<ulong, List<SeasonReplayFriendData>> GetAccountId2CSSocialFriendDataDic() { }

	// RVA: 0x4CEAFFC Offset: 0x4CEAFFC VA: 0x4CEAFFC
	public List<SeasonReplayFriendData> GetCSSocialFriendListDataByAccountId(ulong accountId) { }

	// RVA: 0x4CEAA60 Offset: 0x4CEAA60 VA: 0x4CEAA60
	private void ProcessAccountId2CSSocialFriendDataDic() { }

	// RVA: 0x4CE78CC Offset: 0x4CE78CC VA: 0x4CE78CC
	public List<SeasonReplayFriendData> GetCSSocialFriendListDataByTag(ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x4CEB0EC Offset: 0x4CEB0EC VA: 0x4CEB0EC
	public int SortSocialFriendsTmpList(SeasonReplayFriendData a, SeasonReplayFriendData b) { }

	// RVA: 0x4CEB1E4 Offset: 0x4CEB1E4 VA: 0x4CEB1E4
	public float[] GetBattleStyleMapDataCS() { }

	// RVA: 0x4CEB5E0 Offset: 0x4CEB5E0 VA: 0x4CEB5E0
	public float[] GetBattleStyleMapDataBR() { }

	// RVA: 0x4CEB9E0 Offset: 0x4CEB9E0 VA: 0x4CEB9E0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CEBC08 Offset: 0x4CEBC08 VA: 0x4CEBC08
	public float GetTopRanking(bool isBR) { }

	// RVA: 0x4CEBD40 Offset: 0x4CEBD40 VA: 0x4CEBD40
	public string GetRankNameByRank(bool isBR, int rank, uint rank_master_level) { }

	// RVA: 0x4CEBF38 Offset: 0x4CEBF38 VA: 0x4CEBF38
	public uint GetGoldMedalCount(bool isBR) { }

	// RVA: 0x4CEBFF4 Offset: 0x4CEBFF4 VA: 0x4CEBFF4
	public uint GetSilverMedalCount(bool isBR) { }

	// RVA: 0x4CEC0B0 Offset: 0x4CEC0B0 VA: 0x4CEC0B0
	public void .ctor() { }

	// RVA: 0x4CEC5DC Offset: 0x4CEC5DC VA: 0x4CEC5DC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4CEC884 Offset: 0x4CEC884 VA: 0x4CEC884
	private void <RequestGetCSRankingMatchSeasonReplay>b__87_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CECCE8 Offset: 0x4CECCE8 VA: 0x4CECCE8
	private int <RequestGetCSRankingMatchSeasonReplay>b__87_2(OccupationHistory a, OccupationHistory b) { }

	[CompilerGenerated]
	// RVA: 0x4CECDB8 Offset: 0x4CECDB8 VA: 0x4CECDB8
	private void <RequestGetBRRankingMatchSeasonReplay>b__90_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CED21C Offset: 0x4CED21C VA: 0x4CED21C
	private int <RequestGetBRRankingMatchSeasonReplay>b__90_2(OccupationHistory a, OccupationHistory b) { }

	[CompilerGenerated]
	// RVA: 0x4CED2EC Offset: 0x4CED2EC VA: 0x4CED2EC
	private bool <GetCSSeasonReplayUpwardData>b__94_0(CSPlayerCSRankingSeasonStatsRes x) { }

	[CompilerGenerated]
	// RVA: 0x4CED31C Offset: 0x4CED31C VA: 0x4CED31C
	private bool <GetCSSeasonReplayUpwardData>b__94_1(CSPlayerCSRankingSeasonStatsRes x) { }

	[CompilerGenerated]
	// RVA: 0x4CED350 Offset: 0x4CED350 VA: 0x4CED350
	private bool <GetBRSeasonReplayUpwardData>b__95_0(CSPlayerRankingSeasonStatsRes x) { }

	[CompilerGenerated]
	// RVA: 0x4CED380 Offset: 0x4CED380 VA: 0x4CED380
	private bool <GetBRSeasonReplayUpwardData>b__95_1(CSPlayerRankingSeasonStatsRes x) { }

	// RVA: 0x4CED3B4 Offset: 0x4CED3B4 VA: 0x4CED3B4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27117
{

	// Fields
	public static readonly UIModelSeasonReplay.<>c <>9; // 0x0
	public static Comparison<RankingSeasonFriendStats> <>9__87_1; // 0x8
	public static Comparison<RankingSeasonFriendStats> <>9__90_1; // 0x10
	public static Comparison<RankingSeasonRankRecord> <>9__103_0; // 0x18
	public static Comparison<RankingSeasonRankRecord> <>9__103_1; // 0x20
	public static Comparison<RankingSeasonReplayEvent> <>9__104_0; // 0x28
	public static Comparison<RankingSeasonReplayEvent> <>9__104_1; // 0x30
	public static Comparison<SeasonReplayFriendData> <>9__118_0; // 0x38
	public static Comparison<SeasonReplayFriendData> <>9__126_0; // 0x40
	public static Predicate<SeasonReplayFriendData> <>9__129_0; // 0x48
	public static Predicate<SeasonReplayFriendData> <>9__129_1; // 0x50
	public static Comparison<SeasonReplayFriendData> <>9__129_2; // 0x58
	public static Comparison<SeasonReplayFriendData> <>9__136_0; // 0x60

	// Methods

	// RVA: 0x4CED3BC Offset: 0x4CED3BC VA: 0x4CED3BC
	private static void .cctor() { }

	// RVA: 0x4CED420 Offset: 0x4CED420 VA: 0x4CED420
	public void .ctor() { }

	// RVA: 0x4CED428 Offset: 0x4CED428 VA: 0x4CED428
	internal int <RequestGetCSRankingMatchSeasonReplay>b__87_1(RankingSeasonFriendStats a, RankingSeasonFriendStats b) { }

	// RVA: 0x4CED4C4 Offset: 0x4CED4C4 VA: 0x4CED4C4
	internal int <RequestGetBRRankingMatchSeasonReplay>b__90_1(RankingSeasonFriendStats a, RankingSeasonFriendStats b) { }

	// RVA: 0x4CED560 Offset: 0x4CED560 VA: 0x4CED560
	internal int <GetRankData>b__103_0(RankingSeasonRankRecord x, RankingSeasonRankRecord y) { }

	// RVA: 0x4CED58C Offset: 0x4CED58C VA: 0x4CED58C
	internal int <GetRankData>b__103_1(RankingSeasonRankRecord x, RankingSeasonRankRecord y) { }

	// RVA: 0x4CED5B8 Offset: 0x4CED5B8 VA: 0x4CED5B8
	internal int <GetHighlightData>b__104_0(RankingSeasonReplayEvent x, RankingSeasonReplayEvent y) { }

	// RVA: 0x4CED5E0 Offset: 0x4CED5E0 VA: 0x4CED5E0
	internal int <GetHighlightData>b__104_1(RankingSeasonReplayEvent x, RankingSeasonReplayEvent y) { }

	// RVA: 0x4CED634 Offset: 0x4CED634 VA: 0x4CED634
	internal int <GetScoialFriendListDataBR>b__118_0(SeasonReplayFriendData a, SeasonReplayFriendData b) { }

	// RVA: 0x4CED65C Offset: 0x4CED65C VA: 0x4CED65C
	internal int <GetBRSocialFriendListDataByTag>b__126_0(SeasonReplayFriendData a, SeasonReplayFriendData b) { }

	// RVA: 0x4CED684 Offset: 0x4CED684 VA: 0x4CED684
	internal bool <GetScoialFriendListDataCS>b__129_0(SeasonReplayFriendData x) { }

	// RVA: 0x4CED6A4 Offset: 0x4CED6A4 VA: 0x4CED6A4
	internal bool <GetScoialFriendListDataCS>b__129_1(SeasonReplayFriendData x) { }

	// RVA: 0x4CED6C4 Offset: 0x4CED6C4 VA: 0x4CED6C4
	internal int <GetScoialFriendListDataCS>b__129_2(SeasonReplayFriendData a, SeasonReplayFriendData b) { }

	// RVA: 0x4CED6EC Offset: 0x4CED6EC VA: 0x4CED6EC
	internal int <GetCSSocialFriendListDataByTag>b__136_0(SeasonReplayFriendData a, SeasonReplayFriendData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 27118
{

	// Fields
	public uint date; // 0x10

	// Methods

	// RVA: 0x4CED714 Offset: 0x4CED714 VA: 0x4CED714
	public void .ctor() { }

	// RVA: 0x4CED71C Offset: 0x4CED71C VA: 0x4CED71C
	internal bool <GetHighlightData>b__2(RankingSeasonReplayEvent x) { }

	// RVA: 0x4CED754 Offset: 0x4CED754 VA: 0x4CED754
	internal bool <GetHighlightData>b__3(RankingSeasonReplayEvent x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_1 // TypeDefIndex: 27119
{

	// Fields
	public float evenDate; // 0x10

	// Methods

	// RVA: 0x4CED78C Offset: 0x4CED78C VA: 0x4CED78C
	public void .ctor() { }

	// RVA: 0x4CED794 Offset: 0x4CED794 VA: 0x4CED794
	internal float <GetHighlightData>b__4(RankingSeasonReplayEvent value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 27120
{

	// Fields
	public uint targetSkinId; // 0x10

	// Methods

	// RVA: 0x4CED814 Offset: 0x4CED814 VA: 0x4CED814
	public void .ctor() { }

	// RVA: 0x4CED81C Offset: 0x4CED81C VA: 0x4CED81C
	internal bool <GetDestinyWeaponData>b__0(WeaponSkinBaseInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_1 // TypeDefIndex: 27121
{

	// Fields
	public uint targetSkinId; // 0x10

	// Methods

	// RVA: 0x4CED840 Offset: 0x4CED840 VA: 0x4CED840
	public void .ctor() { }

	// RVA: 0x4CED848 Offset: 0x4CED848 VA: 0x4CED848
	internal bool <GetDestinyWeaponData>b__1(WeaponSkinBaseInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass112_0 // TypeDefIndex: 27122
{

	// Fields
	public List<SeasonReplayFriendData> sortList; // 0x10
	public int i; // 0x18
	public Predicate<SeasonReplayFriendData> <>9__1; // 0x20

	// Methods

	// RVA: 0x4CED86C Offset: 0x4CED86C VA: 0x4CED86C
	public void .ctor() { }

	// RVA: 0x4CED874 Offset: 0x4CED874 VA: 0x4CED874
	internal bool <GetFriendListShowDataByTag>b__1(SeasonReplayFriendData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass112_1 // TypeDefIndex: 27123
{

	// Fields
	public SeasonReplayFriendData data; // 0x10

	// Methods

	// RVA: 0x4CED8F4 Offset: 0x4CED8F4 VA: 0x4CED8F4
	public void .ctor() { }

	// RVA: 0x4CED8FC Offset: 0x4CED8FC VA: 0x4CED8FC
	internal bool <GetFriendListShowDataByTag>b__0(SeasonReplayFriendData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 27124
{

	// Fields
	public List<SeasonReplayFriendData> tmpList; // 0x10

	// Methods

	// RVA: 0x4CED92C Offset: 0x4CED92C VA: 0x4CED92C
	public void .ctor() { }

	// RVA: 0x4CED934 Offset: 0x4CED934 VA: 0x4CED934
	internal bool <GetScoialFriendListDataBR>b__1(SeasonReplayFriendData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 27125
{

	// Fields
	public List<SeasonReplayFriendData> tmpList; // 0x10

	// Methods

	// RVA: 0x4CED9B4 Offset: 0x4CED9B4 VA: 0x4CED9B4
	public void .ctor() { }

	// RVA: 0x4CED9BC Offset: 0x4CED9BC VA: 0x4CED9BC
	internal bool <GetScoialFriendListDataCS>b__3(SeasonReplayFriendData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 27126
{

	// Fields
	public uint occupationId; // 0x10

	// Methods

	// RVA: 0x4CEDA3C Offset: 0x4CEDA3C VA: 0x4CEDA3C
	public void .ctor() { }

	// RVA: 0x4CEDA44 Offset: 0x4CEDA44 VA: 0x4CEDA44
	internal bool <RequestGetCSRankingMatchSeasonReplay>b__3(OccupationHistory x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 27127
{

	// Fields
	public uint occupationId; // 0x10

	// Methods

	// RVA: 0x4CEDA68 Offset: 0x4CEDA68 VA: 0x4CEDA68
	public void .ctor() { }

	// RVA: 0x4CEDA70 Offset: 0x4CEDA70 VA: 0x4CEDA70
	internal bool <RequestGetBRRankingMatchSeasonReplay>b__3(OccupationHistory x) { }
}
