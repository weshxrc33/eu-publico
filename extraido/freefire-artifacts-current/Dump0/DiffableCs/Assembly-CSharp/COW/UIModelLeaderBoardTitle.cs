// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLeaderBoardTitle : UIBaseModel // TypeDefIndex: 26371
{

	// Fields
	public const uint PropID_ChooseLeaderBoardTitle = 1;
	public const uint PropID_GetAllLeaderBoardTitleInfo = 2;
	public const uint PropID_WeaponPowerTitleReady = 4;
	public const uint PropID_ClanWarTitleReady = 8;
	public const uint PropID_AreaTitleReady = 16;
	public const uint PropID_AllLeaderBoardTitleReady = 32;
	public const uint ALL_LEADERBOARD_TITLE_READY = 156;
	public const uint PropID_AreaLeaderboardTitleRecordReady = 64;
	public const uint PropID_PeakTitleReady = 128;
	public bool GotAllLeaderBoardTitleInfo; // 0x1C
	private long m_ChooseAreaNextEffectTime; // 0x20
	private uint m_AllLeaderBoardTitleReadyFlag; // 0x28
	private UIModelWeaponPower m_ModelWeaponPower; // 0x30
	private UIModelClanWarV2 m_ModelClanWar; // 0x38
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x40
	private UIModelLadderMatch m_ModeLadderMatch; // 0x48
	private UIModelCSLadderMatch m_ModeCSLadderMatch; // 0x50
	private Dictionary<uint, LeaderBoardTitleConfigData> m_TitleConfigData; // 0x58
	private Dictionary<uint, ResourceID> m_IconResIdDict; // 0x60
	private Dictionary<uint, ResourceID> m_CommonBGResIdDict; // 0x68
	private Dictionary<uint, ResourceID> m_IconVFXDict; // 0x70
	private Dictionary<uint, ResourceID> m_SingleBGResIdDict; // 0x78
	private Dictionary<uint, Vector3> m_IconScaleDict; // 0x80
	private Dictionary<uint, ResourceID> m_ClanWarTitleBigIcon; // 0x88
	private Dictionary<uint, ResourceID> m_ClanWarTitleBarIcon; // 0x90
	public static string CLAN_TITLE_NAME; // 0x0
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x98
	private readonly Dictionary<ulong, List<WeaponPowerPlayerTitleInfo>> m_BRWeaponTitleOwnDic; // 0xA0
	private readonly Dictionary<ulong, List<WeaponPowerPlayerTitleInfo>> m_CSWeaponTitleOwnDic; // 0xA8
	private readonly Dictionary<ulong, List<RankingPlayerTitleInfo>> m_BRRankingTitleOwnDic; // 0xB0
	private readonly Dictionary<ulong, List<RankingPlayerTitleInfo>> m_CSRankingTitleOwnDic; // 0xB8
	private readonly Dictionary<ulong, List<CSPeakPlayerTitleInfo>> m_PeakTitleOwnDic; // 0xC0
	private readonly Dictionary<ulong, List<GuildWarPlayerTitleInfo>> m_ClanTitleOwnDic; // 0xC8
	private Dictionary<ulong, uint> AreaLeaderboardTitleRecordTSDic; // 0xD0
	private Dictionary<ulong, CSGetAreaLeaderboardTitleRecordRes> AreaLeaderboardTitleRecordResCache; // 0xD8
	private Dictionary<uint, List<WeaponPowerTitleRecordInfo>> ProcessHighestWeaponTitleTmpDicBR; // 0xE0
	private Dictionary<uint, List<WeaponPowerTitleRecordInfo>> ProcessHighestWeaponTitleTmpDicCS; // 0xE8

	// Properties
	public uint AllLeaderBoardTitleReadyFlag { get; set; }
	public long ChooseAreaNextEffectTime { get; }

	// Methods

	// RVA: 0x49D4374 Offset: 0x49D4374 VA: 0x49D4374
	public uint get_AllLeaderBoardTitleReadyFlag() { }

	// RVA: 0x49D43CC Offset: 0x49D43CC VA: 0x49D43CC
	public void set_AllLeaderBoardTitleReadyFlag(uint value) { }

	// RVA: 0x49D44A0 Offset: 0x49D44A0 VA: 0x49D44A0
	public long get_ChooseAreaNextEffectTime() { }

	// RVA: 0x49D4500 Offset: 0x49D4500 VA: 0x49D4500 Slot: 4
	public override void Init() { }

	// RVA: 0x49D4974 Offset: 0x49D4974 VA: 0x49D4974 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49D4B14 Offset: 0x49D4B14 VA: 0x49D4B14 Slot: 6
	public override uint GetModelType() { }

	[IDTag(3)]
	// RVA: 0x49D4B74 Offset: 0x49D4B74 VA: 0x49D4B74
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(LeaderboardTitleInfo titleInfos, ELeaderboardTitleShowOrder order, ELeaderBoardTitleBgType bgType, TitleAccountParams titleAccountParams, JAOINJHFCPM matchMode = 0, NDBAPALGBFN gameMode = 0) { }

	[IDTag(4)]
	// RVA: 0x49D5308 Offset: 0x49D5308 VA: 0x49D5308
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(RankingTitleInfo titleInfo) { }

	[IDTag(6)]
	// RVA: 0x49D55D0 Offset: 0x49D55D0 VA: 0x49D55D0
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(CSPeakTitleInfo titleInfo) { }

	[IDTag(5)]
	// RVA: 0x49D546C Offset: 0x49D546C VA: 0x49D546C
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(WeaponPowerTitleInfo titleInfo) { }

	[IDTag(7)]
	// RVA: 0x49D5734 Offset: 0x49D5734 VA: 0x49D5734
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(GuildWarTitleInfo titleInfo) { }

	// RVA: 0x49D62BC Offset: 0x49D62BC VA: 0x49D62BC
	public LeaderboardTitleInfo GetTcpSelectedLeaderboardTitleInfo() { }

	[IDTag(2)]
	// RVA: 0x49D6B50 Offset: 0x49D6B50 VA: 0x49D6B50
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(LeaderboardTitleInfo titleInfos, ELeaderboardTitleShowOrder order, ELeaderBoardTitleBgType bgType, TitleAccountParams titleAccountParams, JAOINJHFCPM matchMode = 0, NDBAPALGBFN gameMode = 0) { }

	[IDTag(1)]
	// RVA: 0x49D72F0 Offset: 0x49D72F0 VA: 0x49D72F0
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(RankingTitleInfo titleInfo) { }

	[IDTag(3)]
	// RVA: 0x49D76C0 Offset: 0x49D76C0 VA: 0x49D76C0
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(CSPeakTitleInfo titleInfo) { }

	[IDTag(0)]
	// RVA: 0x49D7454 Offset: 0x49D7454 VA: 0x49D7454
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(WeaponPowerTitleInfo titleInfo) { }

	[IDTag(2)]
	// RVA: 0x49D75B8 Offset: 0x49D75B8 VA: 0x49D75B8
	private InGameLeaderBoardTitleInfo ConvertToInGameLeaderBoardTitleInfo(GuildWarTitleInfo titleInfo) { }

	[IDTag(5)]
	// RVA: 0x49D7824 Offset: 0x49D7824 VA: 0x49D7824
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(RankingTitleInfo info, ELeaderBoardTitleBgType bgType, bool ignoreExpire = false) { }

	[IDTag(6)]
	// RVA: 0x49D790C Offset: 0x49D790C VA: 0x49D790C
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(CSPeakTitleInfo info, ELeaderBoardTitleBgType bgType, bool ignoreExpire = false) { }

	[IDTag(1)]
	// RVA: 0x49D79F4 Offset: 0x49D79F4 VA: 0x49D79F4
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(WeaponPowerTitleInfo info, ELeaderBoardTitleBgType bgType, bool ignoreExpire = false) { }

	[IDTag(4)]
	// RVA: 0x49D7AD4 Offset: 0x49D7AD4 VA: 0x49D7AD4
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(GuildWarTitleInfo info, ELeaderBoardTitleBgType bgType, bool ignoreExpire = false) { }

	// RVA: 0x49D7BBC Offset: 0x49D7BBC VA: 0x49D7BBC
	public LeaderboardTitleInfo GetProtoSelectedLeaderboardTitleInfo() { }

	// RVA: 0x49D82B0 Offset: 0x49D82B0 VA: 0x49D82B0
	public ChoosedLeaderBoardTitleIDs GetProtoSelectedLeaderBoardTitleIDs() { }

	// RVA: 0x49D583C Offset: 0x49D583C VA: 0x49D583C
	public InGameLeaderBoardTitleInfo GetTargetInGameLeaderBoardTitleInfoByOrder(List<InGameLeaderBoardTitleInfo> infos, ELeaderboardTitleShowOrder order, JAOINJHFCPM matchMode, bool isFirstRankTitleReceive, bool isFirstPeakTitleReceive) { }

	[IDTag(0)]
	// RVA: 0x49D5D3C Offset: 0x49D5D3C VA: 0x49D5D3C
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(InGameLeaderBoardTitleInfo info, ELeaderBoardTitleBgType bgType, TitleAccountParams titleAccountParams, ELeaderboardTitleShowOrder order = 1, JAOINJHFCPM matchMode = 0, bool ignoreExpire = false) { }

	[IDTag(7)]
	// RVA: 0x49D9444 Offset: 0x49D9444 VA: 0x49D9444
	public LeaderBoardTitleShowingParams GetLeaderBoardTitleShowingParams(VetBarrageInfo info, ELeaderBoardTitleBgType bgType) { }

	// RVA: 0x49D9104 Offset: 0x49D9104 VA: 0x49D9104
	private string GetWeaponNameByWeaponID(uint weaponID) { }

	// RVA: 0x49D921C Offset: 0x49D921C VA: 0x49D921C
	public string GetRankNameByTitleType(ELeaderBoardTitleType type, ELeaderBoardTitleBgType bgType = 2) { }

	// RVA: 0x49D8D14 Offset: 0x49D8D14 VA: 0x49D8D14
	public string GetGMNameByTitleCfgID(ELeaderBoardTitleIconType type, ELeaderBoardTitleBgType bgType = 2) { }

	// RVA: 0x49D960C Offset: 0x49D960C VA: 0x49D960C
	public ELeaderBoardTitleIconType GetGmIconType(bool isBR) { }

	// RVA: 0x49D8B0C Offset: 0x49D8B0C VA: 0x49D8B0C
	public InGameLeaderBoardTitleInfo GetBetterTitleInfo(InGameLeaderBoardTitleInfo a, InGameLeaderBoardTitleInfo b) { }

	// RVA: 0x49D8BE0 Offset: 0x49D8BE0 VA: 0x49D8BE0
	public bool IsForceShowRankInfo(InGameLeaderBoardTitleInfo rankInfo, bool isFirstRankTitleReceive) { }

	// RVA: 0x49D8A94 Offset: 0x49D8A94 VA: 0x49D8A94
	public bool IsForceShowPeakInfo(InGameLeaderBoardTitleInfo peakInfo, bool isFirstPeakTitleReceive) { }

	// RVA: 0x49D9744 Offset: 0x49D9744 VA: 0x49D9744
	public Vector3 GetIconScaleByScaleType(ELeaderBoardTitleIconScale scale) { }

	// RVA: 0x49D9890 Offset: 0x49D9890 VA: 0x49D9890
	public ResourceID GetCommonBGResIdByType(uint iconType) { }

	// RVA: 0x49D99A4 Offset: 0x49D99A4 VA: 0x49D99A4
	public ResourceID GetSingleBGResIdByType(uint iconType) { }

	// RVA: 0x49D9AB8 Offset: 0x49D9AB8 VA: 0x49D9AB8
	public ResourceID GetIconVFXByType(uint iconType) { }

	// RVA: 0x49D9BC4 Offset: 0x49D9BC4 VA: 0x49D9BC4
	public Color GetIconLabelColorByType(uint iconType) { }

	// RVA: 0x49D9CDC Offset: 0x49D9CDC VA: 0x49D9CDC
	public Color GetIconShadowLabelColorByType(uint iconType) { }

	// RVA: 0x49D9DF4 Offset: 0x49D9DF4 VA: 0x49D9DF4
	public ResourceID GetIconResIdByType(uint iconType) { }

	// RVA: 0x49D9F00 Offset: 0x49D9F00 VA: 0x49D9F00
	public ResourceID GetClanWarTitleBigIconResIdByType(uint iconType) { }

	// RVA: 0x49D9FEC Offset: 0x49D9FEC VA: 0x49D9FEC
	public ResourceID GetClanWarTitleBarIconResIdByType(uint iconType) { }

	// RVA: 0x49D898C Offset: 0x49D898C VA: 0x49D898C
	public ELeaderBoardTitleType GetLeaderBoardTitleType(uint iconType) { }

	// RVA: 0x49D967C Offset: 0x49D967C VA: 0x49D967C
	public uint GetLeaderBoardTitlePriority(uint iconType) { }

	// RVA: 0x49DA0E0 Offset: 0x49DA0E0 VA: 0x49DA0E0
	public ELeaderboard.LeaderboardMainType GetLeaderBoardTypeByInGameTitleInfo(InGameLeaderBoardTitleInfo inGameTitleInfo) { }

	// RVA: 0x49DA244 Offset: 0x49DA244 VA: 0x49DA244
	public List<RankingPlayerTitleInfo> GetBRSortedRankingTitleInfoList() { }

	// RVA: 0x49DA2A4 Offset: 0x49DA2A4 VA: 0x49DA2A4
	public List<RankingPlayerTitleInfo> GetCSSortedRankingTitleInfoList() { }

	// RVA: 0x49DA304 Offset: 0x49DA304 VA: 0x49DA304
	public List<CSPeakPlayerTitleInfo> GetCSSortedPeakRankingTitleInfoList() { }

	// RVA: 0x49DA364 Offset: 0x49DA364 VA: 0x49DA364
	public List<WeaponPowerPlayerTitleInfo> GetBRSortedWeaponTitleInfoList() { }

	// RVA: 0x49DA3C4 Offset: 0x49DA3C4 VA: 0x49DA3C4
	public List<WeaponPowerPlayerTitleInfo> GetCSSortedWeaponTitleInfoList() { }

	// RVA: 0x49DA424 Offset: 0x49DA424 VA: 0x49DA424
	public List<GuildWarPlayerTitleInfo> GetSortedClanTitleInfoList() { }

	// RVA: 0x49DA484 Offset: 0x49DA484 VA: 0x49DA484
	public RankingPlayerTitleInfo GetSelectedRankTitleInfo(ELeaderBoardTitleType titleType) { }

	// RVA: 0x49DA524 Offset: 0x49DA524 VA: 0x49DA524
	public CSPeakPlayerTitleInfo GetSelectedPeakTitleInfo(ELeaderBoardTitleType titleType) { }

	// RVA: 0x49DA5A4 Offset: 0x49DA5A4 VA: 0x49DA5A4
	public WeaponPowerPlayerTitleInfo GetSelectedWeaponTitleInfo(ELeaderBoardTitleType titleType) { }

	// RVA: 0x49DA644 Offset: 0x49DA644 VA: 0x49DA644
	public GuildWarPlayerTitleInfo GetSelectedClanTitleInfo() { }

	// RVA: 0x49D8EEC Offset: 0x49D8EEC VA: 0x49D8EEC
	public bool CheckCanShowTitleCtrl(uint iconType, ulong expireTime) { }

	// RVA: 0x49DA6A4 Offset: 0x49DA6A4 VA: 0x49DA6A4
	public bool CheckCanShowBooyahBountyTitle(string titleKey) { }

	// RVA: 0x49DA79C Offset: 0x49DA79C VA: 0x49DA79C
	public bool HasGrandMasterTitleInHud(uint peakRankPos) { }

	// RVA: 0x49D8C58 Offset: 0x49D8C58 VA: 0x49D8C58
	public bool HasGrandMasterTitle(uint peakRankPos, bool isBR) { }

	// RVA: 0x49DA8DC Offset: 0x49DA8DC VA: 0x49DA8DC
	public TitleAccountParams GetGrandMasterTitleAccountParams(ulong accountID, uint peakRankPos, string region) { }

	// RVA: 0x49DAA64 Offset: 0x49DAA64 VA: 0x49DAA64
	public bool IsReady() { }

	// RVA: 0x49DAACC Offset: 0x49DAACC VA: 0x49DAACC
	public void UpdateSocialBasicInfoByLeaderBoardTitles(ChoosedLeaderBoardTitleIDs ids) { }

	// RVA: 0x49DB470 Offset: 0x49DB470 VA: 0x49DB470
	public static List<AreaLeaderboardSelectTitle> ConstructRankingSelectedTitleIDs(List<Vector2Int> rankingTitleIDs) { }

	// RVA: 0x49DB804 Offset: 0x49DB804 VA: 0x49DB804
	public static uint[] ConstructPeakSelectedTitleIDs(List<uint> peakTitleIDs) { }

	// RVA: 0x49DAED8 Offset: 0x49DAED8 VA: 0x49DAED8
	public static uint[] ConstructWeaponPowerSelectedTitleIDs(List<uint> weaponTitleIDs) { }

	// RVA: 0x49DB1A4 Offset: 0x49DB1A4 VA: 0x49DB1A4
	public static uint[] ConstructClanSelectedTitleIDs(List<uint> clanTitleIDs) { }

	// RVA: 0x49DBAD0 Offset: 0x49DBAD0 VA: 0x49DBAD0
	public void RefreshTitleSelectedState() { }

	// RVA: 0x49DBBEC Offset: 0x49DBBEC VA: 0x49DBBEC
	public void RequestLeasderBoardTitleAllMessage(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x49DBCB8 Offset: 0x49DBCB8 VA: 0x49DBCB8
	public void RequestAllLeaderBoardTitleInfo(bool force = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x49DC06C Offset: 0x49DC06C VA: 0x49DC06C
	public ResourceID GetLeaderboardIcon(uint titleConfigID) { }

	// RVA: 0x49DC160 Offset: 0x49DC160 VA: 0x49DC160
	public void RequestGetAreaLeaderboardTitleRecord(ulong accountId, bool isForce = false) { }

	// RVA: 0x49DC540 Offset: 0x49DC540 VA: 0x49DC540
	public void ProcessHighestWeaponTitleRecord(WeaponPowerTitleRecords weaponTitleRecords, ref List<HighestTitleShowParams> brHighestWeaponTitleList, ref List<HighestTitleShowParams> csHighestWeaponTitleList) { }

	// RVA: 0x49DD170 Offset: 0x49DD170 VA: 0x49DD170
	public CSGetAreaLeaderboardTitleRecordRes GetAreaLeaderboardTitleRecordByAccId(ulong accountId) { }

	// RVA: 0x49DD234 Offset: 0x49DD234 VA: 0x49DD234
	private int SortWeaponPowerPlayerTitleList(WeaponPowerTitleRecordInfo a, WeaponPowerTitleRecordInfo b) { }

	// RVA: 0x49DD364 Offset: 0x49DD364 VA: 0x49DD364
	public void ProcessHighestPeakTitleRecord(CSPeakTitleRecords peakTitleRecords, ref HighestTitleShowParams csHighestPeakTitle) { }

	// RVA: 0x49DD6BC Offset: 0x49DD6BC VA: 0x49DD6BC
	public void ProcessHighestRankTitleRecord(RankingTitleRecords rankingTitleRecords, ref HighestTitleShowParams brHighestRankTitle, ref HighestTitleShowParams csHighestRankTitle) { }

	// RVA: 0x49DD58C Offset: 0x49DD58C VA: 0x49DD58C
	private bool ComparePeakTitleRecordInfo(CSPeakTitleRecordInfo a, CSPeakTitleRecordInfo b) { }

	// RVA: 0x49DD954 Offset: 0x49DD954 VA: 0x49DD954
	private bool CompareRankingTitleRecordInfo(RankingTitleRecordInfo a, RankingTitleRecordInfo b) { }

	// RVA: 0x49DDAB4 Offset: 0x49DDAB4 VA: 0x49DDAB4
	private void ProcessWeaponTitleOwn(List<WeaponPowerPlayerTitleInfo> weaponPowerTitleOwn, ulong accountID) { }

	// RVA: 0x49DDFC0 Offset: 0x49DDFC0 VA: 0x49DDFC0
	private void ProcessRankingTitleOwn(List<RankingPlayerTitleInfo> rankingTitleOwn, ulong accountID) { }

	// RVA: 0x49DE4CC Offset: 0x49DE4CC VA: 0x49DE4CC
	private void ProcessPeakTitleOwn(List<CSPeakPlayerTitleInfo> peakTitleOwn, ulong accountID) { }

	// RVA: 0x49DE840 Offset: 0x49DE840 VA: 0x49DE840
	private void ProcessClanTitleOwn(List<GuildWarPlayerTitleInfo> clanTitleOwn, ulong accountID) { }

	// RVA: 0x49DEB68 Offset: 0x49DEB68 VA: 0x49DEB68
	public List<GuildWarPlayerTitleInfo> GetClanTitleOwnList(ulong accountID) { }

	[IDTag(1)]
	// RVA: 0x49DEC7C Offset: 0x49DEC7C VA: 0x49DEC7C
	public int GetHigherTitle(RankingPlayerTitleInfo rankingTitle, WeaponPowerPlayerTitleInfo weaponTitle) { }

	[IDTag(0)]
	// RVA: 0x49DEE34 Offset: 0x49DEE34 VA: 0x49DEE34
	public SelectLeaderBoardTitleInfo GetHigherTitle(SelectLeaderBoardTitleInfo selectTitle1, SelectLeaderBoardTitleInfo selectTitle2) { }

	[IDTag(0)]
	// RVA: 0x49DEFD0 Offset: 0x49DEFD0 VA: 0x49DEFD0
	public SelectLeaderBoardTitleInfo ConvertToSelectLeaderBoardTitleInfo(RankingPlayerTitleInfo info, bool isNew) { }

	[IDTag(1)]
	// RVA: 0x49DF0D4 Offset: 0x49DF0D4 VA: 0x49DF0D4
	public SelectLeaderBoardTitleInfo ConvertToSelectLeaderBoardTitleInfo(WeaponPowerPlayerTitleInfo info, bool isNew) { }

	[IDTag(2)]
	// RVA: 0x49DF1D8 Offset: 0x49DF1D8 VA: 0x49DF1D8
	public SelectLeaderBoardTitleInfo ConvertToSelectLeaderBoardTitleInfo(CSPeakPlayerTitleInfo info, bool isNew) { }

	// RVA: 0x49DF2DC Offset: 0x49DF2DC VA: 0x49DF2DC
	public void SetAutoSelectTitle() { }

	// RVA: 0x49DFAB4 Offset: 0x49DFAB4 VA: 0x49DFAB4
	private void AutoSelectTitle() { }

	// RVA: 0x49DF334 Offset: 0x49DF334 VA: 0x49DF334
	private void SetSelectedTopTitle() { }

	// RVA: 0x49DFBF8 Offset: 0x49DFBF8 VA: 0x49DFBF8
	public void .ctor() { }

	// RVA: 0x49E0620 Offset: 0x49E0620 VA: 0x49E0620
	private static void .cctor() { }

	// RVA: 0x49E06B4 Offset: 0x49E06B4 VA: 0x49E06B4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x49E06BC Offset: 0x49E06BC VA: 0x49E06BC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 26369
{

	// Fields
	public UIModelLeaderBoardTitle <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x49FD1D0 Offset: 0x49FD1D0 VA: 0x49FD1D0
	public void .ctor() { }

	// RVA: 0x49FD1D8 Offset: 0x49FD1D8 VA: 0x49FD1D8
	internal void <RequestAllLeaderBoardTitleInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 26370
{

	// Fields
	public UIModelLeaderBoardTitle <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x49FD490 Offset: 0x49FD490 VA: 0x49FD490
	public void .ctor() { }

	// RVA: 0x49FD498 Offset: 0x49FD498 VA: 0x49FD498
	internal void <RequestGetAreaLeaderboardTitleRecord>b__0(HttpErrorCode errorCode, object obj) { }
}
