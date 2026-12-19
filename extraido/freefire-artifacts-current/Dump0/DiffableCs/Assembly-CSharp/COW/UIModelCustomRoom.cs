// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCustomRoom : UIBaseModel // TypeDefIndex: 24341
{

	// Fields
	private Dictionary<uint, UIModelCustomRoom.RoomPlayerCustomPresetDetail> m_RoomSettingDict; // 0x20
	public const uint RuleSchemaVersion = 1;
	public const string LEAGEROOMGROUPACCOUNTLIST = "LEAGEROOMGROUPACCOUNTLIST";
	public const string LEAGEROOMGROUPNAMECACHE = "LEAGEROOMGROUPNAMECACHE";
	public const string LEAGEROOMGROUPNICKNAMECACHE = "LEAGEROOMGROUPNICKNAMECACHE";
	public const string ADVANCED_SETTING = "T_41_LYF_ROOM_NAME_CUSTOMROOM";
	[CompilerGenerated]
	private ECustomRoomRole <MyRoomRole>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <AmIAtPlayerSeat>k__BackingField; // 0x2C
	public ulong LastGetRemindTimeStamp; // 0x30
	public bool IsJoinFromScanQRCode; // 0x38
	private RoomInfo m_CurrentRoomInfo; // 0x40
	[CompilerGenerated]
	private bool <OpenRoomOnInfoResponse>k__BackingField; // 0x48
	private const string RoomPresetIdentityKey = "ROOM_PRESET_IDENTITY_";
	private ulong m_RoomPresetRoomId; // 0x50
	private ulong m_RoomPresetId; // 0x58
	private string m_RoomPresetName; // 0x60
	private RoomParams m_PendingRoomPreset; // 0x68
	private ulong m_PendingRoomPresetRoomId; // 0x70
	[CompilerGenerated]
	private RoomRuleSnapshot <CurrentRuleSnapshot>k__BackingField; // 0x78
	private int m_RoomLoadoutPlanSnapshot; // 0x80
	private ulong m_LastReportedSocialHallCustomRoomId; // 0x88
	private IKKNEDGDNIN m_RoomCustomParams; // 0x90
	private Dictionary<string, string> m_RoomCustomParamLocDict; // 0x98
	private RoomPlayerInfo m_MyPlayerInfo; // 0xA0
	private RoomGroupInfo m_MyGroupInfo; // 0xA8
	private bool m_IsBPMode; // 0xB0
	public int UIRootWidth; // 0xB4
	public static EGameVoiceListenMode RoomBeforeEnterMicrophoneMode; // 0x0
	public static EGameVoiceListenMode RoomBeforeEnterSpeakerMode; // 0x4
	public static uint RoomVoiceRecordStart; // 0x8
	public static uint RoomVoiceTotal; // 0xC
	public static uint TeamVoiceRecordStart; // 0x10
	public static uint TeamVoiceTotal; // 0x14
	public static List<string> PlayerMuteBeforeEnter; // 0x18
	public bool IsUGCRoomListOpened; // 0xB8
	public bool HaveQuickJoinRoomRequst; // 0xB9
	public bool HasQuickJoined; // 0xBA
	public bool IsRoomHangup; // 0xBB
	private bool m_IsLobbySwitchRoomHangupPending; // 0xBC
	public bool ForceCloseToLobby; // 0xBD
	public bool IsScanQRCodeJoin; // 0xBE
	public uint CurrentRefreshTime; // 0xC0
	private bool m_RoomCreateRulesRequestPending; // 0xC4
	private int m_ModeFilter; // 0xC8
	public bool BackToEsportsWebView; // 0xCC
	public static string HalfWayJoinTimes; // 0x20
	public static string HalfWayJoinTimesSwitch; // 0x28
	private Dictionary<ulong, HashSet<ulong>> m_RepeatActiveSkillAccountIds; // 0xD0
	private int m_GroupFilter; // 0xD8
	private int m_StateFilter; // 0xDC
	private string m_SearchFilte; // 0xE0
	private bool m_ShowNickName; // 0xE8
	private bool m_HasPendingRoomMatchRequest; // 0xE9
	public Dictionary<uint, uint> CardTypeItemIdDic; // 0xF0
	public Dictionary<uint, uint> LimitedCardTypeItemIdDic; // 0xF8
	public Dictionary<uint, string> RoomModeNameDict; // 0x100
	private List<RoomSettingTypeData> m_RoomSettingTypeDataList; // 0x108
	private Dictionary<uint, RoomSettingTypeData> m_RoomSettingTypeDataDict; // 0x110
	public const string OB35_FREE_ROOM_CARD_GUIDE = "OB35_FREE_ROOM_CARD_GUIDE";
	public Dictionary<uint, string> CustomRoomGameSettingTitle; // 0x118
	public const uint PropID_RoomListUpdated = 2;
	public const uint PropID_RoomInfoUpdated = 4;
	public const uint PropID_RefreshRoomParams = 8;
	public const uint PropID_OnHttpResRoomParams = 16;
	public const uint PropID_SendChangeRoomParams = 32;
	public const uint PropID_StartDownloadRoomParamsLoc = 64;
	public const uint PropID_PresetUploadSuccess = 128;
	public const uint PropID_PresetUploadFail = 256;
	public const uint PropID_PresetDownloadSuccess = 512;
	public const uint PropID_PresetDownloadFail = 1024;
	public const uint PropID_HasRepeatActiveSkill = 2048;
	public const uint PropID_PresetRoomListUpdated = 4096;
	public const uint PropID_RoomWinRateStatsUpdated = 8192;
	public const uint PropID_HonorChallengeSelectedChange = 16384;
	public const uint PropID_SkillRestrictionChanged = 32768;
	public const uint PropID_WorkshopStartCancelledForVersionUpdate = 65536;
	public const uint PropID_QuickJoinNoRoom = 131072;
	private UIModelGroup m_ModelGroup; // 0x120
	private Dictionary<uint, List<RoomBasicInfo>> m_RoomListDict; // 0x128
	private Dictionary<uint, List<ulong>> m_FailRoomListDict; // 0x130
	private Dictionary<uint, List<RoomBasicInfo>> m_PresetRoomListDict; // 0x138
	private Dictionary<uint, List<ulong>> m_PresetFailRoomListDict; // 0x140
	private Queue<uint> m_RoomListRequestPresetIdQueue; // 0x148
	private MemoryStream m_MemStream; // 0x150
	private BinaryWriter m_Writer; // 0x158
	private BinaryReader m_Reader; // 0x160
	private bool m_HasCountdownFinished; // 0x168
	private bool m_HasSendTimeoutPack; // 0x169
	private bool m_WorkshopStartCancelledForVersionUpdate; // 0x16A
	private bool m_WorkshopRoomMatchmakingCancelledForVersionUpdate; // 0x16B
	private string m_PendingWorkshopCreateCode; // 0x170
	private Action m_MatchNotifySucAction; // 0x178
	private bool m_IsRequestingRoomStats; // 0x180
	private bool m_HasRoomStatsCache; // 0x181
	private bool m_ShowWinSelected; // 0x182
	private ulong m_LastRoomWinRateChatRoomId; // 0x188
	private uint m_LastRoomWinRateChatMode; // 0x190
	private bool m_LastRoomWinRateChatEnabled; // 0x194
	private PlayerRoomStatsInfo m_PlayerRoomStatsInfo; // 0x198
	private Dictionary<uint, RoomWinRateModeData> m_RoomWinRateModeDataDict; // 0x1A0
	private ulong m_RoomBattleShareWinStatsMatchId; // 0x1A8
	private bool m_HasRequestedRoomBattleShareWinStats; // 0x1B0
	private bool m_HonorChallengeSelected; // 0x1B1
	[CompilerGenerated]
	private bool <PendingHonorChallengeSelected>k__BackingField; // 0x1B2
	private Dictionary<uint, ulong> m_CreateRoomCDFinish; // 0x1B8
	private Dictionary<uint, int> m_CreateRoomCD; // 0x1C0
	private Dictionary<uint, int> m_CreateRoomTypeCD; // 0x1C8
	private Dictionary<uint, ulong> m_CreateRoomTypeCDFinish; // 0x1D0
	private ulong m_LatestTryConnectMatchId; // 0x1D8
	public bool LatestWorkshopRoom; // 0x1E0
	public const uint RoomSettingDropType_CheatCode = 13;
	public const uint RoomSettingDropType_CSEsports = 15;
	[CompilerGenerated]
	private uint <DropIndex>k__BackingField; // 0x1E4
	private const string ShowWinTogglePlayerPrefKey = "ROOM_SHOW_WIN_RATE_TOGGLE";
	private const int ShowWinTogglePrefDefault = 0;
	private const int ShowWinTogglePrefOn = 1;
	private const int ShowWinTogglePrefOff = 2;
	private ulong m_ChangeRoomMapCDFinish; // 0x1E8
	[CompilerGenerated]
	private bool <IsReconnectRoom>k__BackingField; // 0x1F0
	private const ulong UnspecifiedRoomID = 0;
	private object m_PresetQuickJoinRequestToken; // 0x1F8
	private bool m_PresetQuickJoinAsGroup; // 0x200
	private EGameVoiceListenMode m_CurrentModel; // 0x204
	private EGameVoiceListenMode m_PreModel; // 0x208
	private EGameVoiceListenMode m_CurrentMic; // 0x20C
	private ulong m_ReopenId; // 0x210
	private int m_SelectedPos; // 0x218
	private ulong m_ForbiddenTimeStamp; // 0x220
	private List<RoomInfo> m_BatchRoomInfoList; // 0x228
	private const int ADCS_MIN_ROUND = 7;
	private bool m_ADCSDefaultConfigInited; // 0x230
	private Dictionary<uint, int> m_AdCSShopSettingValueDic; // 0x238
	private Dictionary<uint, bool> m_AdCSShopSettingCheckDic; // 0x240
	private Dictionary<int, int> m_AdCSEcoRoundValueDic; // 0x248
	private Dictionary<int, uint> m_AdCSMapZoneRoundValueDic; // 0x250
	private Dictionary<uint, CustomCSShopUpgradeGroup> m_CustomCSShopUpgradeGroups; // 0x258
	private Dictionary<uint, uint> m_CustomCSShopSettingIndexToGroupID; // 0x260
	[CompilerGenerated]
	private bool <ADCSEnabled>k__BackingField; // 0x268
	[CompilerGenerated]
	private int <AdCSEcoRound>k__BackingField; // 0x26C
	[CompilerGenerated]
	private bool <ADCSMapEnabled>k__BackingField; // 0x270
	[CompilerGenerated]
	private uint <ADCSMap>k__BackingField; // 0x274
	public static readonly uint WereWolvesMapConfigID; // 0x30
	private const int WereWolvesParamBitStep = 8;
	public static readonly uint RushingPetsMapConfigID; // 0x34
	private const int RushingPetsParamBitStep = 8;
	[CompilerGenerated]
	private int <ScoreVisible>k__BackingField; // 0x278
	[CompilerGenerated]
	private int <OBSwitchSeatEnabled>k__BackingField; // 0x27C
	[CompilerGenerated]
	private bool <IsAutoLeaveGroup>k__BackingField; // 0x280
	[CompilerGenerated]
	private bool <IsCLSourceNewbieFlow>k__BackingField; // 0x281
	public ECustomRoomAutoCreate NoMatchMakingAutoCreateRoom; // 0x284
	public RoomPlatformDetail m_CachePlatformDetail; // 0x288

	// Properties
	public ECustomRoomRole MyRoomRole { get; set; }
	public bool AmIAtPlayerSeat { get; set; }
	public bool OpenRoomOnInfoResponse { get; set; }
	public RoomRuleSnapshot CurrentRuleSnapshot { get; set; }
	public IKKNEDGDNIN RoomParamsData { get; set; }
	public Dictionary<string, string> RoomCustomParamLocDict { get; }
	public bool IsBPMode { get; }
	public bool IsMatchMaking { get; }
	public Dictionary<ulong, HashSet<ulong>> RepeatActiveSkillAccountIds { get; }
	public int ModeFilter { get; set; }
	public int GroupFilter { get; set; }
	public int StateFilter { get; set; }
	public string SearchFilter { get; set; }
	public bool ShowNickName { get; set; }
	public bool HasPendingRoomMatchRequest { get; set; }
	public bool PendingHonorChallengeSelected { get; set; }
	public ulong LatestTryConnectMatchId { get; set; }
	public uint DropIndex { get; set; }
	public bool DisableAuthority { get; }
	public ulong ChangeRoomMapCDFinish { get; }
	public RoomInfo CurrentRoomInfo { get; }
	public ulong CurrentRoomPresetId { get; }
	public bool IsReconnectRoom { get; set; }
	public RoomPlayerInfo MyPlayerInfo { get; }
	public uint MyGroupIndex { get; }
	public RoomGroupInfo MyGroup { get; }
	public uint CurrentGroupMode { get; }
	public List<RoomPlayerInfo> CurrentSpectators { get; }
	public List<RoomGroupInfo> CurrentGroups { get; }
	public List<RoomGroupInfo> CurrentGroupsOriginList { get; }
	public int CurrentRealGroupCount { get; }
	public int CurrentPlayerCount { get; }
	public int CurrentSpectatorCount { get; }
	public int CurrentGroupCount { get; }
	public bool IsPresetQuickJoinPending { get; }
	public EGameVoiceListenMode CurrentSpeakerMode { get; set; }
	public EGameVoiceListenMode PreSpeakerMode { get; }
	public EGameVoiceListenMode CurrentMicMode { get; set; }
	public int PlayerPrefCheatCode { get; set; }
	public bool IsForbiddenJoinRoom { get; }
	public bool ADCSEnabled { get; set; }
	public int AdCSEcoRound { get; set; }
	public bool ADCSMapEnabled { get; set; }
	public uint ADCSMap { get; set; }
	public ESocial.Language WereWolvesRoomLanguage { get; }
	public int ScoreVisible { get; set; }
	public int OBSwitchSeatEnabled { get; set; }
	public bool IsAutoLeaveGroup { get; set; }
	public bool IsCLSourceNewbieFlow { get; set; }

	// Methods

	// RVA: 0x4349670 Offset: 0x4349670 VA: 0x4349670
	public RoomCreateReq GetRoomPresetByMode(uint gameMode) { }

	// RVA: 0x4349758 Offset: 0x4349758 VA: 0x4349758
	public RoomCreateReq BuildRoomPresetRequest(RoomParams param) { }

	// RVA: 0x434A994 Offset: 0x434A994 VA: 0x434A994 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x434A9F4 Offset: 0x434A9F4 VA: 0x434A9F4
	public ECustomRoomRole get_MyRoomRole() { }

	[CompilerGenerated]
	// RVA: 0x434A9FC Offset: 0x434A9FC VA: 0x434A9FC
	public void set_MyRoomRole(ECustomRoomRole value) { }

	[CompilerGenerated]
	// RVA: 0x434AA04 Offset: 0x434AA04 VA: 0x434AA04
	public bool get_AmIAtPlayerSeat() { }

	[CompilerGenerated]
	// RVA: 0x434AA0C Offset: 0x434AA0C VA: 0x434AA0C
	private void set_AmIAtPlayerSeat(bool value) { }

	[CompilerGenerated]
	// RVA: 0x434AA14 Offset: 0x434AA14 VA: 0x434AA14
	public bool get_OpenRoomOnInfoResponse() { }

	[CompilerGenerated]
	// RVA: 0x434AA1C Offset: 0x434AA1C VA: 0x434AA1C
	private void set_OpenRoomOnInfoResponse(bool value) { }

	[CompilerGenerated]
	// RVA: 0x434AA24 Offset: 0x434AA24 VA: 0x434AA24
	public RoomRuleSnapshot get_CurrentRuleSnapshot() { }

	[CompilerGenerated]
	// RVA: 0x434AA2C Offset: 0x434AA2C VA: 0x434AA2C
	private void set_CurrentRuleSnapshot(RoomRuleSnapshot value) { }

	// RVA: 0x434AA34 Offset: 0x434AA34 VA: 0x434AA34
	public IKKNEDGDNIN get_RoomParamsData() { }

	// RVA: 0x434AA8C Offset: 0x434AA8C VA: 0x434AA8C
	public void set_RoomParamsData(IKKNEDGDNIN value) { }

	// RVA: 0x434AAFC Offset: 0x434AAFC VA: 0x434AAFC
	public Dictionary<string, string> get_RoomCustomParamLocDict() { }

	// RVA: 0x434ABC8 Offset: 0x434ABC8 VA: 0x434ABC8
	public bool get_IsBPMode() { }

	// RVA: 0x434AC28 Offset: 0x434AC28 VA: 0x434AC28
	public bool get_IsMatchMaking() { }

	// RVA: 0x434ACD4 Offset: 0x434ACD4 VA: 0x434ACD4
	public Dictionary<ulong, HashSet<ulong>> get_RepeatActiveSkillAccountIds() { }

	// RVA: 0x434AD34 Offset: 0x434AD34 VA: 0x434AD34
	public void MarkLobbySwitchRoomHangupPending() { }

	// RVA: 0x434AE64 Offset: 0x434AE64 VA: 0x434AE64
	public bool ConsumeLobbySwitchRoomHangupPending() { }

	// RVA: 0x434AF38 Offset: 0x434AF38 VA: 0x434AF38
	public int get_ModeFilter() { }

	// RVA: 0x434AF98 Offset: 0x434AF98 VA: 0x434AF98
	public void set_ModeFilter(int value) { }

	// RVA: 0x434B000 Offset: 0x434B000 VA: 0x434B000
	public int get_GroupFilter() { }

	// RVA: 0x434B060 Offset: 0x434B060 VA: 0x434B060
	public void set_GroupFilter(int value) { }

	// RVA: 0x434B0C8 Offset: 0x434B0C8 VA: 0x434B0C8
	public int get_StateFilter() { }

	// RVA: 0x434B128 Offset: 0x434B128 VA: 0x434B128
	public void set_StateFilter(int value) { }

	// RVA: 0x434B190 Offset: 0x434B190 VA: 0x434B190
	public string get_SearchFilter() { }

	// RVA: 0x434B1F0 Offset: 0x434B1F0 VA: 0x434B1F0
	public void set_SearchFilter(string value) { }

	// RVA: 0x434B260 Offset: 0x434B260 VA: 0x434B260
	public bool get_ShowNickName() { }

	// RVA: 0x434B2C0 Offset: 0x434B2C0 VA: 0x434B2C0
	public void set_ShowNickName(bool value) { }

	// RVA: 0x434B328 Offset: 0x434B328 VA: 0x434B328
	public bool get_HasPendingRoomMatchRequest() { }

	// RVA: 0x434B388 Offset: 0x434B388 VA: 0x434B388
	public void set_HasPendingRoomMatchRequest(bool value) { }

	// RVA: 0x434B5B0 Offset: 0x434B5B0 VA: 0x434B5B0
	public static UIModelCustomRoom.ERoomSettingControlType GetRoomSettingControlType(UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	// RVA: 0x434B694 Offset: 0x434B694 VA: 0x434B694
	private void EnsureRoomSettingTypeDataLoaded() { }

	[IDTag(0)]
	// RVA: 0x434C18C Offset: 0x434C18C VA: 0x434C18C
	public List<RoomSettingTypeData> GetRoomSettingTypeDataList() { }

	[IDTag(1)]
	// RVA: 0x434C1EC Offset: 0x434C1EC VA: 0x434C1EC
	public List<RoomSettingTypeData> GetRoomSettingTypeDataList(UIModelCustomRoom.ERoomSettingType type) { }

	// RVA: 0x434C32C Offset: 0x434C32C VA: 0x434C32C
	public bool TryGetRoomSettingTypeData(UIModelCustomRoom.ECustomRoomGameSetting setting, out RoomSettingTypeData data) { }

	[CompilerGenerated]
	// RVA: 0x434C3E8 Offset: 0x434C3E8 VA: 0x434C3E8
	public bool get_PendingHonorChallengeSelected() { }

	[CompilerGenerated]
	// RVA: 0x434C3F0 Offset: 0x434C3F0 VA: 0x434C3F0
	private void set_PendingHonorChallengeSelected(bool value) { }

	// RVA: 0x434C3F8 Offset: 0x434C3F8 VA: 0x434C3F8
	public bool InitCreateRoomCD() { }

	// RVA: 0x434C600 Offset: 0x434C600 VA: 0x434C600
	public bool InitCreateRoomTypeCD() { }

	// RVA: 0x434C808 Offset: 0x434C808 VA: 0x434C808
	public void SetCreateRoomCoolDown(EInventory.ItemSubType subType) { }

	// RVA: 0x434C910 Offset: 0x434C910 VA: 0x434C910
	public void SetCreateRoomTypeCoolDown(ERoom.Type subType) { }

	// RVA: 0x434CA18 Offset: 0x434CA18 VA: 0x434CA18
	public bool CheckCreateRoomCoolDown(EInventory.ItemSubType subType) { }

	// RVA: 0x434CAFC Offset: 0x434CAFC VA: 0x434CAFC
	public bool CheckCreateRoomTypeCoolDown(ERoom.Type subType) { }

	// RVA: 0x434CBD8 Offset: 0x434CBD8 VA: 0x434CBD8
	public bool TryGetCreateRoomTypeCoolDownEndTime(ERoom.Type subType, out ulong endTime) { }

	// RVA: 0x434CCF8 Offset: 0x434CCF8 VA: 0x434CCF8
	public ulong GetCoolDown(EInventory.ItemSubType subType) { }

	// RVA: 0x434CDA0 Offset: 0x434CDA0 VA: 0x434CDA0
	public ulong GetRoomTypeCoolDown(ERoom.Type subType) { }

	// RVA: 0x434CE40 Offset: 0x434CE40 VA: 0x434CE40
	public ulong get_LatestTryConnectMatchId() { }

	// RVA: 0x434CE98 Offset: 0x434CE98 VA: 0x434CE98
	public void set_LatestTryConnectMatchId(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x434CEF8 Offset: 0x434CEF8 VA: 0x434CEF8
	public uint get_DropIndex() { }

	[CompilerGenerated]
	// RVA: 0x434CF00 Offset: 0x434CF00 VA: 0x434CF00
	public void set_DropIndex(uint value) { }

	// RVA: 0x434CF08 Offset: 0x434CF08 VA: 0x434CF08
	public static string GetPlayerPrefKeyForDropID(uint dropID, ulong accountID) { }

	// RVA: 0x434D00C Offset: 0x434D00C VA: 0x434D00C
	private string GetShowWinTogglePlayerPrefKey() { }

	// RVA: 0x434D100 Offset: 0x434D100 VA: 0x434D100
	private string GetShowWinRateNewTagKey() { }

	// RVA: 0x434D1F4 Offset: 0x434D1F4 VA: 0x434D1F4
	public bool ShouldShowShowWinRateNewTag() { }

	// RVA: 0x434D2F8 Offset: 0x434D2F8 VA: 0x434D2F8
	public void MarkShowWinRateNewTagRead() { }

	// RVA: 0x434D3C4 Offset: 0x434D3C4 VA: 0x434D3C4
	public bool IsShowWinRateSupportedMode(uint gameMode) { }

	// RVA: 0x434D430 Offset: 0x434D430 VA: 0x434D430
	public bool IsRoomShowWinTagOpen() { }

	// RVA: 0x434D4C4 Offset: 0x434D4C4 VA: 0x434D4C4
	public bool CanUseShowWinRateFeature(uint gameMode) { }

	// RVA: 0x434A8BC Offset: 0x434A8BC VA: 0x434A8BC
	private bool GetShowWinRateUploadValue(uint gameMode, uint roomSetting3) { }

	// RVA: 0x434D55C Offset: 0x434D55C VA: 0x434D55C
	public void SetShowWinSelected(bool selected, bool savePlayerPref = false) { }

	// RVA: 0x434D650 Offset: 0x434D650 VA: 0x434D650
	public bool GetShowWinSelected() { }

	// RVA: 0x434D6B0 Offset: 0x434D6B0 VA: 0x434D6B0
	public bool GetShowWinSelectedByPlayerPref(uint showWinState) { }

	// RVA: 0x434D7AC Offset: 0x434D7AC VA: 0x434D7AC
	public uint GetRoomCreateRuleShowWinStateByMode(string roomType, uint mapConfigId, uint groupMode) { }

	// RVA: 0x434D8BC Offset: 0x434D8BC VA: 0x434D8BC
	public bool TryGetRoomWinRateModeData(uint gameMode, out RoomWinRateModeData data) { }

	// RVA: 0x434D970 Offset: 0x434D970 VA: 0x434D970
	public bool HasPlayerRoomStatsCache() { }

	// RVA: 0x434D9D0 Offset: 0x434D9D0 VA: 0x434D9D0
	public bool HasRequestedRoomBattleShareWinStats(ulong matchId) { }

	// RVA: 0x434DA5C Offset: 0x434DA5C VA: 0x434DA5C
	public void MarkRoomBattleShareWinStatsRequested(ulong matchId) { }

	// RVA: 0x434DACC Offset: 0x434DACC VA: 0x434DACC
	public bool TryGetRoomFriendWinCount(ulong friendId, out uint wins) { }

	// RVA: 0x434DC00 Offset: 0x434DC00 VA: 0x434DC00
	public void ClearPlayerRoomStatsCache() { }

	// RVA: 0x434DCA8 Offset: 0x434DCA8 VA: 0x434DCA8
	public void ResetRoomWinRateChatRecord() { }

	// RVA: 0x434DD08 Offset: 0x434DD08 VA: 0x434DD08
	public bool IsCurrentRoomShowWinEnabled() { }

	// RVA: 0x434DDD4 Offset: 0x434DDD4 VA: 0x434DDD4
	public RoomWinRateModeData GetOwnerWinRateModeDataByRoomInfo(uint gameMode) { }

	// RVA: 0x434E0E8 Offset: 0x434E0E8 VA: 0x434E0E8
	public string GetCurrentRoomOwnerName() { }

	// RVA: 0x434E5BC Offset: 0x434E5BC VA: 0x434E5BC
	public bool ShouldPostRoomWinRateChatMessage() { }

	// RVA: 0x434E68C Offset: 0x434E68C VA: 0x434E68C
	public void ConsumeRoomWinRateChatMessagePosted() { }

	// RVA: 0x434E70C Offset: 0x434E70C VA: 0x434E70C
	public void RequestPlayerRoomStats(bool force = false) { }

	// RVA: 0x434E904 Offset: 0x434E904 VA: 0x434E904
	private void UpdatePlayerRoomStatsCache(PlayerRoomStatsInfo statsInfo) { }

	// RVA: 0x434ECD0 Offset: 0x434ECD0 VA: 0x434ECD0 Slot: 4
	public override void Init() { }

	// RVA: 0x434EE80 Offset: 0x434EE80 VA: 0x434EE80 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x434F0DC Offset: 0x434F0DC VA: 0x434F0DC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x434F518 Offset: 0x434F518 VA: 0x434F518
	public bool IsHonorChallengeConfig(uint mapConfigId, uint groupMode) { }

	// RVA: 0x434F5E8 Offset: 0x434F5E8 VA: 0x434F5E8
	public bool GetHonorChallengeSelected(uint mapConfigId, uint groupMode) { }

	// RVA: 0x434F694 Offset: 0x434F694 VA: 0x434F694
	public void SetHonorChallengeSelected(uint mapConfigId, bool selected, uint groupMode) { }

	// RVA: 0x434F868 Offset: 0x434F868 VA: 0x434F868
	private void SyncHonorChallengeSelectedFromRoomInfo() { }

	// RVA: 0x434F8F4 Offset: 0x434F8F4 VA: 0x434F8F4
	public bool get_DisableAuthority() { }

	// RVA: 0x434F99C Offset: 0x434F99C VA: 0x434F99C
	public List<RoomBasicInfo> GetRoomListByType(ERoom.TabType roomType) { }

	// RVA: 0x434FE30 Offset: 0x434FE30 VA: 0x434FE30
	public List<ulong> GetFaillRoomListByType(ERoom.TabType roomType) { }

	// RVA: 0x434FAD4 Offset: 0x434FAD4 VA: 0x434FAD4
	public List<RoomBasicInfo> GenerateRoomBasicInfoFromBatchRoom() { }

	// RVA: 0x4350268 Offset: 0x4350268 VA: 0x4350268
	public ulong get_ChangeRoomMapCDFinish() { }

	// RVA: 0x43502C8 Offset: 0x43502C8 VA: 0x43502C8
	public void SetChangeRoomMapCoolDown() { }

	// RVA: 0x43503C8 Offset: 0x43503C8 VA: 0x43503C8
	public bool CheckChangeRoomMapCoolDown() { }

	// RVA: 0x4350470 Offset: 0x4350470 VA: 0x4350470
	public RoomInfo get_CurrentRoomInfo() { }

	// RVA: 0x43504C8 Offset: 0x43504C8 VA: 0x43504C8
	public ulong get_CurrentRoomPresetId() { }

	// RVA: 0x434F4B0 Offset: 0x434F4B0 VA: 0x434F4B0
	public void ClearPendingRoomPreset() { }

	// RVA: 0x4350590 Offset: 0x4350590 VA: 0x4350590
	private void UpdateRoomPresetIdentity(RoomInfo info, bool acknowledgePending) { }

	// RVA: 0x4350774 Offset: 0x4350774 VA: 0x4350774
	private void SaveRoomPresetIdentity() { }

	// RVA: 0x4350968 Offset: 0x4350968 VA: 0x4350968
	public RoomSkillRestriction GetCurrentSkillRestriction() { }

	// RVA: 0x4350A24 Offset: 0x4350A24 VA: 0x4350A24
	public bool IsCurrentRoomSkillRestricted(uint skillId, bool checkPlayerSeat = true) { }

	// RVA: 0x4350B10 Offset: 0x4350B10 VA: 0x4350B10
	public bool TryPrepareSkillRestriction(RoomParams param, RoomSkillRestriction restriction, out string error) { }

	[CompilerGenerated]
	// RVA: 0x4350E58 Offset: 0x4350E58 VA: 0x4350E58
	public bool get_IsReconnectRoom() { }

	[CompilerGenerated]
	// RVA: 0x4350E60 Offset: 0x4350E60 VA: 0x4350E60
	private void set_IsReconnectRoom(bool value) { }

	// RVA: 0x4350E68 Offset: 0x4350E68 VA: 0x4350E68
	public RoomPlayerInfo get_MyPlayerInfo() { }

	// RVA: 0x4350EC0 Offset: 0x4350EC0 VA: 0x4350EC0
	public uint get_MyGroupIndex() { }

	// RVA: 0x43510CC Offset: 0x43510CC VA: 0x43510CC
	public RoomGroupInfo get_MyGroup() { }

	// RVA: 0x435120C Offset: 0x435120C VA: 0x435120C
	public uint get_CurrentGroupMode() { }

	// RVA: 0x435126C Offset: 0x435126C VA: 0x435126C
	public List<RoomPlayerInfo> get_CurrentSpectators() { }

	// RVA: 0x435130C Offset: 0x435130C VA: 0x435130C
	public List<RoomGroupInfo> get_CurrentGroups() { }

	// RVA: 0x4351004 Offset: 0x4351004 VA: 0x4351004
	public List<RoomGroupInfo> get_CurrentGroupsOriginList() { }

	// RVA: 0x43513F0 Offset: 0x43513F0 VA: 0x43513F0
	public uint GetGroupIcon() { }

	// RVA: 0x43514E8 Offset: 0x43514E8 VA: 0x43514E8
	public int get_CurrentRealGroupCount() { }

	// RVA: 0x4351678 Offset: 0x4351678 VA: 0x4351678
	public int get_CurrentPlayerCount() { }

	// RVA: 0x434FF4C Offset: 0x434FF4C VA: 0x434FF4C
	public uint CalPlayerCount(RoomInfo info) { }

	// RVA: 0x4351950 Offset: 0x4351950 VA: 0x4351950
	public int get_CurrentSpectatorCount() { }

	// RVA: 0x43519E0 Offset: 0x43519E0 VA: 0x43519E0
	public int get_CurrentGroupCount() { }

	// RVA: 0x4351A78 Offset: 0x4351A78 VA: 0x4351A78
	public void RequestSyncOptionalMapResStatus(ERoom.PlayerPatchOptionalResStatus status) { }

	// RVA: 0x4351EA4 Offset: 0x4351EA4 VA: 0x4351EA4
	public void RequestRoomList(ERoom.TabType tabType, ulong id = 0, List<int> gameModes, string code, ulong esportsId = 0) { }

	// RVA: 0x4352368 Offset: 0x4352368 VA: 0x4352368
	private bool IsDefaultRoomName(string name) { }

	// RVA: 0x4352540 Offset: 0x4352540 VA: 0x4352540
	public void RequestCreateRoom(RoomParams param, ECustomRoomAutoCreate autoCreate = 0) { }

	// RVA: 0x4352F5C Offset: 0x4352F5C VA: 0x4352F5C
	public void RequestGroupCreateRoom(RoomParams param, ECustomRoomAutoCreate autoCreate = 0) { }

	// RVA: 0x43537C0 Offset: 0x43537C0 VA: 0x43537C0
	public string TakePendingWorkshopCreateCode() { }

	// RVA: 0x435382C Offset: 0x435382C VA: 0x435382C
	public void RequestChangeRoom(RoomParams param) { }

	// RVA: 0x4353CB8 Offset: 0x4353CB8 VA: 0x4353CB8
	public bool get_IsPresetQuickJoinPending() { }

	// RVA: 0x4353D18 Offset: 0x4353D18 VA: 0x4353D18
	public bool RequestQuickJoinRoom(uint presetId, uint roomType, object requestToken) { }

	// RVA: 0x434F384 Offset: 0x434F384 VA: 0x434F384
	public void CompletePresetQuickJoin(bool noRoom = false) { }

	// RVA: 0x4354B78 Offset: 0x4354B78 VA: 0x4354B78
	public void OnPresetQuickJoinError(EProtocol.Proto protocol, uint cmd) { }

	// RVA: 0x4353F94 Offset: 0x4353F94 VA: 0x4353F94
	public void RequestJoinRoom(ulong id, string code = "", string name = "", string nameAbbr = "", bool solo = false, bool skipTickCheck = false, ulong inviterid = 0, uint roomType = 0, ECustomRoomJoinType joinType = 1, ECustomRoomJoinScene joinScene = 0, EUGCScene ugcScene = 0, string roomqrcode = "", string recruitCode = "", uint channelType = 1, Nullable<uint> quickJoinPresetId) { }

	// RVA: 0x435522C Offset: 0x435522C VA: 0x435522C
	public void RequestJoinFriendRoom(ulong id, uint roomType, ulong friendId) { }

	// RVA: 0x4355710 Offset: 0x4355710 VA: 0x4355710
	public void RequestJoinRoomDirectly(ulong id, ERoom.Type roomType) { }

	// RVA: 0x4355C64 Offset: 0x4355C64 VA: 0x4355C64
	public void RequestJoinRoomByQRCode(ulong id, ERoom.Type roomType, string roomQRCode) { }

	// RVA: 0x4355D7C Offset: 0x4355D7C VA: 0x4355D7C
	public void RequestUpdateRoomHostLastActiveTime() { }

	// RVA: 0x4355F28 Offset: 0x4355F28 VA: 0x4355F28
	public void UpdateRoomHostLastInactiveTime(long lastInactiveTime) { }

	// RVA: 0x4355F90 Offset: 0x4355F90 VA: 0x4355F90
	public void RequestRemind() { }

	// RVA: 0x435614C Offset: 0x435614C VA: 0x435614C
	public void InvitationRequestJoinRoom(ulong id, bool skipTickCheck, ulong inviterid, uint map, uint mode, uint roomtype) { }

	// RVA: 0x4356258 Offset: 0x4356258 VA: 0x4356258
	public void RequestSpectateRoom(ulong id, string code = "", bool solo = false, uint roomType = 0) { }

	// RVA: 0x43566EC Offset: 0x43566EC VA: 0x43566EC
	public void RequestSpectateUGCRoom(ulong accountId, ulong roomId) { }

	// RVA: 0x4356C18 Offset: 0x4356C18 VA: 0x4356C18
	public void RequestRoomInfo(ulong id, ERoom.Type roomType, bool openRoom = true) { }

	// RVA: 0x4356D64 Offset: 0x4356D64 VA: 0x4356D64
	public void CheckWorkshopMapStateOrMatchSuccess() { }

	// RVA: 0x4357044 Offset: 0x4357044 VA: 0x4357044
	public void RequestWorkshopTimeoutOrMatchSuccess(bool request) { }

	// RVA: 0x43571B4 Offset: 0x43571B4 VA: 0x43571B4
	public void RequestWorkshopTimeout() { }

	// RVA: 0x435730C Offset: 0x435730C VA: 0x435730C
	public void RequestLeaveRoom() { }

	// RVA: 0x4357920 Offset: 0x4357920 VA: 0x4357920
	public void RequestBatchLeaveRoom(ulong id) { }

	// RVA: 0x4357CFC Offset: 0x4357CFC VA: 0x4357CFC
	public void RequestStartGame(ulong id) { }

	// RVA: 0x4357ECC Offset: 0x4357ECC VA: 0x4357ECC
	public void ClearMatchSucNotify() { }

	// RVA: 0x4357F2C Offset: 0x4357F2C VA: 0x4357F2C
	public void RequsetCountDown(ulong id, uint time) { }

	// RVA: 0x4358100 Offset: 0x4358100 VA: 0x4358100
	public void SetWaitMatchAction(Action match) { }

	// RVA: 0x4356F18 Offset: 0x4356F18 VA: 0x4356F18
	public bool IsWorkshopStartCancelledForVersionUpdate() { }

	// RVA: 0x4357E74 Offset: 0x4357E74 VA: 0x4357E74
	private void ResetWorkshopStartCancellation() { }

	// RVA: 0x4358240 Offset: 0x4358240 VA: 0x4358240
	private void ResetWorkshopCancellationForRoomState(uint previousState, uint nextState) { }

	// RVA: 0x4358358 Offset: 0x4358358 VA: 0x4358358
	public bool ShouldShowRoomMatchmaking() { }

	// RVA: 0x4358458 Offset: 0x4358458 VA: 0x4358458
	public bool TryHandleWorkshopRoomMatchmakingCancelError(uint errCode) { }

	// RVA: 0x43585A4 Offset: 0x43585A4 VA: 0x43585A4
	public void CancelWorkshopStartForVersionUpdate() { }

	// RVA: 0x43588C0 Offset: 0x43588C0 VA: 0x43588C0
	public void ResumeWorkshopStartAfterVersionUpdate() { }

	// RVA: 0x4358A58 Offset: 0x4358A58 VA: 0x4358A58
	public bool NeewWaitLoadingGame() { }

	// RVA: 0x4358B60 Offset: 0x4358B60 VA: 0x4358B60
	public bool IsTimeoutOfUGCRoomMatch() { }

	// RVA: 0x4358BDC Offset: 0x4358BDC VA: 0x4358BDC
	public void RequestDropMatch(EDropMatchReason reason, ulong matchId) { }

	// RVA: 0x4358DF4 Offset: 0x4358DF4 VA: 0x4358DF4
	public void RequestSetReady(bool ready) { }

	// RVA: 0x4358F28 Offset: 0x4358F28 VA: 0x4358F28
	public void RequestSwitchSeat(ulong account_id, ERoom.PlayerRole role = 1, uint teamIndex = 0, uint memberIndex = 0) { }

	// RVA: 0x4359098 Offset: 0x4359098 VA: 0x4359098
	public void RequestSwitchGroup(int from, int to) { }

	// RVA: 0x435924C Offset: 0x435924C VA: 0x435924C
	public void RequestInvite(ulong account_id, bool needAutoAcpt = false) { }

	// RVA: 0x4359380 Offset: 0x4359380 VA: 0x4359380
	public void RequestRefuseReq(ulong account_id) { }

	// RVA: 0x4359530 Offset: 0x4359530 VA: 0x4359530
	public void RequestUpdateMaps(List<uint> maps) { }

	// RVA: 0x43596D0 Offset: 0x43596D0 VA: 0x43596D0
	public void RequestRoomCreateRules() { }

	// RVA: 0x4359810 Offset: 0x4359810 VA: 0x4359810
	public void RequestKickPlayer(ulong id) { }

	// RVA: 0x4357478 Offset: 0x4357478 VA: 0x4357478
	public void ClearData(string ctx, bool isByDisconnected = false) { }

	// RVA: 0x4355AF0 Offset: 0x4355AF0 VA: 0x4355AF0
	private void ClearRoomHangupState() { }

	// RVA: 0x435997C Offset: 0x435997C VA: 0x435997C
	public void ReportCustomRoomIdToSocialHall(bool force = false) { }

	// RVA: 0x4359C1C Offset: 0x4359C1C VA: 0x4359C1C
	public void UpdateRoomList(RoomListRes infos) { }

	// RVA: 0x435A0A0 Offset: 0x435A0A0 VA: 0x435A0A0
	private void UpdatePresetRoomList(uint presetId, RoomListRes infos) { }

	// RVA: 0x435A4C0 Offset: 0x435A4C0 VA: 0x435A4C0
	public void ClearRoomList() { }

	// RVA: 0x435A550 Offset: 0x435A550 VA: 0x435A550
	public void RecordFailJoinRoom(ERoom.Type type, ulong roomID) { }

	// RVA: 0x4359918 Offset: 0x4359918 VA: 0x4359918
	public void RecordRoomLoadoutSnapshot(int planIndex) { }

	// RVA: 0x435A718 Offset: 0x435A718 VA: 0x435A718
	public void ClearReconnectRoomFlag() { }

	// RVA: 0x435A770 Offset: 0x435A770 VA: 0x435A770
	private void UpdateRoomInfo(RoomInfo info, bool isReconnect = false, bool isPresetChange = false) { }

	// RVA: 0x435BEE4 Offset: 0x435BEE4 VA: 0x435BEE4
	public void CheckLevelVisualStyleUpdate() { }

	// RVA: 0x435C530 Offset: 0x435C530 VA: 0x435C530
	public EGameVoiceListenMode get_CurrentSpeakerMode() { }

	// RVA: 0x435C588 Offset: 0x435C588 VA: 0x435C588
	public void set_CurrentSpeakerMode(EGameVoiceListenMode value) { }

	// RVA: 0x435C5F0 Offset: 0x435C5F0 VA: 0x435C5F0
	public EGameVoiceListenMode get_PreSpeakerMode() { }

	// RVA: 0x435C650 Offset: 0x435C650 VA: 0x435C650
	public EGameVoiceListenMode get_CurrentMicMode() { }

	// RVA: 0x435C708 Offset: 0x435C708 VA: 0x435C708
	public void set_CurrentMicMode(EGameVoiceListenMode value) { }

	// RVA: 0x435C768 Offset: 0x435C768 VA: 0x435C768
	public bool UseTeamVoiceChat() { }

	// RVA: 0x435C854 Offset: 0x435C854 VA: 0x435C854
	public bool EnableRoomVoiceChat() { }

	// RVA: 0x435CB40 Offset: 0x435CB40 VA: 0x435CB40
	public void UpdateCreateRoomInfo(RoomInfo info) { }

	// RVA: 0x435CCE4 Offset: 0x435CCE4 VA: 0x435CCE4
	public void UpdateBatchCreateRoomInfo(RoomInfo info) { }

	// RVA: 0x435CE4C Offset: 0x435CE4C VA: 0x435CE4C
	public void BatchJoinRoom(ulong id) { }

	// RVA: 0x435D14C Offset: 0x435D14C VA: 0x435D14C
	public bool IsUGCAdvanceRoom() { }

	// RVA: 0x435D284 Offset: 0x435D284 VA: 0x435D284
	private string GetChangedParams(RoomInfo info) { }

	// RVA: 0x435DDD4 Offset: 0x435DDD4 VA: 0x435DDD4
	public void IsChangeParams(RoomInfo resdata) { }

	// RVA: 0x435DFF8 Offset: 0x435DFF8 VA: 0x435DFF8
	public static bool IsRoomInvitationBlocked(ERoom.Type roomType) { }

	// RVA: 0x435E0C8 Offset: 0x435E0C8 VA: 0x435E0C8
	public void UpdateCurrentRoomInfo(RoomInfo info, bool checkSeat = false, bool isReconnect = false, bool isPresetChange = false) { }

	// RVA: 0x435E46C Offset: 0x435E46C VA: 0x435E46C
	public void CheckPlayersWhoEquipRepeatActiveSkillInGroup() { }

	// RVA: 0x435EF58 Offset: 0x435EF58 VA: 0x435EF58
	public void CancelCheckRepeatActiveSkill() { }

	// RVA: 0x435F020 Offset: 0x435F020 VA: 0x435F020
	public void CacheGroupNameAndAbbrName() { }

	// RVA: 0x435F29C Offset: 0x435F29C VA: 0x435F29C
	public void RefreshWorkshopVersionUI() { }

	// RVA: 0x4354DD0 Offset: 0x4354DD0 VA: 0x4354DD0
	private long GetWorkshopVersionForRoomRequest(ulong id, uint roomType) { }

	// RVA: 0x435F414 Offset: 0x435F414 VA: 0x435F414
	public void UpdateCurrentOptionalMapResState(RoomSyncPatchOptionalResStatusNtf resData) { }

	// RVA: 0x435FA60 Offset: 0x435FA60 VA: 0x435FA60
	public void UpdateCurrentReadyState(RoomInfo roomInfo, List<RoomPlayerInfo> players, bool needNotify) { }

	// RVA: 0x435FF88 Offset: 0x435FF88 VA: 0x435FF88
	public void UpdateRoomState(RoomInfo roomInfo, RoomStateNtf state, bool needNotify) { }

	// RVA: 0x4360144 Offset: 0x4360144 VA: 0x4360144
	public void UpdateRoomPlayerAvailableMaps(RoomInfo roomInfo, RoomChangeAvailableMapsNtf info, bool needNotify) { }

	// RVA: 0x4360540 Offset: 0x4360540 VA: 0x4360540
	public void UpdateRoom() { }

	// RVA: 0x435B780 Offset: 0x435B780 VA: 0x435B780
	private RoomPlayerInfo FindMyPlayerInfoFromRoomInfo() { }

	// RVA: 0x4360670 Offset: 0x4360670 VA: 0x4360670
	public List<RoomPlayerInfo> GetRoomPlayers(bool includeSpectators = true, bool includeSelf = true) { }

	// RVA: 0x4360C44 Offset: 0x4360C44 VA: 0x4360C44
	public bool IsValidLeaguePlayer(uint groupMode) { }

	// RVA: 0x4360EBC Offset: 0x4360EBC VA: 0x4360EBC
	public bool CheckIsValidUser() { }

	// RVA: 0x436133C Offset: 0x436133C VA: 0x436133C
	public bool IsRoomMaster() { }

	// RVA: 0x43613F4 Offset: 0x43613F4 VA: 0x43613F4
	public bool IsRoomPartner() { }

	// RVA: 0x43614AC Offset: 0x43614AC VA: 0x43614AC
	public bool IsValidPCUser() { }

	// RVA: 0x4361528 Offset: 0x4361528 VA: 0x4361528
	public bool IsMobileRoomMaster() { }

	// RVA: 0x43615D8 Offset: 0x43615D8 VA: 0x43615D8
	public bool CheckEmptySeat(out uint teamIndex, out uint memberIndex) { }

	// RVA: 0x4361794 Offset: 0x4361794 VA: 0x4361794
	public bool IsNeedLeaveNew(List<RoomPlayerInfo> players) { }

	// RVA: 0x4361B6C Offset: 0x4361B6C VA: 0x4361B6C
	public bool IsSelf(ulong id) { }

	// RVA: 0x4361980 Offset: 0x4361980 VA: 0x4361980
	public bool ContainSelf(List<RoomPlayerInfo> infos) { }

	// RVA: 0x435C4D0 Offset: 0x435C4D0 VA: 0x435C4D0
	public bool IsCreater() { }

	// RVA: 0x4361C3C Offset: 0x4361C3C VA: 0x4361C3C
	public bool IsPlayer() { }

	// RVA: 0x4361C9C Offset: 0x4361C9C VA: 0x4361C9C
	public bool IsSpectator() { }

	// RVA: 0x4361CFC Offset: 0x4361CFC VA: 0x4361CFC
	public bool IsGroupLeader() { }

	// RVA: 0x4361DC4 Offset: 0x4361DC4 VA: 0x4361DC4
	public bool NeedShowReadyBtn() { }

	// RVA: 0x4361F1C Offset: 0x4361F1C VA: 0x4361F1C
	public bool NeedShowRemindBtn() { }

	// RVA: 0x4362094 Offset: 0x4362094 VA: 0x4362094
	public bool IsReadyBtnEnabled() { }

	// RVA: 0x436210C Offset: 0x436210C VA: 0x436210C
	public bool CurrentReadyState() { }

	// RVA: 0x4362178 Offset: 0x4362178 VA: 0x4362178
	public void OnCustomRoomDismissed(ERoom.DismissReason reason, bool forceCloseToLobby = false) { }

	// RVA: 0x43624E0 Offset: 0x43624E0 VA: 0x43624E0
	public void DispatchCloseCustomRoomUI(bool forceCloseToLobby, bool keepEsportsWebView = false) { }

	// RVA: 0x434ADE4 Offset: 0x434ADE4 VA: 0x434ADE4
	public bool IsInRoom() { }

	// RVA: 0x43626A8 Offset: 0x43626A8 VA: 0x43626A8
	public bool IsInUGCRoomMatchMaking() { }

	// RVA: 0x4361E58 Offset: 0x4361E58 VA: 0x4361E58
	public bool IsInLeagueRoom() { }

	// RVA: 0x4362714 Offset: 0x4362714 VA: 0x4362714
	public bool IsCasualLikeRoom(ERoom.Type type) { }

	// RVA: 0x4362784 Offset: 0x4362784 VA: 0x4362784
	public bool IsOBSwitchSeatEnabled() { }

	// RVA: 0x43627EC Offset: 0x43627EC VA: 0x43627EC
	public bool CanJoinMyRoom(BaseProfileInfo info) { }

	// RVA: 0x4362898 Offset: 0x4362898 VA: 0x4362898
	public bool IsMyRoomFull() { }

	// RVA: 0x4362988 Offset: 0x4362988 VA: 0x4362988
	public bool IsClanOrCasualRoom() { }

	// RVA: 0x4354D6C Offset: 0x4354D6C VA: 0x4354D6C
	public bool IsCasualRoomType(uint type) { }

	// RVA: 0x43629E8 Offset: 0x43629E8 VA: 0x43629E8
	public bool IsLeagueRoomType(uint type) { }

	// RVA: 0x4361FD4 Offset: 0x4361FD4 VA: 0x4361FD4
	public bool IsCasualRoom() { }

	// RVA: 0x435CADC Offset: 0x435CADC VA: 0x435CADC
	public bool IsWorkshopRoom(ERoom.Type type) { }

	// RVA: 0x4358180 Offset: 0x4358180 VA: 0x4358180
	public bool IsInWorkshopRoom() { }

	// RVA: 0x4362A50 Offset: 0x4362A50 VA: 0x4362A50
	public bool IsInUGCHalfwayJoinRoom() { }

	// RVA: 0x4355A30 Offset: 0x4355A30 VA: 0x4355A30
	public bool IsInTournamentRoom() { }

	// RVA: 0x4362AE4 Offset: 0x4362AE4 VA: 0x4362AE4
	public bool IsInRushingPetsRoom() { }

	// RVA: 0x4362BAC Offset: 0x4362BAC VA: 0x4362BAC
	public bool IsInSocialIslandRoom() { }

	// RVA: 0x4362C88 Offset: 0x4362C88 VA: 0x4362C88
	public bool IsCheatcodeRoom() { }

	// RVA: 0x435CA74 Offset: 0x435CA74 VA: 0x435CA74
	public bool IsLeagueRoom(ERoom.Type type) { }

	// RVA: 0x4362CE8 Offset: 0x4362CE8 VA: 0x4362CE8
	public bool NeedShowQuickStartBtn() { }

	// RVA: 0x4362DB0 Offset: 0x4362DB0 VA: 0x4362DB0
	public bool IsInSpectatorSeat() { }

	// RVA: 0x4362FBC Offset: 0x4362FBC VA: 0x4362FBC
	public bool CheckIsValidSpectatorNumSetting(uint num) { }

	// RVA: 0x4363034 Offset: 0x4363034 VA: 0x4363034
	public ulong GetNotReadyMemberId() { }

	// RVA: 0x434E194 Offset: 0x434E194 VA: 0x434E194
	public string GetNameById(ulong id) { }

	// RVA: 0x4363458 Offset: 0x4363458 VA: 0x4363458
	public RoomPlayerInfo GetCurRoomPlayerInfoById(ulong id) { }

	// RVA: 0x4363868 Offset: 0x4363868 VA: 0x4363868
	public bool CheckIsValidPlayerNumSetting(uint num) { }

	// RVA: 0x4363958 Offset: 0x4363958 VA: 0x4363958
	public bool IsPlayerNumValid() { }

	// RVA: 0x4363CDC Offset: 0x4363CDC VA: 0x4363CDC
	private bool CheckBPRoomTeamValid() { }

	// RVA: 0x4364038 Offset: 0x4364038 VA: 0x4364038
	public bool IsBPTeamCheckFailed() { }

	// RVA: 0x4363A20 Offset: 0x4363A20 VA: 0x4363A20
	public uint GetValidPlayerNum() { }

	// RVA: 0x43640C4 Offset: 0x43640C4 VA: 0x43640C4
	public bool IsPlayerMapsAllAvailable() { }

	// RVA: 0x4364324 Offset: 0x4364324 VA: 0x4364324
	public bool IsObserverMapsAllAvailable() { }

	// RVA: 0x4364538 Offset: 0x4364538 VA: 0x4364538
	public void SetReopenId(ulong id) { }

	// RVA: 0x43645A0 Offset: 0x43645A0 VA: 0x43645A0
	public void ResetReopenId() { }

	// RVA: 0x4364600 Offset: 0x4364600 VA: 0x4364600
	public void SaveOpenRoomId(ulong id) { }

	// RVA: 0x436465C Offset: 0x436465C VA: 0x436465C
	public void LogRoomId(ulong id) { }

	// RVA: 0x43646B8 Offset: 0x43646B8 VA: 0x43646B8
	public void LogBatchMatchId(ulong id) { }

	// RVA: 0x4364714 Offset: 0x4364714 VA: 0x4364714
	public void SetSelected(int index) { }

	// RVA: 0x4364774 Offset: 0x4364774 VA: 0x4364774
	public int GetSelected() { }

	// RVA: 0x43647CC Offset: 0x43647CC VA: 0x43647CC
	public void ClearSelected() { }

	// RVA: 0x4364828 Offset: 0x4364828 VA: 0x4364828
	public bool HasSelected() { }

	// RVA: 0x4364888 Offset: 0x4364888 VA: 0x4364888
	public string GetGroupName(int index) { }

	// RVA: 0x4364964 Offset: 0x4364964 VA: 0x4364964
	public bool IsEnableVoice() { }

	// RVA: 0x4364A6C Offset: 0x4364A6C VA: 0x4364A6C
	public EInventory.ItemSubType GetRoomCardTypeByRoomType() { }

	// RVA: 0x4364BF0 Offset: 0x4364BF0 VA: 0x4364BF0
	public int get_PlayerPrefCheatCode() { }

	// RVA: 0x4364D24 Offset: 0x4364D24 VA: 0x4364D24
	public void set_PlayerPrefCheatCode(int value) { }

	// RVA: 0x4364E6C Offset: 0x4364E6C VA: 0x4364E6C
	public bool SwitchValidCheck(int from, int to) { }

	// RVA: 0x4354CCC Offset: 0x4354CCC VA: 0x4354CCC
	public bool get_IsForbiddenJoinRoom() { }

	// RVA: 0x43651E0 Offset: 0x43651E0 VA: 0x43651E0
	public void OnRoomAfkPunishNtfFromTeam(RoomAfkPunishNtf ntf) { }

	// RVA: 0x43658E8 Offset: 0x43658E8 VA: 0x43658E8
	public void OnRoomAfkPunishNtf(long time) { }

	// RVA: 0x4365948 Offset: 0x4365948 VA: 0x4365948
	public bool IsInBatchRoom() { }

	// RVA: 0x43659D0 Offset: 0x43659D0 VA: 0x43659D0
	public bool IsInCurrentBatchRoom(ulong id) { }

	// RVA: 0x4365A98 Offset: 0x4365A98 VA: 0x4365A98
	public bool IsMyBatchRoom(ulong id) { }

	// RVA: 0x4357A60 Offset: 0x4357A60 VA: 0x4357A60
	public void ClearBatchData(ulong roomid, ERoom.DismissReason reason) { }

	// RVA: 0x4365BC4 Offset: 0x4365BC4 VA: 0x4365BC4
	public void UpdateBatchRoomInfo(RoomInfo roomInfo) { }

	// RVA: 0x4365E5C Offset: 0x4365E5C VA: 0x4365E5C
	public void UpdateBatchRoomState(RoomStateNtf state) { }

	// RVA: 0x4366098 Offset: 0x4366098 VA: 0x4366098
	public void UpdateBatchRoomReadyState(ulong roomid, List<RoomPlayerInfo> players) { }

	// RVA: 0x43662C4 Offset: 0x43662C4 VA: 0x43662C4
	public int GetBatchRoomCount() { }

	// RVA: 0x436634C Offset: 0x436634C VA: 0x436634C
	public void UpdateBatchRoomPlayerAvailableMaps(RoomChangeAvailableMapsNtf info) { }

	[CompilerGenerated]
	// RVA: 0x4366588 Offset: 0x4366588 VA: 0x4366588
	public bool get_ADCSEnabled() { }

	[CompilerGenerated]
	// RVA: 0x4366590 Offset: 0x4366590 VA: 0x4366590
	public void set_ADCSEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4366598 Offset: 0x4366598 VA: 0x4366598
	public int get_AdCSEcoRound() { }

	[CompilerGenerated]
	// RVA: 0x43665A0 Offset: 0x43665A0 VA: 0x43665A0
	public void set_AdCSEcoRound(int value) { }

	[CompilerGenerated]
	// RVA: 0x43665A8 Offset: 0x43665A8 VA: 0x43665A8
	public bool get_ADCSMapEnabled() { }

	[CompilerGenerated]
	// RVA: 0x43665B0 Offset: 0x43665B0 VA: 0x43665B0
	public void set_ADCSMapEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x43665B8 Offset: 0x43665B8 VA: 0x43665B8
	public uint get_ADCSMap() { }

	[CompilerGenerated]
	// RVA: 0x43665C0 Offset: 0x43665C0 VA: 0x43665C0
	public void set_ADCSMap(uint value) { }

	// RVA: 0x43665C8 Offset: 0x43665C8 VA: 0x43665C8
	public void ResetAdCSEcoRound() { }

	// RVA: 0x435AFEC Offset: 0x435AFEC VA: 0x435AFEC
	public void InitDefaultCSSettingFromConfig(bool initRound = true) { }

	// RVA: 0x4366A40 Offset: 0x4366A40 VA: 0x4366A40
	public void InitMapSetting(bool initRound = true) { }

	[IDTag(1)]
	// RVA: 0x435BB88 Offset: 0x435BB88 VA: 0x435BB88
	public void InitCSShopSettingFromBytes() { }

	[IDTag(0)]
	// RVA: 0x4366B40 Offset: 0x4366B40 VA: 0x4366B40
	public void InitCSShopSettingFromBytes(byte[] settings) { }

	[IDTag(1)]
	// RVA: 0x435BC64 Offset: 0x435BC64 VA: 0x435BC64
	public void InitADCSMapSettingFromBytes() { }

	[IDTag(0)]
	// RVA: 0x43673CC Offset: 0x43673CC VA: 0x43673CC
	public void InitADCSMapSettingFromBytes(byte[] settings) { }

	// RVA: 0x435BCE0 Offset: 0x435BCE0 VA: 0x435BCE0
	public void InitSpectatorSettingFromBytes() { }

	// RVA: 0x436773C Offset: 0x436773C VA: 0x436773C
	public int GetCSShopSettingValueByIndex(uint index) { }

	// RVA: 0x43677E4 Offset: 0x43677E4 VA: 0x43677E4
	public void SetCSShopSettingValueByIndex(uint index, int val) { }

	// RVA: 0x4367898 Offset: 0x4367898 VA: 0x4367898
	public bool GetCSShopSettingCheckByIndex(uint index) { }

	// RVA: 0x4367A68 Offset: 0x4367A68 VA: 0x4367A68
	public void SetCSShopSettingCheckByIndex(uint index, bool check) { }

	// RVA: 0x4367B14 Offset: 0x4367B14 VA: 0x4367B14
	public void SetCSShopSettingCheckByIndexWithGroupUpdate(uint index, bool check) { }

	// RVA: 0x4367C60 Offset: 0x4367C60 VA: 0x4367C60
	public int GetCSRoundValueByIndex(int index) { }

	// RVA: 0x4367D08 Offset: 0x4367D08 VA: 0x4367D08
	public void SetCSRoundValueByIndex(int index, int val) { }

	// RVA: 0x4367DBC Offset: 0x4367DBC VA: 0x4367DBC
	public uint GetADCSMapZoneRoundValueByIndex(int index) { }

	// RVA: 0x4367E88 Offset: 0x4367E88 VA: 0x4367E88
	public void SetADCSMapZoneRoundValueByIndex(int index, uint val) { }

	// RVA: 0x4367F3C Offset: 0x4367F3C VA: 0x4367F3C
	public int GetSelectedShopItemCnt(bool hideOnlyShowItem = false) { }

	// RVA: 0x4368154 Offset: 0x4368154 VA: 0x4368154
	public static uint GenerateWereWolvesSettingBitFromMap(int settingNum, int paramCount, Dictionary<uint, uint> paramMap) { }

	// RVA: 0x4368270 Offset: 0x4368270 VA: 0x4368270
	public Dictionary<uint, uint> GenerateWereWolvesSettingMapFromBit() { }

	// RVA: 0x436847C Offset: 0x436847C VA: 0x436847C
	public static uint GenerateRushingPetsSettingBitFromMap(int settingNum, int paramCount, Dictionary<uint, uint> paramMap) { }

	// RVA: 0x4368598 Offset: 0x4368598 VA: 0x4368598
	public Dictionary<uint, uint> GenerateRushingPetsSettingMapFromBit() { }

	// RVA: 0x43687AC Offset: 0x43687AC VA: 0x43687AC
	public ESocial.Language get_WereWolvesRoomLanguage() { }

	// RVA: 0x4349D98 Offset: 0x4349D98 VA: 0x4349D98
	private byte[] GenerateADCSSettingBytes() { }

	// RVA: 0x434A514 Offset: 0x434A514 VA: 0x434A514
	private byte[] GenerateADCSMapZoneSettingBytes() { }

	// RVA: 0x4352E58 Offset: 0x4352E58 VA: 0x4352E58
	private byte[] GenerateSpectatorSettingBytes() { }

	[CompilerGenerated]
	// RVA: 0x4368824 Offset: 0x4368824 VA: 0x4368824
	public int get_ScoreVisible() { }

	[CompilerGenerated]
	// RVA: 0x436882C Offset: 0x436882C VA: 0x436882C
	public void set_ScoreVisible(int value) { }

	[CompilerGenerated]
	// RVA: 0x4368834 Offset: 0x4368834 VA: 0x4368834
	public int get_OBSwitchSeatEnabled() { }

	[CompilerGenerated]
	// RVA: 0x436883C Offset: 0x436883C VA: 0x436883C
	public void set_OBSwitchSeatEnabled(int value) { }

	// RVA: 0x4368844 Offset: 0x4368844 VA: 0x4368844
	public void RequestRoomMatchMakingGame() { }

	// RVA: 0x4368C08 Offset: 0x4368C08 VA: 0x4368C08
	public void RequestStopRoomMatchMakingGame() { }

	[CompilerGenerated]
	// RVA: 0x4368DE8 Offset: 0x4368DE8 VA: 0x4368DE8
	public bool get_IsAutoLeaveGroup() { }

	[CompilerGenerated]
	// RVA: 0x4368DF0 Offset: 0x4368DF0 VA: 0x4368DF0
	public void set_IsAutoLeaveGroup(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4368DF8 Offset: 0x4368DF8 VA: 0x4368DF8
	public bool get_IsCLSourceNewbieFlow() { }

	[CompilerGenerated]
	// RVA: 0x4368E00 Offset: 0x4368E00 VA: 0x4368E00
	public void set_IsCLSourceNewbieFlow(bool value) { }

	// RVA: 0x4368E08 Offset: 0x4368E08 VA: 0x4368E08
	public bool RequestStartLobbyMatchMakingGame() { }

	// RVA: 0x4369D3C Offset: 0x4369D3C VA: 0x4369D3C
	public static MatchClientInfo GetMatchClientInfo() { }

	// RVA: 0x436998C Offset: 0x436998C VA: 0x436998C
	public static bool GetRoomMatchMakingHalfwayjoinEnabled(EMatch.RoomMatchmakingType type) { }

	// RVA: 0x436A078 Offset: 0x436A078 VA: 0x436A078
	public bool RequestStopLobbyMatchMakingGame() { }

	// RVA: 0x4364B9C Offset: 0x4364B9C VA: 0x4364B9C
	public EInventory.ItemSubType GetUGCRoomCardType() { }

	// RVA: 0x436A1A4 Offset: 0x436A1A4 VA: 0x436A1A4
	public CSSharedItemData GetCSSharedItemDataByCardType(EInventory.ItemSubType cardType = 0) { }

	// RVA: 0x436A298 Offset: 0x436A298 VA: 0x436A298
	public void UpdateRoomCustomParams(byte[] res, bool changeMap = true, string workshopCode = "") { }

	// RVA: 0x436A734 Offset: 0x436A734 VA: 0x436A734
	public bool IsTwoCustomParamsEqual(JJPFICKGFLK a, JJPFICKGFLK b) { }

	// RVA: 0x436AA40 Offset: 0x436AA40 VA: 0x436AA40
	public string GetRoomCustomParamsValueString(JJPFICKGFLK data) { }

	// RVA: 0x436B438 Offset: 0x436B438 VA: 0x436B438
	public void RequestRoomParamsData(string code) { }

	// RVA: 0x436B1F4 Offset: 0x436B1F4 VA: 0x436B1F4
	public void RequestRoomParamsLoc(string url, string workshopCode) { }

	// RVA: 0x436B350 Offset: 0x436B350 VA: 0x436B350
	public string GetRoomParamsLoc(string key, string defaultText = "") { }

	// RVA: 0x436B78C Offset: 0x436B78C VA: 0x436B78C
	public void RefreshCurrentRoomParamsLoc(byte[] data) { }

	// RVA: 0x436BA44 Offset: 0x436BA44 VA: 0x436BA44
	public IKKNEDGDNIN CloneRoomCustomParamsSettingData(IKKNEDGDNIN data) { }

	// RVA: 0x436BCB8 Offset: 0x436BCB8 VA: 0x436BCB8
	private JJPFICKGFLK CloneRoomCustomParamData(JJPFICKGFLK param) { }

	[IDTag(1)]
	// RVA: 0x436C768 Offset: 0x436C768 VA: 0x436C768
	public void CachePlatformDetail(UINavigationUtil.UINavigationFrom from, string from_info) { }

	[IDTag(0)]
	// RVA: 0x436C8AC Offset: 0x436C8AC VA: 0x436C8AC
	public void CachePlatformDetail(EUGCScene scene, SceneEditSlotInfo slotInfo) { }

	// RVA: 0x436CC58 Offset: 0x436CC58 VA: 0x436CC58
	public void OnWorkshopHalfwayJoinNtf(RoomWorkshopFriendGameJoinNtf ntf) { }

	// RVA: 0x436CED4 Offset: 0x436CED4 VA: 0x436CED4
	internal RoomPlatformDetail GetCurrentPlatformDetail() { }

	// RVA: 0x436CF2C Offset: 0x436CF2C VA: 0x436CF2C
	public bool TryReconnectMatchAfterLogin(Action onOK, Action onCancel) { }

	// RVA: 0x436D500 Offset: 0x436D500 VA: 0x436D500
	public void OnRevCountdownNtf(RoomCountDownNtf resData) { }

	// RVA: 0x4366624 Offset: 0x4366624 VA: 0x4366624
	private void RecordInCustomCSShopUpgradeGroupsOnInit(RoomCreateCSShopData data) { }

	// RVA: 0x436D624 Offset: 0x436D624 VA: 0x436D624
	public void .ctor() { }

	// RVA: 0x436DF6C Offset: 0x436DF6C VA: 0x436DF6C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x436E024 Offset: 0x436E024 VA: 0x436E024
	private void <RequestPlayerRoomStats>b__215_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x436E178 Offset: 0x436E178 VA: 0x436E178
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x436E180 Offset: 0x436E180 VA: 0x436E180
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x436E188 Offset: 0x436E188 VA: 0x436E188
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RoomPlayerCustomPresetDetail // TypeDefIndex: 24322
{

	// Fields
	public RoomCreateReq presetReq; // 0x10

	// Methods

	// RVA: 0x436E298 Offset: 0x436E298 VA: 0x436E298
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECustomRoomGameSetting // TypeDefIndex: 24323
{

	// Fields
	public int value__; // 0x0
	public const UIModelCustomRoom.ECustomRoomGameSetting None = 0;
	public const UIModelCustomRoom.ECustomRoomGameSetting Revive = 1;
	public const UIModelCustomRoom.ECustomRoomGameSetting HP = 2;
	public const UIModelCustomRoom.ECustomRoomGameSetting EP = 3;
	public const UIModelCustomRoom.ECustomRoomGameSetting MoveSpeed = 4;
	public const UIModelCustomRoom.ECustomRoomGameSetting JumpHeight = 5;
	public const UIModelCustomRoom.ECustomRoomGameSetting Weather = 6;
	public const UIModelCustomRoom.ECustomRoomGameSetting UnLimitedAmmo = 7;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoFallDamage = 8;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoLoadOut = 9;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoAirDrop = 10;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoSkill = 11;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoVehicles = 12;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoPowerGun = 13;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoUAV = 14;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoBomb = 15;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoZeppelin = 16;
	public const UIModelCustomRoom.ECustomRoomGameSetting HideEnemyCloth = 17;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoHud = 18;
	public const UIModelCustomRoom.ECustomRoomGameSetting FriendDmg = 19;
	public const UIModelCustomRoom.ECustomRoomGameSetting CSRound = 20;
	public const UIModelCustomRoom.ECustomRoomGameSetting CSInitEco = 21;
	public const UIModelCustomRoom.ECustomRoomGameSetting FightClubRound = 22;
	public const UIModelCustomRoom.ECustomRoomGameSetting ShopFlow = 23;
	public const UIModelCustomRoom.ECustomRoomGameSetting UseRandomMap = 24;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoAuxAim = 25;
	public const UIModelCustomRoom.ECustomRoomGameSetting InGameChat = 26;
	public const UIModelCustomRoom.ECustomRoomGameSetting AutoRevival = 27;
	public const UIModelCustomRoom.ECustomRoomGameSetting SaveZoneSpeed = 28;
	public const UIModelCustomRoom.ECustomRoomGameSetting SaveZoneDamage = 29;
	public const UIModelCustomRoom.ECustomRoomGameSetting GameMission = 30;
	public const UIModelCustomRoom.ECustomRoomGameSetting SpecialCSEnv = 31;
	public const UIModelCustomRoom.ECustomRoomGameSetting GlobalMission = 32;
	public const UIModelCustomRoom.ECustomRoomGameSetting AirdropType = 33;
	public const UIModelCustomRoom.ECustomRoomGameSetting AFKPunish = 34;
	public const UIModelCustomRoom.ECustomRoomGameSetting HeadShotOnly = 35;
	public const UIModelCustomRoom.ECustomRoomGameSetting SoloActiveSkill = 36;
	public const UIModelCustomRoom.ECustomRoomGameSetting BRWeaponBox = 37;
	public const UIModelCustomRoom.ECustomRoomGameSetting UnLimitedThrowables = 38;
	public const UIModelCustomRoom.ECustomRoomGameSetting PrivilegeVoice = 39;
	public const UIModelCustomRoom.ECustomRoomGameSetting PrivilegeScoreBoard = 40;
	public const UIModelCustomRoom.ECustomRoomGameSetting ItemGenerator = 41;
	public const UIModelCustomRoom.ECustomRoomGameSetting GameAffix = 42;
	public const UIModelCustomRoom.ECustomRoomGameSetting BanPick = 43;
	public const UIModelCustomRoom.ECustomRoomGameSetting TakePhoto = 44;
	public const UIModelCustomRoom.ECustomRoomGameSetting NoHotZone = 45;
	public const UIModelCustomRoom.ECustomRoomGameSetting MoveSafeZone = 46;
	public const UIModelCustomRoom.ECustomRoomGameSetting GunRestriction = 47;
	public const UIModelCustomRoom.ECustomRoomGameSetting HideKillInfo = 48;
	public const UIModelCustomRoom.ECustomRoomGameSetting AccTotalStats = 49;
	public const UIModelCustomRoom.ECustomRoomGameSetting Replay = 50;
	public const UIModelCustomRoom.ECustomRoomGameSetting BackPackLogo = 51;
	public const UIModelCustomRoom.ECustomRoomGameSetting FightReplay = 52;
	public const UIModelCustomRoom.ECustomRoomGameSetting DoubleKillScore = 53;
	public const UIModelCustomRoom.ECustomRoomGameSetting ShowWin = 54;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatGameMode = 128;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatMap = 129;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatPreset = 130;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatGroupMode = 131;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatMaxMembers = 132;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatMaxSpectators = 133;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatMinPlayerLevel = 134;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatDeathSpectate = 135;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatEmulatorCheck = 136;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatContestantRoleCheck = 137;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatHonorChallenge = 138;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatScoreVisible = 139;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatSeatSwitch = 140;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatLimitedEventGameplay = 141;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatAllowAllSkills = 254;
	public const UIModelCustomRoom.ECustomRoomGameSetting ChatDenyAllSkills = 255;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERoomSettingControlType // TypeDefIndex: 24324
{

	// Fields
	public int value__; // 0x0
	public const UIModelCustomRoom.ERoomSettingControlType None = 0;
	public const UIModelCustomRoom.ERoomSettingControlType DropDown = 1;
	public const UIModelCustomRoom.ERoomSettingControlType Toggle = 2;
	public const UIModelCustomRoom.ERoomSettingControlType ThreeStateToggle = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERoomSettingType // TypeDefIndex: 24325
{

	// Fields
	public int value__; // 0x0
	public const UIModelCustomRoom.ERoomSettingType None = 0;
	public const UIModelCustomRoom.ERoomSettingType General = 1;
	public const UIModelCustomRoom.ERoomSettingType Supply = 2;
	public const UIModelCustomRoom.ERoomSettingType Combat = 3;
	public const UIModelCustomRoom.ERoomSettingType Environment = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24326
{

	// Fields
	public static readonly UIModelCustomRoom.<>c <>9; // 0x0
	public static Func<RoomSettingTypeData, bool> <>9__109_0; // 0x8
	public static Func<RoomSettingTypeData, uint> <>9__109_1; // 0x10
	public static Func<RoomSettingTypeData, uint> <>9__109_2; // 0x18
	public static Converter<string, int> <>9__479_0; // 0x20
	public static Converter<string, int> <>9__482_0; // 0x28

	// Methods

	// RVA: 0x436E2A0 Offset: 0x436E2A0 VA: 0x436E2A0
	private static void .cctor() { }

	// RVA: 0x436E304 Offset: 0x436E304 VA: 0x436E304
	public void .ctor() { }

	// RVA: 0x436E30C Offset: 0x436E30C VA: 0x436E30C
	internal bool <EnsureRoomSettingTypeDataLoaded>b__109_0(RoomSettingTypeData data) { }

	// RVA: 0x436E318 Offset: 0x436E318 VA: 0x436E318
	internal uint <EnsureRoomSettingTypeDataLoaded>b__109_1(RoomSettingTypeData data) { }

	// RVA: 0x436E330 Offset: 0x436E330 VA: 0x436E330
	internal uint <EnsureRoomSettingTypeDataLoaded>b__109_2(RoomSettingTypeData data) { }

	// RVA: 0x436E348 Offset: 0x436E348 VA: 0x436E348
	internal int <InitDefaultCSSettingFromConfig>b__479_0(string s) { }

	// RVA: 0x436E354 Offset: 0x436E354 VA: 0x436E354
	internal int <InitCSShopSettingFromBytes>b__482_0(string s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 24327
{

	// Fields
	public UIModelCustomRoom.ERoomSettingType type; // 0x10

	// Methods

	// RVA: 0x436E360 Offset: 0x436E360 VA: 0x436E360
	public void .ctor() { }

	// RVA: 0x436E368 Offset: 0x436E368 VA: 0x436E368
	internal bool <GetRoomSettingTypeDataList>b__0(RoomSettingTypeData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass351_0 // TypeDefIndex: 24328
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x436E38C Offset: 0x436E38C VA: 0x436E38C
	public void .ctor() { }

	// RVA: 0x436E394 Offset: 0x436E394 VA: 0x436E394
	internal bool <BatchJoinRoom>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass361_0 // TypeDefIndex: 24329
{

	// Fields
	public ulong id; // 0x10
	public Predicate<RoomBasicInfo> <>9__0; // 0x18

	// Methods

	// RVA: 0x436E3B8 Offset: 0x436E3B8 VA: 0x436E3B8
	public void .ctor() { }

	// RVA: 0x436E3C0 Offset: 0x436E3C0 VA: 0x436E3C0
	internal bool <GetWorkshopVersionForRoomRequest>b__0(RoomBasicInfo r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass362_0 // TypeDefIndex: 24330
{

	// Fields
	public RoomSyncPatchOptionalResStatusNtf resData; // 0x10
	public Predicate<RoomPlayerInfo> <>9__1; // 0x18

	// Methods

	// RVA: 0x436E3E4 Offset: 0x436E3E4 VA: 0x436E3E4
	public void .ctor() { }

	// RVA: 0x436E3EC Offset: 0x436E3EC VA: 0x436E3EC
	internal bool <UpdateCurrentOptionalMapResState>b__1(RoomPlayerInfo value) { }

	// RVA: 0x436E41C Offset: 0x436E41C VA: 0x436E41C
	internal bool <UpdateCurrentOptionalMapResState>b__0(RoomPlayerInfo value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass363_0 // TypeDefIndex: 24331
{

	// Fields
	public RoomPlayerInfo player; // 0x10

	// Methods

	// RVA: 0x436E44C Offset: 0x436E44C VA: 0x436E44C
	public void .ctor() { }

	// RVA: 0x436E454 Offset: 0x436E454 VA: 0x436E454
	internal bool <UpdateCurrentReadyState>b__0(RoomPlayerInfo p) { }

	// RVA: 0x436E484 Offset: 0x436E484 VA: 0x436E484
	internal bool <UpdateCurrentReadyState>b__1(RoomGroupInfo g) { }

	// RVA: 0x436E4B4 Offset: 0x436E4B4 VA: 0x436E4B4
	internal bool <UpdateCurrentReadyState>b__2(RoomPlayerInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass447_0 // TypeDefIndex: 24332
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x436E4E4 Offset: 0x436E4E4 VA: 0x436E4E4
	public void .ctor() { }

	// RVA: 0x436E4EC Offset: 0x436E4EC VA: 0x436E4EC
	internal bool <IsMyBatchRoom>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass448_0 // TypeDefIndex: 24333
{

	// Fields
	public ulong roomid; // 0x10

	// Methods

	// RVA: 0x436E510 Offset: 0x436E510 VA: 0x436E510
	public void .ctor() { }

	// RVA: 0x436E518 Offset: 0x436E518 VA: 0x436E518
	internal bool <ClearBatchData>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass449_0 // TypeDefIndex: 24334
{

	// Fields
	public RoomInfo roomInfo; // 0x10

	// Methods

	// RVA: 0x436E53C Offset: 0x436E53C VA: 0x436E53C
	public void .ctor() { }

	// RVA: 0x436E544 Offset: 0x436E544 VA: 0x436E544
	internal bool <UpdateBatchRoomInfo>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass450_0 // TypeDefIndex: 24335
{

	// Fields
	public RoomStateNtf state; // 0x10

	// Methods

	// RVA: 0x436E574 Offset: 0x436E574 VA: 0x436E574
	public void .ctor() { }

	// RVA: 0x436E57C Offset: 0x436E57C VA: 0x436E57C
	internal bool <UpdateBatchRoomState>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass451_0 // TypeDefIndex: 24336
{

	// Fields
	public ulong roomid; // 0x10

	// Methods

	// RVA: 0x436E5AC Offset: 0x436E5AC VA: 0x436E5AC
	public void .ctor() { }

	// RVA: 0x436E5B4 Offset: 0x436E5B4 VA: 0x436E5B4
	internal bool <UpdateBatchRoomReadyState>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass453_0 // TypeDefIndex: 24337
{

	// Fields
	public RoomChangeAvailableMapsNtf info; // 0x10

	// Methods

	// RVA: 0x436E5D8 Offset: 0x436E5D8 VA: 0x436E5D8
	public void .ctor() { }

	// RVA: 0x436E5E0 Offset: 0x436E5E0 VA: 0x436E5E0
	internal bool <UpdateBatchRoomPlayerAvailableMaps>b__0(RoomInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass484_0 // TypeDefIndex: 24338
{

	// Fields
	public byte poiid; // 0x10

	// Methods

	// RVA: 0x436E610 Offset: 0x436E610 VA: 0x436E610
	public void .ctor() { }

	// RVA: 0x436E618 Offset: 0x436E618 VA: 0x436E618
	internal bool <InitADCSMapSettingFromBytes>b__0(ADCSMapData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass537_0 // TypeDefIndex: 24339
{

	// Fields
	public UIModelCustomRoom <>4__this; // 0x10
	public string code; // 0x18

	// Methods

	// RVA: 0x436E638 Offset: 0x436E638 VA: 0x436E638
	public void .ctor() { }

	// RVA: 0x436E640 Offset: 0x436E640 VA: 0x436E640
	internal void <RequestRoomParamsData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass548_0 // TypeDefIndex: 24340
{

	// Fields
	public Action onOK; // 0x10
	public Action onCancel; // 0x18
	public int retryCount; // 0x20
	public string key; // 0x28
	public ulong lastMatchId; // 0x30

	// Methods

	// RVA: 0x436E808 Offset: 0x436E808 VA: 0x436E808
	public void .ctor() { }

	// RVA: 0x436E810 Offset: 0x436E810 VA: 0x436E810
	internal void <TryReconnectMatchAfterLogin>b__0() { }

	// RVA: 0x436E934 Offset: 0x436E934 VA: 0x436E934
	internal void <TryReconnectMatchAfterLogin>b__1() { }
}
