// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSceneEdit : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 27109
{

	// Fields
	private const int SCENE_EDIT_SUBSCRIPTION_SLOT_CNT = 50;
	private const int SCENE_EDIT_SHARECODE_LEN = 45;
	private const int SCENE_EDIT_SHARECODESHORT_LEN = 7;
	private const int FIRST_REQ_SELFDOMINFO_CD = 400;
	private const string KEY_REFUSE_SUBSCRIBE_TIME = "refuse_subscribe_time";
	public ulong m_FunnelLogID; // 0x20
	public List<string> FunnelClickBtnNamesLog; // 0x28
	public List<double> FunnelClickTimesLog; // 0x30
	public ulong m_Funnel2LogID; // 0x38
	public List<string> Funnel2ClickBtnNamesLog; // 0x40
	public List<double> Funnel2ClickTimesLog; // 0x48
	private UIWaitingForRequestCircleController m_LoadingUI; // 0x50
	public List<int> m_UGCMapDatas; // 0x58
	public Dictionary<int, ContentPublishChecklistDesc> MapScoreChecklistDesc; // 0x60
	public List<PublishChecklistStatusDesc> MapScoreStatus; // 0x68
	public static readonly string UGCGameModeMapPrefer; // 0x0
	public static readonly string UGCModePre; // 0x8
	public static readonly string UGCMapPre; // 0x10
	public bool TrainingCenterBackToAfterMatch; // 0x70
	public bool InUGCRecommendMapRegisterFlow; // 0x71
	public int TrainingCenterLastPlayedCourseId; // 0x74
	private readonly UIModelSceneEdit.TrainingCenterPendingEnterInfo m_TrainingCenterPendingEnter; // 0x78
	public const int DataChangeParam_TrainingCenterDesc = 1;
	private List<NewbieTrainingCenterDesc> m_TrainingCenterDescs; // 0x80
	private List<NewbieTrainingCenterWikiTabDesc> m_TrainingCenterWikiTabs; // 0x88
	private List<NewbieTrainingCenterWikiDesc> m_TrainingCenterWikis; // 0x90
	[CompilerGenerated]
	private bool <EverHasSomethingToSave>k__BackingField; // 0x98
	[CompilerGenerated]
	private bool <SceneEditGameInitCompleted>k__BackingField; // 0x99
	public const uint PropID_UploadFinish = 1;
	public const uint PropID_DownloadFinish = 2;
	public const uint PropID_RefreshSlotInfo = 4;
	public const uint PropID_MapInfoRefreshed = 8;
	public const uint PropID_SearchFinished = 16;
	public const uint PropID_SubscribeFinieshed = 32;
	public const uint PropID_UnlockFinished = 64;
	public const uint PropID_RefreshRecommendationInfo = 128;
	public const uint PropID_RefreshLatestInfo = 256;
	public const uint PropID_RefreshHistoryInfo = 512;
	public const uint PropID_GetCreateRoomRuleFinish = 1024;
	public const uint PropID_RefreshDescInfo = 2048;
	public const uint PropID_RefreshSlotNameInfo = 4096;
	public const uint PropID_RefreshSelfdomInfo = 8192;
	public const uint PropID_DelFinished = 16384;
	public const uint PropID_DirtyWordFailed = 32768;
	public const uint PropID_SaveAsFinished = 65536;
	public const uint PropID_UpdateWorkShopRoomCard = 131072;
	public const uint PropID_CommentFinished = 262144;
	public const uint PropID_EditorChoiceInfoRefresh = 524288;
	public const uint PropID_RefreshRoomDetailInfo = 1048576;
	public const uint PropID_RefreshCategoryInfo = 2097152;
	public const uint PropID_RefreshRecommendSeriesInfo = 4194304;
	public const uint PropID_GetWorkshopCustomModeTemplateRuleFinish = 8388608;
	public const uint PropID_SaveAsFinishedForSecEdit = 16777216;
	public const uint PropID_RefreshCDN = 33554432;
	public const uint PropID_RefreshMapResInfo = 67108864;
	public const uint PropID_ReviewFinish = 134217728;
	public const uint PropID_SearchMapsFinished = 268435456;
	public const uint PropID_WorkshopAuthor = 268435456;
	public const uint PropID_RefreshOfficialMapInfo = 268435456;
	public const uint PropID_RefreshWaterfallInfo = 268435456;
	private CSVAsyncDataMap<int, LEFBKCKAHIG.HPDEDMJKFKC> m_EditorErrorConfig; // 0xA0
	private Dictionary<uint, WorkshopShowMapIconData> m_WorkShopMapIconMap; // 0xA8
	private Action m_OnReturnToLobbyCallback; // 0xB0
	private bool m_PendingTutorialCongratulationsOnReturnToLobby; // 0xB8
	private UGCTutorialLevelConfig m_CachedTutorialLoadingLevelConfig; // 0xC0
	private ulong m_LastUploadTime; // 0xC8
	private ulong m_LastApplyTime; // 0xD0
	private ulong m_LastUploadDescTime; // 0xD8
	private ulong m_LastUploadSlotNameTime; // 0xE0
	private ulong m_LastSetAuthorTagTime; // 0xE8
	private ulong m_LastSetMapPreviewTime; // 0xF0
	private readonly Dictionary<uint, ulong> m_LastUploadAllowRecreateTimeDic; // 0xF8
	private ulong m_LastShareTime; // 0x100
	private ulong m_LastSearchTime; // 0x108
	private bool m_HasEnterSceneEdit; // 0x110
	private bool m_HasEnterUGCCenter; // 0x111
	private bool m_NeedPushTaskInUGCCenter; // 0x112
	private bool m_UseServerData; // 0x113
	private ulong m_PlayerEnterSceneEditTime; // 0x118
	private uint m_PlayerHideItemListCnt; // 0x120
	private ulong m_PlayerHideItemListStart; // 0x128
	private uint m_PlayerHideItemListTime; // 0x130
	private uint m_PlayerChangeEditTypeCnt; // 0x134
	private ulong m_PlayerFreeEditTotalTime; // 0x138
	private ulong m_PlayerFreeEditStartTime; // 0x140
	private uint mAdjustFloorUpTimes; // 0x148
	private uint mAdjustFloorDownTimes; // 0x14C
	private float mAdjustFloorMaxHeight; // 0x150
	private uint m_PlayerTopViewTime; // 0x154
	private ulong m_PlayerTopViewStartTime; // 0x158
	private uint m_PlayerTopViewCnt; // 0x160
	private uint m_ClickConsoleCnt; // 0x164
	private uint m_ClickConsoleLinkCnt; // 0x168
	public int BlockEditViewTime; // 0x16C
	public int HudEditViewTime; // 0x170
	public bool Is_New_Create; // 0x174
	public bool Is_Change_Items; // 0x175
	public bool Is_Click_Setting; // 0x176
	public bool Is_Click_Mode_Setting; // 0x177
	public bool Is_Enter_BlockEdit; // 0x178
	public bool Is_Enter_HudEit; // 0x179
	public bool Is_Enter_GMVerify; // 0x17A
	public int Edit_mode_when_enter; // 0x17C
	public int Edit_mode_when_exit; // 0x180
	public int Edit_mode_switch_cnt; // 0x184
	public int Move_edit_cnt; // 0x188
	public int Zoom_edit_cnt; // 0x18C
	public int Rotate_edit_cnt; // 0x190
	public int Copy_btn_cnt; // 0x194
	public int Multi_choose_btn_cnt; // 0x198
	public int Combine_btn_cnt; // 0x19C
	public int Uncombine_btn_cnt; // 0x1A0
	public float Crosshair_edit_time; // 0x1A4
	public float Pointdrag_edit_time; // 0x1A8
	public float Text_display_edit_time; // 0x1AC
	public float Grid_mode_edit_time; // 0x1B0
	public int Shelf_item_detail_btn_cnt; // 0x1B4
	public int Select_mode_btn_cnt; // 0x1B8
	public int Axis_mode_btn_cnt; // 0x1BC
	public int Text_display_btn_cnt; // 0x1C0
	public int Grid_mode_btn_cnt; // 0x1C4
	public int Mesh_granularity_btn_cnt; // 0x1C8
	public int Team_invite_btn_cnt; // 0x1CC
	public int Free_layout_btn_cnt; // 0x1D0
	public int Clear_objects_btn_cnt; // 0x1D4
	public int Team_num_btn_cnt; // 0x1D8
	public int Team_member_btn_cnt; // 0x1DC
	public int Round_num_btn_cnt; // 0x1E0
	public int Preparation_time_btn_cnt; // 0x1E4
	public int Match_time_btn_cnt; // 0x1E8
	public int Max_hp_btn_cnt; // 0x1EC
	public int Move_speed_btn_cnt; // 0x1F0
	public int Unlimited_icewalls_btn_cnt; // 0x1F4
	public int Unlimited_ammo_btn_cnt; // 0x1F8
	public int Unlimited_throwables_btn_cnt; // 0x1FC
	public int Passive_skills_btn_cnt; // 0x200
	public int Active_skills_btn_cnt; // 0x204
	public int Pet_skills_btn_cnt; // 0x208
	public int More_setting_btn_cnt; // 0x20C
	public uint Resource_manager_usage_time; // 0x210
	public uint PreAutoSaveSetting; // 0x214
	public uint CurAutoSaveSetting; // 0x218
	public uint AutoSaveSuccessCnt; // 0x21C
	public uint AutoSaveFailCnt; // 0x220
	public long m_SlotExpiredSeconds; // 0x228
	public bool CurrentSlotIsAboutToExpireOrExpired; // 0x230
	private uint m_SaveCount; // 0x234
	private readonly Dictionary<uint, uint> m_SaveErrorInfos; // 0x238
	private WorkshopEditLevelDesc m_CachedAdvancedData; // 0x240
	private ulong m_LastWorkShopUpdateTime; // 0x248
	private ulong m_LastKolUpdateTime; // 0x250
	private const int m_CDSecond = 60;
	private ulong m_FirstReqSelfdomInfoTime; // 0x258
	private ulong m_RefreshSelfdomInfoTime; // 0x260
	private ulong m_LastConsoleCheckBtnTime; // 0x268
	private CSGetWorkshopPersonalRecommendationInfoRes m_SelfdomInfoRes; // 0x270
	private CreateWorkshopRoomInfo m_CreateWorkshopRoomInfo; // 0x278
	private HashSet<string> m_ReportedCode; // 0x280
	private HashSet<ulong> m_ReportResourceId; // 0x288
	private List<WorkshopHotInfo> m_HotWorkshopInfoList; // 0x290
	private List<WorkshopEditorChoiceDesc> m_EditorChoiceRecDescList; // 0x298
	private Dictionary<uint, List<WorkshopEditorChoiceInfo>> m_EditorChoiceRecInfoDic; // 0x2A0
	private List<SceneEditSlotInfo> m_RecommendWorkshopInfoList; // 0x2A8
	private HashSet<string> m_HotWorkShopMapSet; // 0x2B0
	private Dictionary<string, string> m_ShareCodeToCDNUrlDic; // 0x2B8
	private Dictionary<string, ulong> m_ShareCodeToCommentDic; // 0x2C0
	public Dictionary<string, SceneEditSlotInfo> m_RoomDetailInfoDic; // 0x2C8
	private ulong m_LastQuickJoin; // 0x2D0
	private UGCRSP_PersonalInfoResInner m_ResourceShopPersonalInfo; // 0x2D8
	private Dictionary<ulong, UGCRSP_ResourceData> m_ResourceShopUpdateDic; // 0x2E0
	private bool m_ResourceShopPersonalInfoRequested; // 0x2E8
	private bool m_ResourceShopPersonalInfoRequesting; // 0x2E9
	private bool m_ResourceShopUpdateInfoRequested; // 0x2EA
	private bool m_ResourceShopUpdateInfoRequesting; // 0x2EB
	private List<WorkshopMapSurveyUrlDesc> m_WorkshopMapSurveyUrlList; // 0x2F0
	private Dictionary<string, string> m_WorkshopMapSurveyUrlDic; // 0x2F8
	private List<KeyValuePair<string, int>> m_WorkshopMapPlayNumDic; // 0x300
	private List<WorkshopHotSearchConfigDesc> m_HotSearchConfigDescs; // 0x308
	private uint m_WorkshopHotSearchLimit; // 0x310
	private string m_WorkshopSearchHistoryKey; // 0x318
	private int m_WorkshopSearchHistoryLimit; // 0x320
	private string[] m_WorkshopSearchHistorySeparator; // 0x328
	private UIModelSceneEdit.EWorkShopCreateRoomSrc m_CreateRoomSrc; // 0x330
	private WorkshopMatchResultData m_WorkshopMatchResultData; // 0x338
	private bool m_IsMidwayQuit; // 0x340
	private string m_PreviewCode; // 0x348
	private SceneEditSlotInfo m_PreviewSlotInfo; // 0x350
	private string m_OriginCode; // 0x358
	private EOpenWorkshopDetailFrom m_WorkshopDetailWndFrom; // 0x360
	private int m_WorkshopDetailWndTab; // 0x364
	private EEnterEditFrom m_enterEditFrom; // 0x368
	private EUGCScene m_enterEditScene; // 0x36C
	private static bool s_IsClipboardCodeValid; // 0x18
	private WorkshopSceneData m_CurrentCameraData; // 0x370
	private static SceneEditSlotInfo s_WorkshopCodeInfoForClipboard; // 0x20
	private static HashSet<string> s_ClipboardCodeSet; // 0x28
	private static Dictionary<Type, int> m_NavigationPageTypeDict; // 0x30
	private SceneEditSlotInfo m_WorkshopCodeInfoRequested; // 0x378
	[CompilerGenerated]
	private FNGEONIPDOK <TypeMapping>k__BackingField; // 0x380
	public bool AutoEnterEditModeNext; // 0x388
	public Vector3 AutoMovePlayerToPos; // 0x38C
	public Vector3 AutoMoveCamToPos; // 0x398
	public Quaternion AutoMovePlayerToRot; // 0x3A4
	public Quaternion AutoMoveCamToRot; // 0x3B4
	public KAOLGHLDAKI AutoMoveCameraMode; // 0x3C4
	public bool SetWorkshopBirthYearSwitch; // 0x3C8
	private Dictionary<KeyValuePair<uint, int>, List<WorkshopDirtyPicture>> m_DictDirtyPictures; // 0x3D0
	private Dictionary<KeyValuePair<uint, int>, List<WorkshopDirtyWord>> m_DictDirtyWords; // 0x3D8
	private Dictionary<KeyValuePair<uint, int>, List<WorkshopDirtyPicture>> m_DictDirtyScreenShots; // 0x3E0
	private Dictionary<KeyValuePair<uint, int>, List<WorkshopWebAuditInfo>> m_DictDirtyWebAudit; // 0x3E8
	private Dictionary<KeyValuePair<uint, int>, bool> m_DictNeedShowDitryWordsTips; // 0x3F0
	private Dictionary<KeyValuePair<uint, int>, EWorkshop.ReviewResult> m_ReviewResult; // 0x3F8
	private Dictionary<uint, WorkshopModerationViolationTypeData> m_ReviewResultConfigDic; // 0x400
	private int DIRTY_WORD_LIMIT_LENGTH; // 0x408
	private int CONSOLE_DIRTY_WORD_LIMIT_LENGTH; // 0x40C
	private bool m_HasPredownloadRequested; // 0x410
	private List<WorkshopCustomModeTemplateRuleDesc> m_UGCCustomModeTemplateRuleDataList; // 0x418
	private EWorkshop.QuickJoinSwitchType m_WorkshopQuickJoinSwitch; // 0x420
	public WorkshopTagMatchDefaultOptionDesc TagMatchDefaultOption; // 0x428
	private List<WorkshopTagMatchDesc> m_TagMatch; // 0x430
	public List<WorkshopEditLevelDesc> WorkshopEditLevelDescList; // 0x438
	private List<WorkshopRecommendSeriesDesc> m_RecommendSeriesDesc; // 0x440
	private List<WorkshopCategoryPageDesc> m_CategoryPageDesc; // 0x448
	private WorkshopForbiddenResAndAPI m_ForbiddenResAndAPI; // 0x450
	private List<WorkshopTemplateConfigDesc> m_WorkshopTemplateConfigList; // 0x458
	private List<WorkshopUGCOpeningInfoDesc> m_UGCOpeningInfoDesc; // 0x460
	private List<SceneEditSlotInfo> m_TagMatchResourceDownloadInfos; // 0x468
	private List<WorkshopTimeLimitedModeRuleTagDesc> m_WorkshopTimeLimitRuleTagDescs; // 0x470
	private Dictionary<string, WorkshopBasicInfo> m_EditorChoiceCacheDict; // 0x478
	private Dictionary<string, WorkshopBasicInfo> m_ShareCodeInGameCacheDict; // 0x480
	private int m_MyMaxCost; // 0x488
	private HashSet<string> m_ShareCodeWithoutCDNSet; // 0x490
	private Dictionary<string, bool> m_ShareCodeToIsShowCrown; // 0x498
	private List<SceneEditSlotInfo> m_LatestInfoList; // 0x4A0
	private List<WorkshopLatestInfo> m_WorkshopLatestInfos; // 0x4A8
	public bool NeedRefreshLatest; // 0x4B0
	private Dictionary<uint, List<string>> m_RecommendSeriesInfos; // 0x4B8
	private Dictionary<uint, List<string>> m_CategoryInfos; // 0x4C0
	private List<string> m_OfficialMapInfos; // 0x4C8
	private uint m_ClearWaterfallDataDC; // 0x4D0
	private List<WorkshopMapPoolSortOptionDesc> m_WaterfallFliterData; // 0x4D8
	private List<WorkshopLeaderboardConfigDesc> m_WaterfallLeaderboardConfig; // 0x4E0
	private List<WorkshopCreatorPrivilegeDesc> m_WorkshopCreatorPrivilegeInfos; // 0x4E8
	private List<WorkshopCreatorRewardDesc> m_WorkshopCreatorRewardInfos; // 0x4F0
	private List<WaterfallPoolData> m_WaterfallPoolDataList; // 0x4F8
	private Dictionary<uint, List<WorkshopCodeWithRankInfo>> m_WaterfallLeaderboardCache; // 0x500
	private UGCMapDataCacheManager m_MapDataCache; // 0x508
	private List<WorkshopHistoryInfo> m_HistoryInfoList; // 0x510
	private bool m_NeedRefreshHistory; // 0x518
	private GallerySocialMediaInfo m_SelfSocialMediaInfo; // 0x520
	private GalleryShow.SocialMediaType m_SelfShowMedia; // 0x528
	private ulong m_LastSetDisplaySocialMediaTime; // 0x530
	public List<SceneEditSlotInfo> DeterminedSlotInfo; // 0x538
	private Queue<SceneEditSlotInfo> m_RecentQuickJoinSlotInfo; // 0x540
	private List<UGCRemarkRuleData> m_RemarkRuleDataList; // 0x548
	private UIModelSceneEdit.CreatorFeedBackData m_LastSaveCFData; // 0x550
	[CompilerGenerated]
	private byte[] <CustomCover>k__BackingField; // 0x558
	[CompilerGenerated]
	private byte[] <TemplateCover>k__BackingField; // 0x560
	private const string LastSaveCFTimeStampKey = "LastSaveCFTimeStampKey";
	private const string LastCFDataKey = "LastCFDataKey";
	private const string HasOpenedUserAgreement = "HasOpenedUserAgreement";
	private int m_RecordHasOpendUserAgreement; // 0x568
	private Dictionary<uint, Dictionary<string, List<string>>> crossRegionConfig; // 0x570
	private const int WorkShopVideoMapMaxCache = 20;
	private Dictionary<string, WorkShopVideoInfo> m_WorkShopVideoMap; // 0x578
	private List<WorkshopReportConfig> m_WorkshopReportConfigs; // 0x580
	private List<AssetStoreReportConfig> m_AssetStoreReportConfigs; // 0x588
	private Dictionary<uint, UGCMapLabelConfig> m_WorkshopMapLabelsDesc; // 0x590
	private Dictionary<uint, UGCCreatorLabelConfig> m_WorkshopAuthorLabelsDesc; // 0x598
	private RecordDownloadGameDataInfo m_AlgorithmDownloadGameDataRecord; // 0x5A0
	private RecordResCheckInfo m_AlgorithmResCheckRecord; // 0x5A8
	private Dictionary<uint, UGCAI_SetParameter_Mapping> m_UGCAISetParameterMapping; // 0x5B0
	private string m_ItemGenSearchHistoryKey; // 0x5B8
	private const int ItemGenSearchHistoryLimit = 4;
	private Dictionary<uint, UGCAI_3DGen_RecoList> m_ItemGenGuessConfigDic; // 0x5C0
	private Dictionary<uint, WorkshopGenreID> m_WorkshopGenreIDConfigDic; // 0x5C8
	private Dictionary<uint, WorkshopTagType> m_WorkshopTagTypeConfigDic; // 0x5D0
	private Dictionary<uint, List<WorkshopModeTagData>> m_WorkshopModeTagDataByTagTypeDic; // 0x5D8
	private Dictionary<uint, WorkShopPlayerStartTag> m_WorkShopPlayerStartTagConfigDic; // 0x5E0
	private object[] m_RestoreParameters; // 0x5E8
	private uint m_RestoreParametersDelayCall; // 0x5F0
	private bool m_HasUGCUserCenterRestore; // 0x5F4
	private uint m_UGCUserCenterRestoreTabType; // 0x5F8
	private uint m_UGCUserCenterRestoreDelayCall; // 0x5FC
	private const string KEY_PLAY_PREFERENCE = "UGC_WORKSHOP_PLAY_PREFERENCE";
	private const string KEY_PLAY_PREFERENCE_LAST_VISIT = "UGC_WORKSHOP_PLAY_PREFERENCE_LAST_VISIT";
	private const ulong PLAY_PREFERENCE_INTERVAL_SECONDS = 2592000;
	private List<SceneEditSlotInfo> m_AuthorSlotList; // 0x600
	public uint InGameEditSlotId; // 0x608
	public bool InGameEditSlotIdAllocated; // 0x60C
	public uint InGameEditServerSlotId; // 0x610
	public EWorkshop.SlotType InGameEditSlotType; // 0x614
	public bool InGameEditNeedDownload; // 0x618
	public uint InGameEditMapId; // 0x61C
	public uint InGameEditModeId; // 0x620
	public uint InGameEditModeTemplate; // 0x624
	public uint InGameEditAreaID; // 0x628
	public string InGameEditName; // 0x630
	public bool InGameEditNameEdited; // 0x638
	public string InGameSecEditShareCode; // 0x640
	public string AutoOpenGraphID; // 0x648
	private SceneEditSlotInfo m_LatestSearchSlotInfo; // 0x650
	private List<SceneEditSlotInfo> m_LatestSearchSlotInfos; // 0x658
	private bool m_LatestSearchWithCodeSucceeded; // 0x660
	private UINavigationUtil.UINavigationFrom m_LatestSource; // 0x664
	private uint m_LatestSelectedSlotID; // 0x668
	private SceneEditSlotInfo m_GameMapSlotInfo; // 0x670
	private SceneEditSlotInfo m_SelectedSlotInfo; // 0x678
	public UIModelSceneEdit.EEnterSceneEditMode CurrentEnterSceneEditMode; // 0x680
	private bool m_DelayClearOnReturnToLobby; // 0x684
	public UIModelSceneEdit.EUGCTutorialEntrySource CurrentTutorialEntrySource; // 0x688
	public EWorkshop.SlotType CurrentEnterSceneSlotType; // 0x68C
	public SceneEditSlotInfo m_LoadingSceneSlotInfo; // 0x690
	public string OfflineSlotInfoShareCode; // 0x698
	public long OfflineSlotInfoUpdateTime; // 0x6A0
	private SceneEditSlotInfo InGameSecEditSlotInfo; // 0x6A8
	private bool m_LastMySlotDownloadFailed; // 0x6B0
	private List<WorkShopLoadingTipsData> m_WorkshopLoadingTipsList; // 0x6B8
	private int m_TutorialLoadingTipsIndex; // 0x6C0
	private List<CSVBaseData> m_UGCURLWhiteList; // 0x6C8
	public HashSet<string> LoadingReasons; // 0x6D0
	public UIModelSceneEdit_CDNUpload m_curUploadingCDN; // 0x6D8
	public UIModelSceneEdit_CDNDownLoad CurDownloadingCDN; // 0x6E0
	public readonly HashSet<string> DownloadingFileUrls; // 0x6E8
	private Dictionary<string, int> m_ResInfoShareCodeMapLimit; // 0x6F0
	private HashSet<string> m_DownloadingMapSet; // 0x6F8
	private HashSet<string> m_ErrorMapSet; // 0x700
	private const string UGCPushSavedKey = "UGCLocalNotificationPushes";
	private const LocalNotificationManager.NotifyType UGCPushType = 119;
	public static bool m_UGCPushLoggedIn; // 0x38
	private string m_UGCPushRegion; // 0x708
	private string m_UGCPushLanguage; // 0x710
	private bool m_UGCSubscriptionReady; // 0x718
	private bool m_UGCHistoryReady; // 0x719
	private readonly List<UIModelSceneEdit.UGCPushEntry> m_UGCPushEntries; // 0x720
	private Dictionary<uint, UIModelSceneEdit.UGCSavedPush> m_UGCSavedPushes; // 0x728
	private static readonly int[] UGCPushPermissions; // 0x40
	private const int TooManyRequestsHttpStatusCode = 429;
	private ulong m_LastMapFeedbackSubmitTime; // 0x730
	private bool m_IsMapFeedbackSubmitting; // 0x738
	private string m_WorkshopVersionContext; // 0x740
	private string m_LastRoomWorkshopReport; // 0x748
	private readonly Dictionary<ulong, long> m_RoomWorkshopVersions; // 0x750
	private readonly HashSet<ulong> m_OutdatedWorkshopMembers; // 0x758
	private long m_CheckedWorkshopVersion; // 0x760
	private long m_WorkshopUpdateTargetVersion; // 0x768
	private uint m_WorkshopReportCall; // 0x770
	private uint m_WorkshopUpdateTimeout; // 0x774
	private float m_LastWorkshopReportAt; // 0x778
	private bool m_WorkshopUpdateInProgress; // 0x77C
	private string m_WorkshopUpdateCode; // 0x780
	private SceneEditSlotInfo m_WorkshopUpdatingSlot; // 0x788
	private uint m_WorkshopUpdateToken; // 0x790
	private int m_WorkshopReportRetries; // 0x794
	private WorkshopMapVersionInfo m_ConfirmedWorkshopVersion; // 0x798
	private bool m_WorkshopRefreshAfterInGameMatchmaking; // 0x7A0
	private bool m_HasRequestInited; // 0x7A1
	private bool m_SelfSlotInfoInFlight; // 0x7A2
	private List<Action<bool>> m_SlotInfoRequestCallbacks; // 0x7A8
	private Dictionary<uint, SceneEditPublishedSlotInfo> m_AuthorPublishedSlotMap; // 0x7B0
	private Dictionary<string, SceneEditSlotInfo> m_PreReleaseSlotInfoByReleasedCode; // 0x7B8
	private WorkshopAccountInfo m_WorkShopAccountInfo; // 0x7C0
	private uint[] m_LabelIds; // 0x7C8
	private string m_WorkshopKolContent; // 0x7D0
	private bool m_CheckLevelReward; // 0x7D8
	private bool m_IsBanned; // 0x7D9
	private bool m_IsManager; // 0x7DA
	private uint m_AuthorTag; // 0x7DC
	private uint m_AddSlotCnt; // 0x7E0
	private uint m_EditLevel; // 0x7E4
	private bool m_MapAllowRecreationPri; // 0x7E8
	private bool m_MapAllowStrictMode; // 0x7E9
	private bool m_MapAllowCoverEidt; // 0x7EA
	private bool m_UserReview; // 0x7EB
	private uint m_CreatorSlotsIdFrom; // 0x7EC
	private uint m_CreatorAddSlots; // 0x7F0
	private WorkshopAuthorInfo m_OtherWorkshopAuthorInfo; // 0x7F8
	private Dictionary<ulong, WorkshopAuthorInfo> m_OtherWorkshopAuthorInfoCache; // 0x800
	private const ulong OtherWorkshopAuthorInfoCacheMaxSeconds = 86400;
	private const int OtherWorkshopAuthorInfoCacheMaxNum = 100;
	private int m_CachedFirstEmptyAuthorSlotIndex; // 0x808
	private List<SceneEditSlotInfo> m_SubscriptionSlotList; // 0x810
	private bool m_HasReqSubscribeRecommend; // 0x818
	private ulong m_LastRefuseSubscribeTimeS; // 0x820
	private Queue<ulong> m_TimestampQueue; // 0x828
	private Dictionary<string, int> m_LocalSubscribeMap; // 0x830
	private List<WorkshopLikeRateDescData> m_LikeRateDescList; // 0x838
	private List<WorkshopMatchmakingSuccessRateData> m_MatchmakingSuccessRateList; // 0x840

	// Properties
	public bool EverHasSomethingToSave { get; set; }
	public bool SceneEditGameInitCompleted { get; set; }
	public ulong FunnelLogID { get; set; }
	public ulong Funnel2LogID { get; set; }
	private BNOIPMIBMLF Game { get; }
	private SceneEditResourceShopManager ShopManager { get; }
	public CSVAsyncDataMap<int, LEFBKCKAHIG.HPDEDMJKFKC> EditorErrorConfig { get; }
	public Action OnReturnToLobbyCallback { set; }
	public bool HasPendingTutorialCongratulationsOnReturnToLobby { get; }
	public ulong LastUploadTime { get; }
	public ulong LastApplyTime { get; }
	public ulong LastUploadDescTime { get; }
	public ulong LastUploadSlotNameTime { get; }
	public ulong LastShareTime { get; }
	public ulong LastSearchTime { get; }
	public bool HasEnterSceneEdit { get; }
	public bool HasEnterUGCCenter { get; set; }
	public bool NeedPushTaskInUGCCenter { get; }
	public uint EditorLevel { get; }
	public long SlotExpiredSeconds { get; }
	public ulong LastConsoleCheckBtnTime { set; }
	private CreateWorkshopRoomInfo CreateWorkshopRoomInfo { get; set; }
	public WorkshopMatchResultData WorkshopMatchResultData { get; set; }
	public bool IsMidwayQuit { get; set; }
	public string PreviewCode { get; set; }
	public SceneEditSlotInfo PreviewSlotInfo { get; set; }
	public string OriginCode { get; set; }
	public EOpenWorkshopDetailFrom WorkshopDetailWndFrom { get; set; }
	public int WorkshopDetailWndTab { get; set; }
	public bool IsClipboardCodeValid { get; }
	public WorkshopSceneData CurrentCameraData { get; }
	public SceneEditSlotInfo WorkshopCodeInfoForClipboard { get; }
	public SceneEditSlotInfo WorkshopCodeInfoRequested { get; }
	public FNGEONIPDOK TypeMapping { get; set; }
	public bool IsSubscribeRecommand { get; }
	public bool IsMapAutoTranslateOpen { get; set; }
	public bool IsMapCoverCustomizeSwitchOpen { get; }
	public bool IsMapCoverScreenShotSwitchOpen { get; }
	public List<WorkshopTagMatchDesc> TagMatch { get; set; }
	public int MyMaxCost { get; }
	public UGCMapDataCacheManager MapDataCache { get; }
	public bool NeedRefreshHistory { get; set; }
	public GallerySocialMediaInfo SelfSocialMediaInfo { get; }
	public GalleryShow.SocialMediaType SelfShowMedia { get; }
	public List<UGCRemarkRuleData> RemarkRuleDataList { get; }
	public UIModelSceneEdit.CreatorFeedBackData LastSaveCFData { get; }
	public EWorkshop.QuickJoinSwitchType WorkshopQuickJoinSwitch { get; set; }
	public Queue<SceneEditSlotInfo> RecentQuickJoinSlotInfo { get; set; }
	public byte[] CustomCover { get; set; }
	public byte[] TemplateCover { get; set; }
	public Dictionary<uint, Dictionary<string, List<string>>> CrossRegionConfig { get; }
	public List<WorkshopReportConfig> WorkshopReportConfigs { get; }
	public List<AssetStoreReportConfig> AssetStoreReportConfigs { get; }
	public Dictionary<uint, UGCMapLabelConfig> WorkshopMapLabelsDesc { get; }
	public Dictionary<uint, UGCCreatorLabelConfig> WorkshopAuthorLabelsDesc { get; }
	public Dictionary<uint, UGCAI_SetParameter_Mapping> UGCAISetParameterMapping { get; }
	public SceneEditSlotInfo GameMapSlotInfo { get; set; }
	public SceneEditSlotInfo SelectedSlotInfo { get; set; }
	public bool DelayClearOnReturnToLobby { get; set; }
	public int TutorialLoadingTipIndex { get; set; }
	public bool IsLoadingCDN { get; }
	public uint AddSlotCnt { get; }
	public uint EditLevel { get; }
	public bool MapAllowRecreationPri { get; }
	public bool MapAllowStrictMode { get; }
	public bool MapAllowCoverEidt { get; }
	public bool UserReview { get; }
	public WorkshopAuthorInfo OtherWorkshopAuthorInfo { get; }
	public ulong LastRefuseSubscribeTimeS { get; set; }
	private List<WorkshopLikeRateDescData> LikeRateDescList { get; }
	private List<WorkshopMatchmakingSuccessRateData> MatchmakingSuccessRateList { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4C4EF3C Offset: 0x4C4EF3C VA: 0x4C4EF3C
	public bool get_EverHasSomethingToSave() { }

	[CompilerGenerated]
	// RVA: 0x4C4EF44 Offset: 0x4C4EF44 VA: 0x4C4EF44
	private void set_EverHasSomethingToSave(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4C4EF4C Offset: 0x4C4EF4C VA: 0x4C4EF4C
	public bool get_SceneEditGameInitCompleted() { }

	[CompilerGenerated]
	// RVA: 0x4C4EF54 Offset: 0x4C4EF54 VA: 0x4C4EF54
	public void set_SceneEditGameInitCompleted(bool value) { }

	// RVA: 0x4C4EF5C Offset: 0x4C4EF5C VA: 0x4C4EF5C
	public void MarkEverHasSomethingToSave() { }

	// RVA: 0x4C4EFC0 Offset: 0x4C4EFC0 VA: 0x4C4EFC0
	public void ResetEverHasSomethingToSave() { }

	// RVA: 0x4C4F018 Offset: 0x4C4F018 VA: 0x4C4F018
	public void MarkTrainingCenterPendingEnter(int id, int sortId, int tag, int tabs, int preProcess, string shareCode, uint mapId) { }

	// RVA: 0x4C4F13C Offset: 0x4C4F13C VA: 0x4C4F13C
	public void ClearTrainingCenterPendingEnter() { }

	// RVA: 0x4C4F19C Offset: 0x4C4F19C VA: 0x4C4F19C
	public void TryLogTrainingCenterEnterOnMatchSuccess(uint matchMode, uint gameMode, uint mapId, string shareCode) { }

	// RVA: 0x4C4F5A0 Offset: 0x4C4F5A0 VA: 0x4C4F5A0
	public ulong get_FunnelLogID() { }

	// RVA: 0x4C4F5F8 Offset: 0x4C4F5F8 VA: 0x4C4F5F8
	public void set_FunnelLogID(ulong value) { }

	// RVA: 0x4C4F6D0 Offset: 0x4C4F6D0 VA: 0x4C4F6D0
	public ulong get_Funnel2LogID() { }

	// RVA: 0x4C4F728 Offset: 0x4C4F728 VA: 0x4C4F728
	public void set_Funnel2LogID(ulong value) { }

	// RVA: 0x4C4F800 Offset: 0x4C4F800 VA: 0x4C4F800
	private BNOIPMIBMLF get_Game() { }

	// RVA: 0x4C4F908 Offset: 0x4C4F908 VA: 0x4C4F908
	private SceneEditResourceShopManager get_ShopManager() { }

	// RVA: 0x4C4F978 Offset: 0x4C4F978 VA: 0x4C4F978
	public CSVAsyncDataMap<int, LEFBKCKAHIG.HPDEDMJKFKC> get_EditorErrorConfig() { }

	// RVA: 0x4C4F9D0 Offset: 0x4C4F9D0 VA: 0x4C4F9D0
	public void set_OnReturnToLobbyCallback(Action value) { }

	// RVA: 0x4C4FA38 Offset: 0x4C4FA38 VA: 0x4C4FA38
	public bool get_HasPendingTutorialCongratulationsOnReturnToLobby() { }

	// RVA: 0x4C4FA98 Offset: 0x4C4FA98 VA: 0x4C4FA98
	public ulong get_LastUploadTime() { }

	// RVA: 0x4C4FAF8 Offset: 0x4C4FAF8 VA: 0x4C4FAF8
	public ulong get_LastApplyTime() { }

	// RVA: 0x4C4FB58 Offset: 0x4C4FB58 VA: 0x4C4FB58
	public ulong get_LastUploadDescTime() { }

	// RVA: 0x4C4FBB8 Offset: 0x4C4FBB8 VA: 0x4C4FBB8
	public ulong get_LastUploadSlotNameTime() { }

	// RVA: 0x4C4FC18 Offset: 0x4C4FC18 VA: 0x4C4FC18
	public ulong get_LastShareTime() { }

	// RVA: 0x4C4FC78 Offset: 0x4C4FC78 VA: 0x4C4FC78
	public ulong get_LastSearchTime() { }

	// RVA: 0x4C4FCD0 Offset: 0x4C4FCD0 VA: 0x4C4FCD0
	public bool get_HasEnterSceneEdit() { }

	// RVA: 0x4C4FD28 Offset: 0x4C4FD28 VA: 0x4C4FD28
	public bool get_HasEnterUGCCenter() { }

	// RVA: 0x4C4FD80 Offset: 0x4C4FD80 VA: 0x4C4FD80
	public void set_HasEnterUGCCenter(bool value) { }

	// RVA: 0x4C4FDE8 Offset: 0x4C4FDE8 VA: 0x4C4FDE8
	public bool get_NeedPushTaskInUGCCenter() { }

	// RVA: 0x4C4FE48 Offset: 0x4C4FE48 VA: 0x4C4FE48
	public uint get_EditorLevel() { }

	// RVA: 0x4C4FF40 Offset: 0x4C4FF40 VA: 0x4C4FF40
	public long get_SlotExpiredSeconds() { }

	// RVA: 0x4C50218 Offset: 0x4C50218 VA: 0x4C50218
	public void AddSaveCount() { }

	// RVA: 0x4C50280 Offset: 0x4C50280 VA: 0x4C50280
	public void AddErrorSummary(Dictionary<uint, uint> summary) { }

	// RVA: 0x4C50518 Offset: 0x4C50518 VA: 0x4C50518
	public int GetUGCData(UIModelSceneEdit.UGCAdvancedDataType type) { }

	// RVA: 0x4C50784 Offset: 0x4C50784 VA: 0x4C50784
	private uint GetUGCAdvancedData(UIModelSceneEdit.UGCAdvancedDataType type) { }

	// RVA: 0x4C5098C Offset: 0x4C5098C VA: 0x4C5098C
	public void set_LastConsoleCheckBtnTime(ulong value) { }

	// RVA: 0x4C509F4 Offset: 0x4C509F4 VA: 0x4C509F4
	public void OnPlayerEnterFreeEdit(bool enter) { }

	// RVA: 0x4C50AF0 Offset: 0x4C50AF0 VA: 0x4C50AF0
	public void LogEventPlayerChangeEditType() { }

	// RVA: 0x4C50B58 Offset: 0x4C50B58 VA: 0x4C50B58
	public void LogEventClickConsole() { }

	// RVA: 0x4C50BC0 Offset: 0x4C50BC0 VA: 0x4C50BC0
	public void LogEventClickConsoleLink() { }

	// RVA: 0x4C50C28 Offset: 0x4C50C28 VA: 0x4C50C28
	public void OnPlayerHideItemList() { }

	// RVA: 0x4C50CEC Offset: 0x4C50CEC VA: 0x4C50CEC
	public void OnPlayerShowItemList() { }

	// RVA: 0x4C50DA8 Offset: 0x4C50DA8 VA: 0x4C50DA8
	private CreateWorkshopRoomInfo get_CreateWorkshopRoomInfo() { }

	// RVA: 0x4C51080 Offset: 0x4C51080 VA: 0x4C51080
	private void set_CreateWorkshopRoomInfo(CreateWorkshopRoomInfo value) { }

	// RVA: 0x4C510E8 Offset: 0x4C510E8 VA: 0x4C510E8
	public WorkshopMatchResultData get_WorkshopMatchResultData() { }

	// RVA: 0x4C51140 Offset: 0x4C51140 VA: 0x4C51140
	public void set_WorkshopMatchResultData(WorkshopMatchResultData value) { }

	// RVA: 0x4C511B0 Offset: 0x4C511B0 VA: 0x4C511B0
	public bool get_IsMidwayQuit() { }

	// RVA: 0x4C51208 Offset: 0x4C51208 VA: 0x4C51208
	public void set_IsMidwayQuit(bool value) { }

	// RVA: 0x4C51268 Offset: 0x4C51268 VA: 0x4C51268
	public string get_PreviewCode() { }

	// RVA: 0x4C512C8 Offset: 0x4C512C8 VA: 0x4C512C8
	public void set_PreviewCode(string value) { }

	// RVA: 0x4C51330 Offset: 0x4C51330 VA: 0x4C51330
	public SceneEditSlotInfo get_PreviewSlotInfo() { }

	// RVA: 0x4C51388 Offset: 0x4C51388 VA: 0x4C51388
	public void set_PreviewSlotInfo(SceneEditSlotInfo value) { }

	// RVA: 0x4C513F0 Offset: 0x4C513F0 VA: 0x4C513F0
	public string get_OriginCode() { }

	// RVA: 0x4C51448 Offset: 0x4C51448 VA: 0x4C51448
	public void set_OriginCode(string value) { }

	// RVA: 0x4C51504 Offset: 0x4C51504 VA: 0x4C51504
	public EOpenWorkshopDetailFrom get_WorkshopDetailWndFrom() { }

	// RVA: 0x4C5155C Offset: 0x4C5155C VA: 0x4C5155C
	public void set_WorkshopDetailWndFrom(EOpenWorkshopDetailFrom value) { }

	// RVA: 0x4C515C4 Offset: 0x4C515C4 VA: 0x4C515C4
	public int get_WorkshopDetailWndTab() { }

	// RVA: 0x4C5161C Offset: 0x4C5161C VA: 0x4C5161C
	public void set_WorkshopDetailWndTab(int value) { }

	// RVA: 0x4C51684 Offset: 0x4C51684 VA: 0x4C51684
	public void SetEnterEditReason(EEnterEditFrom enterEditFrom, EOpenWorkshopDetailFrom detailFrom, int wndTab, SceneEditSlotInfo previewSlotInfo, EUGCScene enterEditScene = 0) { }

	// RVA: 0x4C5177C Offset: 0x4C5177C VA: 0x4C5177C
	public bool get_IsClipboardCodeValid() { }

	// RVA: 0x4C51828 Offset: 0x4C51828 VA: 0x4C51828
	public WorkshopSceneData get_CurrentCameraData() { }

	// RVA: 0x4C51880 Offset: 0x4C51880 VA: 0x4C51880
	public SceneEditSlotInfo get_WorkshopCodeInfoForClipboard() { }

	// RVA: 0x4C5192C Offset: 0x4C5192C VA: 0x4C5192C
	public SceneEditSlotInfo get_WorkshopCodeInfoRequested() { }

	[CompilerGenerated]
	// RVA: 0x4C51984 Offset: 0x4C51984 VA: 0x4C51984
	public FNGEONIPDOK get_TypeMapping() { }

	[CompilerGenerated]
	// RVA: 0x4C5198C Offset: 0x4C5198C VA: 0x4C5198C
	private void set_TypeMapping(FNGEONIPDOK value) { }

	// RVA: 0x4C51998 Offset: 0x4C51998 VA: 0x4C51998
	public static bool GetSubscribeRecommendEnabled() { }

	// RVA: 0x4C51A6C Offset: 0x4C51A6C VA: 0x4C51A6C
	public bool get_IsSubscribeRecommand() { }

	// RVA: 0x4C51B04 Offset: 0x4C51B04 VA: 0x4C51B04
	public bool get_IsMapAutoTranslateOpen() { }

	// RVA: 0x4C51BA0 Offset: 0x4C51BA0 VA: 0x4C51BA0
	public void set_IsMapAutoTranslateOpen(bool value) { }

	// RVA: 0x4C51C8C Offset: 0x4C51C8C VA: 0x4C51C8C
	public bool get_IsMapCoverCustomizeSwitchOpen() { }

	// RVA: 0x4C51DD8 Offset: 0x4C51DD8 VA: 0x4C51DD8
	public bool get_IsMapCoverScreenShotSwitchOpen() { }

	// RVA: 0x4C51E94 Offset: 0x4C51E94 VA: 0x4C51E94
	private void OnEnterResetVar() { }

	// RVA: 0x4C51F10 Offset: 0x4C51F10 VA: 0x4C51F10
	public void OnAdjustFloorClicked(bool moveUp, float newHeight) { }

	// RVA: 0x4C51FC4 Offset: 0x4C51FC4 VA: 0x4C51FC4
	private void LogEventBegin() { }

	// RVA: 0x4C520A0 Offset: 0x4C520A0 VA: 0x4C520A0
	public void ExitSceneEdit() { }

	// RVA: 0x4C531CC Offset: 0x4C531CC VA: 0x4C531CC
	public void CacheTutorialLoadingLevelConfig(UGCTutorialLevelConfig levelConfig) { }

	// RVA: 0x4C5323C Offset: 0x4C5323C VA: 0x4C5323C
	public UGCTutorialLevelConfig GetPendingTutorialCongratulationsLoadingConfig() { }

	// RVA: 0x4C532B8 Offset: 0x4C532B8 VA: 0x4C532B8
	public void PrepareTutorialCongratulationsOnReturnToLobby() { }

	// RVA: 0x4C53464 Offset: 0x4C53464 VA: 0x4C53464
	private void OnHandleTutorialCongratulationsReturnToLobby() { }

	// RVA: 0x4C537AC Offset: 0x4C537AC VA: 0x4C537AC
	public void TryOpenNeedUIWhenExitEdit() { }

	// RVA: 0x4C5422C Offset: 0x4C5422C VA: 0x4C5422C
	public void OnChangePerspective(bool enterOrthographic) { }

	// RVA: 0x4C54338 Offset: 0x4C54338 VA: 0x4C54338
	public bool CheckApplyDuringCD() { }

	// RVA: 0x4C54474 Offset: 0x4C54474 VA: 0x4C54474
	public bool CheckSearchDuringCD() { }

	// RVA: 0x4C545A0 Offset: 0x4C545A0 VA: 0x4C545A0
	public bool IsUGCRoomMatchSoloOrLeader() { }

	// RVA: 0x4C546C8 Offset: 0x4C546C8 VA: 0x4C546C8
	public void HandleReturnToLobby() { }

	// RVA: 0x4C54B4C Offset: 0x4C54B4C VA: 0x4C54B4C
	public void FillInSceneEditExtraData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, SceneEditPrefabConfigData csvConfig, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C57D1C Offset: 0x4C57D1C VA: 0x4C57D1C
	private void FillInSceneEditExtraDataToOilDrum(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C573B8 Offset: 0x4C573B8 VA: 0x4C573B8
	private void FillInSceneEditExtraDataToSpawnBox(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C57A44 Offset: 0x4C57A44 VA: 0x4C57A44
	private void FillInSceneEditExtraDataToSingleTeleportEndPointDoorData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C57740 Offset: 0x4C57740 VA: 0x4C57740
	private void FillInSceneEditExtraDataToSingleTeleportDoorData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C54FA0 Offset: 0x4C54FA0 VA: 0x4C54FA0
	private void FillInSceneEditExtraDataToTeleportDoorData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C55238 Offset: 0x4C55238 VA: 0x4C55238
	private void FillInSceneEditExtraDataToBuffGenData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C55FF8 Offset: 0x4C55FF8 VA: 0x4C55FF8
	private void FillInSceneEditExtraDataToItemBoxData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C56238 Offset: 0x4C56238 VA: 0x4C56238
	private void FillInSceneEditExtraDataToMiniSentryData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C56778 Offset: 0x4C56778 VA: 0x4C56778
	private void FillInSceneEditExtraDataToVendingMachineData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C56938 Offset: 0x4C56938 VA: 0x4C56938
	private void FillInSceneEditExtraDataToWardrobeData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C56AF8 Offset: 0x4C56AF8 VA: 0x4C56AF8
	private void FillInSceneEditExtraDataToPointLightData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C56CB8 Offset: 0x4C56CB8 VA: 0x4C56CB8
	private void FillInSceneEditExtraDataToFootballData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C580A4 Offset: 0x4C580A4 VA: 0x4C580A4
	private void FillInSceneEditExtraDataToSphereTriggerData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C582E4 Offset: 0x4C582E4 VA: 0x4C582E4
	private void FillInSceneEditExtraDataToCapsuleTriggerData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C57EE4 Offset: 0x4C57EE4 VA: 0x4C57EE4
	private void FillInSceneEditExtraDataToBasicSphereData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C57580 Offset: 0x4C57580 VA: 0x4C57580
	private void FillInSceneEditExtraDataToFootballGoalData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C571F8 Offset: 0x4C571F8 VA: 0x4C571F8
	private void FillInSceneEditExtraDataToCoinGeneratorData(FSceneEditObjectData objectData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C563F8 Offset: 0x4C563F8 VA: 0x4C563F8
	private void FillInSceneEditExtraDataToUGCPathData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C565B8 Offset: 0x4C565B8 VA: 0x4C565B8
	private void FillInSceneEditExtraDataToUGCBotGeneratorData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C554A0 Offset: 0x4C554A0 VA: 0x4C554A0
	private void FillInSceneEditExtraDataToMusicElementData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C556E0 Offset: 0x4C556E0 VA: 0x4C556E0
	private void FillInSceneEditExtraDataToMoveObjData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C55AE0 Offset: 0x4C55AE0 VA: 0x4C55AE0
	private void FillInSceneEditExtraDataToScaleItemData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C55D88 Offset: 0x4C55D88 VA: 0x4C55D88
	private void FillInSceneEditExtraDataToTriggerData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C56E78 Offset: 0x4C56E78 VA: 0x4C56E78
	private void FillInSceneEditExtraDataToUGCAIData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C57038 Offset: 0x4C57038 VA: 0x4C57038
	private void FillInSceneEditExtraDataToEntityGeneratorData(FSceneEditObjectData objData, CMPFOCMGIMN attrProto, OJKEHIIADDI attrWrapMap) { }

	// RVA: 0x4C5854C Offset: 0x4C5854C VA: 0x4C5854C
	public void ExportSceneEditObject(SceneEditObjectBase obj, AHFLGONPOKJ subLevel, EditorMiscData miscData) { }

	// RVA: 0x4C5C604 Offset: 0x4C5C604 VA: 0x4C5C604
	private void BuildGoalProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5C3F4 Offset: 0x4C5C3F4 VA: 0x4C5C3F4
	private void BuildSpawnBoxProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5CCE8 Offset: 0x4C5CCE8 VA: 0x4C5CCE8
	private void BuildSingleOilDrumAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5CA78 Offset: 0x4C5CA78 VA: 0x4C5CA78
	private void BuildSingleTeleportEndPointAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5C800 Offset: 0x4C5C800 VA: 0x4C5C800
	private void BuildSingleTeleportAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C58FC8 Offset: 0x4C58FC8 VA: 0x4C58FC8
	private void BuildTeleportAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C591D4 Offset: 0x4C591D4 VA: 0x4C591D4
	private void BuildMusicElementAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C593C4 Offset: 0x4C593C4 VA: 0x4C593C4
	private void BuildBuffGenAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C595C8 Offset: 0x4C595C8 VA: 0x4C595C8
	private void BuildItemBoxAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C597B8 Offset: 0x4C597B8 VA: 0x4C597B8
	private void BuildMoveObjectAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C599D8 Offset: 0x4C599D8 VA: 0x4C599D8
	private void BuildScaleItemAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C59A50 Offset: 0x4C59A50 VA: 0x4C59A50
	private void BuildCapsuleTriggerAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C59C50 Offset: 0x4C59C50 VA: 0x4C59C50
	private void BuildSphereTriggerAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C59E40 Offset: 0x4C59E40 VA: 0x4C59E40
	private void BuildTriggerAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5A030 Offset: 0x4C5A030 VA: 0x4C5A030
	private void BuildMiniSentryAttributeProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5B5A0 Offset: 0x4C5B5A0 VA: 0x4C5B5A0
	private void BuildVendingMachineProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attributeProtoData) { }

	// RVA: 0x4C5B7AC Offset: 0x4C5B7AC VA: 0x4C5B7AC
	private void BuildWardrobeProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attributeProtoData) { }

	// RVA: 0x4C5BBB4 Offset: 0x4C5BBB4 VA: 0x4C5BBB4
	private void BuildFootballProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attributeProtoData) { }

	// RVA: 0x4C5B9A4 Offset: 0x4C5B9A4 VA: 0x4C5B9A4
	private void BuildPointLightProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attributeProtoData) { }

	// RVA: 0x4C5CEF0 Offset: 0x4C5CEF0 VA: 0x4C5CEF0
	private void BuildBasicSphereProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attributeProtoData) { }

	// RVA: 0x4C5C20C Offset: 0x4C5C20C VA: 0x4C5C20C
	private void BuildCoinGeneratorProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attributeProtodata) { }

	// RVA: 0x4C5A250 Offset: 0x4C5A250 VA: 0x4C5A250
	private void BuildCustomPathProtoBuff(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5D14C Offset: 0x4C5D14C VA: 0x4C5D14C
	public string GetType(ODCPFJOCICM data) { }

	// RVA: 0x4C5D3CC Offset: 0x4C5D3CC VA: 0x4C5D3CC
	private void BuildMapIconProtoDataFromObject(SceneEditItemIconInfo info, SceneEditObjectBase obj) { }

	// RVA: 0x4C5B010 Offset: 0x4C5B010 VA: 0x4C5B010
	private void BuildBigToyBallProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5B210 Offset: 0x4C5B210 VA: 0x4C5B210
	private void BuildBotGeneratorProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5BFE4 Offset: 0x4C5BFE4 VA: 0x4C5BFE4
	private void BuildInstacneGeneratorProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5BDF4 Offset: 0x4C5BDF4 VA: 0x4C5BDF4
	private void BuildUGCAIProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5B4F4 Offset: 0x4C5B4F4 VA: 0x4C5B4F4
	private void BuildResetableProtoDataFromObject(SceneEditObjectBase obj, CMPFOCMGIMN attriProto) { }

	// RVA: 0x4C5D658 Offset: 0x4C5D658 VA: 0x4C5D658
	public EditorMiscData BuildMiscDataFromSceneEditObjects() { }

	// RVA: 0x4C5DBE8 Offset: 0x4C5DBE8 VA: 0x4C5DBE8
	public SceneEditItemIconInfo GetIconItemDataFromBytes(byte[] settings) { }

	// RVA: 0x4C5DE74 Offset: 0x4C5DE74 VA: 0x4C5DE74
	public string DitryWord2String(WorkshopDirtyWord word, string dirtyWord, bool bLink = true) { }

	// RVA: 0x4C5E4F8 Offset: 0x4C5E4F8 VA: 0x4C5E4F8
	public bool IsDirtySlot(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C5E688 Offset: 0x4C5E688 VA: 0x4C5E688
	public string GetReviewSummary(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C5EB2C Offset: 0x4C5EB2C VA: 0x4C5EB2C
	private bool IsToxicWordsResult(List<WorkshopDirtyWord> dirtyWords) { }

	// RVA: 0x4C5EC50 Offset: 0x4C5EC50 VA: 0x4C5EC50
	private bool IsToxicPictureResult(List<WorkshopDirtyPicture> dirtyPic) { }

	[IDTag(1)]
	// RVA: 0x4C5E8DC Offset: 0x4C5E8DC VA: 0x4C5E8DC
	private string GetReviewResultByDirtyWords(uint slotID, EWorkshop.SlotType type) { }

	[IDTag(0)]
	// RVA: 0x4C5EEE0 Offset: 0x4C5EEE0 VA: 0x4C5EEE0
	private string GetReviewResultByDirtyWords(List<WorkshopDirtyWord> dirtyWords, bool bLink = true) { }

	[IDTag(1)]
	// RVA: 0x4C5E970 Offset: 0x4C5E970 VA: 0x4C5E970
	private string GetReviewResultByPicture(uint slotID, EWorkshop.SlotType type) { }

	[IDTag(0)]
	// RVA: 0x4C5F98C Offset: 0x4C5F98C VA: 0x4C5F98C
	private string GetReviewResultByPicture(List<WorkshopDirtyPicture> dirtyPic, bool bLink = true) { }

	[IDTag(1)]
	// RVA: 0x4C5EA04 Offset: 0x4C5EA04 VA: 0x4C5EA04
	private string GetReviewResultByScreenShot(uint slotID, EWorkshop.SlotType type) { }

	[IDTag(0)]
	// RVA: 0x4C5FF34 Offset: 0x4C5FF34 VA: 0x4C5FF34
	private string GetReviewResultByScreenShot(List<WorkshopDirtyPicture> dirtyPic, bool bLink = true) { }

	[IDTag(1)]
	// RVA: 0x4C5EA98 Offset: 0x4C5EA98 VA: 0x4C5EA98
	private string GetReviewResultByWebAduit(uint slotID, EWorkshop.SlotType type) { }

	[IDTag(0)]
	// RVA: 0x4C60244 Offset: 0x4C60244 VA: 0x4C60244
	private string GetReviewResultByWebAduit(List<WorkshopWebAuditInfo> auditInfo, bool bLink = true) { }

	// RVA: 0x4C5F384 Offset: 0x4C5F384 VA: 0x4C5F384
	private string GetReviewResultRealText(HashSet<uint> toxic_ids, bool bLink = true) { }

	// RVA: 0x4C603E8 Offset: 0x4C603E8 VA: 0x4C603E8
	public int GetReviewResultCount(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C60534 Offset: 0x4C60534 VA: 0x4C60534
	public string GetReviewDetails(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C61D40 Offset: 0x4C61D40 VA: 0x4C61D40
	private string GetReviewResultPosition(WorkshopDirtyWord dirtyWord) { }

	// RVA: 0x4C606DC Offset: 0x4C606DC VA: 0x4C606DC
	private string GetReviewResultDetailsByDirtyWords(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C624B0 Offset: 0x4C624B0 VA: 0x4C624B0
	public string GetConsoleLogValue(WorkshopDirtyWord word) { }

	// RVA: 0x4C627D8 Offset: 0x4C627D8 VA: 0x4C627D8
	private string GetWebAduitPos(uint location) { }

	// RVA: 0x4C61818 Offset: 0x4C61818 VA: 0x4C61818
	private string GetReviewResultByDetailsWebAduit(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C61334 Offset: 0x4C61334 VA: 0x4C61334
	private string GetReviewResultByDetailsScreenShot(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C60C7C Offset: 0x4C60C7C VA: 0x4C60C7C
	private string GetReviewResultByDetailsPicture(uint slotID, EWorkshop.SlotType type) { }

	// RVA: 0x4C5F258 Offset: 0x4C5F258 VA: 0x4C5F258
	private void DirtyWordFilter(ref HashSet<uint> hashSet, uint[] idxs) { }

	// RVA: 0x4C62154 Offset: 0x4C62154 VA: 0x4C62154
	private List<string> DirtyWord2Strings(WorkshopDirtyWord word) { }

	// RVA: 0x4C62980 Offset: 0x4C62980 VA: 0x4C62980
	public void SetReviewResult(uint serverSlotId, EWorkshop.SlotType type, EWorkshop.ReviewResult result) { }

	// RVA: 0x4C5E588 Offset: 0x4C5E588 VA: 0x4C5E588
	public EWorkshop.ReviewResult GetReviewResult(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C62A80 Offset: 0x4C62A80 VA: 0x4C62A80
	public void DelReviewResuleAll(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C62BF0 Offset: 0x4C62BF0 VA: 0x4C62BF0
	public void SetDirtyScreenShots(List<WorkshopDirtyPicture> dirtyPictures, uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C5FDC8 Offset: 0x4C5FDC8 VA: 0x4C5FDC8
	public List<WorkshopDirtyPicture> GetDirtyScreenShots(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C62CF0 Offset: 0x4C62CF0 VA: 0x4C62CF0
	public void DelDirtyScreenShots(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C62E00 Offset: 0x4C62E00 VA: 0x4C62E00
	public void SetDirtyWebAudit(List<WorkshopWebAuditInfo> dirtyPictures, uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C600D8 Offset: 0x4C600D8 VA: 0x4C600D8
	public List<WorkshopWebAuditInfo> GetDirtyWebAudit(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C62F00 Offset: 0x4C62F00 VA: 0x4C62F00
	public void SetDirtyPictures(List<WorkshopDirtyPicture> dirtyPictures, uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C5F820 Offset: 0x4C5F820 VA: 0x4C5F820
	public List<WorkshopDirtyPicture> GetDirtyPictures(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C63000 Offset: 0x4C63000 VA: 0x4C63000
	public void DelDirtyPictures(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C63110 Offset: 0x4C63110 VA: 0x4C63110
	public bool IsMapCoverAuditFailed(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C6340C Offset: 0x4C6340C VA: 0x4C6340C
	public void DelNeedShowDirtyWordsTips(uint serverSlotId, int type) { }

	// RVA: 0x4C63524 Offset: 0x4C63524 VA: 0x4C63524
	public bool CheckNeedShowDirtyWordsTips(uint serverSlotId, int type) { }

	// RVA: 0x4C6363C Offset: 0x4C6363C VA: 0x4C6363C
	public void SetDirtyWords(List<WorkshopDirtyWord> dirtyWords, uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C5ED74 Offset: 0x4C5ED74 VA: 0x4C5ED74
	public List<WorkshopDirtyWord> GetDirtyWords(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C6377C Offset: 0x4C6377C VA: 0x4C6377C
	public void DelDirtyWords(uint serverSlotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C638E0 Offset: 0x4C638E0 VA: 0x4C638E0
	public string GetResourceShopReviewSummary(WorkshopReviewResult reviewResult, bool bLink = true) { }

	// RVA: 0x4C63A98 Offset: 0x4C63A98 VA: 0x4C63A98
	public string[] GetWorkshopSearchHistories() { }

	// RVA: 0x4C63BB4 Offset: 0x4C63BB4 VA: 0x4C63BB4
	public void AddWorkshopSearchHistory(string searchHistory) { }

	// RVA: 0x4C63EFC Offset: 0x4C63EFC VA: 0x4C63EFC
	public void ResetSearchHistory() { }

	// RVA: 0x4C63FB8 Offset: 0x4C63FB8 VA: 0x4C63FB8 Slot: 4
	public override void Init() { }

	// RVA: 0x4C642D4 Offset: 0x4C642D4 VA: 0x4C642D4 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4C64664 Offset: 0x4C64664 VA: 0x4C64664 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C646C4 Offset: 0x4C646C4 VA: 0x4C646C4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C65434 Offset: 0x4C65434 VA: 0x4C65434
	public void OnStartMatch() { }

	// RVA: 0x4C654AC Offset: 0x4C654AC VA: 0x4C654AC
	public void OnRecordMatch() { }

	// RVA: 0x4C659D0 Offset: 0x4C659D0 VA: 0x4C659D0
	public List<NewbieTrainingCenterDesc> GetTrainingCenterDescs() { }

	// RVA: 0x4C65A30 Offset: 0x4C65A30 VA: 0x4C65A30
	public List<NewbieTrainingCenterWikiTabDesc> GetTrainingCenterWikiTabs() { }

	// RVA: 0x4C65A90 Offset: 0x4C65A90 VA: 0x4C65A90
	public List<NewbieTrainingCenterWikiDesc> GetTrainingCenterWikis() { }

	// RVA: 0x4C65AF0 Offset: 0x4C65AF0 VA: 0x4C65AF0
	public void RequestTrainingCenterData() { }

	// RVA: 0x4C65B58 Offset: 0x4C65B58 VA: 0x4C65B58
	private void RequestTrainingCenterDesc() { }

	// RVA: 0x4C65F4C Offset: 0x4C65F4C VA: 0x4C65F4C
	private void RequestTrainingCenterInfo() { }

	// RVA: 0x4C66260 Offset: 0x4C66260 VA: 0x4C66260
	public bool RequestResourceStoreAuthorName(ulong[] ids, Action callback) { }

	// RVA: 0x4C66540 Offset: 0x4C66540 VA: 0x4C66540
	public void NotifyResourceShop(NotifyPlayer notifyPlayer) { }

	// RVA: 0x4C6661C Offset: 0x4C6661C VA: 0x4C6661C
	public bool RequestResourceStore(EWorkshop.ResourceStoreCmd cmd, object reqObj, object[] extra) { }

	// RVA: 0x4C66A34 Offset: 0x4C66A34 VA: 0x4C66A34
	public void RequestResourceShopPersonalInfo() { }

	// RVA: 0x4C66D98 Offset: 0x4C66D98 VA: 0x4C66D98
	public void RequestResourceShopUpdateInfo() { }

	// RVA: 0x4C67084 Offset: 0x4C67084 VA: 0x4C67084
	public bool TryApplyResourceShopMandatoryUpdateForSlot(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C67360 Offset: 0x4C67360 VA: 0x4C67360
	private static Dictionary<ulong, UGCRSP_ResourceData> BuildResourceShopUpdateDic(List<UGCRSP_ResourceData> dataList) { }

	// RVA: 0x4C6756C Offset: 0x4C6756C VA: 0x4C6756C
	private static void ApplyMandatoryUpdatesToResourceIndex(Dictionary<ulong, UGCRSP_ResourceData> updateDic) { }

	// RVA: 0x4C52F88 Offset: 0x4C52F88 VA: 0x4C52F88
	public void RequestWorkshopMapDetection(string workshopCode, uint debug_count, uint save_count, uint upload_count, uint update_count, uint edit_time, uint object_count, uint block_count, uint widget_count) { }

	// RVA: 0x4C50E1C Offset: 0x4C50E1C VA: 0x4C50E1C
	public void RequestCreateRoomInfo() { }

	// RVA: 0x4C6786C Offset: 0x4C6786C VA: 0x4C6786C
	public uint GetfFreeRoomCardCount() { }

	// RVA: 0x4C67964 Offset: 0x4C67964 VA: 0x4C67964
	public bool IsRoomFreeForever(bool defaultValue = false) { }

	[Obsolete]
	// RVA: 0x4C67AD0 Offset: 0x4C67AD0 VA: 0x4C67AD0
	public bool IsFreeRoomCardRefresh() { }

	// RVA: 0x4C67C3C Offset: 0x4C67C3C VA: 0x4C67C3C
	public void UpdateReviewState(ReviewFinishedNtf nft) { }

	// RVA: 0x4C698AC Offset: 0x4C698AC VA: 0x4C698AC
	private SceneEditSlotInfo GetOrCreatePreReleaseSlotInfoByReviewNtf(ReviewFinishedNtf nft) { }

	// RVA: 0x4C68730 Offset: 0x4C68730 VA: 0x4C68730
	private void UpdatePreReleaseReviewState(ReviewFinishedNtf nft) { }

	// RVA: 0x4C69BE8 Offset: 0x4C69BE8 VA: 0x4C69BE8
	public void UpdateWorkShopRoomCard(uint freeNum, bool refresh) { }

	// RVA: 0x4C69E0C Offset: 0x4C69E0C VA: 0x4C69E0C
	public List<WorkshopTagMatchDesc> get_TagMatch() { }

	// RVA: 0x4C64FF4 Offset: 0x4C64FF4 VA: 0x4C64FF4
	public void set_TagMatch(List<WorkshopTagMatchDesc> value) { }

	// RVA: 0x4C6A1F8 Offset: 0x4C6A1F8 VA: 0x4C6A1F8
	public List<UGCCustomModeTemplateRuleData> GetUGCCustomModeTemplateRuleDataList() { }

	// RVA: 0x4C6A404 Offset: 0x4C6A404 VA: 0x4C6A404
	public List<WorkshopRecommendSeriesDesc> GetRecommendSeriesDesc() { }

	// RVA: 0x4C6A464 Offset: 0x4C6A464 VA: 0x4C6A464
	public List<WorkshopCategoryPageDesc> GetCategoryPageDesc() { }

	// RVA: 0x4C6A4C4 Offset: 0x4C6A4C4 VA: 0x4C6A4C4
	public List<WorkshopTemplateConfigDesc> GetWorkshopTemplateList() { }

	// RVA: 0x4C6A524 Offset: 0x4C6A524 VA: 0x4C6A524
	public List<SceneEditSlotInfo> GetTagMatchResourceDownloadInfos() { }

	// RVA: 0x4C6A59C Offset: 0x4C6A59C VA: 0x4C6A59C
	public WorkshopTimeLimitedModeRuleTagDesc GetTimeLimitedModeRuleTagDesc(uint tagId) { }

	// RVA: 0x4C69E84 Offset: 0x4C69E84 VA: 0x4C69E84
	public void RequestWorkshopCustomModeTemplateRule(LoadingType loadingType = 0) { }

	// RVA: 0x4C6A6C8 Offset: 0x4C6A6C8 VA: 0x4C6A6C8
	private void SetWorkshopMapSurveyData() { }

	// RVA: 0x4C6B048 Offset: 0x4C6B048 VA: 0x4C6B048
	public string GetWorkshopMapSurveyUrl(string code) { }

	// RVA: 0x4C6B154 Offset: 0x4C6B154 VA: 0x4C6B154
	public int GetWorkshopMapPlayNum(string code) { }

	// RVA: 0x4C6B2D0 Offset: 0x4C6B2D0 VA: 0x4C6B2D0
	public void LogFunnelClickByName(string name) { }

	// RVA: 0x4C6B524 Offset: 0x4C6B524 VA: 0x4C6B524
	public static bool HasPendingClipboardWorkshopInfo() { }

	// RVA: 0x4C6B5FC Offset: 0x4C6B5FC VA: 0x4C6B5FC
	public static bool HasPendingClipboardWorkshopRequest() { }

	// RVA: 0x4C6B6A0 Offset: 0x4C6B6A0 VA: 0x4C6B6A0
	public static UIWorkshopDetailV2Controller OpenPendingClipboardWorkshopDetail() { }

	// RVA: 0x4C6B968 Offset: 0x4C6B968 VA: 0x4C6B968
	public void RequestCheckShareCode(bool isLogin, LoadingType loadingType = 0, uint httpOption = 4, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4C6BA3C Offset: 0x4C6BA3C VA: 0x4C6BA3C
	public static void RequestCheckShareCodeStatic(bool isLogin, LoadingType loadingType = 0, uint httpOption = 4, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4C6C000 Offset: 0x4C6C000 VA: 0x4C6C000
	public void RequestShareCodeInGame(string str, Action<SceneEditSlotInfo> onFinished) { }

	// RVA: 0x4C6949C Offset: 0x4C6949C VA: 0x4C6949C
	public void RequestEditorChoiceWorkshopDetail(string code, Action<WorkshopBasicInfo> onFinished, bool force = false, Action<UIModelSceneEdit.EWorkshopDetailFetchFailReason> onFailed, bool needPgcInfo = false, uint httpOption = 4) { }

	// RVA: 0x4C6C450 Offset: 0x4C6C450 VA: 0x4C6C450
	public void RequestWorkshopDetailByCode(string code, Action<bool> onFinished) { }

	// RVA: 0x4C6C864 Offset: 0x4C6C864 VA: 0x4C6C864
	public void RequestRoomDetailInfo(string code) { }

	// RVA: 0x4C6CC60 Offset: 0x4C6CC60 VA: 0x4C6CC60
	public SceneEditSlotInfo GetRoomDetailInfo(string code) { }

	// RVA: 0x4C6CD3C Offset: 0x4C6CD3C VA: 0x4C6CD3C
	public void ClearRoomDetailInfo() { }

	// RVA: 0x4C6CDCC Offset: 0x4C6CDCC VA: 0x4C6CDCC
	public int GetRoomTemplateID(string workshopcode) { }

	// RVA: 0x4C6CEDC Offset: 0x4C6CEDC VA: 0x4C6CEDC
	public void RequestSearch(string code, bool isGMPreview = false) { }

	// RVA: 0x4C6D278 Offset: 0x4C6D278 VA: 0x4C6D278
	public void RequestSearchMap(string code, bool skipCD = false, Action<bool, SceneEditSlotInfo> onFinished) { }

	// RVA: 0x4C6D5C8 Offset: 0x4C6D5C8 VA: 0x4C6D5C8
	public void RequestSearchMaps(string str, bool skipCD = false, bool offlineSerach = false) { }

	// RVA: 0x4C6D9DC Offset: 0x4C6D9DC VA: 0x4C6D9DC
	public void RequestReportAsset(UGCResourceShopMetaData metaData, List<uint> common_datas, string common_text, List<uint> other_datas, string other_text) { }

	// RVA: 0x4C6DC08 Offset: 0x4C6DC08 VA: 0x4C6DC08
	public void RequestReport(string code, List<uint> common_datas, string common_text, List<uint> other_datas, string other_text, EUGCScene src, EUGCScene map_scene) { }

	// RVA: 0x4C6DFAC Offset: 0x4C6DFAC VA: 0x4C6DFAC
	public void UpdateWorkshopMatchResultData(uint DeltaExp, uint DeltaPlayCount, uint PlayDuration, uint AccountTotalExp, bool ReachDailyLimit) { }

	// RVA: 0x4C6E0F8 Offset: 0x4C6E0F8 VA: 0x4C6E0F8
	public WorkshopAccountInfo GetMyAccountWorkShopInfo() { }

	// RVA: 0x4C6E150 Offset: 0x4C6E150 VA: 0x4C6E150
	public UGCRSP_PersonalInfoResInner GetMyAccountResourceShopInfo() { }

	// RVA: 0x4C50934 Offset: 0x4C50934 VA: 0x4C50934
	public int get_MyMaxCost() { }

	// RVA: 0x4C6E1B0 Offset: 0x4C6E1B0 VA: 0x4C6E1B0
	public void InitMyMaxCost() { }

	// RVA: 0x4C6E2C0 Offset: 0x4C6E2C0 VA: 0x4C6E2C0
	public void RequestWorkShopPersonalInfo() { }

	// RVA: 0x4C6E5F4 Offset: 0x4C6E5F4 VA: 0x4C6E5F4
	public void ReqSetWorkshopBirthYear(int birthYear) { }

	// RVA: 0x4C6E83C Offset: 0x4C6E83C VA: 0x4C6E83C
	public bool IsCanClaimReward() { }

	// RVA: 0x4C6E93C Offset: 0x4C6E93C VA: 0x4C6E93C
	public void CheckLevelCanRewarded() { }

	// RVA: 0x4C6EBD0 Offset: 0x4C6EBD0 VA: 0x4C6EBD0
	public bool CheckLevelCanCreateBigMap() { }

	// RVA: 0x4C6ED58 Offset: 0x4C6ED58 VA: 0x4C6ED58
	private void SendUGCLoginInfo() { }

	// RVA: 0x4C6EE84 Offset: 0x4C6EE84 VA: 0x4C6EE84
	public void RequestRecommendationInfo(bool force = false) { }

	// RVA: 0x4C6F1E4 Offset: 0x4C6F1E4 VA: 0x4C6F1E4
	public void RequestEditorChoiceById(uint id) { }

	// RVA: 0x4C6F56C Offset: 0x4C6F56C VA: 0x4C6F56C
	public List<WorkshopLatestInfo> GetWorkShopLatestInfos() { }

	// RVA: 0x4C6F5CC Offset: 0x4C6F5CC VA: 0x4C6F5CC
	public void RequestLatestInfo() { }

	// RVA: 0x4C6F948 Offset: 0x4C6F948 VA: 0x4C6F948
	public Dictionary<uint, List<string>> GetRecommendSeriesInfos() { }

	// RVA: 0x4C6F9A8 Offset: 0x4C6F9A8 VA: 0x4C6F9A8
	public bool CheckRecommendSeriesCache(List<uint> seriList) { }

	// RVA: 0x4C6FAD4 Offset: 0x4C6FAD4 VA: 0x4C6FAD4
	public void RequestRecommendSeriesInfo(List<uint> seriList) { }

	// RVA: 0x4C70154 Offset: 0x4C70154 VA: 0x4C70154
	private bool IsOfficialRecommendSeries(uint seriesID) { }

	// RVA: 0x4C70330 Offset: 0x4C70330 VA: 0x4C70330
	public void RequestCategoryInfo(uint id, int index) { }

	// RVA: 0x4C707D8 Offset: 0x4C707D8 VA: 0x4C707D8
	public void RequestOfficialMapInfo(int index) { }

	// RVA: 0x4C70C40 Offset: 0x4C70C40 VA: 0x4C70C40
	public void LeaveUGCCenter() { }

	// RVA: 0x4C710B8 Offset: 0x4C710B8 VA: 0x4C710B8
	public void CancelClearWaterfallData() { }

	// RVA: 0x4C7118C Offset: 0x4C7118C VA: 0x4C7118C
	public List<WorkshopMapPoolSortOptionDesc> GetWaterfallFliterData() { }

	// RVA: 0x4C711EC Offset: 0x4C711EC VA: 0x4C711EC
	public List<WorkshopLeaderboardConfigDesc> GetWaterfallLeaderboardConfig() { }

	// RVA: 0x4C7124C Offset: 0x4C7124C VA: 0x4C7124C
	public List<WorkshopCreatorPrivilegeDesc> GetWorkshopCreatorPrivilegeInfos() { }

	// RVA: 0x4C712CC Offset: 0x4C712CC VA: 0x4C712CC
	public WorkshopCreatorRewardDesc GetWorkshopCreatorRewardInfoByLevel(uint level) { }

	// RVA: 0x4C7003C Offset: 0x4C7003C VA: 0x4C7003C
	public UGCMapDataCacheManager get_MapDataCache() { }

	// RVA: 0x4C713D4 Offset: 0x4C713D4 VA: 0x4C713D4
	public WaterfallPoolData GetWaterfallPoolData(uint poolType = 0, uint genreID = 0) { }

	// RVA: 0x4C715E4 Offset: 0x4C715E4 VA: 0x4C715E4
	public List<WorkshopCodeWithRankInfo> GetWaterfallLeaderboardData(uint poolType = 0) { }

	// RVA: 0x4C716B0 Offset: 0x4C716B0 VA: 0x4C716B0
	public void SetWaterfallLeaderboardData(uint poolType = 0, List<WorkshopCodeWithRankInfo> data) { }

	// RVA: 0x4C717C8 Offset: 0x4C717C8 VA: 0x4C717C8
	public SceneEditSlotInfo GetWaterfallSlotInfo(string code) { }

	// RVA: 0x4C651F8 Offset: 0x4C651F8 VA: 0x4C651F8
	public void ClearWaterfallData() { }

	// RVA: 0x4C71860 Offset: 0x4C71860 VA: 0x4C71860
	public void RequestWaterfallPoolData(WaterfallPoolData data) { }

	// RVA: 0x4C71C10 Offset: 0x4C71C10 VA: 0x4C71C10
	public void RequestWaterfallLeaderboardData(WaterfallPoolData data) { }

	// RVA: 0x4C71E64 Offset: 0x4C71E64 VA: 0x4C71E64
	public void RequestBatchWaterfallLeaderboardData(List<WaterfallPoolData> dataList) { }

	// RVA: 0x4C72180 Offset: 0x4C72180 VA: 0x4C72180
	public void RequestWaterfallSlotInfo(List<string> codes, WaterfallPoolData data, bool needAddToValidCodeList = false, int lastIndex = 0) { }

	// RVA: 0x4C72490 Offset: 0x4C72490 VA: 0x4C72490
	public void RequestWaterfallSlotInfoByLeaderboard(List<int> nums, List<WaterfallPoolData> dataList) { }

	// RVA: 0x4C72B04 Offset: 0x4C72B04 VA: 0x4C72B04
	public List<WorkshopHistoryInfo> GetWorkshopHistoryInfos() { }

	// RVA: 0x4C72B64 Offset: 0x4C72B64 VA: 0x4C72B64
	public bool get_NeedRefreshHistory() { }

	// RVA: 0x4C6505C Offset: 0x4C6505C VA: 0x4C6505C
	public void set_NeedRefreshHistory(bool value) { }

	// RVA: 0x4C72EE0 Offset: 0x4C72EE0 VA: 0x4C72EE0
	public void RequestHistoryInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4C73258 Offset: 0x4C73258 VA: 0x4C73258
	public void RequestSelfdomInfo(bool isFirst) { }

	// RVA: 0x4C7389C Offset: 0x4C7389C VA: 0x4C7389C
	public bool CheckRefreshSelfdomInfoCD() { }

	// RVA: 0x4C73BDC Offset: 0x4C73BDC VA: 0x4C73BDC
	public void RequestLikeCode(string code, bool isLike, EUGCScene scene) { }

	// RVA: 0x4C73ED8 Offset: 0x4C73ED8 VA: 0x4C73ED8
	public void RequestCommentCode(SceneEditSlotInfo info, uint[] tags, EUGCScene src, ulong match_id) { }

	// RVA: 0x4C74288 Offset: 0x4C74288 VA: 0x4C74288
	public bool IsCommentDuringCD(string code) { }

	// RVA: 0x4C743B4 Offset: 0x4C743B4 VA: 0x4C743B4
	public bool IsConsoleCheckCD(out float cd) { }

	// RVA: 0x4C7452C Offset: 0x4C7452C VA: 0x4C7452C
	public bool IsQuickJoinDuringCD(out float cd) { }

	// RVA: 0x4C7469C Offset: 0x4C7469C VA: 0x4C7469C
	private void HandleErrorMsg() { }

	// RVA: 0x4C691F0 Offset: 0x4C691F0 VA: 0x4C691F0
	private void ShowPopTips(string msg, object[] data) { }

	// RVA: 0x4C74B88 Offset: 0x4C74B88 VA: 0x4C74B88
	public void CloseWorkshopDetailLoadingUIImmediately() { }

	// RVA: 0x4C74CC4 Offset: 0x4C74CC4 VA: 0x4C74CC4
	private void LoadSceneEditGame() { }

	// RVA: 0x4C75148 Offset: 0x4C75148 VA: 0x4C75148
	public byte[] ExtractWorkshopBitMap(EFPAIPBFPCG sceneBuilder) { }

	// RVA: 0x4C757B0 Offset: 0x4C757B0 VA: 0x4C757B0
	public byte[] ExtractWorkshopIconMap(Dictionary<int, SceneEditObjectBase> itemMap) { }

	// RVA: 0x4C75AC4 Offset: 0x4C75AC4 VA: 0x4C75AC4
	public List<uint> ExtractTags() { }

	// RVA: 0x4C75C00 Offset: 0x4C75C00 VA: 0x4C75C00
	public List<uint> ExtractGraphTags() { }

	// RVA: 0x4C760C4 Offset: 0x4C760C4 VA: 0x4C760C4
	public List<uint> ExtractSceneEditObjectTags(Dictionary<int, SceneEditObjectBase> itemMap) { }

	// RVA: 0x4C765A0 Offset: 0x4C765A0 VA: 0x4C765A0
	public GOMNMIEHAGH ExtractModeSetting() { }

	// RVA: 0x4C76654 Offset: 0x4C76654 VA: 0x4C76654
	public bool IsWorkshopBanned() { }

	// RVA: 0x4C766AC Offset: 0x4C766AC VA: 0x4C766AC
	public bool IsWorkshopManager() { }

	// RVA: 0x4C7670C Offset: 0x4C7670C VA: 0x4C7670C
	public uint GetAuthorTag() { }

	// RVA: 0x4C7676C Offset: 0x4C7676C VA: 0x4C7676C
	public GallerySocialMediaInfo get_SelfSocialMediaInfo() { }

	// RVA: 0x4C767CC Offset: 0x4C767CC VA: 0x4C767CC
	public GalleryShow.SocialMediaType get_SelfShowMedia() { }

	// RVA: 0x4C7682C Offset: 0x4C7682C VA: 0x4C7682C
	public void RequestSetDisplaySocialMedia(GalleryShow.SocialMediaType targetType, Action<bool> callback) { }

	// RVA: 0x4C76C78 Offset: 0x4C76C78 VA: 0x4C76C78
	public void UpdateSelfSocialMediaProfile(SocialProfileInfo profileInfo, bool isBinding) { }

	// RVA: 0x4C76EC4 Offset: 0x4C76EC4 VA: 0x4C76EC4
	public void RemoveSelfSocialMediaProfile(uint platform) { }

	// RVA: 0x4C53D74 Offset: 0x4C53D74 VA: 0x4C53D74
	public UIWorkshopDetailV2Controller OpenWorkshopDetailWnd(SceneEditSlotInfo slotInfo, EUGCScene scene, EOpenWorkshopDetailFrom from = 0, ESceneEditUGCCenterTabIndex tabIndex = 0, bool needPopEventLog = true, EUGCWndFrom wndFrom = 0, bool roomAutoEventLog = true, EditorConnectionMode editorConnectionMode = 2) { }

	// RVA: 0x4C6B824 Offset: 0x4C6B824 VA: 0x4C6B824
	public void LogUGCMapPopup(SceneEditSlotInfo slotInfo, UINavigationUtil.UINavigationFrom ui_from, string from_info) { }

	// RVA: 0x4C76FE4 Offset: 0x4C76FE4 VA: 0x4C76FE4
	public void RecordQuickJoinMap(SceneEditSlotInfo info) { }

	// RVA: 0x4C77434 Offset: 0x4C77434 VA: 0x4C77434
	public List<SceneEditSlotInfo> GetCreateRoomSlotInfos(UIModelSceneEdit.EWorkShopCreateRoomSrc src) { }

	// RVA: 0x4C77F50 Offset: 0x4C77F50 VA: 0x4C77F50
	public void SetRoomCreateSrcWorkshopCode(UIModelSceneEdit.EWorkShopCreateRoomSrc src, string wscode) { }

	// RVA: 0x4C78088 Offset: 0x4C78088 VA: 0x4C78088
	public UIModelSceneEdit.EWorkShopCreateRoomSrc GetRoomCreateSrc() { }

	// RVA: 0x4C781D8 Offset: 0x4C781D8 VA: 0x4C781D8
	public string GetRoomCreateWorkshopCode() { }

	// RVA: 0x4C78340 Offset: 0x4C78340 VA: 0x4C78340
	public List<UGCRemarkRuleData> get_RemarkRuleDataList() { }

	// RVA: 0x4C7855C Offset: 0x4C7855C VA: 0x4C7855C
	public UIModelSceneEdit.CreatorFeedBackData get_LastSaveCFData() { }

	// RVA: 0x4C786D8 Offset: 0x4C786D8 VA: 0x4C786D8
	public EWorkshop.QuickJoinSwitchType get_WorkshopQuickJoinSwitch() { }

	// RVA: 0x4C78744 Offset: 0x4C78744 VA: 0x4C78744
	public void set_WorkshopQuickJoinSwitch(EWorkshop.QuickJoinSwitchType value) { }

	// RVA: 0x4C77394 Offset: 0x4C77394 VA: 0x4C77394
	public Queue<SceneEditSlotInfo> get_RecentQuickJoinSlotInfo() { }

	// RVA: 0x4C787AC Offset: 0x4C787AC VA: 0x4C787AC
	public void set_RecentQuickJoinSlotInfo(Queue<SceneEditSlotInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4C7881C Offset: 0x4C7881C VA: 0x4C7881C
	public byte[] get_CustomCover() { }

	[CompilerGenerated]
	// RVA: 0x4C78824 Offset: 0x4C78824 VA: 0x4C78824
	internal void set_CustomCover(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x4C78830 Offset: 0x4C78830 VA: 0x4C78830
	public byte[] get_TemplateCover() { }

	[CompilerGenerated]
	// RVA: 0x4C78838 Offset: 0x4C78838 VA: 0x4C78838
	internal void set_TemplateCover(byte[] value) { }

	// RVA: 0x4C78844 Offset: 0x4C78844 VA: 0x4C78844
	public void SaveCreatorData(ulong mapSubscription, ulong mapLike, ulong assetLike, ulong assetBuy) { }

	// RVA: 0x4C789D0 Offset: 0x4C789D0 VA: 0x4C789D0
	private void SaveLastOpenCFTimeStamp() { }

	// RVA: 0x4C78ADC Offset: 0x4C78ADC VA: 0x4C78ADC
	private void DeleteCFLocalData() { }

	// RVA: 0x4C78BE4 Offset: 0x4C78BE4 VA: 0x4C78BE4
	public bool CheckShowCFPopWin() { }

	// RVA: 0x4C78ED0 Offset: 0x4C78ED0 VA: 0x4C78ED0
	public int GetAuthorPublishedAssetCount() { }

	// RVA: 0x4C78F48 Offset: 0x4C78F48 VA: 0x4C78F48
	public UISceneEditCreatorFeedbackPopWndController OpenCreatorFeedBackWnd() { }

	// RVA: 0x4C790BC Offset: 0x4C790BC VA: 0x4C790BC
	public bool CheckHasOpendUserAgreement() { }

	// RVA: 0x4C791A4 Offset: 0x4C791A4 VA: 0x4C791A4
	public void SetHasOpendUserAgreementOpen() { }

	// RVA: 0x4C7927C Offset: 0x4C7927C VA: 0x4C7927C
	public bool EnableShowGMVerify() { }

	// RVA: 0x4C792D8 Offset: 0x4C792D8 VA: 0x4C792D8
	public UGCRoomMatchMakingData GetRoomMatchData() { }

	// RVA: 0x4C79A5C Offset: 0x4C79A5C VA: 0x4C79A5C
	public void RefreshDeterminedMap() { }

	// RVA: 0x4C79D20 Offset: 0x4C79D20 VA: 0x4C79D20
	public bool IsWorkshopItemForbidden(uint itemId) { }

	// RVA: 0x4C79DCC Offset: 0x4C79DCC VA: 0x4C79DCC
	public bool IsWorkshopAPIForbidden(string apiName) { }

	// RVA: 0x4C79E94 Offset: 0x4C79E94 VA: 0x4C79E94
	public Dictionary<uint, Dictionary<string, List<string>>> get_CrossRegionConfig() { }

	// RVA: 0x4C7A37C Offset: 0x4C7A37C VA: 0x4C7A37C
	public void RequestGoPosInfo(string shareCode, Action<WorkShopVideoInfo> callback) { }

	// RVA: 0x4C7A6D0 Offset: 0x4C7A6D0 VA: 0x4C7A6D0
	public List<WorkshopReportConfig> get_WorkshopReportConfigs() { }

	// RVA: 0x4C7A74C Offset: 0x4C7A74C VA: 0x4C7A74C
	public void InitReportCSV() { }

	// RVA: 0x4C7ABB4 Offset: 0x4C7ABB4 VA: 0x4C7ABB4
	public List<AssetStoreReportConfig> get_AssetStoreReportConfigs() { }

	// RVA: 0x4C7AC30 Offset: 0x4C7AC30 VA: 0x4C7AC30
	public void InitAssetStoreReportCSV() { }

	// RVA: 0x4C7B098 Offset: 0x4C7B098 VA: 0x4C7B098
	public Dictionary<uint, UGCMapLabelConfig> get_WorkshopMapLabelsDesc() { }

	// RVA: 0x4C7B114 Offset: 0x4C7B114 VA: 0x4C7B114
	private void InitWorkshopMapLabelsDesc() { }

	// RVA: 0x4C7B268 Offset: 0x4C7B268 VA: 0x4C7B268
	public UGCMapLabelConfig GetActiveMapLabelConfig(uint[] ids) { }

	// RVA: 0x4C7B3F0 Offset: 0x4C7B3F0 VA: 0x4C7B3F0
	public Dictionary<uint, UGCCreatorLabelConfig> get_WorkshopAuthorLabelsDesc() { }

	// RVA: 0x4C7B464 Offset: 0x4C7B464 VA: 0x4C7B464
	private void InitWorkshopAuthorLabelsDesc() { }

	// RVA: 0x4C7B5B0 Offset: 0x4C7B5B0 VA: 0x4C7B5B0
	public UGCCreatorLabelConfig GetActiveAuthorLabelConfig(uint[] ids) { }

	// RVA: 0x4C7B728 Offset: 0x4C7B728 VA: 0x4C7B728
	public void InitAlgorithmRecordDownloadGameData(List<string> workshopCodes) { }

	// RVA: 0x4C7B89C Offset: 0x4C7B89C VA: 0x4C7B89C
	private void RecordStartDownloadGameData(string workshopCode) { }

	[IDTag(1)]
	// RVA: 0x4C7B914 Offset: 0x4C7B914 VA: 0x4C7B914
	private void RecordFinishDownloadGameData(string workshopCode, byte[] gameData) { }

	[IDTag(0)]
	// RVA: 0x4C7B9B0 Offset: 0x4C7B9B0 VA: 0x4C7B9B0
	private void RecordFinishDownloadGameData(string workshopCode, string localPath) { }

	// RVA: 0x4C7BA44 Offset: 0x4C7BA44 VA: 0x4C7BA44
	public void StartRecordResCheck() { }

	// RVA: 0x4C7BAB0 Offset: 0x4C7BAB0 VA: 0x4C7BAB0
	public void EndRecordResCheck() { }

	// RVA: 0x4C7BB1C Offset: 0x4C7BB1C VA: 0x4C7BB1C
	public void SubmitRecordResCheck() { }

	// RVA: 0x4C7BB90 Offset: 0x4C7BB90 VA: 0x4C7BB90
	public void CollectLevelObjectInfoAndShopInfo(List<OFEKIGNEJHE> itemInfos, List<GKJADIFGDFB> resourceInfos, List<LEJFMDDMNOH> hudPrefabDataList) { }

	// RVA: 0x4C7CBDC Offset: 0x4C7CBDC VA: 0x4C7CBDC
	public Dictionary<uint, UGCAI_SetParameter_Mapping> get_UGCAISetParameterMapping() { }

	// RVA: 0x4C7CC50 Offset: 0x4C7CC50 VA: 0x4C7CC50
	private void InitUGCAISetParameterMapping() { }

	// RVA: 0x4C7CD9C Offset: 0x4C7CD9C VA: 0x4C7CD9C
	public UGCAI_SetParameter_Mapping GetParameterDataByName(string name) { }

	// RVA: 0x4C7CFE4 Offset: 0x4C7CFE4 VA: 0x4C7CFE4
	public UGCAI_SetParameter_Mapping GetParameterDataByID(int id) { }

	// RVA: 0x4C7D0EC Offset: 0x4C7D0EC VA: 0x4C7D0EC
	public void RequestChangeCraftlandEditPresence(EPresence.AccountCraftLandEditStatus status) { }

	// RVA: 0x4C7D1D8 Offset: 0x4C7D1D8 VA: 0x4C7D1D8
	public string[] GetItemGenSearchHistories() { }

	// RVA: 0x4C7D3D4 Offset: 0x4C7D3D4 VA: 0x4C7D3D4
	public void AddItemGenSearchHistory(string searchHistory) { }

	// RVA: 0x4C7D6D8 Offset: 0x4C7D6D8 VA: 0x4C7D6D8
	public void ResetItemGenSearchHistory() { }

	// RVA: 0x4C7D7C4 Offset: 0x4C7D7C4 VA: 0x4C7D7C4
	public bool HasItemGenSearchHistory() { }

	// RVA: 0x4C7D978 Offset: 0x4C7D978 VA: 0x4C7D978
	public List<UGCAI_3DGen_RecoList> GetRandomItemGenGuess() { }

	[IDTag(0)]
	// RVA: 0x4C7DBF0 Offset: 0x4C7DBF0 VA: 0x4C7DBF0
	public bool DownloadResourceBytes(UGCResourceShopMetaData metaData, Action onSuccess, Action onFailure) { }

	// RVA: 0x4C7DE98 Offset: 0x4C7DE98 VA: 0x4C7DE98
	public List<WorkshopGenreID> GetWorkshopGenreIDs() { }

	// RVA: 0x4C7DFFC Offset: 0x4C7DFFC VA: 0x4C7DFFC
	public WorkshopGenreID GetWorkshopGenreIDByID(uint genreId) { }

	// RVA: 0x4C7E164 Offset: 0x4C7E164 VA: 0x4C7E164
	public WorkshopGenreID GetWorkshopEditGenreIDBySlotInfo(SceneEditSlotInfo info) { }

	// RVA: 0x4C7E2C4 Offset: 0x4C7E2C4 VA: 0x4C7E2C4
	public WorkshopGenreID GetWorkshopServerGenreIDBySlotInfo(SceneEditSlotInfo info) { }

	// RVA: 0x4C7E424 Offset: 0x4C7E424 VA: 0x4C7E424
	public List<WorkshopTagType> GetWorkshopTagType() { }

	// RVA: 0x4C7E588 Offset: 0x4C7E588 VA: 0x4C7E588
	public List<WorkshopModeTagData> GetWorkshopModeTagDataByTagType(uint tagTypeId) { }

	// RVA: 0x4C7EB50 Offset: 0x4C7EB50 VA: 0x4C7EB50
	public List<uint> FilterManualTags(uint[] raw) { }

	// RVA: 0x4C7EDB0 Offset: 0x4C7EDB0 VA: 0x4C7EDB0
	public List<WorkShopPlayerStartTag> GetWorkShopPlayerStartTag() { }

	// RVA: 0x4C7EF14 Offset: 0x4C7EF14 VA: 0x4C7EF14
	public void StoreBeforeClose(object[] parameters) { }

	// RVA: 0x4C7F078 Offset: 0x4C7F078 VA: 0x4C7F078
	public object[] GetRestoreParameters() { }

	// RVA: 0x4C650D4 Offset: 0x4C650D4 VA: 0x4C650D4
	public void ClearRestoreParameters() { }

	// RVA: 0x4C6513C Offset: 0x4C6513C VA: 0x4C6513C
	public void ClearRestoreParametersDelayCall() { }

	// RVA: 0x4C7F0D8 Offset: 0x4C7F0D8 VA: 0x4C7F0D8
	public void StoreUGCUserCenterBeforeClose(uint tabType) { }

	// RVA: 0x4C7F2FC Offset: 0x4C7F2FC VA: 0x4C7F2FC
	public bool TryConsumeUGCUserCenterRestore(out uint tabType) { }

	// RVA: 0x4C7F3D4 Offset: 0x4C7F3D4 VA: 0x4C7F3D4
	public void ClearUGCUserCenterRestore() { }

	// RVA: 0x4C7F240 Offset: 0x4C7F240 VA: 0x4C7F240
	public void ClearUGCUserCenterRestoreDelayCall() { }

	// RVA: 0x4C7F43C Offset: 0x4C7F43C VA: 0x4C7F43C Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4C7FB98 Offset: 0x4C7FB98 VA: 0x4C7FB98 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4C7FC94 Offset: 0x4C7FC94 VA: 0x4C7FC94
	public bool CheckShowPlayPreference(out EventLogger.EventTypeUGCPlatformStartSurveySubmitTriggerReason triggerReason) { }

	// RVA: 0x4C7FED8 Offset: 0x4C7FED8 VA: 0x4C7FED8
	public void MarkPlayPreferenceShown() { }

	// RVA: 0x4C8000C Offset: 0x4C8000C VA: 0x4C8000C
	public void RecordPlayPreferenceLastVisit() { }

	// RVA: 0x4C8017C Offset: 0x4C8017C VA: 0x4C8017C
	public SceneEditSlotInfo get_GameMapSlotInfo() { }

	// RVA: 0x4C801D4 Offset: 0x4C801D4 VA: 0x4C801D4
	public void set_GameMapSlotInfo(SceneEditSlotInfo value) { }

	// RVA: 0x4C80244 Offset: 0x4C80244 VA: 0x4C80244
	public SceneEditSlotInfo get_SelectedSlotInfo() { }

	// RVA: 0x4C802A4 Offset: 0x4C802A4 VA: 0x4C802A4
	public void set_SelectedSlotInfo(SceneEditSlotInfo value) { }

	// RVA: 0x4C54A94 Offset: 0x4C54A94 VA: 0x4C54A94
	public bool get_DelayClearOnReturnToLobby() { }

	// RVA: 0x4C54AEC Offset: 0x4C54AEC VA: 0x4C54AEC
	public void set_DelayClearOnReturnToLobby(bool value) { }

	// RVA: 0x4C80314 Offset: 0x4C80314 VA: 0x4C80314
	public void SetLoadingSceneSlotInfoOffline(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C803A4 Offset: 0x4C803A4 VA: 0x4C803A4
	public void SetLoadingSceneSlotInfo(MatchmakingSussNtf resData) { }

	// RVA: 0x4C806E0 Offset: 0x4C806E0 VA: 0x4C806E0
	public SceneEditSlotInfo GetLoadingSccEditSlotInfo() { }

	[IDTag(1)]
	// RVA: 0x4C80740 Offset: 0x4C80740 VA: 0x4C80740
	public string GetRandomWorkshopLoadingTipKey(string excludeKey) { }

	[IDTag(0)]
	// RVA: 0x4C807C4 Offset: 0x4C807C4 VA: 0x4C807C4
	public string GetRandomWorkshopLoadingTipKey(out int index, string excludeKey) { }

	// RVA: 0x4C80ED0 Offset: 0x4C80ED0 VA: 0x4C80ED0
	public int GetWorkshopLoadingTipPoolSize() { }

	// RVA: 0x4C809E4 Offset: 0x4C809E4 VA: 0x4C809E4
	private void LoadWorkshopLoadingTipsIfNeeded() { }

	// RVA: 0x4C80CBC Offset: 0x4C80CBC VA: 0x4C80CBC
	private int CalcWorkshopLoadingTipsTotalWeight(string excludeKey) { }

	// RVA: 0x4C80E10 Offset: 0x4C80E10 VA: 0x4C80E10
	private static bool IsValidWorkshopLoadingTip(WorkShopLoadingTipsData data, string excludeKey) { }

	// RVA: 0x4C81000 Offset: 0x4C81000 VA: 0x4C81000
	public bool EnterSceneEditInPreview(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C81428 Offset: 0x4C81428 VA: 0x4C81428
	private void OnEnterSceneEditAdjustCameraData() { }

	[IDTag(0)]
	// RVA: 0x4C814CC Offset: 0x4C814CC VA: 0x4C814CC
	public bool EnterSceneEditWithMySlot(uint slotID, uint templateID, uint mapID, uint areaID, bool download, bool reEnterEdit = false, UIModelSceneEdit.EEnterSceneEditMode editMode = 1, EWorkshop.SlotType slotType = 5, SceneEditSlotInfo oriSlotInfo) { }

	[IDTag(1)]
	// RVA: 0x4C81B78 Offset: 0x4C81B78 VA: 0x4C81B78
	public bool EnterSceneEditWithMySlot(SceneEditSlotInfo slotInfo, bool download, UIModelSceneEdit.EEnterSceneEditMode editMode = 1) { }

	// RVA: 0x4C820C4 Offset: 0x4C820C4 VA: 0x4C820C4
	public bool EnterSceneEditWithCreateNew(uint id, string name, bool nameEdited, uint map, uint mode, uint template, uint areaID = 0) { }

	// RVA: 0x4C826B4 Offset: 0x4C826B4 VA: 0x4C826B4
	public int get_TutorialLoadingTipIndex() { }

	// RVA: 0x4C533FC Offset: 0x4C533FC VA: 0x4C533FC
	public void set_TutorialLoadingTipIndex(int value) { }

	[IDTag(1)]
	// RVA: 0x4C82714 Offset: 0x4C82714 VA: 0x4C82714
	public bool EnterSceneEditWithTutorialLevel() { }

	[IDTag(0)]
	// RVA: 0x4C82780 Offset: 0x4C82780 VA: 0x4C82780
	public bool EnterSceneEditWithTutorialLevel(uint mapId, uint areaId = 0) { }

	// RVA: 0x4C832B4 Offset: 0x4C832B4 VA: 0x4C832B4
	public bool EnterSceneEditWithSecEdit(SceneEditSlotInfo info, uint slotId, string name) { }

	// RVA: 0x4C8389C Offset: 0x4C8389C VA: 0x4C8389C
	public SceneEditSlotInfo GetLatestSceneEditSlotInfo() { }

	// RVA: 0x4C838FC Offset: 0x4C838FC VA: 0x4C838FC
	public List<SceneEditSlotInfo> GetLatestSearchSlotInfos() { }

	// RVA: 0x4C8395C Offset: 0x4C8395C VA: 0x4C8395C
	public bool GetLatestSearchWithCodeSucceeded() { }

	// RVA: 0x4C839BC Offset: 0x4C839BC VA: 0x4C839BC
	public void SetLatestSelectedSlotID(uint id) { }

	// RVA: 0x4C83A24 Offset: 0x4C83A24 VA: 0x4C83A24
	public UINavigationUtil.UINavigationFrom GetLatestSource() { }

	// RVA: 0x4C83A84 Offset: 0x4C83A84 VA: 0x4C83A84
	public bool PopulateSlotInfoToSceneEditGame(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C83C14 Offset: 0x4C83C14 VA: 0x4C83C14
	private void LoadLocalSaves() { }

	// RVA: 0x4C83E70 Offset: 0x4C83E70 VA: 0x4C83E70
	public void NotifyDataSavedInGame() { }

	// RVA: 0x4C83F0C Offset: 0x4C83F0C VA: 0x4C83F0C
	public void UpdateAuthorAndLocalSaveSlot(uint slotId) { }

	// RVA: 0x4C84018 Offset: 0x4C84018 VA: 0x4C84018
	public void UpdtaeAuthorAndLocalRuntimeData(uint slotId) { }

	// RVA: 0x4C840FC Offset: 0x4C840FC VA: 0x4C840FC
	public void CopyLocalSaveTo(uint srcSlotId, uint destSlotId, EWorkshop.SlotType srcType) { }

	// RVA: 0x4C84528 Offset: 0x4C84528 VA: 0x4C84528
	public bool SaveAsToSlot(uint srcSlotId, uint destSlotId, EWorkshop.SlotType srcSlotType) { }

	// RVA: 0x4C84810 Offset: 0x4C84810 VA: 0x4C84810
	public void LobbySaveAsToEmptySlot(uint srcSlotId, EWorkshop.SlotType srcSlotType, Action<bool, uint> callback) { }

	// RVA: 0x4C8498C Offset: 0x4C8498C VA: 0x4C8498C
	public void InGameSaveAsToEmptySlot(uint srcSlotId, EWorkshop.SlotType srcSlotType, Action<bool, uint> callback) { }

	// RVA: 0x4C84DC4 Offset: 0x4C84DC4 VA: 0x4C84DC4
	public void SwitchEditingToNewSlot(uint destSlotId, bool reopenModeSetting) { }

	// RVA: 0x4C852E8 Offset: 0x4C852E8 VA: 0x4C852E8
	public uint GetNextUnlockSlotID() { }

	// RVA: 0x4C85470 Offset: 0x4C85470 VA: 0x4C85470
	public uint GetNextEmptySlotID() { }

	// RVA: 0x4C855F8 Offset: 0x4C855F8 VA: 0x4C855F8
	public void RequestGameMapSlotInfo(string code, bool isGMPreview = false, Action action) { }

	// RVA: 0x4C859D0 Offset: 0x4C859D0 VA: 0x4C859D0
	public void RequestInGameMapSlotInfo(string code, Action<SceneEditSlotInfo> action) { }

	// RVA: 0x4C85D0C Offset: 0x4C85D0C VA: 0x4C85D0C
	public void OnUploadCDNSuccResponse(MGOHEECJAHP info, EWorkshop.SlotType slotType) { }

	// RVA: 0x4C78DC0 Offset: 0x4C78DC0 VA: 0x4C78DC0
	public int GetAuthorPublishedSlotCount() { }

	// RVA: 0x4C860B0 Offset: 0x4C860B0 VA: 0x4C860B0
	public bool get_IsLoadingCDN() { }

	// RVA: 0x4C861BC Offset: 0x4C861BC VA: 0x4C861BC
	public static byte[] CompressGzip(byte[] inputBytes) { }

	// RVA: 0x4C86578 Offset: 0x4C86578 VA: 0x4C86578
	public static byte[] UnGZip(byte[] byteArray) { }

	// RVA: 0x4C869EC Offset: 0x4C869EC VA: 0x4C869EC
	private static bool TryBuildClientRuntimeDataForUpload(uint slotID, byte[] runtimeDataBytes, out byte[] clientRuntimeDataBytes) { }

	// RVA: 0x4C872FC Offset: 0x4C872FC VA: 0x4C872FC
	private static bool IsUploadBytesInvalidForUpload(uint slotID, string dataName, byte[] dataBytes, ulong expectedLength, byte[] expectedMD5) { }

	// RVA: 0x4C875B8 Offset: 0x4C875B8 VA: 0x4C875B8
	private static bool IsClientRuntimeDataValidForUpload(SceneEditSlotInfo slotInfo, byte[] clientRuntimeDataBytes) { }

	// RVA: 0x4C876B4 Offset: 0x4C876B4 VA: 0x4C876B4
	private bool CheckUploadURLs(byte[] projectBytes, byte[] runtimeBytes, byte[] clientRuntimeBytes) { }

	// RVA: 0x4C87770 Offset: 0x4C87770 VA: 0x4C87770
	private bool IsProjectDataURLsValid(byte[] bytes) { }

	// RVA: 0x4C8786C Offset: 0x4C8786C VA: 0x4C8786C
	private bool IsVersionControlDataURLsValid(byte[] bytes) { }

	// RVA: 0x4C87968 Offset: 0x4C87968 VA: 0x4C87968
	private bool IsDownloadDescURLsValid(byte[] bytes) { }

	// RVA: 0x4C88298 Offset: 0x4C88298 VA: 0x4C88298
	private List<CSVBaseData> GetUGCURLWhiteList() { }

	// RVA: 0x4C87EC4 Offset: 0x4C87EC4 VA: 0x4C87EC4
	private bool IsURLInWhiteList(Uri uri) { }

	// RVA: 0x4C883F8 Offset: 0x4C883F8 VA: 0x4C883F8
	private static void SaveClientRuntimeDataMetaForUpload(SceneEditSlotInfo slotInfo, byte[] clientRuntimeDataBytes) { }

	// RVA: 0x4C8879C Offset: 0x4C8879C VA: 0x4C8879C
	private static bool EnsureClientRuntimeDataForUpload(SceneEditSlotInfo slotInfo, byte[] runtimeDataBytes, out byte[] clientRuntimeDataBytes) { }

	// RVA: 0x4C88978 Offset: 0x4C88978 VA: 0x4C88978
	private void AppendCreatorTrace(CSGetUploadWorkshopURLReq req, uint slotID) { }

	// RVA: 0x4C88AC8 Offset: 0x4C88AC8 VA: 0x4C88AC8
	private void AppendUGCDefinedStrings(CSGetUploadWorkshopURLReq req, SceneEditSlotInfo slot) { }

	// RVA: 0x4C88E94 Offset: 0x4C88E94 VA: 0x4C88E94
	private void AddMapScoreDetails(CSGetUploadWorkshopURLReq req, SceneEditSlotInfo slot) { }

	// RVA: 0x4C891C8 Offset: 0x4C891C8 VA: 0x4C891C8
	private void AddAutoSaveDataStorage(CSGetUploadWorkshopURLReq req, SceneEditSlotInfo localSave) { }

	// RVA: 0x4C8937C Offset: 0x4C8937C VA: 0x4C8937C
	private bool IsAutoSaveEnabledInProjectFile(SceneEditSlotInfo localSave) { }

	// RVA: 0x4C8956C Offset: 0x4C8956C VA: 0x4C8956C
	private bool HasAutoSaveAttribute(HIDGKMMCLCM projectData, uint slotId) { }

	// RVA: 0x4C89984 Offset: 0x4C89984 VA: 0x4C89984
	private bool CheckBlockTxtValid(CSGetUploadWorkshopURLReq req) { }

	// RVA: 0x4C89A74 Offset: 0x4C89A74 VA: 0x4C89A74
	public void RequestUploadWorkShopDirtyWord(uint slot_id, EWorkshop.SlotType type, List<WorkshopWordFilter> strs) { }

	// RVA: 0x4C89DCC Offset: 0x4C89DCC VA: 0x4C89DCC
	public bool RequestUploadWorkshopCDN(SceneEditSlotInfo slot, bool update, bool needNotify = false) { }

	// RVA: 0x4C8B010 Offset: 0x4C8B010 VA: 0x4C8B010
	private void NotifyUploadWorkshopRequestFailed(uint slotId, string reason) { }

	// RVA: 0x4C8B2C8 Offset: 0x4C8B2C8 VA: 0x4C8B2C8
	public void RequestDownloadWorkshopCDN(UIModelSceneEdit.EWorkshopDownloadType downloadType, EWorkshop.SlotType slotType, uint slotID, uint destId, EWorkshop.SlotType destType = 5, Action callback, bool needTips = true) { }

	// RVA: 0x4C8B67C Offset: 0x4C8B67C VA: 0x4C8B67C
	public void OnDownLoadWorkShopCDNSuccResponse(CSDownloadWorkshopRes data, UIModelSceneEdit.EWorkshopDownloadType downloadType, EWorkshop.SlotType slotType, EWorkshop.SlotType destType, uint slotID, uint destID, byte[] cdnProjectBytes, byte[] cdnRuntimeBytes, byte[] coverBytes, Action callback, bool needTips = true) { }

	// RVA: 0x4C8B888 Offset: 0x4C8B888 VA: 0x4C8B888
	private void HandleDownloadInGame(EWorkshop.SlotType slotType, uint slotID, uint destID, byte[] downloadedProjectDataBytes, byte[] downloadedRuntimeDataBytes, byte[] coverBytes, Action callback) { }

	// RVA: 0x4C8BE3C Offset: 0x4C8BE3C VA: 0x4C8BE3C
	private void HandleDownloadLobbySaveAs(EWorkshop.SlotType slotType, uint srcId, uint destId, byte[] projectBytes, byte[] runtimeBytes, byte[] customCover, EWorkshop.SlotType destType = 5, Action callback, bool needTips = true) { }

	// RVA: 0x4C8C3E4 Offset: 0x4C8C3E4 VA: 0x4C8C3E4
	private void HandleDownloadAndSave(EWorkshop.SlotType slotType, uint srcId, uint destId, byte[] projectBytes, byte[] runtimeBytes, byte[] customCover, EWorkshop.SlotType destType = 5, Action callback, bool needTips = true) { }

	// RVA: 0x4C8C888 Offset: 0x4C8C888 VA: 0x4C8C888
	private void ProcessLocalSaveOnDel(uint slotId, EWorkshop.SlotType slotType) { }

	// RVA: 0x4C8CBF0 Offset: 0x4C8CBF0 VA: 0x4C8CBF0
	public void ClearCDNCache() { }

	// RVA: 0x4C8CD94 Offset: 0x4C8CD94 VA: 0x4C8CD94
	public void RequestPreview(string previewCode) { }

	// RVA: 0x4C8D0C4 Offset: 0x4C8D0C4 VA: 0x4C8D0C4
	public void RequestSecEdit(SceneEditSlotInfo info, uint destId) { }

	// RVA: 0x4C8D408 Offset: 0x4C8D408 VA: 0x4C8D408
	public void RequestSecEditInGame() { }

	// RVA: 0x4C64190 Offset: 0x4C64190 VA: 0x4C64190
	private void InitClearResInfoMapLimit() { }

	// RVA: 0x4C8D6DC Offset: 0x4C8D6DC VA: 0x4C8D6DC
	private void ClearResInfoMapLimit() { }

	// RVA: 0x4C8D76C Offset: 0x4C8D76C VA: 0x4C8D76C
	public bool IsInErrorMapSet(string workshopCode) { }

	// RVA: 0x4C8D814 Offset: 0x4C8D814 VA: 0x4C8D814
	public void RequestResInfo(SceneEditSlotInfo slotInfo, bool showDownloadPop = false, bool needLoading = true, bool force = false, EUGCScene from = 0, Action<bool> onComplete) { }

	// RVA: 0x4C8DE88 Offset: 0x4C8DE88 VA: 0x4C8DE88
	public void RequestResInfoWithExportUrl(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C8E0C8 Offset: 0x4C8E0C8 VA: 0x4C8E0C8
	public bool IsMapDownloading(string workshopCode) { }

	// RVA: 0x4C8E168 Offset: 0x4C8E168 VA: 0x4C8E168
	public void RequestGameData(SceneEditSlotInfo slotInfo, bool showDownloadPop = false) { }

	[IDTag(1)]
	// RVA: 0x4C8E7E0 Offset: 0x4C8E7E0 VA: 0x4C8E7E0
	public bool DownloadResourceBytes(List<UGCResInfo> resInfos, Dictionary<string, UGCResourceForGameData.PackageOrABFileInfo> fileInfos) { }

	// RVA: 0x4C8F360 Offset: 0x4C8F360 VA: 0x4C8F360
	private void DownloadResourceBytesInternal(List<UGCResourceForGameData.PackageOrABFileInfo> fileInfos) { }

	// RVA: 0x4C8F7DC Offset: 0x4C8F7DC VA: 0x4C8F7DC
	public void OnDownLoadPreivewCDNSuccResponse(CSPreviewWorkshopCodeRes data, string previewCode, byte[] downloadedBytes) { }

	// RVA: 0x4C8FBA0 Offset: 0x4C8FBA0 VA: 0x4C8FBA0
	public void OnDownLoadSecEditCDNSuccResponse(CSAllowRecreateRes data, SceneEditSlotInfo info, uint destId, byte[] downloadedBytes, byte[] runtimeBytes) { }

	// RVA: 0x4C8FFE8 Offset: 0x4C8FFE8 VA: 0x4C8FFE8
	public void OnDownLoadInGameSecEditCNDSuccResponse(uint slotID, byte[] cdnProjectBytes, byte[] cdnRuntimeBytes, byte[] coverBytes, Action callback) { }

	// RVA: 0x4C90604 Offset: 0x4C90604 VA: 0x4C90604
	public void OnDownloadFailed(UIModelSceneEdit.EWorkshopDownloadType downloadType, SceneEditSlotInfo slotInfo) { }

	// RVA: 0x4C906EC Offset: 0x4C906EC VA: 0x4C906EC
	public void OnDownloading() { }

	// RVA: 0x4C90790 Offset: 0x4C90790 VA: 0x4C90790
	public void OnUploadFailed(bool isUpdate) { }

	// RVA: 0x4C8F8C4 Offset: 0x4C8F8C4 VA: 0x4C8F8C4
	private void HandlePreviewInGame(string previewCode, byte[] downloadedProjectDataBytesForPreview) { }

	// RVA: 0x4C8FCBC Offset: 0x4C8FCBC VA: 0x4C8FCBC
	private void HandleDownLoadForSecEdit(SceneEditSlotInfo info, uint destId, byte[] downloadedProjectDataBytesForSecEdit, byte[] runtimeBytes) { }

	// RVA: 0x4C90878 Offset: 0x4C90878 VA: 0x4C90878
	private void HandleDownloadGameData(SceneEditSlotInfo info, byte[] gameData, bool showDownloadPop) { }

	// RVA: 0x4C90B78 Offset: 0x4C90B78 VA: 0x4C90B78
	private void HandleDownloadGameDataFromLocalPath(SceneEditSlotInfo info, string localPath, bool showDownloadPop) { }

	// RVA: 0x4C90928 Offset: 0x4C90928 VA: 0x4C90928
	private bool HandleDownloadGameDataResult(SceneEditSlotInfo info, bool downloadSucceed) { }

	// RVA: 0x4C90AA4 Offset: 0x4C90AA4 VA: 0x4C90AA4
	private void OnGameDataReady(SceneEditSlotInfo info, byte[] gameData, bool showDownloadPop) { }

	// RVA: 0x4C90C38 Offset: 0x4C90C38 VA: 0x4C90C38
	private void OnGameDataReadyFromLocalPath(SceneEditSlotInfo info, string localPath, bool showDownloadPop) { }

	// RVA: 0x4C90D0C Offset: 0x4C90D0C VA: 0x4C90D0C
	private void OnGameDataResInfoReady(SceneEditSlotInfo info, bool showDownloadPop) { }

	// RVA: 0x4C8F270 Offset: 0x4C8F270 VA: 0x4C8F270
	public void CloseLoadingUI(string reason) { }

	// RVA: 0x4C8E4F8 Offset: 0x4C8E4F8 VA: 0x4C8E4F8
	public void OpenLoadingUI(string reason, bool needResetDepth = false, int newDepth = 200, EUGCScene from = 0) { }

	// RVA: 0x4C9112C Offset: 0x4C9112C VA: 0x4C9112C
	private void CloseLoadingUIImmediately() { }

	// RVA: 0x4C9120C Offset: 0x4C9120C VA: 0x4C9120C
	public static bool IsCreatorFeedbackScreenshotWithinConfiguredLimit(byte[] bytes) { }

	// RVA: 0x4C91310 Offset: 0x4C91310 VA: 0x4C91310
	public static void ShowCreatorFeedbackFailureBox(string infoLocKey, UIPopupMessageBoxController.EStandardMessageBoxType mbType = 3, string reportLog, EventLogger.UGCSurveySceneType surveySceneType = 3) { }

	// RVA: 0x4C917A4 Offset: 0x4C917A4 VA: 0x4C917A4
	public void UploadCreatorFeedbackBytes(byte[] bytes, ECreatorFeedback.UploadFileType fileType, string fileExt, Action<bool, string, string> callback) { }

	// RVA: 0x4C91B70 Offset: 0x4C91B70 VA: 0x4C91B70
	public void FilterCreatorFeedbackDirtyWord(string description, Action<bool, bool, string> callback) { }

	// RVA: 0x4C91F74 Offset: 0x4C91F74 VA: 0x4C91F74
	public void SubmitCreatorFeedback(uint feedbackType, uint moduleSelection, string description, List<string> screenshotUrls, string reportLog, Action<bool, string> callback) { }

	[IteratorStateMachine]
	// RVA: 0x4C9284C Offset: 0x4C9284C VA: 0x4C9284C
	private IEnumerator UploadOneCreatorFeedbackFile(string url, byte[] data, Action<bool, string> done) { }

	// RVA: 0x4C645A8 Offset: 0x4C645A8 VA: 0x4C645A8
	private void LogoutUGCPush() { }

	// RVA: 0x4C92950 Offset: 0x4C92950 VA: 0x4C92950
	private void ResetUGCPushState() { }

	// RVA: 0x4C92A24 Offset: 0x4C92A24 VA: 0x4C92A24
	private bool IsUGCPushContextCurrent(string region, string language) { }

	// RVA: 0x4C92BB0 Offset: 0x4C92BB0 VA: 0x4C92BB0
	private void ApplyUGCPushConfiguration(CSGetWorkshopDescRes data, string region, string language) { }

	// RVA: 0x4C72BBC Offset: 0x4C72BBC VA: 0x4C72BBC
	public void RefreshUGCNotifications(bool requestConditionData = true) { }

	// RVA: 0x4C93A44 Offset: 0x4C93A44 VA: 0x4C93A44
	private void ReevaluateUGCPushNotifications() { }

	// RVA: 0x4C94014 Offset: 0x4C94014 VA: 0x4C94014
	private void ConvergeUGCPushNotifications() { }

	// RVA: 0x4C95264 Offset: 0x4C95264 VA: 0x4C95264
	private static int UGCPushContentHash(UIModelSceneEdit.UGCPushEntry entry) { }

	// RVA: 0x4C9590C Offset: 0x4C9590C VA: 0x4C9590C
	private static uint UGCPushHashAppend(uint hash, string value) { }

	// RVA: 0x4C954D8 Offset: 0x4C954D8 VA: 0x4C954D8
	private static void CancelUGCPushNotification(UIModelSceneEdit.UGCSavedPush saved) { }

	// RVA: 0x4C95764 Offset: 0x4C95764 VA: 0x4C95764
	private void ScheduleUGCPushNotification(UIModelSceneEdit.UGCPushEntry entry, UIModelSceneEdit.UGCSavedPush target) { }

	// RVA: 0x4C930B8 Offset: 0x4C930B8 VA: 0x4C930B8
	private void BuildUGCPushEntries(IList<WorkshopPushControlDesc> controls, IList<WorkshopPushDetailDesc> details, string region, string language) { }

	// RVA: 0x4C95FCC Offset: 0x4C95FCC VA: 0x4C95FCC
	private static string AppendUGCPushFromInfo(string subGoPos, uint pushId) { }

	// RVA: 0x4C959C0 Offset: 0x4C959C0 VA: 0x4C959C0
	private static int UGCPushRegionPriority(string value, string region) { }

	// RVA: 0x4C95A90 Offset: 0x4C95A90 VA: 0x4C95A90
	private static WorkshopPushDetailDesc SelectUGCPushDetail(IList<WorkshopPushDetailDesc> details, uint id, string language) { }

	// RVA: 0x4C92D30 Offset: 0x4C92D30 VA: 0x4C92D30
	private void LoadUGCSavedPushes() { }

	// RVA: 0x4C95620 Offset: 0x4C95620 VA: 0x4C95620
	private void SaveUGCSavedPushes() { }

	// RVA: 0x4C94DBC Offset: 0x4C94DBC VA: 0x4C94DBC
	private Nullable<bool> EvaluateUGCPushCondition(WorkshopPushControlDesc control) { }

	// RVA: 0x4C93BF4 Offset: 0x4C93BF4 VA: 0x4C93BF4
	private bool IsUGCPushMapSubscribed(string code) { }

	// RVA: 0x4C961A0 Offset: 0x4C961A0 VA: 0x4C961A0
	private static bool SameUGCPushMap(string first, string second) { }

	// RVA: 0x4C96248 Offset: 0x4C96248 VA: 0x4C96248
	private void StartMapFeedbackCooldown() { }

	// RVA: 0x4C96300 Offset: 0x4C96300 VA: 0x4C96300
	public bool IsMapFeedbackDuringCooldown() { }

	// RVA: 0x4C64F90 Offset: 0x4C64F90 VA: 0x4C64F90
	private void ResetMapFeedbackSubmitState() { }

	// RVA: 0x4C96410 Offset: 0x4C96410 VA: 0x4C96410
	public void SubmitMapFeedback(MapFeedbackSubmitData data, Action<MapFeedbackSubmitResult> callback) { }

	// RVA: 0x4C96714 Offset: 0x4C96714 VA: 0x4C96714
	public void MarkWorkshopRefreshAfterInGameMatchmaking() { }

	// RVA: 0x4C54A00 Offset: 0x4C54A00 VA: 0x4C54A00
	private void RefreshWorkshopAfterInGameMatchmaking() { }

	// RVA: 0x4C96770 Offset: 0x4C96770 VA: 0x4C96770
	public static string GetWorkshopVersionCode(SceneEditSlotInfo slot) { }

	// RVA: 0x4C9682C Offset: 0x4C9682C VA: 0x4C9682C
	public long GetWorkshopVersionForRequest(SceneEditSlotInfo slot, string diagnosticContext, bool showUnknownVersionTip = true) { }

	// RVA: 0x4C96B74 Offset: 0x4C96B74 VA: 0x4C96B74
	private bool TryConfirmWorkshopVersion(SceneEditSlotInfo slot, bool legacyResponse = false) { }

	// RVA: 0x4C96F84 Offset: 0x4C96F84 VA: 0x4C96F84
	public void OnLocalWorkshopGameDataDeleted() { }

	// RVA: 0x4C971C8 Offset: 0x4C971C8 VA: 0x4C971C8
	internal static bool IsUGCWorkshopVersionMap(uint gameMode) { }

	// RVA: 0x4C97270 Offset: 0x4C97270 VA: 0x4C97270
	public SceneEditSlotInfo GetCurrentWorkshopVersionSlot() { }

	// RVA: 0x4C97500 Offset: 0x4C97500 VA: 0x4C97500
	private string GetWorkshopVersionContext() { }

	// RVA: 0x4C97770 Offset: 0x4C97770 VA: 0x4C97770
	public void CheckWorkshopVersionContext() { }

	// RVA: 0x4C64414 Offset: 0x4C64414 VA: 0x4C64414
	private void ResetWorkshopVersionState() { }

	// RVA: 0x4C97804 Offset: 0x4C97804 VA: 0x4C97804
	public long GetLocalWorkshopVersion(SceneEditSlotInfo slot) { }

	// RVA: 0x4C97870 Offset: 0x4C97870 VA: 0x4C97870
	public void FillCurrentWorkshopVersion(List<WorkshopMapVersionInfo> versions) { }

	// RVA: 0x4C97A8C Offset: 0x4C97A8C VA: 0x4C97A8C
	public void OnWorkshopCoreDataPrepared(SceneEditSlotInfo slot, bool legacyResponse = false) { }

	// RVA: 0x4C97058 Offset: 0x4C97058 VA: 0x4C97058
	private void QueueWorkshopVersionReport() { }

	// RVA: 0x4C98608 Offset: 0x4C98608 VA: 0x4C98608
	private void ReportWorkshopVersion() { }

	// RVA: 0x4C98BE0 Offset: 0x4C98BE0 VA: 0x4C98BE0
	private bool IsGroupWorkshopVersionAcknowledged(GroupInfo group, string code, long version) { }

	// RVA: 0x4C98E40 Offset: 0x4C98E40 VA: 0x4C98E40
	public void RefreshWorkshopVersionReport(bool roomReconnect = false) { }

	// RVA: 0x4C98EC0 Offset: 0x4C98EC0 VA: 0x4C98EC0
	public void OnGroupWorkshopVersions(GroupChangeWorkshopMapVersionsNtf ntf) { }

	// RVA: 0x4C995D0 Offset: 0x4C995D0 VA: 0x4C995D0
	public void OnRoomWorkshopVersions(RoomChangeWorkshopMapVersionsNtf ntf) { }

	// RVA: 0x4C99098 Offset: 0x4C99098 VA: 0x4C99098
	private void RefreshWorkshopMemberVersion(ulong accountId, List<WorkshopMapVersionInfo> versions, bool room) { }

	// RVA: 0x4C996D4 Offset: 0x4C996D4 VA: 0x4C996D4
	public int GetWorkshopMemberResourceStatus(ulong accountId, int resourceStatus, bool room) { }

	// RVA: 0x4C98528 Offset: 0x4C98528 VA: 0x4C98528
	private void RefreshWorkshopVersionUI() { }

	// RVA: 0x4C99B38 Offset: 0x4C99B38 VA: 0x4C99B38
	public void OnWorkshopVersionCheck(RoomCheckWorkshopMapVersionsNtf ntf) { }

	// RVA: 0x4C99E40 Offset: 0x4C99E40 VA: 0x4C99E40
	public void ConfirmWorkshopVersionUpdate(string workshopCode) { }

	// RVA: 0x4C99A60 Offset: 0x4C99A60 VA: 0x4C99A60
	private bool IsCurrentWorkshopMapUpdating() { }

	// RVA: 0x4C9A534 Offset: 0x4C9A534 VA: 0x4C9A534
	private bool IsCurrentWorkshopUpdate(string context, uint token) { }

	// RVA: 0x4C980EC Offset: 0x4C980EC VA: 0x4C980EC
	private void FailWorkshopVersionUpdate(string context, uint token, bool showError = true, string reason = "request_failed") { }

	// RVA: 0x4C7F784 Offset: 0x4C7F784 VA: 0x4C7F784
	private void OnPGCWorkshopResourceInfoReady(UIModelMapOpeningInfo.PGCMapInfo info) { }

	// RVA: 0x4C90FA0 Offset: 0x4C90FA0 VA: 0x4C90FA0
	private void OnWorkshopResourceInfoReady(SceneEditSlotInfo slot) { }

	// RVA: 0x4C9A5D8 Offset: 0x4C9A5D8 VA: 0x4C9A5D8
	public uint get_AddSlotCnt() { }

	// RVA: 0x4C9A638 Offset: 0x4C9A638 VA: 0x4C9A638
	public uint get_EditLevel() { }

	// RVA: 0x4C9A698 Offset: 0x4C9A698 VA: 0x4C9A698
	public bool get_MapAllowRecreationPri() { }

	// RVA: 0x4C9A6F8 Offset: 0x4C9A6F8 VA: 0x4C9A6F8
	public bool get_MapAllowStrictMode() { }

	// RVA: 0x4C51D78 Offset: 0x4C51D78 VA: 0x4C51D78
	public bool get_MapAllowCoverEidt() { }

	// RVA: 0x4C9A758 Offset: 0x4C9A758 VA: 0x4C9A758
	public bool get_UserReview() { }

	// RVA: 0x4C8ADFC Offset: 0x4C8ADFC VA: 0x4C8ADFC
	public uint GetFirstEmptyAuthorPublishedSlotId() { }

	// RVA: 0x4C74764 Offset: 0x4C74764 VA: 0x4C74764
	public bool RequestSlotInfo(bool force = false, Action<bool> onDone) { }

	// RVA: 0x4C9A7F0 Offset: 0x4C9A7F0 VA: 0x4C9A7F0
	private void EnqueueSlotInfoRequestCallback(Action<bool> onDone) { }

	// RVA: 0x4C9A964 Offset: 0x4C9A964 VA: 0x4C9A964
	private void InvokeSlotInfoRequestCallback(Action<bool> onDone, bool success) { }

	// RVA: 0x4C9AAD8 Offset: 0x4C9AAD8 VA: 0x4C9AAD8
	private void FireSlotInfoRequestCallbacks(bool success) { }

	// RVA: 0x4C9ABE0 Offset: 0x4C9ABE0 VA: 0x4C9ABE0
	public bool TryGetPreReleaseSlotInfo(string releasedWorkshopCode, out SceneEditSlotInfo preInfo) { }

	// RVA: 0x4C9ACC8 Offset: 0x4C9ACC8 VA: 0x4C9ACC8
	public void RequestUnlock(uint slotId, EWorkshop.UnlockSlotCostType costType) { }

	// RVA: 0x4C9AEC0 Offset: 0x4C9AEC0 VA: 0x4C9AEC0
	public void RequestDelAuthor(uint id, UIModelSceneEdit.EWorkshopDelType type, SceneEditSlotInfo workshopInfo) { }

	// RVA: 0x4C9B034 Offset: 0x4C9B034 VA: 0x4C9B034
	private void RequestDel(EWorkshop.SlotType type, uint id, UIModelSceneEdit.EWorkshopDelType delType, SceneEditSlotInfo workshopInfo) { }

	// RVA: 0x4C9B500 Offset: 0x4C9B500 VA: 0x4C9B500
	public bool CheckUploadAllowDisclosureDuringCD() { }

	// RVA: 0x4C9B5EC Offset: 0x4C9B5EC VA: 0x4C9B5EC
	public bool RequestSetWorkshopAuthorTag(bool toggle, bool skipCD = false) { }

	// RVA: 0x4C9BA1C Offset: 0x4C9BA1C VA: 0x4C9BA1C
	public WorkshopAuthorInfo get_OtherWorkshopAuthorInfo() { }

	// RVA: 0x4C9BA74 Offset: 0x4C9BA74 VA: 0x4C9BA74
	public WorkshopAuthorInfo GetWorkshopAuthorInfo() { }

	// RVA: 0x4C9BFD8 Offset: 0x4C9BFD8 VA: 0x4C9BFD8
	public void RequestWorkshopAuthorInfo(ulong author_id, bool myself = false, bool cache = false) { }

	// RVA: 0x4C9C3C4 Offset: 0x4C9C3C4 VA: 0x4C9C3C4
	public WorkshopAuthorInfo GetOtherWorkshopAuthorInfoFromCache(ulong author_id) { }

	// RVA: 0x4C9C4A4 Offset: 0x4C9C4A4 VA: 0x4C9C4A4
	public static bool CanMapBeEdited(uint mapid) { }

	// RVA: 0x4C9C574 Offset: 0x4C9C574 VA: 0x4C9C574
	public bool CanBeUpdated(uint id) { }

	// RVA: 0x4C9C704 Offset: 0x4C9C704 VA: 0x4C9C704
	public ulong CalculateDefaultResCnt(ulong resCnt, ulong preCost) { }

	// RVA: 0x4C52CE0 Offset: 0x4C52CE0 VA: 0x4C52CE0
	public SceneEditSlotInfo GetSceneEditSlotInfoBySlotTypeAndID(uint slotType, uint slotID) { }

	// RVA: 0x4C69068 Offset: 0x4C69068 VA: 0x4C69068
	public SceneEditSlotInfo GetAuthorSceneEditSlotInfo(uint slotID) { }

	// RVA: 0x4C8CA44 Offset: 0x4C8CA44 VA: 0x4C8CA44
	public SceneEditSlotInfo GetAuthorSceneEditSlotInfoByServerId(uint serverId) { }

	// RVA: 0x4C9C79C Offset: 0x4C9C79C VA: 0x4C9C79C
	public List<WorkshopHotInfo> GetHotWorkshopInfoList() { }

	// RVA: 0x4C9C7FC Offset: 0x4C9C7FC VA: 0x4C9C7FC
	public List<WorkshopHotSearchConfigDesc> GetHotSearchConfigDescList() { }

	// RVA: 0x4C9CC5C Offset: 0x4C9CC5C VA: 0x4C9CC5C
	public List<WorkshopEditorChoiceDesc> GetWorkshopEditorChoiceList() { }

	// RVA: 0x4C9CCBC Offset: 0x4C9CCBC VA: 0x4C9CCBC
	public List<WorkshopEditorChoiceDesc> GetResourceShopEditorChoiceList() { }

	// RVA: 0x4C9CF88 Offset: 0x4C9CF88 VA: 0x4C9CF88
	public bool IsHotWorkshopMap(SceneEditSlotInfo info) { }

	// RVA: 0x4C9D034 Offset: 0x4C9D034 VA: 0x4C9D034
	public bool GetWorkshopPictureURL(string workshopCode, out string result) { }

	// RVA: 0x4C9D190 Offset: 0x4C9D190 VA: 0x4C9D190
	public bool CheckIsShowNotifySubscriber(long notifyTime, bool isUGCCenter = true) { }

	// RVA: 0x4C9D3D0 Offset: 0x4C9D3D0 VA: 0x4C9D3D0
	public bool CheckIsShowCrown(string workshopCode) { }

	// RVA: 0x4C755DC Offset: 0x4C755DC VA: 0x4C755DC
	private byte[] GetWorkShopBitMapBytes(int width, object[] arr) { }

	// RVA: 0x4C9D4D4 Offset: 0x4C9D4D4 VA: 0x4C9D4D4
	public object[] GetWorkShopBitMapArr(int width, byte[] bytes) { }

	// RVA: 0x4C9D930 Offset: 0x4C9D930 VA: 0x4C9D930
	public WorkshopShowMapIconData GetWorkShopMapShowIconData(uint itemid) { }

	// RVA: 0x4C77AE8 Offset: 0x4C77AE8 VA: 0x4C77AE8
	public List<SceneEditSlotInfo> GetSlotListByType(EWorkshop.SlotType type) { }

	// RVA: 0x4C77B80 Offset: 0x4C77B80 VA: 0x4C77B80
	public List<SceneEditPublishedSlotInfo> GetPublishedSlotInfoList() { }

	// RVA: 0x4C9DC44 Offset: 0x4C9DC44 VA: 0x4C9DC44
	public Dictionary<uint, SceneEditPublishedSlotInfo> GetPublishedSlotInfoMap() { }

	// RVA: 0x4C68F88 Offset: 0x4C68F88 VA: 0x4C68F88
	public SceneEditPublishedSlotInfo GetPublishedSlotInfoByServerSlotId(uint slotId) { }

	[Obsolete("There is no local slot list anymore. Local slots and server slots are merged into one list now. Use GetAuthorSceneEditSlotInfo instead.")]
	// RVA: 0x4C9DCA4 Offset: 0x4C9DCA4 VA: 0x4C9DCA4
	public SceneEditSlotInfo GetLocalSaveBySlotId(uint slotId, EWorkshop.SlotType type) { }

	// RVA: 0x4C81E78 Offset: 0x4C81E78 VA: 0x4C81E78
	public uint GetFirstEmptyAuthorSlotId() { }

	// RVA: 0x4C9DD68 Offset: 0x4C9DD68 VA: 0x4C9DD68
	public ulong get_LastRefuseSubscribeTimeS() { }

	// RVA: 0x4C7FA14 Offset: 0x4C7FA14 VA: 0x4C7FA14
	private void set_LastRefuseSubscribeTimeS(ulong value) { }

	// RVA: 0x4C9DEE0 Offset: 0x4C9DEE0 VA: 0x4C9DEE0
	public bool HasThisCodeSubscribed(string code) { }

	// RVA: 0x4C9E038 Offset: 0x4C9E038 VA: 0x4C9E038
	public bool IsThisCodeCanBeSubscribed(string code) { }

	// RVA: 0x4C93D80 Offset: 0x4C93D80 VA: 0x4C93D80
	public void RequestSubscriptionSlotInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4C9E190 Offset: 0x4C9E190 VA: 0x4C9E190
	public void RequestDelSubscription(uint id, SceneEditSlotInfo workshopInfo) { }

	// RVA: 0x4C9E21C Offset: 0x4C9E21C VA: 0x4C9E21C
	public void RequestBatchDelSubscription(uint[] slots) { }

	// RVA: 0x4C9E424 Offset: 0x4C9E424 VA: 0x4C9E424
	public bool CheckSubscribeCapacity() { }

	// RVA: 0x4C9E624 Offset: 0x4C9E624 VA: 0x4C9E624
	public bool TryDeleteInvalidSubscribe(out uint slotId) { }

	// RVA: 0x4C9E938 Offset: 0x4C9E938 VA: 0x4C9E938
	public UIModelSceneEdit.EQuickSubResult TryRequestQuickSubscribeOrDel(string code, EUGCScene src) { }

	// RVA: 0x4C9EC1C Offset: 0x4C9EC1C VA: 0x4C9EC1C
	private bool IsValidQuickOp() { }

	// RVA: 0x4C9F0DC Offset: 0x4C9F0DC VA: 0x4C9F0DC
	public ulong GetSubscribeFixedCount(SceneEditSlotInfo info) { }

	// RVA: 0x4C9ED94 Offset: 0x4C9ED94 VA: 0x4C9ED94
	public void RequestSubscribe(uint id, string code, EUGCScene src) { }

	// RVA: 0x4C9F230 Offset: 0x4C9F230 VA: 0x4C9F230
	public void RequestSetWorkshopRecommendInfoSubscription(bool subscribe) { }

	// RVA: 0x4C9F374 Offset: 0x4C9F374 VA: 0x4C9F374
	private List<WorkshopLikeRateDescData> get_LikeRateDescList() { }

	// RVA: 0x4C9F498 Offset: 0x4C9F498 VA: 0x4C9F498
	public string GetLikeRateDescKey(float likeRatePercent) { }

	// RVA: 0x4C9F610 Offset: 0x4C9F610 VA: 0x4C9F610
	private List<WorkshopMatchmakingSuccessRateData> get_MatchmakingSuccessRateList() { }

	// RVA: 0x4C9F734 Offset: 0x4C9F734 VA: 0x4C9F734
	public uint GetMatchmakingSuccessRate(float hotRatio) { }

	// RVA: 0x4C9F8B4 Offset: 0x4C9F8B4 VA: 0x4C9F8B4
	public void .ctor() { }

	// RVA: 0x4CA0D48 Offset: 0x4CA0D48 VA: 0x4CA0D48
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4CA10F8 Offset: 0x4CA10F8 VA: 0x4CA10F8
	private bool <GetUGCAdvancedData>b__205_0(WorkshopEditLevelDesc item) { }

	[CompilerGenerated]
	// RVA: 0x4CA111C Offset: 0x4CA111C VA: 0x4CA111C
	private void <RequestTrainingCenterDesc>b__454_0(HttpErrorCode err, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA157C Offset: 0x4CA157C VA: 0x4CA157C
	private void <RequestResourceShopPersonalInfo>b__459_0(HttpErrorCode errorCode, object resObj) { }

	[CompilerGenerated]
	// RVA: 0x4CA16B8 Offset: 0x4CA16B8 VA: 0x4CA16B8
	private void <RequestResourceShopUpdateInfo>b__460_0(HttpErrorCode errorCode, object resObj) { }

	[CompilerGenerated]
	// RVA: 0x4CA17F0 Offset: 0x4CA17F0 VA: 0x4CA17F0
	private void <RequestCreateRoomInfo>b__465_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA1918 Offset: 0x4CA1918 VA: 0x4CA1918
	private bool <SetWorkshopMapSurveyData>b__496_1(KeyValuePair<string, int> map) { }

	[CompilerGenerated]
	// RVA: 0x4CA1990 Offset: 0x4CA1990 VA: 0x4CA1990
	private void <RequestWorkShopPersonalInfo>b__527_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA1CCC Offset: 0x4CA1CCC VA: 0x4CA1CCC
	private void <RequestRecommendationInfo>b__535_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA2280 Offset: 0x4CA2280 VA: 0x4CA2280
	private void <RequestLatestInfo>b__541_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA253C Offset: 0x4CA253C VA: 0x4CA253C
	private void <RequestRecommendSeriesInfo>b__545_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA2BA0 Offset: 0x4CA2BA0 VA: 0x4CA2BA0
	private void <get_MapDataCache>b__566_0(List<string> codes) { }

	[CompilerGenerated]
	// RVA: 0x4CA2C64 Offset: 0x4CA2C64 VA: 0x4CA2C64
	private void <RequestHistoryInfo>b__583_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA2E1C Offset: 0x4CA2E1C VA: 0x4CA2E1C
	private void <RequestCommentCode>b__587_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA2FA0 Offset: 0x4CA2FA0 VA: 0x4CA2FA0
	private void <RefreshDeterminedMap>b__659_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA30B8 Offset: 0x4CA30B8 VA: 0x4CA30B8
	private void <RequestSecEditInGame>b__871_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA33F8 Offset: 0x4CA33F8 VA: 0x4CA33F8
	private void <ReevaluateUGCPushNotifications>b__925_0(bool granted) { }

	[CompilerGenerated]
	// RVA: 0x4CA3404 Offset: 0x4CA3404 VA: 0x4CA3404
	private void <QueueWorkshopVersionReport>b__977_0() { }

	[CompilerGenerated]
	// RVA: 0x4CA340C Offset: 0x4CA340C VA: 0x4CA340C
	private void <RequestSlotInfo>b__1026_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA5174 Offset: 0x4CA5174 VA: 0x4CA5174
	private void <RequestUnlock>b__1031_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA53A4 Offset: 0x4CA53A4 VA: 0x4CA53A4
	private void <RequestSubscriptionSlotInfo>b__1080_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4CA59E8 Offset: 0x4CA59E8 VA: 0x4CA59E8
	private void <RequestBatchDelSubscription>b__1082_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4CA5DE4 Offset: 0x4CA5DE4 VA: 0x4CA5DE4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4CA5DEC Offset: 0x4CA5DEC VA: 0x4CA5DEC
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4CA5DF4 Offset: 0x4CA5DF4 VA: 0x4CA5DF4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TrainingCenterPendingEnterInfo // TypeDefIndex: 27008
{

	// Fields
	public bool IsValid; // 0x10
	public int Id; // 0x14
	public int SortId; // 0x18
	public int Tag; // 0x1C
	public int Tabs; // 0x20
	public int PreProcess; // 0x24
	public string ShareCode; // 0x28
	public uint MapId; // 0x30

	// Methods

	// RVA: 0x4CD1AAC Offset: 0x4CD1AAC VA: 0x4CD1AAC
	public void .ctor() { }

	// RVA: 0x4CD1B20 Offset: 0x4CD1B20 VA: 0x4CD1B20
	public void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESpecialPramID // TypeDefIndex: 27009
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.ESpecialPramID SkyEnv = 10001;
	public const UIModelSceneEdit.ESpecialPramID Grid = 10002;
	public const UIModelSceneEdit.ESpecialPramID MeshGranularity = 10003;
	public const UIModelSceneEdit.ESpecialPramID MapDepthDisplay = 10004;
	public const UIModelSceneEdit.ESpecialPramID ObjectClean = 10005;
	public const UIModelSceneEdit.ESpecialPramID CameraSpeed = 10006;
	public const UIModelSceneEdit.ESpecialPramID CasualShop = 10007;
	public const UIModelSceneEdit.ESpecialPramID SingleItemShop = 10008;
	public const UIModelSceneEdit.ESpecialPramID GridSnap = 10009;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UGCAdvancedDataType // TypeDefIndex: 27010
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.UGCAdvancedDataType MaxCost = 0;
	public const UIModelSceneEdit.UGCAdvancedDataType HudInterfaceLimit = 1;
	public const UIModelSceneEdit.UGCAdvancedDataType HudControlLimit = 2;
	public const UIModelSceneEdit.UGCAdvancedDataType ObjectLimit = 3;
	public const UIModelSceneEdit.UGCAdvancedDataType ProjectGraphLimit = 4;
	public const UIModelSceneEdit.UGCAdvancedDataType ScriptGraphLimit = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EWorkshopDetailFetchFailReason // TypeDefIndex: 27011
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EWorkshopDetailFetchFailReason RequestFailed = 1;
	public const UIModelSceneEdit.EWorkshopDetailFetchFailReason MapNotFound = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EWorkShopCreateRoomSrc // TypeDefIndex: 27012
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc Subscription = 3;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc Latest = 5;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc Recommendation = 6;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc MyWorkshop = 7;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc Determined = 8;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc RecentQuickJoin = 9;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc NoMatchMakingAutoCreate = 10;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc MemberCountExceedAutoCreate = 11;
	public const UIModelSceneEdit.EWorkShopCreateRoomSrc RoomCurrent = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CreatorFeedBackData // TypeDefIndex: 27013
{

	// Fields
	public ulong m_SubscriptionTimes; // 0x10
	public ulong m_LikedTimes; // 0x18
	public ulong m_AssetLike; // 0x20
	public ulong m_AssetBuy; // 0x28

	// Methods

	// RVA: 0x4CD1BC8 Offset: 0x4CD1BC8 VA: 0x4CD1BC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class SearchHistoryWrapper // TypeDefIndex: 27014
{

	// Fields
	public List<string> historyList; // 0x10

	// Methods

	// RVA: 0x4CD1BD0 Offset: 0x4CD1BD0 VA: 0x4CD1BD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEnterSceneEditMode // TypeDefIndex: 27015
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_Default = 0;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_MySlot = 1;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_Preview = 2;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_CreateNew = 3;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_TutorialLevel = 4;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_SecEdit = 5;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_Photo = 6;
	public const UIModelSceneEdit.EEnterSceneEditMode EMode_InGameSecEdit = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUGCTutorialEntrySource // TypeDefIndex: 27016
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EUGCTutorialEntrySource None = 0;
	public const UIModelSceneEdit.EUGCTutorialEntrySource CreateMapBtnAuto = 1;
	public const UIModelSceneEdit.EUGCTutorialEntrySource BtnInCreateNewPage = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EWorkshopDownloadType // TypeDefIndex: 27017
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EWorkshopDownloadType EWorkshopDownoadType_None = 0;
	public const UIModelSceneEdit.EWorkshopDownloadType EWorkshopDownloadType_EnterGameMySlot = 1;
	public const UIModelSceneEdit.EWorkshopDownloadType EWorkshopDownloadType_EnterGamePreview = 2;
	public const UIModelSceneEdit.EWorkshopDownloadType EWorkshopDownloadType_LobbySaveAs = 3;
	public const UIModelSceneEdit.EWorkshopDownloadType EWorkshopDownloadType_InGameSecEdit = 4;
	public const UIModelSceneEdit.EWorkshopDownloadType EWorkshopDownloadType_DownloadAndSave = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EWorkshopDelType // TypeDefIndex: 27018
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EWorkshopDelType EWorkshopDelType_None = 0;
	public const UIModelSceneEdit.EWorkshopDelType EWorkshopDelType_Local = 1;
	public const UIModelSceneEdit.EWorkshopDelType EWorkshopDelType_Online = 2;
	public const UIModelSceneEdit.EWorkshopDelType EWorkshopDelType_Both = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UGCPushEntry // TypeDefIndex: 27019
{

	// Fields
	public WorkshopPushControlDesc Control; // 0x10
	public string Title; // 0x18
	public string Content; // 0x20
	public string Link; // 0x28
	public long TimeMS; // 0x30

	// Methods

	// RVA: 0x4CD1C5C Offset: 0x4CD1C5C VA: 0x4CD1C5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private sealed class UGCSavedPush // TypeDefIndex: 27020
{

	// Fields
	public uint Id; // 0x10
	public string Guid; // 0x18
	public long TimeSeconds; // 0x20
	public int ContentHash; // 0x28

	// Methods

	// RVA: 0x4CD1C64 Offset: 0x4CD1C64 VA: 0x4CD1C64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private sealed class UGCSavedPushList // TypeDefIndex: 27021
{

	// Fields
	public List<UIModelSceneEdit.UGCSavedPush> Items; // 0x10

	// Methods

	// RVA: 0x4CD1C6C Offset: 0x4CD1C6C VA: 0x4CD1C6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EQuickSubResult // TypeDefIndex: 27022
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit.EQuickSubResult EDel = 0;
	public const UIModelSceneEdit.EQuickSubResult ESub = 1;
	public const UIModelSceneEdit.EQuickSubResult EFull = 2;
	public const UIModelSceneEdit.EQuickSubResult EAutoCover = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27023
{

	// Fields
	public static readonly UIModelSceneEdit.<>c <>9; // 0x0
	public static Func<WorkshopDirtyPicture, bool> <>9__434_0; // 0x8
	public static Func<WorkshopDirtyPicture, bool> <>9__434_1; // 0x10
	public static Action<HttpErrorCode, object> <>9__455_0; // 0x18
	public static Converter<WorkshopDirtyWord, WorkshopDirtyWord> <>9__469_0; // 0x20
	public static Converter<WorkshopDirtyPicture, WorkshopDirtyPicture> <>9__469_1; // 0x28
	public static Converter<WorkshopDirtyPicture, WorkshopDirtyPicture> <>9__469_2; // 0x30
	public static Converter<WorkshopDirtyWord, WorkshopDirtyWord> <>9__471_0; // 0x38
	public static Converter<WorkshopDirtyPicture, WorkshopDirtyPicture> <>9__471_1; // 0x40
	public static Converter<WorkshopDirtyPicture, WorkshopDirtyPicture> <>9__471_2; // 0x48
	public static Comparison<WorkshopCategoryPageDesc> <>9__495_1; // 0x50
	public static Comparison<WorkshopEditorChoiceDesc> <>9__495_2; // 0x58
	public static Comparison<WorkshopTimeLimitedModeRuleTagDesc> <>9__495_3; // 0x60
	public static Comparison<WorkshopHotSearchConfigDesc> <>9__495_4; // 0x68
	public static Comparison<WorkshopTagMatchDesc> <>9__495_5; // 0x70
	public static Comparison<WorkshopHotInfo> <>9__535_1; // 0x78
	public static Comparison<WorkshopEditorChoiceInfo> <>9__536_1; // 0x80
	public static Comparison<WorkshopRecommendSeriesInfo> <>9__545_1; // 0x88
	public static Comparison<WorkshopAuthorSlotInfo> <>9__550_1; // 0x90
	public static Converter<string, string> <>9__572_0; // 0x98
	public static Action<HttpErrorCode, object> <>9__586_0; // 0xA0
	public static Predicate<SceneEditSlotInfo> <>9__620_0; // 0xA8
	public static Predicate<SceneEditSlotInfo> <>9__620_1; // 0xB0
	public static Comparison<UGCRemarkRuleData> <>9__626_0; // 0xB8
	public static Func<KeyValuePair<string, WorkShopVideoInfo>, ulong> <>9__667_1; // 0xC0
	public static Comparison<WorkshopReportConfig> <>9__671_0; // 0xC8
	public static Comparison<AssetStoreReportConfig> <>9__675_0; // 0xD0
	public static Func<SceneEditSlotInfo, bool> <>9__824_0; // 0xD8
	public static Func<SceneEditSlotInfo, bool> <>9__825_0; // 0xE0
	public static Predicate<WorkshopHistoryInfo> <>9__937_0; // 0xE8
	public static Predicate<GroupMemberInfo> <>9__979_0; // 0xF0
	public static Comparison<SceneEditSlotInfo> <>9__1026_1; // 0xF8
	public static Comparison<UISceneEditRecommendationItemInfo> <>9__1042_0; // 0x100
	public static Comparison<SceneEditPublishedSlotInfo> <>9__1063_0; // 0x108
	public static Comparison<SceneEditSlotInfo> <>9__1080_1; // 0x110
	public static Predicate<SceneEditSlotInfo> <>9__1083_0; // 0x118
	public static Predicate<SceneEditSlotInfo> <>9__1085_1; // 0x120

	// Methods

	// RVA: 0x4CD1CF8 Offset: 0x4CD1CF8 VA: 0x4CD1CF8
	private static void .cctor() { }

	// RVA: 0x4CD1D5C Offset: 0x4CD1D5C VA: 0x4CD1D5C
	public void .ctor() { }

	// RVA: 0x4CD1D64 Offset: 0x4CD1D64 VA: 0x4CD1D64
	internal bool <IsMapCoverAuditFailed>b__434_0(WorkshopDirtyPicture dirtyPicture) { }

	// RVA: 0x4CD1D80 Offset: 0x4CD1D80 VA: 0x4CD1D80
	internal bool <IsMapCoverAuditFailed>b__434_1(WorkshopDirtyPicture dirtyPicture) { }

	// RVA: 0x4CD1D9C Offset: 0x4CD1D9C VA: 0x4CD1D9C
	internal void <RequestTrainingCenterInfo>b__455_0(HttpErrorCode err, object res) { }

	// RVA: 0x4CD20CC Offset: 0x4CD20CC VA: 0x4CD20CC
	internal WorkshopDirtyWord <UpdateReviewState>b__469_0(WorkshopDirtyWord input) { }

	// RVA: 0x4CD21A4 Offset: 0x4CD21A4 VA: 0x4CD21A4
	internal WorkshopDirtyPicture <UpdateReviewState>b__469_1(WorkshopDirtyPicture input) { }

	// RVA: 0x4CD224C Offset: 0x4CD224C VA: 0x4CD224C
	internal WorkshopDirtyPicture <UpdateReviewState>b__469_2(WorkshopDirtyPicture input) { }

	// RVA: 0x4CD22F4 Offset: 0x4CD22F4 VA: 0x4CD22F4
	internal WorkshopDirtyWord <UpdatePreReleaseReviewState>b__471_0(WorkshopDirtyWord input) { }

	// RVA: 0x4CD23CC Offset: 0x4CD23CC VA: 0x4CD23CC
	internal WorkshopDirtyPicture <UpdatePreReleaseReviewState>b__471_1(WorkshopDirtyPicture input) { }

	// RVA: 0x4CD2474 Offset: 0x4CD2474 VA: 0x4CD2474
	internal WorkshopDirtyPicture <UpdatePreReleaseReviewState>b__471_2(WorkshopDirtyPicture input) { }

	// RVA: 0x4CD251C Offset: 0x4CD251C VA: 0x4CD251C
	internal int <RequestWorkshopCustomModeTemplateRule>b__495_1(WorkshopCategoryPageDesc a, WorkshopCategoryPageDesc b) { }

	// RVA: 0x4CD2548 Offset: 0x4CD2548 VA: 0x4CD2548
	internal int <RequestWorkshopCustomModeTemplateRule>b__495_2(WorkshopEditorChoiceDesc a, WorkshopEditorChoiceDesc b) { }

	// RVA: 0x4CD2574 Offset: 0x4CD2574 VA: 0x4CD2574
	internal int <RequestWorkshopCustomModeTemplateRule>b__495_3(WorkshopTimeLimitedModeRuleTagDesc a, WorkshopTimeLimitedModeRuleTagDesc b) { }

	// RVA: 0x4CD25A0 Offset: 0x4CD25A0 VA: 0x4CD25A0
	internal int <RequestWorkshopCustomModeTemplateRule>b__495_4(WorkshopHotSearchConfigDesc a, WorkshopHotSearchConfigDesc b) { }

	// RVA: 0x4CD25CC Offset: 0x4CD25CC VA: 0x4CD25CC
	internal int <RequestWorkshopCustomModeTemplateRule>b__495_5(WorkshopTagMatchDesc a, WorkshopTagMatchDesc b) { }

	// RVA: 0x4CD25F8 Offset: 0x4CD25F8 VA: 0x4CD25F8
	internal int <RequestRecommendationInfo>b__535_1(WorkshopHotInfo a, WorkshopHotInfo b) { }

	// RVA: 0x4CD2624 Offset: 0x4CD2624 VA: 0x4CD2624
	internal int <RequestEditorChoiceById>b__536_1(WorkshopEditorChoiceInfo a, WorkshopEditorChoiceInfo b) { }

	// RVA: 0x4CD2650 Offset: 0x4CD2650 VA: 0x4CD2650
	internal int <RequestRecommendSeriesInfo>b__545_1(WorkshopRecommendSeriesInfo a, WorkshopRecommendSeriesInfo b) { }

	// RVA: 0x4CD26C4 Offset: 0x4CD26C4 VA: 0x4CD26C4
	internal int <RequestOfficialMapInfo>b__550_1(WorkshopAuthorSlotInfo a, WorkshopAuthorSlotInfo b) { }

	// RVA: 0x4CD2738 Offset: 0x4CD2738 VA: 0x4CD2738
	internal string <RequestWaterfallPoolData>b__572_0(string x) { }

	// RVA: 0x4CD2770 Offset: 0x4CD2770 VA: 0x4CD2770
	internal void <RequestLikeCode>b__586_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4CD2774 Offset: 0x4CD2774 VA: 0x4CD2774
	internal bool <GetCreateRoomSlotInfos>b__620_0(SceneEditSlotInfo e) { }

	// RVA: 0x4CD2794 Offset: 0x4CD2794 VA: 0x4CD2794
	internal bool <GetCreateRoomSlotInfos>b__620_1(SceneEditSlotInfo e) { }

	// RVA: 0x4CD27B4 Offset: 0x4CD27B4 VA: 0x4CD27B4
	internal int <get_RemarkRuleDataList>b__626_0(UGCRemarkRuleData a, UGCRemarkRuleData b) { }

	// RVA: 0x4CD27DC Offset: 0x4CD27DC VA: 0x4CD27DC
	internal ulong <RequestGoPosInfo>b__667_1(KeyValuePair<string, WorkShopVideoInfo> x) { }

	// RVA: 0x4CD2824 Offset: 0x4CD2824 VA: 0x4CD2824
	internal int <InitReportCSV>b__671_0(WorkshopReportConfig a, WorkshopReportConfig b) { }

	// RVA: 0x4CD2870 Offset: 0x4CD2870 VA: 0x4CD2870
	internal int <InitAssetStoreReportCSV>b__675_0(AssetStoreReportConfig a, AssetStoreReportConfig b) { }

	// RVA: 0x4CD28BC Offset: 0x4CD28BC VA: 0x4CD28BC
	internal bool <GetNextUnlockSlotID>b__824_0(SceneEditSlotInfo e) { }

	// RVA: 0x4CD28D8 Offset: 0x4CD28D8 VA: 0x4CD28D8
	internal bool <GetNextEmptySlotID>b__825_0(SceneEditSlotInfo e) { }

	// RVA: 0x4CD28F4 Offset: 0x4CD28F4 VA: 0x4CD28F4
	internal bool <EvaluateUGCPushCondition>b__937_0(WorkshopHistoryInfo history) { }

	// RVA: 0x4CD2920 Offset: 0x4CD2920 VA: 0x4CD2920
	internal bool <IsGroupWorkshopVersionAcknowledged>b__979_0(GroupMemberInfo m) { }

	// RVA: 0x4CD29A8 Offset: 0x4CD29A8 VA: 0x4CD29A8
	internal int <RequestSlotInfo>b__1026_1(SceneEditSlotInfo a, SceneEditSlotInfo b) { }

	// RVA: 0x4CD29D4 Offset: 0x4CD29D4 VA: 0x4CD29D4
	internal int <GetWorkshopAuthorInfo>b__1042_0(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b) { }

	// RVA: 0x4CD2A0C Offset: 0x4CD2A0C VA: 0x4CD2A0C
	internal int <GetPublishedSlotInfoList>b__1063_0(SceneEditPublishedSlotInfo a, SceneEditPublishedSlotInfo b) { }

	// RVA: 0x4CD2A68 Offset: 0x4CD2A68 VA: 0x4CD2A68
	internal int <RequestSubscriptionSlotInfo>b__1080_1(SceneEditSlotInfo a, SceneEditSlotInfo b) { }

	// RVA: 0x4CD2A94 Offset: 0x4CD2A94 VA: 0x4CD2A94
	internal bool <CheckSubscribeCapacity>b__1083_0(SceneEditSlotInfo e) { }

	// RVA: 0x4CD2AB0 Offset: 0x4CD2AB0 VA: 0x4CD2AB0
	internal bool <TryRequestQuickSubscribeOrDel>b__1085_1(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1026_0 // TypeDefIndex: 27024
{

	// Fields
	public WorkshopSubscribeSlotInfo slot; // 0x10

	// Methods

	// RVA: 0x4CD2ACC Offset: 0x4CD2ACC VA: 0x4CD2ACC
	public void .ctor() { }

	// RVA: 0x4CD2AD4 Offset: 0x4CD2AD4 VA: 0x4CD2AD4
	internal bool <RequestSlotInfo>b__2(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1026_1 // TypeDefIndex: 27025
{

	// Fields
	public SceneEditSlotInfo slotInfo; // 0x10

	// Methods

	// RVA: 0x4CD2B04 Offset: 0x4CD2B04 VA: 0x4CD2B04
	public void .ctor() { }

	// RVA: 0x4CD2B0C Offset: 0x4CD2B0C VA: 0x4CD2B0C
	internal bool <RequestSlotInfo>b__3(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1033_0 // TypeDefIndex: 27026
{

	// Fields
	public EWorkshop.SlotType type; // 0x10
	public uint id; // 0x14
	public UIModelSceneEdit <>4__this; // 0x18
	public UIModelSceneEdit.EWorkshopDelType delType; // 0x20

	// Methods

	// RVA: 0x4CD2B38 Offset: 0x4CD2B38 VA: 0x4CD2B38
	public void .ctor() { }

	// RVA: 0x4CD2B40 Offset: 0x4CD2B40 VA: 0x4CD2B40
	internal void <RequestDel>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1033_1 // TypeDefIndex: 27027
{

	// Fields
	public uint slot_id; // 0x10

	// Methods

	// RVA: 0x4CD3530 Offset: 0x4CD3530 VA: 0x4CD3530
	public void .ctor() { }

	// RVA: 0x4CD3538 Offset: 0x4CD3538 VA: 0x4CD3538
	internal bool <RequestDel>b__1(SceneEditSlotInfo e) { }

	// RVA: 0x4CD355C Offset: 0x4CD355C VA: 0x4CD355C
	internal bool <RequestDel>b__2(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1035_0 // TypeDefIndex: 27028
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public CSSetWorkshopAuthorTagReq req; // 0x18

	// Methods

	// RVA: 0x4CD3580 Offset: 0x4CD3580 VA: 0x4CD3580
	public void .ctor() { }

	// RVA: 0x4CD3588 Offset: 0x4CD3588 VA: 0x4CD3588
	internal void <RequestSetWorkshopAuthorTag>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1043_0 // TypeDefIndex: 27029
{

	// Fields
	public bool myself; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public ulong author_id; // 0x20
	public bool cache; // 0x28

	// Methods

	// RVA: 0x4CD35C0 Offset: 0x4CD35C0 VA: 0x4CD35C0
	public void .ctor() { }

	// RVA: 0x4CD35C8 Offset: 0x4CD35C8 VA: 0x4CD35C8
	internal void <RequestWorkshopAuthorInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1046_0 // TypeDefIndex: 27030
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4CD42D4 Offset: 0x4CD42D4 VA: 0x4CD42D4
	public void .ctor() { }

	// RVA: 0x4CD42DC Offset: 0x4CD42DC VA: 0x4CD42DC
	internal bool <CanBeUpdated>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1048_0 // TypeDefIndex: 27031
{

	// Fields
	public uint slotID; // 0x10

	// Methods

	// RVA: 0x4CD4320 Offset: 0x4CD4320 VA: 0x4CD4320
	public void .ctor() { }

	// RVA: 0x4CD4328 Offset: 0x4CD4328 VA: 0x4CD4328
	internal bool <GetSceneEditSlotInfoBySlotTypeAndID>b__0(SceneEditSlotInfo e) { }

	// RVA: 0x4CD434C Offset: 0x4CD434C VA: 0x4CD434C
	internal bool <GetSceneEditSlotInfoBySlotTypeAndID>b__1(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1049_0 // TypeDefIndex: 27032
{

	// Fields
	public uint slotID; // 0x10

	// Methods

	// RVA: 0x4CD4370 Offset: 0x4CD4370 VA: 0x4CD4370
	public void .ctor() { }

	// RVA: 0x4CD4378 Offset: 0x4CD4378 VA: 0x4CD4378
	internal bool <GetAuthorSceneEditSlotInfo>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1050_0 // TypeDefIndex: 27033
{

	// Fields
	public uint slotIdLocal; // 0x10

	// Methods

	// RVA: 0x4CD439C Offset: 0x4CD439C VA: 0x4CD439C
	public void .ctor() { }

	// RVA: 0x4CD43A4 Offset: 0x4CD43A4 VA: 0x4CD43A4
	internal bool <GetAuthorSceneEditSlotInfoByServerId>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1078_0 // TypeDefIndex: 27034
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CD43C8 Offset: 0x4CD43C8 VA: 0x4CD43C8
	public void .ctor() { }

	// RVA: 0x4CD43D0 Offset: 0x4CD43D0 VA: 0x4CD43D0
	internal bool <HasThisCodeSubscribed>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1079_0 // TypeDefIndex: 27035
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CD43F4 Offset: 0x4CD43F4 VA: 0x4CD43F4
	public void .ctor() { }

	// RVA: 0x4CD43FC Offset: 0x4CD43FC VA: 0x4CD43FC
	internal bool <IsThisCodeCanBeSubscribed>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1080_0 // TypeDefIndex: 27036
{

	// Fields
	public WorkshopSubscribeSlotInfo slot; // 0x10

	// Methods

	// RVA: 0x4CD4420 Offset: 0x4CD4420 VA: 0x4CD4420
	public void .ctor() { }

	// RVA: 0x4CD4428 Offset: 0x4CD4428 VA: 0x4CD4428
	internal bool <RequestSubscriptionSlotInfo>b__2(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1082_0 // TypeDefIndex: 27037
{

	// Fields
	public uint slot_id; // 0x10

	// Methods

	// RVA: 0x4CD4458 Offset: 0x4CD4458 VA: 0x4CD4458
	public void .ctor() { }

	// RVA: 0x4CD4460 Offset: 0x4CD4460 VA: 0x4CD4460
	internal bool <RequestBatchDelSubscription>b__1(SceneEditSlotInfo e) { }

	// RVA: 0x4CD4484 Offset: 0x4CD4484 VA: 0x4CD4484
	internal bool <RequestBatchDelSubscription>b__2(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1085_0 // TypeDefIndex: 27038
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CD44A8 Offset: 0x4CD44A8 VA: 0x4CD44A8
	public void .ctor() { }

	// RVA: 0x4CD44B0 Offset: 0x4CD44B0 VA: 0x4CD44B0
	internal bool <TryRequestQuickSubscribeOrDel>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1088_0 // TypeDefIndex: 27039
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public uint id; // 0x18
	public Predicate<SceneEditSlotInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x4CD44D4 Offset: 0x4CD44D4 VA: 0x4CD44D4
	public void .ctor() { }

	// RVA: 0x4CD44DC Offset: 0x4CD44DC VA: 0x4CD44DC
	internal void <RequestSubscribe>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4CD4854 Offset: 0x4CD4854 VA: 0x4CD4854
	internal bool <RequestSubscribe>b__1(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass449_0 // TypeDefIndex: 27040
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CD4878 Offset: 0x4CD4878 VA: 0x4CD4878
	public void .ctor() { }

	// RVA: 0x4CD4880 Offset: 0x4CD4880 VA: 0x4CD4880
	internal bool <OnRecordMatch>b__0(KeyValuePair<string, int> e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass456_0 // TypeDefIndex: 27041
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x4CD48D4 Offset: 0x4CD48D4 VA: 0x4CD48D4
	public void .ctor() { }

	// RVA: 0x4CD48DC Offset: 0x4CD48DC VA: 0x4CD48DC
	internal void <RequestResourceStoreAuthorName>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass458_0 // TypeDefIndex: 27042
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public object reqObj; // 0x18
	public object[] extra; // 0x20

	// Methods

	// RVA: 0x4CD4958 Offset: 0x4CD4958 VA: 0x4CD4958
	public void .ctor() { }

	// RVA: 0x4CD4960 Offset: 0x4CD4960 VA: 0x4CD4960
	internal void <RequestResourceStore>b__0(HttpErrorCode errorCode, object resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass469_0 // TypeDefIndex: 27043
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public SceneEditSlotInfo local_slot; // 0x18
	public SceneEditPublishedSlotInfo publishedInfo; // 0x20
	public ReviewFinishedNtf nft; // 0x28

	// Methods

	// RVA: 0x4CD4AA4 Offset: 0x4CD4AA4 VA: 0x4CD4AA4
	public void .ctor() { }

	// RVA: 0x4CD4AAC Offset: 0x4CD4AAC VA: 0x4CD4AAC
	internal void <UpdateReviewState>b__3(WorkshopBasicInfo data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass471_0 // TypeDefIndex: 27044
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public SceneEditSlotInfo preInfo; // 0x18
	public ReviewFinishedNtf nft; // 0x20
	public string releasedWorkshopCode; // 0x28

	// Methods

	// RVA: 0x4CD4E90 Offset: 0x4CD4E90 VA: 0x4CD4E90
	public void .ctor() { }

	// RVA: 0x4CD4E98 Offset: 0x4CD4E98 VA: 0x4CD4E98
	internal void <UpdatePreReleaseReviewState>b__3(WorkshopBasicInfo data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass494_0 // TypeDefIndex: 27045
{

	// Fields
	public uint tagId; // 0x10

	// Methods

	// RVA: 0x4CD50D4 Offset: 0x4CD50D4 VA: 0x4CD50D4
	public void .ctor() { }

	// RVA: 0x4CD50DC Offset: 0x4CD50DC VA: 0x4CD50DC
	internal bool <GetTimeLimitedModeRuleTagDesc>b__0(WorkshopTimeLimitedModeRuleTagDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass495_0 // TypeDefIndex: 27046
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string region; // 0x18
	public CSGetWorkshopDescReq req; // 0x20

	// Methods

	// RVA: 0x4CD5100 Offset: 0x4CD5100 VA: 0x4CD5100
	public void .ctor() { }

	// RVA: 0x4CD5108 Offset: 0x4CD5108 VA: 0x4CD5108
	internal void <RequestWorkshopCustomModeTemplateRule>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass496_0 // TypeDefIndex: 27047
{

	// Fields
	public KeyValuePair<string, string> item; // 0x10

	// Methods

	// RVA: 0x4CD5DE0 Offset: 0x4CD5DE0 VA: 0x4CD5DE0
	public void .ctor() { }

	// RVA: 0x4CD5DE8 Offset: 0x4CD5DE8 VA: 0x4CD5DE8
	internal bool <SetWorkshopMapSurveyData>b__0(KeyValuePair<string, int> e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass498_0 // TypeDefIndex: 27048
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CD5E48 Offset: 0x4CD5E48 VA: 0x4CD5E48
	public void .ctor() { }

	// RVA: 0x4CD5E50 Offset: 0x4CD5E50 VA: 0x4CD5E50
	internal bool <GetWorkshopMapPlayNum>b__0(KeyValuePair<string, int> e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass504_0 // TypeDefIndex: 27049
{

	// Fields
	public bool isLogin; // 0x10
	public CSSearchWorkshopCodeReq req; // 0x18

	// Methods

	// RVA: 0x4CD5EA4 Offset: 0x4CD5EA4 VA: 0x4CD5EA4
	public void .ctor() { }

	// RVA: 0x4CD5EAC Offset: 0x4CD5EAC VA: 0x4CD5EAC
	internal void <RequestCheckShareCodeStatic>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass505_0 // TypeDefIndex: 27050
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string workshopCode; // 0x18
	public Action<SceneEditSlotInfo> onFinished; // 0x20

	// Methods

	// RVA: 0x4CD6100 Offset: 0x4CD6100 VA: 0x4CD6100
	public void .ctor() { }

	// RVA: 0x4CD6108 Offset: 0x4CD6108 VA: 0x4CD6108
	internal void <RequestShareCodeInGame>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass509_0 // TypeDefIndex: 27051
{

	// Fields
	public string workshopCode; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public Action<WorkshopBasicInfo> onFinished; // 0x20
	public Action<UIModelSceneEdit.EWorkshopDetailFetchFailReason> onFailed; // 0x28

	// Methods

	// RVA: 0x4CD6308 Offset: 0x4CD6308 VA: 0x4CD6308
	public void .ctor() { }

	// RVA: 0x4CD6310 Offset: 0x4CD6310 VA: 0x4CD6310
	internal void <RequestEditorChoiceWorkshopDetail>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass510_0 // TypeDefIndex: 27052
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public Action<bool> onFinished; // 0x18

	// Methods

	// RVA: 0x4CD6588 Offset: 0x4CD6588 VA: 0x4CD6588
	public void .ctor() { }

	// RVA: 0x4CD6590 Offset: 0x4CD6590 VA: 0x4CD6590
	internal void <RequestWorkshopDetailByCode>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass511_0 // TypeDefIndex: 27053
{

	// Fields
	public SceneEditSlotInfo RoomDetailInfo; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public string code; // 0x20

	// Methods

	// RVA: 0x4CD6974 Offset: 0x4CD6974 VA: 0x4CD6974
	public void .ctor() { }

	// RVA: 0x4CD697C Offset: 0x4CD697C VA: 0x4CD697C
	internal void <RequestRoomDetailInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass515_0 // TypeDefIndex: 27054
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string workshopCode; // 0x18
	public bool isGMPreview; // 0x20

	// Methods

	// RVA: 0x4CD6B78 Offset: 0x4CD6B78 VA: 0x4CD6B78
	public void .ctor() { }

	// RVA: 0x4CD6B80 Offset: 0x4CD6B80 VA: 0x4CD6B80
	internal void <RequestSearch>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass516_0 // TypeDefIndex: 27055
{

	// Fields
	public string code; // 0x10
	public Action<bool, SceneEditSlotInfo> onFinished; // 0x18
	public UIModelSceneEdit <>4__this; // 0x20

	// Methods

	// RVA: 0x4CD6DB0 Offset: 0x4CD6DB0 VA: 0x4CD6DB0
	public void .ctor() { }

	// RVA: 0x4CD6DB8 Offset: 0x4CD6DB8 VA: 0x4CD6DB8
	internal void <RequestSearchMap>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass517_0 // TypeDefIndex: 27056
{

	// Fields
	public bool offlineSerach; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public bool isCode; // 0x20

	// Methods

	// RVA: 0x4CD6F78 Offset: 0x4CD6F78 VA: 0x4CD6F78
	public void .ctor() { }

	// RVA: 0x4CD6F80 Offset: 0x4CD6F80 VA: 0x4CD6F80
	internal void <RequestSearchMaps>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass519_0 // TypeDefIndex: 27057
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string code; // 0x18

	// Methods

	// RVA: 0x4CD7694 Offset: 0x4CD7694 VA: 0x4CD7694
	public void .ctor() { }

	// RVA: 0x4CD769C Offset: 0x4CD769C VA: 0x4CD769C
	internal void <RequestReport>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass528_0 // TypeDefIndex: 27058
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public int birthYear; // 0x18

	// Methods

	// RVA: 0x4CD77D4 Offset: 0x4CD77D4 VA: 0x4CD77D4
	public void .ctor() { }

	// RVA: 0x4CD77DC Offset: 0x4CD77DC VA: 0x4CD77DC
	internal void <ReqSetWorkshopBirthYear>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass530_0 // TypeDefIndex: 27059
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public uint level; // 0x18

	// Methods

	// RVA: 0x4CD780C Offset: 0x4CD780C VA: 0x4CD780C
	public void .ctor() { }

	// RVA: 0x4CD7814 Offset: 0x4CD7814 VA: 0x4CD7814
	internal void <CheckLevelCanRewarded>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass536_0 // TypeDefIndex: 27060
{

	// Fields
	public List<WorkshopEditorChoiceInfo> resList; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public uint id; // 0x20

	// Methods

	// RVA: 0x4CD799C Offset: 0x4CD799C VA: 0x4CD799C
	public void .ctor() { }

	// RVA: 0x4CD79A4 Offset: 0x4CD79A4 VA: 0x4CD79A4
	internal void <RequestEditorChoiceById>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass546_0 // TypeDefIndex: 27061
{

	// Fields
	public uint seriesID; // 0x10
	public WorkshopRecommendSeriesDesc seriesDesc; // 0x18

	// Methods

	// RVA: 0x4CD7E68 Offset: 0x4CD7E68 VA: 0x4CD7E68
	public void .ctor() { }

	// RVA: 0x4CD7E70 Offset: 0x4CD7E70 VA: 0x4CD7E70
	internal bool <IsOfficialRecommendSeries>b__0(WorkshopRecommendSeriesDesc e) { }

	// RVA: 0x4CD7E90 Offset: 0x4CD7E90 VA: 0x4CD7E90
	internal bool <IsOfficialRecommendSeries>b__1(WorkshopCategoryPageDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass548_0 // TypeDefIndex: 27062
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public uint id; // 0x18
	public int index; // 0x1C

	// Methods

	// RVA: 0x4CD7EC4 Offset: 0x4CD7EC4 VA: 0x4CD7EC4
	public void .ctor() { }

	// RVA: 0x4CD7ECC Offset: 0x4CD7ECC VA: 0x4CD7ECC
	internal void <RequestCategoryInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass550_0 // TypeDefIndex: 27063
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x4CD84CC Offset: 0x4CD84CC VA: 0x4CD84CC
	public void .ctor() { }

	// RVA: 0x4CD84D4 Offset: 0x4CD84D4 VA: 0x4CD84D4
	internal void <RequestOfficialMapInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass567_0 // TypeDefIndex: 27064
{

	// Fields
	public uint poolType; // 0x10
	public uint genreID; // 0x14

	// Methods

	// RVA: 0x4CD8AA0 Offset: 0x4CD8AA0 VA: 0x4CD8AA0
	public void .ctor() { }

	// RVA: 0x4CD8AA8 Offset: 0x4CD8AA8 VA: 0x4CD8AA8
	internal bool <GetWaterfallPoolData>b__0(WaterfallPoolData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass572_0 // TypeDefIndex: 27065
{

	// Fields
	public WaterfallPoolData data; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18

	// Methods

	// RVA: 0x4CD8AE4 Offset: 0x4CD8AE4 VA: 0x4CD8AE4
	public void .ctor() { }

	// RVA: 0x4CD8AEC Offset: 0x4CD8AEC VA: 0x4CD8AEC
	internal void <RequestWaterfallPoolData>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass573_0 // TypeDefIndex: 27066
{

	// Fields
	public WaterfallPoolData data; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18

	// Methods

	// RVA: 0x4CD8F14 Offset: 0x4CD8F14 VA: 0x4CD8F14
	public void .ctor() { }

	// RVA: 0x4CD8F1C Offset: 0x4CD8F1C VA: 0x4CD8F1C
	internal void <RequestWaterfallLeaderboardData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass574_0 // TypeDefIndex: 27067
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public List<WaterfallPoolData> dataList; // 0x18

	// Methods

	// RVA: 0x4CD9064 Offset: 0x4CD9064 VA: 0x4CD9064
	public void .ctor() { }

	// RVA: 0x4CD906C Offset: 0x4CD906C VA: 0x4CD906C
	internal void <RequestBatchWaterfallLeaderboardData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass575_0 // TypeDefIndex: 27068
{

	// Fields
	public WaterfallPoolData data; // 0x10
	public bool needAddToValidCodeList; // 0x18
	public UIModelSceneEdit <>4__this; // 0x20
	public int lastIndex; // 0x28

	// Methods

	// RVA: 0x4CD9424 Offset: 0x4CD9424 VA: 0x4CD9424
	public void .ctor() { }

	// RVA: 0x4CD942C Offset: 0x4CD942C VA: 0x4CD942C
	internal void <RequestWaterfallSlotInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass576_0 // TypeDefIndex: 27069
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public List<WaterfallPoolData> dataList; // 0x18
	public int[] newLastIndexes; // 0x20
	public int dataCount; // 0x28

	// Methods

	// RVA: 0x4CD98E4 Offset: 0x4CD98E4 VA: 0x4CD98E4
	public void .ctor() { }

	// RVA: 0x4CD98EC Offset: 0x4CD98EC VA: 0x4CD98EC
	internal void <RequestWaterfallSlotInfoByLeaderboard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass584_0 // TypeDefIndex: 27070
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public bool isFirst; // 0x18

	// Methods

	// RVA: 0x4CD9E78 Offset: 0x4CD9E78 VA: 0x4CD9E78
	public void .ctor() { }

	// RVA: 0x4CD9E80 Offset: 0x4CD9E80 VA: 0x4CD9E80
	internal void <RequestSelfdomInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass611_0 // TypeDefIndex: 27071
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public GalleryShow.SocialMediaType targetType; // 0x18
	public Action<bool> callback; // 0x20

	// Methods

	// RVA: 0x4CDA034 Offset: 0x4CDA034 VA: 0x4CDA034
	public void .ctor() { }

	// RVA: 0x4CDA03C Offset: 0x4CDA03C VA: 0x4CDA03C
	internal void <RequestSetDisplaySocialMedia>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass667_0 // TypeDefIndex: 27072
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public Action<WorkShopVideoInfo> callback; // 0x18

	// Methods

	// RVA: 0x4CDA1CC Offset: 0x4CDA1CC VA: 0x4CDA1CC
	public void .ctor() { }

	// RVA: 0x4CDA1D4 Offset: 0x4CDA1D4 VA: 0x4CDA1D4
	internal void <RequestGoPosInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass712_0 // TypeDefIndex: 27073
{

	// Fields
	public Action onSuccess; // 0x10
	public Action onFailure; // 0x18

	// Methods

	// RVA: 0x4CDA4D4 Offset: 0x4CDA4D4 VA: 0x4CDA4D4
	public void .ctor() { }

	// RVA: 0x4CDA4DC Offset: 0x4CDA4DC VA: 0x4CDA4DC
	internal void <DownloadResourceBytes>b__0(bool succeed) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass797_0 // TypeDefIndex: 27074
{

	// Fields
	public UIModelGroup groupModel; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public SceneEditSlotInfo slotInfo; // 0x20

	// Methods

	// RVA: 0x4CDA5A4 Offset: 0x4CDA5A4 VA: 0x4CDA5A4
	public void .ctor() { }

	// RVA: 0x4CDA5AC Offset: 0x4CDA5AC VA: 0x4CDA5AC
	internal void <EnterSceneEditInPreview>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass799_0 // TypeDefIndex: 27075
{

	// Fields
	public UIModelGroup groupModel; // 0x10
	public bool reEnterEdit; // 0x18
	public UIModelSceneEdit <>4__this; // 0x20
	public UIModelSceneEdit.EEnterSceneEditMode editMode; // 0x28
	public uint slotID; // 0x2C
	public EWorkshop.SlotType slotType; // 0x30
	public uint templateID; // 0x34
	public uint mapID; // 0x38
	public bool download; // 0x3C
	public uint areaID; // 0x40
	public SceneEditSlotInfo info; // 0x48

	// Methods

	// RVA: 0x4CDA6E8 Offset: 0x4CDA6E8 VA: 0x4CDA6E8
	public void .ctor() { }

	// RVA: 0x4CDA6F0 Offset: 0x4CDA6F0 VA: 0x4CDA6F0
	internal void <EnterSceneEditWithMySlot>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass801_0 // TypeDefIndex: 27076
{

	// Fields
	public UIModelGroup groupModel; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public uint id; // 0x20
	public uint map; // 0x24
	public uint mode; // 0x28
	public uint template; // 0x2C
	public uint areaID; // 0x30
	public string name; // 0x38
	public bool nameEdited; // 0x40

	// Methods

	// RVA: 0x4CDA8D4 Offset: 0x4CDA8D4 VA: 0x4CDA8D4
	public void .ctor() { }

	// RVA: 0x4CDA8DC Offset: 0x4CDA8DC VA: 0x4CDA8DC
	internal void <EnterSceneEditWithCreateNew>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass807_0 // TypeDefIndex: 27077
{

	// Fields
	public UIModelGroup groupModel; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public uint localSlotId; // 0x20
	public bool slotIdAllocated; // 0x24
	public SceneEditSlotInfo slotInfo; // 0x28
	public uint targetMapId; // 0x30
	public uint decodedModeId; // 0x34
	public uint decodedTemplateId; // 0x38
	public uint areaId; // 0x3C

	// Methods

	// RVA: 0x4CDAA90 Offset: 0x4CDAA90 VA: 0x4CDAA90
	public void .ctor() { }

	// RVA: 0x4CDAA98 Offset: 0x4CDAA98 VA: 0x4CDAA98
	internal void <EnterSceneEditWithTutorialLevel>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass808_0 // TypeDefIndex: 27078
{

	// Fields
	public UIModelGroup groupModel; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public uint slotId; // 0x20
	public SceneEditSlotInfo info; // 0x28
	public string name; // 0x30

	// Methods

	// RVA: 0x4CDAD20 Offset: 0x4CDAD20 VA: 0x4CDAD20
	public void .ctor() { }

	// RVA: 0x4CDAD28 Offset: 0x4CDAD28 VA: 0x4CDAD28
	internal void <EnterSceneEditWithSecEdit>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass822_0 // TypeDefIndex: 27079
{

	// Fields
	public BNOIPMIBMLF game; // 0x10
	public uint srcSlotId; // 0x18
	public Action<bool, uint> callback; // 0x20
	public uint destSlotId; // 0x28

	// Methods

	// RVA: 0x4CDAF9C Offset: 0x4CDAF9C VA: 0x4CDAF9C
	public void .ctor() { }

	// RVA: 0x4CDAFA4 Offset: 0x4CDAFA4 VA: 0x4CDAFA4
	internal void <InGameSaveAsToEmptySlot>b__0(bool exportResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass823_0 // TypeDefIndex: 27080
{

	// Fields
	public BNOIPMIBMLF game; // 0x10
	public uint destSlotId; // 0x18
	public SceneEditSlotInfo destSlotInfo; // 0x20

	// Methods

	// RVA: 0x4CDB040 Offset: 0x4CDB040 VA: 0x4CDB040
	public void .ctor() { }

	// RVA: 0x4CDB048 Offset: 0x4CDB048 VA: 0x4CDB048
	internal void <SwitchEditingToNewSlot>b__0(bool exportResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass826_0 // TypeDefIndex: 27081
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string workshopCode; // 0x18
	public string url; // 0x20
	public Action action; // 0x28

	// Methods

	// RVA: 0x4CDB104 Offset: 0x4CDB104 VA: 0x4CDB104
	public void .ctor() { }

	// RVA: 0x4CDB10C Offset: 0x4CDB10C VA: 0x4CDB10C
	internal void <RequestGameMapSlotInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass827_0 // TypeDefIndex: 27082
{

	// Fields
	public string workshopCode; // 0x10
	public string url; // 0x18
	public Action<SceneEditSlotInfo> action; // 0x20

	// Methods

	// RVA: 0x4CDB2BC Offset: 0x4CDB2BC VA: 0x4CDB2BC
	public void .ctor() { }

	// RVA: 0x4CDB2C4 Offset: 0x4CDB2C4 VA: 0x4CDB2C4
	internal void <RequestInGameMapSlotInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass854_0 // TypeDefIndex: 27083
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public uint slot_id; // 0x18
	public EWorkshop.SlotType type; // 0x1C

	// Methods

	// RVA: 0x4CDB434 Offset: 0x4CDB434 VA: 0x4CDB434
	public void .ctor() { }

	// RVA: 0x4CDB43C Offset: 0x4CDB43C VA: 0x4CDB43C
	internal void <RequestUploadWorkShopDirtyWord>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass856_0 // TypeDefIndex: 27084
{

	// Fields
	public SceneEditSlotInfo localSave; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public byte[] requestClientRuntimeDataBytes; // 0x20
	public bool update; // 0x28
	public uint[] finalGenreID; // 0x30

	// Methods

	// RVA: 0x4CDB534 Offset: 0x4CDB534 VA: 0x4CDB534
	public void .ctor() { }

	// RVA: 0x4CDB53C Offset: 0x4CDB53C VA: 0x4CDB53C
	internal void <RequestUploadWorkshopCDN>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass862_0 // TypeDefIndex: 27085
{

	// Fields
	public UIModelSceneEdit.EWorkshopDownloadType downloadType; // 0x10
	public EWorkshop.SlotType slotType; // 0x14
	public uint slotID; // 0x18
	public uint destId; // 0x1C
	public UIModelSceneEdit <>4__this; // 0x20
	public EWorkshop.SlotType destType; // 0x28
	public Action callback; // 0x30
	public bool needTips; // 0x38

	// Methods

	// RVA: 0x4CDC2C4 Offset: 0x4CDC2C4 VA: 0x4CDC2C4
	public void .ctor() { }

	// RVA: 0x4CDC2CC Offset: 0x4CDC2CC VA: 0x4CDC2CC
	internal void <RequestDownloadWorkshopCDN>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass869_0 // TypeDefIndex: 27086
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string previewCode; // 0x18

	// Methods

	// RVA: 0x4CDC870 Offset: 0x4CDC870 VA: 0x4CDC870
	public void .ctor() { }

	// RVA: 0x4CDC878 Offset: 0x4CDC878 VA: 0x4CDC878
	internal void <RequestPreview>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass870_0 // TypeDefIndex: 27087
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public SceneEditSlotInfo info; // 0x18
	public uint destId; // 0x20

	// Methods

	// RVA: 0x4CDCBA4 Offset: 0x4CDCBA4 VA: 0x4CDCBA4
	public void .ctor() { }

	// RVA: 0x4CDCBAC Offset: 0x4CDCBAC VA: 0x4CDCBAC
	internal void <RequestSecEdit>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass878_0 // TypeDefIndex: 27088
{

	// Fields
	public CSGetWorkshopExportSettingReq req; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public SceneEditSlotInfo slotInfo; // 0x20
	public long resourceUpdateTime; // 0x28
	public bool showDownloadPop; // 0x30
	public Action<bool> onComplete; // 0x38
	public bool needLoading; // 0x40
	public EUGCScene from; // 0x44

	// Methods

	// RVA: 0x4CDCE98 Offset: 0x4CDCE98 VA: 0x4CDCE98
	public void .ctor() { }

	// RVA: 0x4CDCEA0 Offset: 0x4CDCEA0 VA: 0x4CDCEA0
	internal void <RequestResInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass878_1 // TypeDefIndex: 27089
{

	// Fields
	public CSGetWorkshopExportSettingRes data; // 0x10
	public bool downloadCompleted; // 0x18
	public int pending; // 0x1C
	public string parentLocalPath; // 0x20
	public Action<bool> finishDownload; // 0x28
	public UIModelSceneEdit.<>c__DisplayClass878_0 CS$<>8__locals1; // 0x30

	// Methods

	// RVA: 0x4CDDDD8 Offset: 0x4CDDDD8 VA: 0x4CDDDD8
	public void .ctor() { }

	// RVA: 0x4CDDDE8 Offset: 0x4CDDDE8 VA: 0x4CDDDE8
	internal void <RequestResInfo>b__1(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass878_2 // TypeDefIndex: 27090
{

	// Fields
	public string downloadUrl; // 0x10
	public SceneEditSlotInfo downloadSlot; // 0x18
	public Action<string> downloadGameDataCallback; // 0x20
	public UIModelSceneEdit.<>c__DisplayClass878_1 CS$<>8__locals2; // 0x28

	// Methods

	// RVA: 0x4CDDDE0 Offset: 0x4CDDDE0 VA: 0x4CDDDE0
	public void .ctor() { }

	// RVA: 0x4CDE0A4 Offset: 0x4CDE0A4 VA: 0x4CDE0A4
	internal void <RequestResInfo>b__2(string localPath) { }

	// RVA: 0x4CDE288 Offset: 0x4CDE288 VA: 0x4CDE288
	internal void <RequestResInfo>b__3(ResultTextureInfo texture) { }

	// RVA: 0x4CDE364 Offset: 0x4CDE364 VA: 0x4CDE364
	internal void <RequestResInfo>b__4(CDNDownloadFailedInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass879_0 // TypeDefIndex: 27091
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public SceneEditSlotInfo slotInfo; // 0x18

	// Methods

	// RVA: 0x4CDE3DC Offset: 0x4CDE3DC VA: 0x4CDE3DC
	public void .ctor() { }

	// RVA: 0x4CDE3E4 Offset: 0x4CDE3E4 VA: 0x4CDE3E4
	internal void <RequestResInfoWithExportUrl>b__0(byte[] gameDataBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass881_0 // TypeDefIndex: 27092
{

	// Fields
	public SceneEditSlotInfo slotInfo; // 0x10
	public long resourceUpdateTime; // 0x18
	public UIModelSceneEdit <>4__this; // 0x20
	public bool showDownloadPop; // 0x28

	// Methods

	// RVA: 0x4CDE4B0 Offset: 0x4CDE4B0 VA: 0x4CDE4B0
	public void .ctor() { }

	// RVA: 0x4CDE4B8 Offset: 0x4CDE4B8 VA: 0x4CDE4B8
	internal void <RequestGameData>b__0(byte[] gameDataBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass883_0 // TypeDefIndex: 27093
{

	// Fields
	public List<UGCResourceForGameData.PackageOrABFileInfo> fileInfos; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18

	// Methods

	// RVA: 0x4CDE554 Offset: 0x4CDE554 VA: 0x4CDE554
	public void .ctor() { }

	// RVA: 0x4CDE55C Offset: 0x4CDE55C VA: 0x4CDE55C
	internal void <DownloadResourceBytesInternal>b__0(bool succeed) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass902_0 // TypeDefIndex: 27094
{

	// Fields
	public EventLogger.UGCSurveySceneType surveySceneType; // 0x10
	public UIPopupMessageBoxController msgBox; // 0x18
	public string reportLog; // 0x20

	// Methods

	// RVA: 0x4CDE958 Offset: 0x4CDE958 VA: 0x4CDE958
	public void .ctor() { }

	// RVA: 0x4CDE960 Offset: 0x4CDE960 VA: 0x4CDE960
	internal void <ShowCreatorFeedbackFailureBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass903_0 // TypeDefIndex: 27095
{

	// Fields
	public Action<bool, string, string> callback; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public byte[] bytes; // 0x20

	// Methods

	// RVA: 0x4CDEC60 Offset: 0x4CDEC60 VA: 0x4CDEC60
	public void .ctor() { }

	// RVA: 0x4CDEC68 Offset: 0x4CDEC68 VA: 0x4CDEC68
	internal void <UploadCreatorFeedbackBytes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass903_1 // TypeDefIndex: 27096
{

	// Fields
	public string downloadUrl; // 0x10
	public UIModelSceneEdit.<>c__DisplayClass903_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4CDEFA0 Offset: 0x4CDEFA0 VA: 0x4CDEFA0
	public void .ctor() { }

	// RVA: 0x4CDEFA8 Offset: 0x4CDEFA8 VA: 0x4CDEFA8
	internal void <UploadCreatorFeedbackBytes>b__1(bool ok, string err) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass904_0 // TypeDefIndex: 27097
{

	// Fields
	public Action<bool, bool, string> callback; // 0x10

	// Methods

	// RVA: 0x4CDF01C Offset: 0x4CDF01C VA: 0x4CDF01C
	public void .ctor() { }

	// RVA: 0x4CDF024 Offset: 0x4CDF024 VA: 0x4CDF024
	internal void <FilterCreatorFeedbackDirtyWord>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass905_0 // TypeDefIndex: 27098
{

	// Fields
	public Action<bool, string> callback; // 0x10

	// Methods

	// RVA: 0x4CDF1B4 Offset: 0x4CDF1B4 VA: 0x4CDF1B4
	public void .ctor() { }

	// RVA: 0x4CDF1BC Offset: 0x4CDF1BC VA: 0x4CDF1BC
	internal void <SubmitCreatorFeedback>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass929_0 // TypeDefIndex: 27099
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4CDF2A0 Offset: 0x4CDF2A0 VA: 0x4CDF2A0
	public void .ctor() { }

	// RVA: 0x4CDF2A8 Offset: 0x4CDF2A8 VA: 0x4CDF2A8
	internal void <CancelUGCPushNotification>b__0(bool success, string message) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass930_0 // TypeDefIndex: 27100
{

	// Fields
	public uint id; // 0x10
	public UIModelSceneEdit <>4__this; // 0x18
	public UIModelSceneEdit.UGCSavedPush target; // 0x20
	public Action<bool, string> <>9__1; // 0x28

	// Methods

	// RVA: 0x4CDF408 Offset: 0x4CDF408 VA: 0x4CDF408
	public void .ctor() { }

	// RVA: 0x4CDF410 Offset: 0x4CDF410 VA: 0x4CDF410
	internal void <ScheduleUGCPushNotification>b__0(bool success, string result) { }

	// RVA: 0x4CDF6C4 Offset: 0x4CDF6C4 VA: 0x4CDF6C4
	internal void <ScheduleUGCPushNotification>b__1(bool s, string m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass938_0 // TypeDefIndex: 27101
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CDF824 Offset: 0x4CDF824 VA: 0x4CDF824
	public void .ctor() { }

	// RVA: 0x4CDF82C Offset: 0x4CDF82C VA: 0x4CDF82C
	internal bool <IsUGCPushMapSubscribed>b__0(SceneEditSlotInfo slot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass946_0 // TypeDefIndex: 27102
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public Action<MapFeedbackSubmitResult> callback; // 0x18

	// Methods

	// RVA: 0x4CDF8B8 Offset: 0x4CDF8B8 VA: 0x4CDF8B8
	public void .ctor() { }

	// RVA: 0x4CDF8C0 Offset: 0x4CDF8C0 VA: 0x4CDF8C0
	internal void <SubmitMapFeedback>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass979_0 // TypeDefIndex: 27103
{

	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x4CDF968 Offset: 0x4CDF968 VA: 0x4CDF968
	public void .ctor() { }

	// RVA: 0x4CDF970 Offset: 0x4CDF970 VA: 0x4CDF970
	internal bool <IsGroupWorkshopVersionAcknowledged>b__1(WorkshopMapVersionInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass981_0 // TypeDefIndex: 27104
{

	// Fields
	public GroupChangeWorkshopMapVersionsNtf ntf; // 0x10

	// Methods

	// RVA: 0x4CDF994 Offset: 0x4CDF994 VA: 0x4CDF994
	public void .ctor() { }

	// RVA: 0x4CDF99C Offset: 0x4CDF99C VA: 0x4CDF99C
	internal bool <OnGroupWorkshopVersions>b__0(GroupMemberInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass983_0 // TypeDefIndex: 27105
{

	// Fields
	public SceneEditSlotInfo slot; // 0x10

	// Methods

	// RVA: 0x4CDF9CC Offset: 0x4CDF9CC VA: 0x4CDF9CC
	public void .ctor() { }

	// RVA: 0x4CDF9D4 Offset: 0x4CDF9D4 VA: 0x4CDF9D4
	internal bool <RefreshWorkshopMemberVersion>b__0(WorkshopMapVersionInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass984_0 // TypeDefIndex: 27106
{

	// Fields
	public ulong accountId; // 0x10
	public SceneEditSlotInfo slot; // 0x18

	// Methods

	// RVA: 0x4CDFA5C Offset: 0x4CDFA5C VA: 0x4CDFA5C
	public void .ctor() { }

	// RVA: 0x4CDFA64 Offset: 0x4CDFA64 VA: 0x4CDFA64
	internal bool <GetWorkshopMemberResourceStatus>b__0(GroupMemberInfo m) { }

	// RVA: 0x4CDFA88 Offset: 0x4CDFA88 VA: 0x4CDFA88
	internal bool <GetWorkshopMemberResourceStatus>b__1(WorkshopMapVersionInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass987_0 // TypeDefIndex: 27107
{

	// Fields
	public UIModelSceneEdit <>4__this; // 0x10
	public string context; // 0x18
	public uint token; // 0x20
	public bool knownTarget; // 0x24
	public Action<bool> <>9__3; // 0x28

	// Methods

	// RVA: 0x4CDFB10 Offset: 0x4CDFB10 VA: 0x4CDFB10
	public void .ctor() { }

	// RVA: 0x4CDFB18 Offset: 0x4CDFB18 VA: 0x4CDFB18
	internal void <ConfirmWorkshopVersionUpdate>b__0() { }

	// RVA: 0x4CDFB7C Offset: 0x4CDFB7C VA: 0x4CDFB7C
	internal void <ConfirmWorkshopVersionUpdate>b__1(WorkshopBasicInfo info) { }

	// RVA: 0x4CDFF04 Offset: 0x4CDFF04 VA: 0x4CDFF04
	internal void <ConfirmWorkshopVersionUpdate>b__3(bool success) { }

	// RVA: 0x4CDFF88 Offset: 0x4CDFF88 VA: 0x4CDFF88
	internal void <ConfirmWorkshopVersionUpdate>b__2(UIModelSceneEdit.EWorkshopDetailFetchFailReason reason) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadOneCreatorFeedbackFile>d__906 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27108
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public Action<bool, string> done; // 0x28
	public byte[] data; // 0x30
	private bool <isSucc>5__2; // 0x38
	private string <lastError>5__3; // 0x40
	private float <retryDuration>5__4; // 0x48
	private int <retryCount>5__5; // 0x4C
	private UnityWebRequest <www>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4CDFFEC Offset: 0x4CDFFEC VA: 0x4CDFFEC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4CE0018 Offset: 0x4CE0018 VA: 0x4CE0018 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4CE001C Offset: 0x4CE001C VA: 0x4CE001C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4CE0694 Offset: 0x4CE0694 VA: 0x4CE0694 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4CE069C Offset: 0x4CE069C VA: 0x4CE069C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4CE06DC Offset: 0x4CE06DC VA: 0x4CE06DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
