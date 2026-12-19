// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelMapOpeningInfo : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26563
{

	// Fields
	private long RegionServerTimeOffset; // 0x20
	public const string RANK_GUIDE_KEY = "rank_guide";
	public const string MEET_RANK_LIMIT_KEY = "rank_limit";
	public const string LASTPLAY_RANKINGMODE = "player_last_play_rankingmode";
	public const string LASTPLAY_CSPEAK_SEASON = "player_last_play_cspeak_season";
	private bool m_HasCheckRandomUGCMap; // 0x28
	private RankingLevelLimitDescList m_MatchLevelLimitDescList; // 0x30
	private ModeLevelLimitDescList m_mode_level_limit_list; // 0x38
	private Dictionary<ulong, uint> m_PreCloseTimeDict; // 0x40
	[CompilerGenerated]
	private bool <NeedCheckUGCResDownloadOptionalPop>k__BackingField; // 0x48
	private List<LevelVisualStyleSettingDesc> m_LevelVisualStyleSettingList; // 0x50
	private List<MapOpeningInfo> m_TotalOpeningInfoList; // 0x58
	[CompilerGenerated]
	private float <MapRP>k__BackingField; // 0x60
	private List<MapModeData> m_MapModeList; // 0x68
	private SortedDictionary<uint, List<MapModeData>> m_SortedMapModeDict; // 0x70
	private List<MapOpeningInfo> m_NewOpeningInfoList; // 0x78
	private Dictionary<int, UGCSimpleDownloadTask> m_UGCResourceDownloadTaskDict; // 0x80
	private bool m_IsUGCNecessaryResourceDownloaded; // 0x88
	private string m_LastReportedUGCSocialUrl; // 0x90
	private Dictionary<uint, List<MapModeData>> m_ModeDictOfRandomMap; // 0x98
	private Dictionary<UIModelMapOpeningInfo.ModesPickMoreMaps, List<MapModeData>> m_DictModesPickMoreMaps; // 0xA0
	private Dictionary<uint, SpecialModeOpeningInfoDesc> m_CSRankSpecialMatchOpeningDic; // 0xA8
	private Dictionary<uint, uint> m_CSSpecialMatchProtectCostTimesDic; // 0xB0
	private Dictionary<uint, bool> m_CSSpecialMatchCurrentSelectDic; // 0xB8
	public Dictionary<uint, uint> UGCGameModePickWndHotTagInfo; // 0xC0
	private Dictionary<int, MapModeData> m_AllDifficultyHippoCrisisMapDataDict; // 0xC8
	public List<MapModeData> HippoCrisisMapDataList; // 0xD0
	private List<UIModelMapOpeningInfo.GameModeSortData> m_SortedGameModeData; // 0xD8
	private uint m_CurrentPeriodicMapSelectConfigID; // 0xE0
	private bool m_NeedRefreshGameOpeningInfo; // 0xE4
	private List<MMCertainMapDesc> m_RankLimitMapDataList; // 0xE8
	private List<MapOpeningInfo> m_PermanentMapInfoList; // 0xF0
	private List<MapOpeningInfo> m_HintMapInfoList; // 0xF8
	private List<MapOpeningInfo> m_ChampionshipMapList; // 0x100
	private List<MapOpeningInfo> m_CupMatchMapList; // 0x108
	private List<MapModeData> m_TrainingMapList; // 0x110
	private List<MapModeData> m_SocialMapList; // 0x118
	private List<MapModeData> m_LobbySocialAreaMapList; // 0x120
	private List<MapOpeningInfo> m_NewModeBubbleMapInfoMapList; // 0x128
	private List<MapOpeningInfo> m_PeriodicRankMapOpeningInfoMapList; // 0x130
	private List<SpectateModeDesc> m_FriendSpectateModeList; // 0x138
	public List<MapModeData> PeriodicRankMapList; // 0x140
	[CompilerGenerated]
	private MapOpeningInfo <Shangrila>k__BackingField; // 0x148
	public const uint PropID_OpeningInfoListUpdate = 2;
	public const uint PropID_WinnerTakeAllInfoUpdate = 4;
	public const uint PropID_UGCMapChanged = 8;
	public const uint PropID_MapPickedMoreChanged = 16;
	public const uint PropID_UGCHotTagInfoUpdate = 32;
	public const uint PropID_MapModeChange = 64;
	public const uint PropID_UGCOpeningUpdate = 128;
	public const uint PropID_SpecialMatchInfoReady = 256;
	public const uint PropID_CSSpecialMatchSelectedChange = 512;
	public const uint PropID_MapGameModeChange = 1024;
	public const uint PropID_GameModeStatsConfigUpdate = 2048;
	public const uint PropID_UGCAlgorithmUpdate = 4096;
	public const uint PropID_PGCMapUpdated = 8192;
	public const uint PropID_AvailableMapChange = 16384;
	public const uint PropID_AvailableModeChange = 32768;
	public const uint PropID_RefreshWorkshopSelectionPageInfo = 65536;
	public const uint PropID_HonorChallengeSelectedChange = 131072;
	private MapModeData m_SelectedMapData; // 0x150
	private bool m_RestoringDownloadedDefaultMap; // 0x158
	private bool m_HonorChallengeSelected; // 0x159
	[CompilerGenerated]
	private bool <SkipOpenMapPanelOnHonorChallengeChanged>k__BackingField; // 0x15A
	[CompilerGenerated]
	private MapModeData <SelectToDownloadMapMode>k__BackingField; // 0x160
	public SceneEditSlotInfo UGCCertainRoomMapInfo; // 0x168
	private SceneEditSlotInfo UGCCertainSocialAreaMapInfo; // 0x170
	public bool IsSocialAreaWithUGCMapResEnabled; // 0x178
	public EUGCScene RoomMatchMakingScene; // 0x17C
	private bool m_HasSetBrDefaultGroupMode; // 0x180
	private UGCMatchMakingInfo m_UGCMatchMakingInfo; // 0x188
	private int newTagId; // 0x190
	private long newTagTime; // 0x198
	public bool ShowSelectAllTips; // 0x1A0
	private uint m_PendingPGCMapMatchMakingInfoGameMode; // 0x1A4
	public int DefaultPermanentMapIndex; // 0x1A8
	public bool m_HasAvailableMapsInited; // 0x1AC
	public bool m_HasNotAvailableModeInited; // 0x1AD
	public bool LoginRequestedMapOpeningInfo; // 0x1AE
	private const string MAP_HINT_KEY = "map_hint";
	private const string MAP_PVE_KEY = "pve_map_id";
	private const string CSSpecialMatchIsSelectPrefix = "CSSpecial";
	public bool InitDefaultMap; // 0x1AF
	public bool PlayingBrRankGuide; // 0x1B0
	[CompilerGenerated]
	private bool <NeedRefreshSelectMapData>k__BackingField; // 0x1B1
	[CompilerGenerated]
	private bool <IsRequestPending>k__BackingField; // 0x1B2
	private Dictionary<uint, string> m_GameModeNameDict; // 0x1B8
	public List<UIModelMapOpeningInfo.ModesPickMoreMaps> ModesPickMoreList; // 0x1C0
	private bool m_HasInitUGCOpeningDescs; // 0x1C8
	private List<WorkshopUGCOpeningInfoDesc> m_WorkshopUGCOpeningInfoDesc; // 0x1D0
	private bool m_HasInitWorkshopSelectionPageInfo; // 0x1D8
	private List<WorkshopCraftlandRecommendationInfo> m_WorkshopSelectionPageInfo; // 0x1E0
	private bool m_HasInitUGCAlgorithmDesc; // 0x1E8
	private Dictionary<string, WorkshopBasicInfoWithExtra> m_UGCAlgorithmDict; // 0x1F0
	public Dictionary<string, SceneEditSlotInfo> WorkshopUGCOpeningInfos; // 0x1F8
	public Dictionary<string, SceneEditSlotInfo> WorkshopUGCOpeningBasicInfos; // 0x200
	private Dictionary<string, string> m_MultipleMapNameDict; // 0x208
	private List<uint> m_AvailableMapIdList; // 0x210
	private List<uint> m_PreAvailableMapIdList; // 0x218
	private List<uint> m_PreNotAvailableModeIdList; // 0x220
	private List<uint> m_NotAvailableModeIdList; // 0x228
	private List<uint> m_SkipOptionalMapConfigIdList; // 0x230
	private List<uint> m_SkipOptionalMapIdList; // 0x238
	private Dictionary<uint, UIModelMapOpeningInfo.PGCMapInfos> m_PGCMapInfos; // 0x240
	private bool m_PGCMapInfosInited; // 0x248
	private uint m_PGCModeNeedsToUpdate; // 0x24C
	private List<QuitControlDesc> m_quitControlDescList; // 0x250

	// Properties
	public DateTime RegionServerTime { get; }
	public bool NeedCheckUGCResDownloadOptionalPop { get; set; }
	public List<MapOpeningInfo> TotalOpeningInfoList { get; }
	public float MapRP { get; set; }
	public List<MapModeData> MapModeList { get; }
	public List<MapOpeningInfo> NewOpeningInfoList { get; }
	public Dictionary<uint, SpecialModeOpeningInfoDesc> CSRankSpecialMatchOpeningDic { get; }
	public Dictionary<int, MapModeData> AllDifficultyHippoCrisisMapDataDict { get; }
	public uint CurrentPeriodicMapSelectConfigID { get; set; }
	public bool NeedRefreshGameOpeningInfo { get; set; }
	public List<MapOpeningInfo> PermanentMapInfoList { get; }
	public List<MapOpeningInfo> HintMapInfoList { get; }
	public List<MapModeData> TrainingMapInfoList { get; }
	public List<MapModeData> SocialMapInfoList { get; }
	public List<MapModeData> LobbySocialAreaMapInfoList { get; }
	public List<MapOpeningInfo> newModeBubbleMapInfoMapList { get; }
	public MapOpeningInfo Shangrila { get; set; }
	public bool SkipOpenMapPanelOnHonorChallengeChanged { get; set; }
	public MapModeData SelectedMapData { get; set; }
	public MapModeData SelectToDownloadMapMode { get; set; }
	public MapModeData CachedUISelectedMapData { get; set; }
	public bool UGCMapSelected { get; }
	public UGCMatchMakingInfo UGCMatchMakingInfo { get; }
	public int NewTagId { get; }
	public long NewTagTime { get; }
	public bool NeedRefreshSelectMapData { get; set; }
	public bool IsRequestPending { get; set; }
	public List<WorkshopUGCOpeningInfoDesc> WorkshopUGCOpeningInfoDesc { get; }
	public List<WorkshopCraftlandRecommendationInfo> WorkshopSelectionPageInfo { get; }
	public Dictionary<string, WorkshopBasicInfoWithExtra> UGCAlgorithmDict { get; }
	public List<QuitControlDesc> QuitControlDescList { get; set; }

	// Methods

	// RVA: 0x4A6FB98 Offset: 0x4A6FB98 VA: 0x4A6FB98
	public List<uint> GetNewbieTopModes() { }

	// RVA: 0x4A6FE30 Offset: 0x4A6FE30 VA: 0x4A6FE30
	public DateTime get_RegionServerTime() { }

	// RVA: 0x4A6FF34 Offset: 0x4A6FF34 VA: 0x4A6FF34
	public static uint MakeOpeningInfoID(uint matchMode, uint mapID, uint gameMode) { }

	[CompilerGenerated]
	// RVA: 0x4A6FFBC Offset: 0x4A6FFBC VA: 0x4A6FFBC
	public bool get_NeedCheckUGCResDownloadOptionalPop() { }

	[CompilerGenerated]
	// RVA: 0x4A6FFC4 Offset: 0x4A6FFC4 VA: 0x4A6FFC4
	public void set_NeedCheckUGCResDownloadOptionalPop(bool value) { }

	// RVA: 0x4A6FFCC Offset: 0x4A6FFCC VA: 0x4A6FFCC
	public List<MapOpeningInfo> get_TotalOpeningInfoList() { }

	[CompilerGenerated]
	// RVA: 0x4A70024 Offset: 0x4A70024 VA: 0x4A70024
	public float get_MapRP() { }

	[CompilerGenerated]
	// RVA: 0x4A7002C Offset: 0x4A7002C VA: 0x4A7002C
	private void set_MapRP(float value) { }

	// RVA: 0x4A70034 Offset: 0x4A70034 VA: 0x4A70034
	public List<MapModeData> get_MapModeList() { }

	// RVA: 0x4A70094 Offset: 0x4A70094 VA: 0x4A70094
	public SortedDictionary<uint, List<MapModeData>> SortedMapModeDict() { }

	// RVA: 0x4A700EC Offset: 0x4A700EC VA: 0x4A700EC
	public List<MapOpeningInfo> get_NewOpeningInfoList() { }

	// RVA: 0x4A7014C Offset: 0x4A7014C VA: 0x4A7014C
	public UGCSimpleDownloadTask GetUGCResourceDownloadTask(EUGCMatchMode matchMode, MapModeData mapModeData) { }

	// RVA: 0x4A70450 Offset: 0x4A70450 VA: 0x4A70450
	public void DeleteUGCResourceDownloadTask(EUGCMatchMode matchMode) { }

	// RVA: 0x4A7024C Offset: 0x4A7024C VA: 0x4A7024C
	private UGCSimpleDownloadTask AddUGCResourceDownloadTask(EUGCMatchMode matchMode, MapModeData mapModeData) { }

	// RVA: 0x4A704F0 Offset: 0x4A704F0 VA: 0x4A704F0
	public Dictionary<uint, SpecialModeOpeningInfoDesc> get_CSRankSpecialMatchOpeningDic() { }

	// RVA: 0x4A70548 Offset: 0x4A70548 VA: 0x4A70548
	public Dictionary<int, MapModeData> get_AllDifficultyHippoCrisisMapDataDict() { }

	// RVA: 0x4A705A0 Offset: 0x4A705A0 VA: 0x4A705A0
	public List<UIModelMapOpeningInfo.GameModeSortData> SortedGameModeDataList() { }

	// RVA: 0x4A70ABC Offset: 0x4A70ABC VA: 0x4A70ABC
	public uint get_CurrentPeriodicMapSelectConfigID() { }

	// RVA: 0x4A70B1C Offset: 0x4A70B1C VA: 0x4A70B1C
	public void set_CurrentPeriodicMapSelectConfigID(uint value) { }

	// RVA: 0x4A70C10 Offset: 0x4A70C10 VA: 0x4A70C10
	public void set_NeedRefreshGameOpeningInfo(bool value) { }

	// RVA: 0x4A70C70 Offset: 0x4A70C70 VA: 0x4A70C70
	public bool get_NeedRefreshGameOpeningInfo() { }

	// RVA: 0x4A70CC8 Offset: 0x4A70CC8 VA: 0x4A70CC8
	public List<MapOpeningInfo> get_PermanentMapInfoList() { }

	// RVA: 0x4A70D20 Offset: 0x4A70D20 VA: 0x4A70D20
	public List<MapOpeningInfo> get_HintMapInfoList() { }

	// RVA: 0x4A70D80 Offset: 0x4A70D80 VA: 0x4A70D80
	public List<MapModeData> get_TrainingMapInfoList() { }

	// RVA: 0x4A70DD8 Offset: 0x4A70DD8 VA: 0x4A70DD8
	public List<MapModeData> get_SocialMapInfoList() { }

	// RVA: 0x4A70E30 Offset: 0x4A70E30 VA: 0x4A70E30
	public List<MapModeData> get_LobbySocialAreaMapInfoList() { }

	// RVA: 0x4A70E90 Offset: 0x4A70E90 VA: 0x4A70E90
	public List<MapOpeningInfo> get_newModeBubbleMapInfoMapList() { }

	[CompilerGenerated]
	// RVA: 0x4A70EF0 Offset: 0x4A70EF0 VA: 0x4A70EF0
	public MapOpeningInfo get_Shangrila() { }

	[CompilerGenerated]
	// RVA: 0x4A70EF8 Offset: 0x4A70EF8 VA: 0x4A70EF8
	private void set_Shangrila(MapOpeningInfo value) { }

	[CompilerGenerated]
	// RVA: 0x4A70F04 Offset: 0x4A70F04 VA: 0x4A70F04
	public bool get_SkipOpenMapPanelOnHonorChallengeChanged() { }

	[CompilerGenerated]
	// RVA: 0x4A70F0C Offset: 0x4A70F0C VA: 0x4A70F0C
	public void set_SkipOpenMapPanelOnHonorChallengeChanged(bool value) { }

	// RVA: 0x4A70F14 Offset: 0x4A70F14 VA: 0x4A70F14
	public MapModeData get_SelectedMapData() { }

	// RVA: 0x4A7112C Offset: 0x4A7112C VA: 0x4A7112C
	public void set_SelectedMapData(MapModeData value) { }

	[CompilerGenerated]
	// RVA: 0x4A71798 Offset: 0x4A71798 VA: 0x4A71798
	public MapModeData get_SelectToDownloadMapMode() { }

	[CompilerGenerated]
	// RVA: 0x4A717A0 Offset: 0x4A717A0 VA: 0x4A717A0
	public void set_SelectToDownloadMapMode(MapModeData value) { }

	[IDTag(1)]
	// RVA: 0x4A717AC Offset: 0x4A717AC VA: 0x4A717AC
	public bool IsHonorChallengeMode(MapModeData mapData) { }

	[IDTag(1)]
	// RVA: 0x4A715FC Offset: 0x4A715FC VA: 0x4A715FC
	public bool IsHonorChallengeAvailable(MapModeData mapData) { }

	[IDTag(0)]
	// RVA: 0x4A719A8 Offset: 0x4A719A8 VA: 0x4A719A8
	public bool IsHonorChallengeAvailable(uint mapMode, uint gameMode, uint matchMode) { }

	[IDTag(0)]
	// RVA: 0x4A71880 Offset: 0x4A71880 VA: 0x4A71880
	public bool IsHonorChallengeMode(MapModeData mapData, uint groupMode, bool intraTeamDuel) { }

	// RVA: 0x4A71DF0 Offset: 0x4A71DF0 VA: 0x4A71DF0
	public bool IsHonorChallengeConfig(uint mapConfigId, uint groupMode, bool intraTeamDuel) { }

	// RVA: 0x4A71F20 Offset: 0x4A71F20 VA: 0x4A71F20
	public bool IsHonorChallengeCustomRoomConfig(uint mapConfigId, uint groupMode) { }

	[IDTag(2)]
	// RVA: 0x4A72128 Offset: 0x4A72128 VA: 0x4A72128
	public bool GetHonorChallengeSelected(MapModeData mapData) { }

	[IDTag(1)]
	// RVA: 0x4A721FC Offset: 0x4A721FC VA: 0x4A721FC
	public bool GetHonorChallengeSelected(MapModeData mapData, uint groupMode, bool intraTeamDuel) { }

	[IDTag(0)]
	// RVA: 0x4A722FC Offset: 0x4A722FC VA: 0x4A722FC
	public bool GetHonorChallengeSelected(uint mapConfigId, uint groupMode, bool intraTeamDuel) { }

	[IDTag(2)]
	// RVA: 0x4A723AC Offset: 0x4A723AC VA: 0x4A723AC
	public void SetHonorChallengeSelected(MapModeData mapData, bool selected) { }

	[IDTag(1)]
	// RVA: 0x4A72498 Offset: 0x4A72498 VA: 0x4A72498
	public void SetHonorChallengeSelected(MapModeData mapData, bool selected, uint groupMode, bool intraTeamDuel) { }

	[IDTag(0)]
	// RVA: 0x4A725C0 Offset: 0x4A725C0 VA: 0x4A725C0
	public void SetHonorChallengeSelected(uint mapConfigId, bool selected, uint groupMode, bool intraTeamDuel) { }

	// RVA: 0x4A71744 Offset: 0x4A71744 VA: 0x4A71744
	public void ClearHonorChallengeSelected() { }

	// RVA: 0x4A71678 Offset: 0x4A71678 VA: 0x4A71678
	private bool ShouldPreserveHonorChallengeSelectedFromGroupInfo() { }

	// RVA: 0x4A7268C Offset: 0x4A7268C VA: 0x4A7268C
	private void UpdateHonorChallengeSelected(uint mapConfigId, bool selected) { }

	// RVA: 0x4A71B20 Offset: 0x4A71B20 VA: 0x4A71B20
	private bool IsHonorChallengeGroupGameMode(uint gameMode) { }

	// RVA: 0x4A71A8C Offset: 0x4A71A8C VA: 0x4A71A8C
	private bool IsHonorChallengeOpen() { }

	// RVA: 0x4A7205C Offset: 0x4A7205C VA: 0x4A7205C
	private bool IsHonorChallengeCustomRoomGameMode(uint gameMode) { }

	// RVA: 0x4A71D78 Offset: 0x4A71D78 VA: 0x4A71D78
	private bool IsHonorChallengeGroupMode(uint groupMode, bool intraTeamDuel) { }

	// RVA: 0x4A720C4 Offset: 0x4A720C4 VA: 0x4A720C4
	private bool IsHonorChallengeCustomRoomGroupMode(uint groupMode) { }

	// RVA: 0x4A72840 Offset: 0x4A72840 VA: 0x4A72840
	public MapModeData get_CachedUISelectedMapData() { }

	// RVA: 0x4A728E0 Offset: 0x4A728E0 VA: 0x4A728E0
	public void set_CachedUISelectedMapData(MapModeData value) { }

	// RVA: 0x4A72BA4 Offset: 0x4A72BA4 VA: 0x4A72BA4
	public void InitUGCCertainSocialAreaMapInfo() { }

	// RVA: 0x4A73078 Offset: 0x4A73078 VA: 0x4A73078
	public void RequestUGCSocialAreaMapInfo(string workshopCode) { }

	// RVA: 0x4A72EE8 Offset: 0x4A72EE8 VA: 0x4A72EE8
	private void CreateUGCSocialAreaSlotInfo(string workshopCode, string exportDataUrl) { }

	// RVA: 0x4A73190 Offset: 0x4A73190 VA: 0x4A73190
	public string GetUGCSocialAreaExportDataUrlIfReady() { }

	// RVA: 0x4A74854 Offset: 0x4A74854 VA: 0x4A74854
	public bool get_UGCMapSelected() { }

	// RVA: 0x4A748B4 Offset: 0x4A748B4 VA: 0x4A748B4
	public UGCMatchMakingInfo get_UGCMatchMakingInfo() { }

	// RVA: 0x4A7490C Offset: 0x4A7490C VA: 0x4A7490C
	public int get_NewTagId() { }

	// RVA: 0x4A74A64 Offset: 0x4A74A64 VA: 0x4A74A64
	public long get_NewTagTime() { }

	// RVA: 0x4A74BB8 Offset: 0x4A74BB8 VA: 0x4A74BB8
	public void UpdateUGCRandomMatchMakingInfo(List<string> CodePool, uint GroupMode, bool isTeamContest, uint[] teamCounts) { }

	// RVA: 0x4A74CEC Offset: 0x4A74CEC VA: 0x4A74CEC
	public void UpdateUGCCertainMapMatchMakingInfo(SceneEditSlotInfo slotInfo, bool force = false, bool showTips = true) { }

	// RVA: 0x4A74F8C Offset: 0x4A74F8C VA: 0x4A74F8C
	public void SetPendingPGCMapMatchMakingInfo(uint gameMode) { }

	// RVA: 0x4A74FEC Offset: 0x4A74FEC VA: 0x4A74FEC
	public void UpdatePendingPGCMapMatchMakingInfo(UIModelMapOpeningInfo.PGCMapInfo pgcMapInfo) { }

	[CompilerGenerated]
	// RVA: 0x4A75294 Offset: 0x4A75294 VA: 0x4A75294
	public void set_NeedRefreshSelectMapData(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A7529C Offset: 0x4A7529C VA: 0x4A7529C
	public bool get_NeedRefreshSelectMapData() { }

	[CompilerGenerated]
	// RVA: 0x4A752A4 Offset: 0x4A752A4 VA: 0x4A752A4
	public void set_IsRequestPending(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A752AC Offset: 0x4A752AC VA: 0x4A752AC
	public bool get_IsRequestPending() { }

	// RVA: 0x4A752B4 Offset: 0x4A752B4 VA: 0x4A752B4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A75314 Offset: 0x4A75314 VA: 0x4A75314 Slot: 4
	public override void Init() { }

	// RVA: 0x4A753D8 Offset: 0x4A753D8 VA: 0x4A753D8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A75910 Offset: 0x4A75910 VA: 0x4A75910
	private void ClearInvaildPlayerPrefersKey() { }

	// RVA: 0x4A75CC4 Offset: 0x4A75CC4 VA: 0x4A75CC4 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4A75E50 Offset: 0x4A75E50 VA: 0x4A75E50 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4A76054 Offset: 0x4A76054 VA: 0x4A76054
	public List<MapOpeningInfo> GetPeriodicRankMapAvailableMapList() { }

	// RVA: 0x4A76134 Offset: 0x4A76134 VA: 0x4A76134
	public void RequestMapOpeningInfo() { }

	// RVA: 0x4A763A0 Offset: 0x4A763A0 VA: 0x4A763A0
	public void UpdateMapOpeningInfo(GameOpeningInfoRes data) { }

	// RVA: 0x4A7B2AC Offset: 0x4A7B2AC VA: 0x4A7B2AC
	public bool CheckGameModeAndMatchModeCanShowVisitor(uint gameMode, uint matchMode) { }

	// RVA: 0x4A7B414 Offset: 0x4A7B414 VA: 0x4A7B414
	public bool CheckGameModeAndMatchModeCanReward(uint gameMode, uint matchMode) { }

	// RVA: 0x4A7B634 Offset: 0x4A7B634 VA: 0x4A7B634
	public bool CheckGameModeAndMatchModeCanBeSpectate(uint gameMode, uint matchMode) { }

	// RVA: 0x4A79A9C Offset: 0x4A79A9C VA: 0x4A79A9C
	public bool IsNewModeBubbleMap(MapOpeningInfo info) { }

	[IDTag(0)]
	// RVA: 0x4A7B824 Offset: 0x4A7B824 VA: 0x4A7B824
	public int SortPerioidicMap(MapOpeningInfo a, MapOpeningInfo b) { }

	[IDTag(1)]
	// RVA: 0x4A7B8C8 Offset: 0x4A7B8C8 VA: 0x4A7B8C8
	public int SortPerioidicMap(MapModeData a, MapModeData b) { }

	// RVA: 0x4A7A31C Offset: 0x4A7A31C VA: 0x4A7A31C
	private RankingLevelLimitDesc GetLevelLimitDesc(NDBAPALGBFN tarGameMode, JAOINJHFCPM tarMatchMode) { }

	// RVA: 0x4A7C20C Offset: 0x4A7C20C VA: 0x4A7C20C
	public UIModelMapOpeningInfo.GameModeSortData GetCurNewModeSortDataBySortId(uint sortId) { }

	// RVA: 0x4A7C308 Offset: 0x4A7C308 VA: 0x4A7C308
	public uint GetCurNewModeBubbleId(ref uint curNewModeSortId) { }

	// RVA: 0x4A7C7C4 Offset: 0x4A7C7C4 VA: 0x4A7C7C4
	public uint GetModeLimitLevel(NDBAPALGBFN tarGameMode, uint mapId) { }

	// RVA: 0x4A79E74 Offset: 0x4A79E74 VA: 0x4A79E74
	private bool IsIgnoreUID(MapOpeningInfo openInfo) { }

	// RVA: 0x4A7A4E8 Offset: 0x4A7A4E8 VA: 0x4A7A4E8
	private void ResetLevelEntranceUnlockData() { }

	// RVA: 0x4A7C9D4 Offset: 0x4A7C9D4 VA: 0x4A7C9D4
	public int GetMatchGuestUnlockLevel(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x4A7CA5C Offset: 0x4A7CA5C VA: 0x4A7CA5C
	public int GetMatchNormalUnlockLevel(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x4A7CAE4 Offset: 0x4A7CAE4 VA: 0x4A7CAE4
	public bool IsGuest() { }

	// RVA: 0x4A7CB8C Offset: 0x4A7CB8C VA: 0x4A7CB8C
	public bool CheckLevelSatisfy(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode, bool showTips = false, bool rankingModeCheckLevel = false) { }

	// RVA: 0x4A7D0D4 Offset: 0x4A7D0D4 VA: 0x4A7D0D4
	public bool CheckCurGroupModePlayerLimits() { }

	// RVA: 0x4A7DC08 Offset: 0x4A7DC08 VA: 0x4A7DC08
	public bool CheckMapModes(List<MapModeData> maps, bool showTips = true, bool showExtraTips = true) { }

	// RVA: 0x4A7DDD8 Offset: 0x4A7DDD8 VA: 0x4A7DDD8
	public bool CheckMapMode(MapModeData mapData, bool showTips = true, bool showExtraTips = true) { }

	// RVA: 0x4A7FBC4 Offset: 0x4A7FBC4 VA: 0x4A7FBC4
	public int GetGuestRegisterNeedTime(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x4A7FC4C Offset: 0x4A7FC4C VA: 0x4A7FC4C
	public int GetNormalRegisterNeedTime(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x4A7EEC0 Offset: 0x4A7EEC0 VA: 0x4A7EEC0
	public bool CheckRegisterTimeSatisfy(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode, bool showTips) { }

	// RVA: 0x4A79F24 Offset: 0x4A79F24 VA: 0x4A79F24
	private void SaveModeOfRandomMap(MapOpeningInfo mapOpening) { }

	// RVA: 0x4A7FCD4 Offset: 0x4A7FCD4 VA: 0x4A7FCD4
	public bool NeedPickMoreMaps(uint gameMode, uint matchMode) { }

	// RVA: 0x4A7B0B4 Offset: 0x4A7B0B4 VA: 0x4A7B0B4
	public void SetMapsPickedMore(uint gameMode, uint matchMode, List<MapModeData> modes, bool notify = true, bool needUpdateRankLimitMapData = true) { }

	// RVA: 0x4A7AC7C Offset: 0x4A7AC7C VA: 0x4A7AC7C
	public List<MapModeData> GetMapsPickedMore(uint gameMode, uint matchMode) { }

	// RVA: 0x4A7AD78 Offset: 0x4A7AD78 VA: 0x4A7AD78
	public List<MapModeData> GetDefaultMapsPickedMore(uint gameMode, uint matchMode) { }

	// RVA: 0x4A80080 Offset: 0x4A80080 VA: 0x4A80080
	private bool IsPresetRoomMode(MapModeData map) { }

	// RVA: 0x4A80104 Offset: 0x4A80104 VA: 0x4A80104
	public bool TryRestoreDownloadedDefaultMap(MapModeData previewMap) { }

	// RVA: 0x4A814F8 Offset: 0x4A814F8 VA: 0x4A814F8
	public void RefreshDownloadMapsPickedMore(uint gameMode, uint matchMode, bool notify = false) { }

	// RVA: 0x4A81C30 Offset: 0x4A81C30 VA: 0x4A81C30
	public uint[] GetRandomMapIds(uint gameMode, uint matchMode, bool ingoreNotInOpenTimeMap = false) { }

	// RVA: 0x4A7C4B8 Offset: 0x4A7C4B8 VA: 0x4A7C4B8
	public bool IsInMapOpeingPeriod(MapOpeningInfo mapInfo) { }

	// RVA: 0x4A7C5E8 Offset: 0x4A7C5E8 VA: 0x4A7C5E8
	public bool IsModeOpening(uint sortId) { }

	// RVA: 0x4A7F420 Offset: 0x4A7F420 VA: 0x4A7F420
	public bool IsDescOpening(uint game_mode, uint match_mode) { }

	[IDTag(2)]
	// RVA: 0x4A7F5BC Offset: 0x4A7F5BC VA: 0x4A7F5BC
	public bool IsMapOpening(uint map_id, uint game_mode, uint match_mode, List<int> diff) { }

	[IDTag(0)]
	// RVA: 0x4A82478 Offset: 0x4A82478 VA: 0x4A82478
	public bool IsMapOpening(uint map_id, uint game_mode, uint match_mode, out bool isPreClose) { }

	[IDTag(1)]
	// RVA: 0x4A82700 Offset: 0x4A82700 VA: 0x4A82700
	public bool IsMapOpening(uint map_id, uint game_mode, uint match_mode, out bool isPreClose, int difficulty) { }

	// RVA: 0x4A829F4 Offset: 0x4A829F4 VA: 0x4A829F4
	public bool IsGameModeOpening(uint game_mode) { }

	// RVA: 0x4A72CA0 Offset: 0x4A72CA0 VA: 0x4A72CA0
	public MapOpeningInfo GetOpeningMapByGameMode(uint gameMode) { }

	// RVA: 0x4A82C20 Offset: 0x4A82C20 VA: 0x4A82C20
	public List<MapModeData> GetMapModeListByGameModeAndMatchMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4A8343C Offset: 0x4A8343C VA: 0x4A8343C
	public List<MapModeData> GetOpenMapModeListByGameModeAndMatchMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4A83C68 Offset: 0x4A83C68 VA: 0x4A83C68
	public List<MapModeData> GetMapModeListByMatchMode(uint matchMode) { }

	// RVA: 0x4A83F78 Offset: 0x4A83F78 VA: 0x4A83F78
	public List<MapModeData> GetPveMapModeList() { }

	// RVA: 0x4A71B84 Offset: 0x4A71B84 VA: 0x4A71B84
	public bool CheckIntraTeamDuel(uint map_id, uint game_mode, uint match_mode) { }

	// RVA: 0x4A7D6E0 Offset: 0x4A7D6E0 VA: 0x4A7D6E0
	public uint[] GetPlayersLimits(uint map_id, uint game_mode, uint match_mode, int difficulty = -1) { }

	// RVA: 0x4A84328 Offset: 0x4A84328 VA: 0x4A84328
	public bool MapCanSolo(MapModeData map) { }

	[IDTag(0)]
	// RVA: 0x4A84410 Offset: 0x4A84410 VA: 0x4A84410
	public uint GetMaxPlayerLimit(uint game_mode, uint match_mode) { }

	[IDTag(1)]
	// RVA: 0x4A84680 Offset: 0x4A84680 VA: 0x4A84680
	public uint GetMaxPlayerLimit(uint map_id, uint game_mode, uint match_mode) { }

	// RVA: 0x4A847BC Offset: 0x4A847BC VA: 0x4A847BC
	public MHDHIJFMCHE GetSelectedGameModeMaxGroupMode() { }

	// RVA: 0x4A82290 Offset: 0x4A82290 VA: 0x4A82290
	public bool CheckMapIsOpening(MapOpeningInfo info) { }

	// RVA: 0x4A849AC Offset: 0x4A849AC VA: 0x4A849AC
	public bool CheckMapIsOpeningInToday(MapOpeningInfo info) { }

	// RVA: 0x4A84B18 Offset: 0x4A84B18 VA: 0x4A84B18
	public int GetNextMapOpenTime(MapOpeningInfo info) { }

	// RVA: 0x4A84E18 Offset: 0x4A84E18 VA: 0x4A84E18
	public string GetMatchModeString(uint matchMode) { }

	// RVA: 0x4A85078 Offset: 0x4A85078 VA: 0x4A85078
	public string GetGameModeString(uint gMode) { }

	// RVA: 0x4A850DC Offset: 0x4A850DC VA: 0x4A850DC
	public string GetGameModeStringLobbyOnly(uint gMode) { }

	// RVA: 0x4A8522C Offset: 0x4A8522C VA: 0x4A8522C
	public string GetMapModeString(uint mapMode, uint matchMode = 0) { }

	// RVA: 0x4A852A8 Offset: 0x4A852A8 VA: 0x4A852A8
	public void SetDefaultMap() { }

	// RVA: 0x4A8537C Offset: 0x4A8537C VA: 0x4A8537C
	public void SetDefaultMapWithPlayLastPlay() { }

	// RVA: 0x4A856FC Offset: 0x4A856FC VA: 0x4A856FC
	private MapModeData GetDefaultMapFilterBySwitchContent(SwitchDesc desc, uint num, uint matchmode) { }

	// RVA: 0x4A858DC Offset: 0x4A858DC VA: 0x4A858DC
	public void UpdateMapAfterGameopenInfoUpdate() { }

	// RVA: 0x4A85840 Offset: 0x4A85840 VA: 0x4A85840
	private MapModeData GetDefaultMapFilterByMatchMode(uint matchmode) { }

	// RVA: 0x4A86A90 Offset: 0x4A86A90 VA: 0x4A86A90
	public MapModeData GetBrDefaultMap() { }

	// RVA: 0x4A85E00 Offset: 0x4A85E00 VA: 0x4A85E00
	public MapModeData GetBrDefaultMapWithGroup(ref bool needChangeGroupMode) { }

	// RVA: 0x4A87088 Offset: 0x4A87088 VA: 0x4A87088
	public MapModeData GetCsPeakDefaultMap() { }

	// RVA: 0x4A87264 Offset: 0x4A87264 VA: 0x4A87264
	public bool IsCoveredRankGuideAvailable() { }

	// RVA: 0x4A86D8C Offset: 0x4A86D8C VA: 0x4A86D8C
	public MapModeData GetCsDefaultMap() { }

	// RVA: 0x4A87400 Offset: 0x4A87400 VA: 0x4A87400
	public MapModeData GetCsCasualDefaultMap() { }

	// RVA: 0x4A8621C Offset: 0x4A8621C VA: 0x4A8621C
	public MapModeData GetCsDefaultMapWithGroup(ref bool needChangeGroupMode) { }

	// RVA: 0x4A875A0 Offset: 0x4A875A0 VA: 0x4A875A0
	public MapModeData GetOtherDefaultMap() { }

	// RVA: 0x4A86638 Offset: 0x4A86638 VA: 0x4A86638
	public MapModeData GetOtherDefaultMapWithGroup(ref bool needChangeGroupMode) { }

	// RVA: 0x4A70F94 Offset: 0x4A70F94 VA: 0x4A70F94
	public MapModeData GetDefaultMap() { }

	// RVA: 0x4A87918 Offset: 0x4A87918 VA: 0x4A87918
	public void UpdateSelectedMapData(uint matchMode, uint gameMode, uint mapMode, uint difficty, List<uint> mapids, bool changeMapForRankLimit = true) { }

	// RVA: 0x4A88628 Offset: 0x4A88628 VA: 0x4A88628
	public uint FixLevelVisualStyle(uint matchMode, uint gameMode, uint mapMode, uint originStyle) { }

	// RVA: 0x4A888B8 Offset: 0x4A888B8 VA: 0x4A888B8
	public uint QueryLevelVisualStyle(uint matchMode, uint gameMode, uint mapMode, uint originStyle) { }

	// RVA: 0x4A7A180 Offset: 0x4A7A180 VA: 0x4A7A180
	private void UpdateLevelVisualStyle() { }

	// RVA: 0x4A88C9C Offset: 0x4A88C9C VA: 0x4A88C9C
	public void UpdateInGameLevelVisualStyle() { }

	// RVA: 0x4A7FA5C Offset: 0x4A7FA5C VA: 0x4A7FA5C
	public MapOpeningInfo GetOpeningInfo(MapModeData data) { }

	// RVA: 0x4A881B0 Offset: 0x4A881B0 VA: 0x4A881B0
	public MapOpeningInfo GetChampionshipMapByType(uint championshipType) { }

	// RVA: 0x4A89234 Offset: 0x4A89234 VA: 0x4A89234
	public MapOpeningInfo GetCupMatchMapByType(int key) { }

	// RVA: 0x4A7F374 Offset: 0x4A7F374 VA: 0x4A7F374
	public bool IsClanWarMode(uint match_mode, uint game_mode) { }

	// RVA: 0x4A896B4 Offset: 0x4A896B4 VA: 0x4A896B4
	public bool IsClanWarOrTournament(uint match_mode, uint game_mode) { }

	// RVA: 0x4A7F558 Offset: 0x4A7F558 VA: 0x4A7F558
	public bool IsClanWarChampionshipMode(uint matchMode) { }

	// RVA: 0x4A79B18 Offset: 0x4A79B18 VA: 0x4A79B18
	public bool IsChampionshipMode(uint match_mode) { }

	// RVA: 0x4A79BE0 Offset: 0x4A79BE0 VA: 0x4A79BE0
	public bool IsPeriodicMode(uint match_mode) { }

	// RVA: 0x4A79B7C Offset: 0x4A79B7C VA: 0x4A79B7C
	public bool IsCupMatchMode(uint match_mode) { }

	// RVA: 0x4A79C44 Offset: 0x4A79C44 VA: 0x4A79C44
	public bool IsTrainingMode(MapOpeningInfo map_info) { }

	// RVA: 0x4A79CD4 Offset: 0x4A79CD4 VA: 0x4A79CD4
	public bool IsSocialMode(MapOpeningInfo map_info) { }

	// RVA: 0x4A79D64 Offset: 0x4A79D64 VA: 0x4A79D64
	public bool IsLobbySocialAreaMode(MapOpeningInfo map_info) { }

	// RVA: 0x4A79DF4 Offset: 0x4A79DF4 VA: 0x4A79DF4
	public bool IsHippoCrisisMode(uint matchMode, uint gameMode) { }

	// RVA: 0x4A897E8 Offset: 0x4A897E8 VA: 0x4A897E8
	public static bool IsRankingMatchMode(uint match_mode) { }

	// RVA: 0x4A89850 Offset: 0x4A89850 VA: 0x4A89850
	public static int MapComparison(MapModeData a, MapModeData b) { }

	[IDTag(0)]
	// RVA: 0x4A886E8 Offset: 0x4A886E8 VA: 0x4A886E8
	public MapModeData GetMapModeData(uint matchMode, uint gameMode, uint mapMode) { }

	[IDTag(1)]
	// RVA: 0x4A89AEC Offset: 0x4A89AEC VA: 0x4A89AEC
	public MapModeData GetMapModeData(uint matchMode, uint gameMode, uint mapMode, int difficulty) { }

	// RVA: 0x4A89D1C Offset: 0x4A89D1C VA: 0x4A89D1C
	public List<WorkshopUGCOpeningInfoDesc> get_WorkshopUGCOpeningInfoDesc() { }

	// RVA: 0x4A8A0F4 Offset: 0x4A8A0F4 VA: 0x4A8A0F4
	public List<WorkshopCraftlandRecommendationInfo> get_WorkshopSelectionPageInfo() { }

	// RVA: 0x4A8A4FC Offset: 0x4A8A4FC VA: 0x4A8A4FC
	public Dictionary<string, WorkshopBasicInfoWithExtra> get_UGCAlgorithmDict() { }

	[IDTag(1)]
	// RVA: 0x4A8A888 Offset: 0x4A8A888 VA: 0x4A8A888
	public WorkshopUGCOpeningInfoDesc GetWorkshopUGCOpeningInfoDesc(MapModeData data) { }

	// RVA: 0x4A8AA78 Offset: 0x4A8AA78 VA: 0x4A8AA78
	public string GetMultipleMapName(string code) { }

	// RVA: 0x4A89DC4 Offset: 0x4A89DC4 VA: 0x4A89DC4
	public void RequestUGCMapOpeningInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A8A19C Offset: 0x4A8A19C VA: 0x4A8A19C
	public void RequestWorkshopSelectionPageInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A8A568 Offset: 0x4A8A568 VA: 0x4A8A568
	public void RequestUGCAlgorithmInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A8AB7C Offset: 0x4A8AB7C VA: 0x4A8AB7C
	public bool IsMapDataAvailable() { }

	// RVA: 0x4A8AC1C Offset: 0x4A8AC1C VA: 0x4A8AC1C
	public string GetGameModeName(MapModeData data, bool inGameModeMain = false) { }

	// RVA: 0x4A8ACFC Offset: 0x4A8ACFC VA: 0x4A8ACFC
	public bool IsUGCOptionalMapConfigId(uint configId) { }

	// RVA: 0x4A8AE04 Offset: 0x4A8AE04 VA: 0x4A8AE04
	public bool IsSocialAreaMapConfigId(uint configId) { }

	// RVA: 0x4A8AF2C Offset: 0x4A8AF2C VA: 0x4A8AF2C
	public bool IsUGCEnabled(uint mapId, uint gameMode) { }

	// RVA: 0x4A8AFB4 Offset: 0x4A8AFB4 VA: 0x4A8AFB4
	public string GetUGCShareCode(uint gameMode) { }

	// RVA: 0x4A74794 Offset: 0x4A74794 VA: 0x4A74794
	public string GetUGCMapUrl(uint gameMode) { }

	// RVA: 0x4A8B074 Offset: 0x4A8B074 VA: 0x4A8B074
	public void SetUGCMapUrl(uint gameMode, string newUrl) { }

	// RVA: 0x4A8B124 Offset: 0x4A8B124 VA: 0x4A8B124
	public void TryReportUGCSocialUrlToBackendWhenInTeam() { }

	// RVA: 0x4A758B0 Offset: 0x4A758B0 VA: 0x4A758B0
	public void ClearLastReportedUGCSocialUrl() { }

	[IDTag(0)]
	// RVA: 0x4A7BA2C Offset: 0x4A7BA2C VA: 0x4A7BA2C
	public List<ResourceID> NeedDownloadMapRes(uint mapConfigID, bool includeMode = false, bool includeModeRes = true) { }

	[IDTag(1)]
	// RVA: 0x4A8B2D4 Offset: 0x4A8B2D4 VA: 0x4A8B2D4
	public bool CheckMapNeedDownloadFinished(uint map_mode, uint game_mode) { }

	[IDTag(0)]
	// RVA: 0x4A81A24 Offset: 0x4A81A24 VA: 0x4A81A24
	public bool CheckMapNeedDownloadFinished(uint mapConfigID) { }

	// RVA: 0x4A8B35C Offset: 0x4A8B35C VA: 0x4A8B35C
	public bool MapIsForceMatch(MapModeData data) { }

	[IDTag(1)]
	// RVA: 0x4A8B6F0 Offset: 0x4A8B6F0 VA: 0x4A8B6F0
	public List<ResourceID> NeedDownloadMapRes(uint map_mode, uint game_mode, bool includeMode = false, bool includeModeRes = true) { }

	// RVA: 0x4A8B79C Offset: 0x4A8B79C VA: 0x4A8B79C
	public uint[] GetAvailableMapIdArray() { }

	// RVA: 0x4A80648 Offset: 0x4A80648 VA: 0x4A80648
	public void RefreshAvailableMapIdArray() { }

	// RVA: 0x4A8B83C Offset: 0x4A8B83C VA: 0x4A8B83C
	public void RefreshUnAvailableMode() { }

	// RVA: 0x4A8BFD0 Offset: 0x4A8BFD0 VA: 0x4A8BFD0
	public uint[] GetUnAvailableModeIDArray() { }

	// RVA: 0x4A87860 Offset: 0x4A87860 VA: 0x4A87860
	public bool IsMapAvailable(uint mapID) { }

	// RVA: 0x4A8C070 Offset: 0x4A8C070 VA: 0x4A8C070
	public bool IsModeAvailable(uint modeID) { }

	[IDTag(0)]
	// RVA: 0x4A8A908 Offset: 0x4A8A908 VA: 0x4A8A908
	public WorkshopUGCOpeningInfoDesc GetWorkshopUGCOpeningInfoDesc(List<int> difficultys) { }

	// RVA: 0x4A8C130 Offset: 0x4A8C130 VA: 0x4A8C130
	public List<string> GetMultiMapsWorkshopCodes(WorkshopUGCOpeningInfoDesc infoDesc) { }

	// RVA: 0x4A8C6C8 Offset: 0x4A8C6C8 VA: 0x4A8C6C8
	public void SetMultipleMapCodes(WorkshopUGCOpeningInfoDesc desc, List<string> codes) { }

	// RVA: 0x4A8C918 Offset: 0x4A8C918 VA: 0x4A8C918
	public EUGCMatchMode GetUGCMapMatchMode(MapModeData mapModeData) { }

	// RVA: 0x4A8CBC4 Offset: 0x4A8CBC4 VA: 0x4A8CBC4
	public int GetUGCMapUniqueID(MapModeData data) { }

	[IDTag(1)]
	// RVA: 0x4A8CCC4 Offset: 0x4A8CCC4 VA: 0x4A8CCC4
	public bool IsUGCMapAvailable(bool request = false, Action notReadyCallback, MapModeData mapModeData) { }

	[IDTag(0)]
	// RVA: 0x4A73320 Offset: 0x4A73320 VA: 0x4A73320
	public bool IsUGCMapAvailable(bool request, Action notReadyCallback, EUGCMatchMode matchMode, bool isCustomTag = false, MapModeData mapModeData) { }

	// RVA: 0x4A8CE6C Offset: 0x4A8CE6C VA: 0x4A8CE6C
	public bool IsNewPGCMapAvailable(MapModeData mapModeData, out UIModelMapOpeningInfo.PGCMapInfo pgcMapInfo) { }

	// RVA: 0x4A8D0B8 Offset: 0x4A8D0B8 VA: 0x4A8D0B8
	private void RequestPGCMapInfo(List<UIModelMapOpeningInfo.PGCMapInfos> mapInfosList, bool requestSlotInfo = false) { }

	// RVA: 0x4A8D560 Offset: 0x4A8D560 VA: 0x4A8D560
	private static void AppendBindingExportUrls(ref HashSet<string> urls, SceneEditSlotInfo slot) { }

	// RVA: 0x4A8D7AC Offset: 0x4A8D7AC VA: 0x4A8D7AC
	private void RequestPGCGameData(UIModelMapOpeningInfo.PGCMapInfos pgcMapInfos, HashSet<string> urls) { }

	// RVA: 0x4A8D948 Offset: 0x4A8D948 VA: 0x4A8D948
	private void NotifyPGCMapResourcesReady(UIModelMapOpeningInfo.PGCMapInfos pgcMapInfos) { }

	// RVA: 0x4A8CFDC Offset: 0x4A8CFDC VA: 0x4A8CFDC
	public UIModelMapOpeningInfo.PGCMapInfo GetMainPGCMapInfo(uint gameMode) { }

	// RVA: 0x4A8DBA4 Offset: 0x4A8DBA4 VA: 0x4A8DBA4
	public UIModelMapOpeningInfo.PGCMapInfos GetPGCMapInfos(uint gameMode) { }

	// RVA: 0x4A8DC68 Offset: 0x4A8DC68 VA: 0x4A8DC68
	public void ClearPGCMapResInfo() { }

	// RVA: 0x4A8DFC4 Offset: 0x4A8DFC4 VA: 0x4A8DFC4
	public void ReloadPGCMapResInfo() { }

	// RVA: 0x4A8E2A0 Offset: 0x4A8E2A0 VA: 0x4A8E2A0
	public void ReRequestFailedPGCMapInfo() { }

	// RVA: 0x4A7A5DC Offset: 0x4A7A5DC VA: 0x4A7A5DC
	private void InitPGCMapInfos() { }

	// RVA: 0x4A8E4A4 Offset: 0x4A8E4A4 VA: 0x4A8E4A4
	public void RequestUpdatePGCMapInfo(uint gameMode, bool requestSlotInfo = false) { }

	// RVA: 0x4A8E7A4 Offset: 0x4A8E7A4 VA: 0x4A8E7A4
	public void MarkPGCMapNeedsToUpdate(uint gameMode) { }

	// RVA: 0x4A8E80C Offset: 0x4A8E80C VA: 0x4A8E80C
	public void ClearCSSpecialMatchProtectCostTimesDic() { }

	// RVA: 0x4A8E8A0 Offset: 0x4A8E8A0 VA: 0x4A8E8A0
	public bool IsCSSpecialModeDisplayNoInteract(uint specialModeEventID) { }

	// RVA: 0x4A8EB6C Offset: 0x4A8EB6C VA: 0x4A8EB6C
	public void SetCSSpecialMatchChoose(uint special_mode_event_id, bool target) { }

	// RVA: 0x4A8EE98 Offset: 0x4A8EE98 VA: 0x4A8EE98
	public bool GetCSSpecialMatchChoose(uint special_mode_event_id) { }

	// RVA: 0x4A8EF74 Offset: 0x4A8EF74 VA: 0x4A8EF74
	public void RequestPlayerSpecialModeInfo() { }

	// RVA: 0x4A8F470 Offset: 0x4A8F470 VA: 0x4A8F470
	public SpecialModeOpeningInfoDesc GetVaildCSSpecialMatchInfo() { }

	// RVA: 0x4A8F794 Offset: 0x4A8F794 VA: 0x4A8F794
	public bool TryGetCSSpecialModeOpeningInfoWithEventID(uint eventID, out SpecialModeOpeningInfoDesc specialModeOpeningInfo) { }

	// RVA: 0x4A8F868 Offset: 0x4A8F868 VA: 0x4A8F868
	public bool TryGetCSSpecialMatchCoverCDN(uint eventID, out string link) { }

	// RVA: 0x4A8F990 Offset: 0x4A8F990 VA: 0x4A8F990
	public SpecialModeOpeningInfoDesc GetValidSpecialMatchInfo(uint gameMode, uint matchMode) { }

	// RVA: 0x4A8FD00 Offset: 0x4A8FD00 VA: 0x4A8FD00
	public ResourceID GetSpecialPlayDropdownRes_CS_Rank() { }

	// RVA: 0x4A90164 Offset: 0x4A90164 VA: 0x4A90164
	public bool IsShowProtectPointsCarousel_CSrank() { }

	// RVA: 0x4A791D0 Offset: 0x4A791D0 VA: 0x4A791D0
	private void PrepareAllCSSpecialModeContainers() { }

	// RVA: 0x4A75BA0 Offset: 0x4A75BA0 VA: 0x4A75BA0
	private void CleanAllCSSpecialModeContainers() { }

	// RVA: 0x4A793B8 Offset: 0x4A793B8 VA: 0x4A793B8
	private void InitCSSpecialModeSelectState(SpecialModeOpeningInfoDesc desc) { }

	// RVA: 0x4A8E90C Offset: 0x4A8E90C VA: 0x4A8E90C
	private bool IsCSSpecialModeDisplayNoInteractInternal(uint specialModeEventID) { }

	// RVA: 0x4A90030 Offset: 0x4A90030 VA: 0x4A90030
	private bool GetCurrentCSSpecialStyleConfigData(out GameplayAffixEventStyleConfigData configData) { }

	// RVA: 0x4A7994C Offset: 0x4A7994C VA: 0x4A7994C
	public void ProcesccRankLimitMapData(List<MMCertainMapDesc> dataList) { }

	// RVA: 0x4A90260 Offset: 0x4A90260 VA: 0x4A90260
	public bool CheckIsLimitByCertainMapData(uint gameMode, uint matchMode, out MMCertainMapDesc certainLimitMapData) { }

	// RVA: 0x4A90948 Offset: 0x4A90948 VA: 0x4A90948
	public uint GetMapUnlimitRank(uint gameMode, uint matchMode, uint mapID) { }

	// RVA: 0x4A7FED4 Offset: 0x4A7FED4 VA: 0x4A7FED4
	public bool UpdateRankLimitMapData(uint gameMode, uint matchMode, List<MapModeData> modes) { }

	// RVA: 0x4A796F8 Offset: 0x4A796F8 VA: 0x4A796F8
	public void ProcessCSRankSpecialMatchOpeningRankMapping(bool needNotifyDataChanged = true) { }

	// RVA: 0x4A90CA8 Offset: 0x4A90CA8 VA: 0x4A90CA8
	public uint GetCurrentCSRankSpecialMatchIdSelect() { }

	// RVA: 0x4A90D20 Offset: 0x4A90D20 VA: 0x4A90D20
	public uint GetCSSpecialMatchProtectTimes(uint event_id) { }

	[IDTag(1)]
	// RVA: 0x4A90E00 Offset: 0x4A90E00 VA: 0x4A90E00
	public UGCSimpleDownloadTask NeedDownloadUGCMapRes(bool request = false, MapModeData mapModeData) { }

	[IDTag(0)]
	// RVA: 0x4A90E90 Offset: 0x4A90E90 VA: 0x4A90E90
	public UGCSimpleDownloadTask NeedDownloadUGCMapRes(bool request, EUGCMatchMode matchMode = 0, bool isCustomTag = false, MapModeData mapModeData) { }

	[IDTag(2)]
	// RVA: 0x4A92068 Offset: 0x4A92068 VA: 0x4A92068
	public void TryDownloadMapRes(MapModeData modeMapData) { }

	// RVA: 0x4A8CD60 Offset: 0x4A8CD60 VA: 0x4A8CD60
	public bool IsTagMatchNeedForceDownload() { }

	// RVA: 0x4A933CC Offset: 0x4A933CC VA: 0x4A933CC Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4A936E4 Offset: 0x4A936E4 VA: 0x4A936E4
	public bool IsSocialAreaOptionalResTag(uint tag) { }

	// RVA: 0x4A75D4C Offset: 0x4A75D4C VA: 0x4A75D4C
	private void CheckUGCNecessaryResourceDownloaded() { }

	// RVA: 0x4A93A2C Offset: 0x4A93A2C VA: 0x4A93A2C Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4A93AB8 Offset: 0x4A93AB8 VA: 0x4A93AB8
	public bool IsClassicMode(MapModeData data) { }

	// RVA: 0x4A93B48 Offset: 0x4A93B48 VA: 0x4A93B48
	public List<QuitControlDesc> get_QuitControlDescList() { }

	// RVA: 0x4A93BA0 Offset: 0x4A93BA0 VA: 0x4A93BA0
	public void set_QuitControlDescList(List<QuitControlDesc> value) { }

	// RVA: 0x4A93C08 Offset: 0x4A93C08 VA: 0x4A93C08
	public void SetMapDelayExitDesc(CSQuitControlDescRes desc) { }

	// RVA: 0x4A93D08 Offset: 0x4A93D08 VA: 0x4A93D08
	public void SetMapRP(RankingMatchParam data) { }

	// RVA: 0x4A891DC Offset: 0x4A891DC VA: 0x4A891DC
	public long GetRegionServerTimeOffset() { }

	// RVA: 0x4A93D68 Offset: 0x4A93D68 VA: 0x4A93D68
	public bool DownloadMapModesIfNeed(List<MapModeData> maps) { }

	// RVA: 0x4A93F14 Offset: 0x4A93F14 VA: 0x4A93F14
	public bool DownloadMapModeIfNeed(MapModeData mapModeData) { }

	// RVA: 0x4A92B84 Offset: 0x4A92B84 VA: 0x4A92B84
	public void TryDownloadUGCMapRes(UGCSimpleDownloadTask resDownloadTask, bool auto = false) { }

	// RVA: 0x4A92F84 Offset: 0x4A92F84 VA: 0x4A92F84
	public void TryDownloadPGCMapRes(UIModelMapOpeningInfo.PGCMapInfo pgcMapInfo) { }

	[IDTag(0)]
	// RVA: 0x4A947AC Offset: 0x4A947AC VA: 0x4A947AC
	public void TryDownloadMapRes(uint mapId, uint modeId, EBundleNotReadyBlockScene blockScene = 1) { }

	[IDTag(3)]
	// RVA: 0x4A94914 Offset: 0x4A94914 VA: 0x4A94914
	public void TryDownloadMapRes(uint mapConfigId, EBundleNotReadyBlockScene blockScene = 1) { }

	[IDTag(1)]
	// RVA: 0x4A94A14 Offset: 0x4A94A14 VA: 0x4A94A14
	public void TryDownloadMapRes(List<ResourceID> needDownloadRes, uint mapID, uint modeID, EBundleNotReadyBlockScene blockScene = 1) { }

	// RVA: 0x4A94AF8 Offset: 0x4A94AF8 VA: 0x4A94AF8
	public void RequestUGCHotTagInfo() { }

	// RVA: 0x4A94DBC Offset: 0x4A94DBC VA: 0x4A94DBC
	public bool IsSameMapData(MapModeData mapConfig1, MapModeData mapConfig2) { }

	// RVA: 0x4A714E8 Offset: 0x4A714E8 VA: 0x4A714E8
	public bool IsMapDifficultySame(MapModeData mapConfig1, MapModeData mapConfig2) { }

	// RVA: 0x4A94F08 Offset: 0x4A94F08 VA: 0x4A94F08
	public void CheckRandomUGCMap(WorkshopUGCOpeningInfoDesc desc) { }

	// RVA: 0x4A95394 Offset: 0x4A95394 VA: 0x4A95394
	private ulong EncodeMatchGameToUlong(uint matchMode, uint gameMode) { }

	// RVA: 0x4A9540C Offset: 0x4A9540C VA: 0x4A9540C
	public void ProcessGameCloseInfo(CSGameCloseInfoDescRes infos) { }

	// RVA: 0x4A95638 Offset: 0x4A95638 VA: 0x4A95638
	private uint GetMatchGamePreCloseTime(uint matchMode, uint gameMode, out bool needPreClose) { }

	// RVA: 0x4A8218C Offset: 0x4A8218C VA: 0x4A8218C
	public bool IsMatchGamePreClose(uint matchMode, uint gameMode) { }

	// RVA: 0x4A95758 Offset: 0x4A95758 VA: 0x4A95758
	public void PreCloseMapAutoReSelected() { }

	// RVA: 0x4A95AC4 Offset: 0x4A95AC4 VA: 0x4A95AC4
	public void RequestGameModeStatsOpeningInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A81BA4 Offset: 0x4A81BA4 VA: 0x4A81BA4
	private bool CanPick(MapModeData mapData) { }

	// RVA: 0x4A95D74 Offset: 0x4A95D74 VA: 0x4A95D74
	private bool MapIsInRankLImit(MapModeData mapData) { }

	// RVA: 0x4A95E80 Offset: 0x4A95E80 VA: 0x4A95E80
	public List<MapModeData> GetCanPickMaps(List<MapModeData> maps) { }

	// RVA: 0x4A961F4 Offset: 0x4A961F4 VA: 0x4A961F4
	public string GetCraftLandGameModeCDN(string CDNType) { }

	// RVA: 0x4A96564 Offset: 0x4A96564 VA: 0x4A96564
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4A96ED4 Offset: 0x4A96ED4 VA: 0x4A96ED4
	private void <RequestUGCSocialAreaMapInfo>b__148_0(bool success, SceneEditSlotInfo slotInfo) { }

	[CompilerGenerated]
	// RVA: 0x4A96FA4 Offset: 0x4A96FA4 VA: 0x4A96FA4
	private bool <GetPeriodicRankMapAvailableMapList>b__194_0(MapOpeningInfo x) { }

	[CompilerGenerated]
	// RVA: 0x4A804F4 Offset: 0x4A804F4 VA: 0x4A804F4
	private bool <TryRestoreDownloadedDefaultMap>g__CanUseMap|227_0(MapModeData map) { }

	[CompilerGenerated]
	// RVA: 0x4A96FA8 Offset: 0x4A96FA8 VA: 0x4A96FA8
	private bool <TryRestoreDownloadedDefaultMap>b__227_1(MapModeData map) { }

	[CompilerGenerated]
	// RVA: 0x4A96FE8 Offset: 0x4A96FE8 VA: 0x4A96FE8
	private bool <GetBrDefaultMap>b__260_0(MapOpeningInfo info) { }

	[CompilerGenerated]
	// RVA: 0x4A9706C Offset: 0x4A9706C VA: 0x4A9706C
	private bool <GetCsPeakDefaultMap>b__262_0(MapOpeningInfo info) { }

	[CompilerGenerated]
	// RVA: 0x4A970F0 Offset: 0x4A970F0 VA: 0x4A970F0
	private bool <GetCsDefaultMap>b__264_0(MapOpeningInfo info) { }

	[CompilerGenerated]
	// RVA: 0x4A97174 Offset: 0x4A97174 VA: 0x4A97174
	private bool <GetCsCasualDefaultMap>b__265_0(MapOpeningInfo info) { }

	[CompilerGenerated]
	// RVA: 0x4A971F8 Offset: 0x4A971F8 VA: 0x4A971F8
	private bool <UpdateLevelVisualStyle>b__273_0(MapModeData a) { }

	[CompilerGenerated]
	// RVA: 0x4A97254 Offset: 0x4A97254 VA: 0x4A97254
	private void <RequestUGCMapOpeningInfo>b__309_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A97794 Offset: 0x4A97794 VA: 0x4A97794
	private void <RequestWorkshopSelectionPageInfo>b__310_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A978D4 Offset: 0x4A978D4 VA: 0x4A978D4
	private void <RequestUGCAlgorithmInfo>b__311_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A97B98 Offset: 0x4A97B98 VA: 0x4A97B98
	private void <RequestPlayerSpecialModeInfo>b__369_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A97E68 Offset: 0x4A97E68 VA: 0x4A97E68
	private void <RequestUGCHotTagInfo>b__411_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A980E0 Offset: 0x4A980E0 VA: 0x4A980E0
	private bool <PreCloseMapAutoReSelected>b__419_0(MapOpeningInfo x) { }

	[CompilerGenerated]
	// RVA: 0x4A98130 Offset: 0x4A98130 VA: 0x4A98130
	private void <RequestGameModeStatsOpeningInfo>b__420_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A98234 Offset: 0x4A98234 VA: 0x4A98234
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A9823C Offset: 0x4A9823C VA: 0x4A9823C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4A98244 Offset: 0x4A98244 VA: 0x4A98244
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4A9824C Offset: 0x4A9824C VA: 0x4A9824C
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GameModeSortData // TypeDefIndex: 26543
{

	// Fields
	public uint sort_id; // 0x10
	public List<MapModeData> mapmode_list; // 0x18

	// Methods

	// RVA: 0x4AD79E8 Offset: 0x4AD79E8 VA: 0x4AD79E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ModesPickMoreMaps // TypeDefIndex: 26544
{

	// Fields
	public uint GameMode; // 0x10
	public uint MatchMode; // 0x14

	// Methods

	// RVA: 0x4AD79F0 Offset: 0x4AD79F0 VA: 0x4AD79F0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x4AD7A58 Offset: 0x4AD7A58 VA: 0x4AD7A58 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x4AD7B54 Offset: 0x4AD7B54 VA: 0x4AD7B54
	public void .ctor() { }

	// RVA: 0x4AD7B5C Offset: 0x4AD7B5C VA: 0x4AD7B5C
	public int <>iFixBaseProxy_GetHashCode() { }

	// RVA: 0x4AD7B64 Offset: 0x4AD7B64 VA: 0x4AD7B64
	public bool <>iFixBaseProxy_Equals(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPGCMapInfoState // TypeDefIndex: 26545
{

	// Fields
	public int value__; // 0x0
	public const UIModelMapOpeningInfo.EPGCMapInfoState NotReady = 0;
	public const UIModelMapOpeningInfo.EPGCMapInfoState Ready = 1;
	public const UIModelMapOpeningInfo.EPGCMapInfoState Updating = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PGCMapInfos // TypeDefIndex: 26546
{

	// Fields
	public MapModeData MapMode; // 0x10
	public UIModelMapOpeningInfo.EPGCMapInfoState State; // 0x18
	public List<UIModelMapOpeningInfo.PGCMapInfo> MapInfos; // 0x20

	// Methods

	// RVA: 0x4AD7B6C Offset: 0x4AD7B6C VA: 0x4AD7B6C
	public void ClearMapInfos() { }

	// RVA: 0x4AD7DE8 Offset: 0x4AD7DE8 VA: 0x4AD7DE8
	public bool IsReady() { }

	// RVA: 0x4AD7FA0 Offset: 0x4AD7FA0 VA: 0x4AD7FA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PGCMapInfo // TypeDefIndex: 26547
{

	// Fields
	public SceneEditSlotInfo SlotInfo; // 0x10
	public string LastUrl; // 0x18
	public UIModelMapOpeningInfo.EPGCMapInfoState State; // 0x20
	public UGCResInfo ResInfo; // 0x28
	public UGCSimpleDownloadTask DownloadTask; // 0x30

	// Methods

	// RVA: 0x4AD7D78 Offset: 0x4AD7D78 VA: 0x4AD7D78
	public void ClearResInfo() { }

	// RVA: 0x4AD802C Offset: 0x4AD802C VA: 0x4AD802C
	public void ReloadResInfo() { }

	// RVA: 0x4AD8238 Offset: 0x4AD8238 VA: 0x4AD8238
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIUGCMapItemData // TypeDefIndex: 26548
{

	// Fields
	public WorkshopCraftlandRecommendationInfo mapItemData; // 0x10
	public int panelDepth; // 0x18

	// Methods

	// RVA: 0x4AD8240 Offset: 0x4AD8240 VA: 0x4AD8240
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26549
{

	// Fields
	public static readonly UIModelMapOpeningInfo.<>c <>9; // 0x0
	public static Comparison<MapOpeningInfo> <>9__196_0; // 0x8
	public static Comparison<UIModelMapOpeningInfo.GameModeSortData> <>9__196_1; // 0x10
	public static Func<uint, string> <>9__334_0; // 0x18
	public static Func<string, string, string> <>9__334_1; // 0x20
	public static Func<uint, string> <>9__335_0; // 0x28
	public static Func<string, string, string> <>9__335_1; // 0x30
	public static Predicate<WorkshopTagMatchDesc> <>9__345_0; // 0x38
	public static Predicate<WorkshopTagMatchDesc> <>9__389_0; // 0x40

	// Methods

	// RVA: 0x4AD8248 Offset: 0x4AD8248 VA: 0x4AD8248
	private static void .cctor() { }

	// RVA: 0x4AD82AC Offset: 0x4AD82AC VA: 0x4AD82AC
	public void .ctor() { }

	// RVA: 0x4AD82B4 Offset: 0x4AD82B4 VA: 0x4AD82B4
	internal int <UpdateMapOpeningInfo>b__196_0(MapOpeningInfo a, MapOpeningInfo b) { }

	// RVA: 0x4AD82E0 Offset: 0x4AD82E0 VA: 0x4AD82E0
	internal int <UpdateMapOpeningInfo>b__196_1(UIModelMapOpeningInfo.GameModeSortData a, UIModelMapOpeningInfo.GameModeSortData b) { }

	// RVA: 0x4AD830C Offset: 0x4AD830C VA: 0x4AD830C
	internal string <RefreshAvailableMapIdArray>b__334_0(uint i) { }

	// RVA: 0x4AD8380 Offset: 0x4AD8380 VA: 0x4AD8380
	internal string <RefreshAvailableMapIdArray>b__334_1(string s1, string s2) { }

	// RVA: 0x4AD83E0 Offset: 0x4AD83E0 VA: 0x4AD83E0
	internal string <RefreshUnAvailableMode>b__335_0(uint i) { }

	// RVA: 0x4AD8454 Offset: 0x4AD8454 VA: 0x4AD8454
	internal string <RefreshUnAvailableMode>b__335_1(string s1, string s2) { }

	// RVA: 0x4AD84B4 Offset: 0x4AD84B4 VA: 0x4AD84B4
	internal bool <IsUGCMapAvailable>b__345_0(WorkshopTagMatchDesc e) { }

	// RVA: 0x4AD84CC Offset: 0x4AD84CC VA: 0x4AD84CC
	internal bool <NeedDownloadUGCMapRes>b__389_0(WorkshopTagMatchDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass197_0 // TypeDefIndex: 26550
{

	// Fields
	public uint gameMode; // 0x10
	public uint matchMode; // 0x14

	// Methods

	// RVA: 0x4AD84E4 Offset: 0x4AD84E4 VA: 0x4AD84E4
	public void .ctor() { }

	// RVA: 0x4AD84EC Offset: 0x4AD84EC VA: 0x4AD84EC
	internal bool <CheckGameModeAndMatchModeCanShowVisitor>b__0(SpectateModeDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 26551
{

	// Fields
	public UIModelMapOpeningInfo <>4__this; // 0x10
	public uint curGroupModePlayerLimit; // 0x18

	// Methods

	// RVA: 0x4AD8528 Offset: 0x4AD8528 VA: 0x4AD8528
	public void .ctor() { }

	// RVA: 0x4AD8530 Offset: 0x4AD8530 VA: 0x4AD8530
	internal bool <GetBrDefaultMapWithGroup>b__0(MapOpeningInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass266_0 // TypeDefIndex: 26552
{

	// Fields
	public UIModelMapOpeningInfo <>4__this; // 0x10
	public uint curGroupPlayerMaxLimit; // 0x18

	// Methods

	// RVA: 0x4AD85E8 Offset: 0x4AD85E8 VA: 0x4AD85E8
	public void .ctor() { }

	// RVA: 0x4AD85F0 Offset: 0x4AD85F0 VA: 0x4AD85F0
	internal bool <GetCsDefaultMapWithGroup>b__0(MapOpeningInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass270_0 // TypeDefIndex: 26553
{

	// Fields
	public uint matchMode; // 0x10
	public uint gameMode; // 0x14
	public uint mapMode; // 0x18
	public uint difficty; // 0x1C

	// Methods

	// RVA: 0x4AD86A8 Offset: 0x4AD86A8 VA: 0x4AD86A8
	public void .ctor() { }

	// RVA: 0x4AD86B0 Offset: 0x4AD86B0 VA: 0x4AD86B0
	internal bool <UpdateSelectedMapData>b__0(MapModeData a) { }

	// RVA: 0x4AD8788 Offset: 0x4AD8788 VA: 0x4AD8788
	internal bool <UpdateSelectedMapData>b__1(MapModeData a) { }

	// RVA: 0x4AD8860 Offset: 0x4AD8860 VA: 0x4AD8860
	internal bool <UpdateSelectedMapData>b__2(MapModeData a) { }

	// RVA: 0x4AD8928 Offset: 0x4AD8928 VA: 0x4AD8928
	internal bool <UpdateSelectedMapData>b__3(MapModeData a) { }

	// RVA: 0x4AD8964 Offset: 0x4AD8964 VA: 0x4AD8964
	internal bool <UpdateSelectedMapData>b__4(MapModeData a) { }

	// RVA: 0x4AD8A3C Offset: 0x4AD8A3C VA: 0x4AD8A3C
	internal bool <UpdateSelectedMapData>b__5(MapModeData a) { }

	// RVA: 0x4AD8A88 Offset: 0x4AD8A88 VA: 0x4AD8A88
	internal bool <UpdateSelectedMapData>b__6(MapModeData a) { }

	// RVA: 0x4AD8AD4 Offset: 0x4AD8AD4 VA: 0x4AD8AD4
	internal bool <UpdateSelectedMapData>b__7(MapModeData a) { }

	// RVA: 0x4AD8B20 Offset: 0x4AD8B20 VA: 0x4AD8B20
	internal bool <UpdateSelectedMapData>b__8(MapModeData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass274_0 // TypeDefIndex: 26554
{

	// Fields
	public uint matchMode; // 0x10
	public uint gameMode; // 0x14
	public uint mapMode; // 0x18
	public uint difficulty; // 0x1C

	// Methods

	// RVA: 0x4AD8B6C Offset: 0x4AD8B6C VA: 0x4AD8B6C
	public void .ctor() { }

	// RVA: 0x4AD8B74 Offset: 0x4AD8B74 VA: 0x4AD8B74
	internal bool <UpdateInGameLevelVisualStyle>b__0(MapModeData a) { }

	// RVA: 0x4AD8C4C Offset: 0x4AD8C4C VA: 0x4AD8C4C
	internal bool <UpdateInGameLevelVisualStyle>b__1(MapModeData a) { }

	// RVA: 0x4AD8D24 Offset: 0x4AD8D24 VA: 0x4AD8D24
	internal bool <UpdateInGameLevelVisualStyle>b__2(MapModeData a) { }

	// RVA: 0x4AD8DFC Offset: 0x4AD8DFC VA: 0x4AD8DFC
	internal bool <UpdateInGameLevelVisualStyle>b__3(MapModeData a) { }

	// RVA: 0x4AD8ECC Offset: 0x4AD8ECC VA: 0x4AD8ECC
	internal bool <UpdateInGameLevelVisualStyle>b__4(MapModeData a) { }

	// RVA: 0x4AD8F18 Offset: 0x4AD8F18 VA: 0x4AD8F18
	internal bool <UpdateInGameLevelVisualStyle>b__5(MapModeData a) { }

	// RVA: 0x4AD8F64 Offset: 0x4AD8F64 VA: 0x4AD8F64
	internal bool <UpdateInGameLevelVisualStyle>b__6(MapModeData a) { }

	// RVA: 0x4AD8FB0 Offset: 0x4AD8FB0 VA: 0x4AD8FB0
	internal bool <UpdateInGameLevelVisualStyle>b__7(MapModeData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass275_0 // TypeDefIndex: 26555
{

	// Fields
	public MapModeData data; // 0x10
	public UIModelMapOpeningInfo <>4__this; // 0x18

	// Methods

	// RVA: 0x4AD8FFC Offset: 0x4AD8FFC VA: 0x4AD8FFC
	public void .ctor() { }

	// RVA: 0x4AD9004 Offset: 0x4AD9004 VA: 0x4AD9004
	internal bool <GetOpeningInfo>b__0(MapOpeningInfo a) { }

	// RVA: 0x4AD9034 Offset: 0x4AD9034 VA: 0x4AD9034
	internal bool <GetOpeningInfo>b__1(MapOpeningInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass339_0 // TypeDefIndex: 26556
{

	// Fields
	public List<int> difficultys; // 0x10

	// Methods

	// RVA: 0x4AD90C0 Offset: 0x4AD90C0 VA: 0x4AD90C0
	public void .ctor() { }

	// RVA: 0x4AD90C8 Offset: 0x4AD90C8 VA: 0x4AD90C8
	internal bool <GetWorkshopUGCOpeningInfoDesc>b__0(WorkshopUGCOpeningInfoDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass350_0 // TypeDefIndex: 26557
{

	// Fields
	public List<UIModelMapOpeningInfo.PGCMapInfos> mapInfosList; // 0x10
	public bool requestSlotInfo; // 0x18
	public UIModelMapOpeningInfo <>4__this; // 0x20

	// Methods

	// RVA: 0x4AD9140 Offset: 0x4AD9140 VA: 0x4AD9140
	public void .ctor() { }

	// RVA: 0x4AD9148 Offset: 0x4AD9148 VA: 0x4AD9148
	internal void <RequestPGCMapInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass352_0 // TypeDefIndex: 26558
{

	// Fields
	public HashSet<string> urls; // 0x10
	public UIModelMapOpeningInfo.PGCMapInfos pgcMapInfos; // 0x18
	public UIModelMapOpeningInfo <>4__this; // 0x20

	// Methods

	// RVA: 0x4ADAE54 Offset: 0x4ADAE54 VA: 0x4ADAE54
	public void .ctor() { }

	// RVA: 0x4ADAE5C Offset: 0x4ADAE5C VA: 0x4ADAE5C
	internal void <RequestPGCGameData>b__0(Dictionary<string, byte[]> gameDataDict) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass382_0 // TypeDefIndex: 26559
{

	// Fields
	public uint gameMode; // 0x10
	public uint matchMode; // 0x14

	// Methods

	// RVA: 0x4ADB9D4 Offset: 0x4ADB9D4 VA: 0x4ADB9D4
	public void .ctor() { }

	// RVA: 0x4ADB9DC Offset: 0x4ADB9DC VA: 0x4ADB9DC
	internal bool <CheckIsLimitByCertainMapData>b__0(MMCertainMapDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass383_0 // TypeDefIndex: 26560
{

	// Fields
	public uint gameMode; // 0x10
	public uint matchMode; // 0x14

	// Methods

	// RVA: 0x4ADBA18 Offset: 0x4ADBA18 VA: 0x4ADBA18
	public void .ctor() { }

	// RVA: 0x4ADBA20 Offset: 0x4ADBA20 VA: 0x4ADBA20
	internal bool <GetMapUnlimitRank>b__0(MMCertainMapDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass405_0 // TypeDefIndex: 26561
{

	// Fields
	public UIModelMapOpeningInfo <>4__this; // 0x10
	public UGCSimpleDownloadTask resDownloadTask; // 0x18

	// Methods

	// RVA: 0x4ADBA5C Offset: 0x4ADBA5C VA: 0x4ADBA5C
	public void .ctor() { }

	// RVA: 0x4ADBA64 Offset: 0x4ADBA64 VA: 0x4ADBA64
	internal void <DownloadMapModeIfNeed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass405_1 // TypeDefIndex: 26562
{

	// Fields
	public uint mainTagID; // 0x10

	// Methods

	// RVA: 0x4ADBB44 Offset: 0x4ADBB44 VA: 0x4ADBB44
	public void .ctor() { }

	// RVA: 0x4ADBB4C Offset: 0x4ADBB4C VA: 0x4ADBB4C
	internal void <DownloadMapModeIfNeed>b__1() { }
}
