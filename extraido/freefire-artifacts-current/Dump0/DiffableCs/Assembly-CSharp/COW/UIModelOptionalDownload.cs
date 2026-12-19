// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelOptionalDownload : UIBaseModel // TypeDefIndex: 26710
{

	// Fields
	public static int OptionalSettingOpen; // 0x0
	public static int OptionalSettingOff; // 0x4
	public List<uint> m_NeedAutoClearDownloadTypeList; // 0x20
	private List<uint> m_DownloadTypeList; // 0x28
	private List<DownloadInfo> m_DownloadInfoList; // 0x30
	private readonly HashSet<string> m_AbDepAddedSet; // 0x38
	private readonly HashSet<string> m_AbDepVisitingSet; // 0x40
	public const uint PropID_VersionChecked = 2;
	public const uint PropID_NotifyAssetRefresh = 4;
	public const uint PropID_DownloadFinished = 8;
	public const uint PropID_SingleFileDownloadFinished = 16;
	public const uint PropID_InfoListRefreshed = 32;
	public const uint PropID_ActivityStateRefreshed = 64;
	public const uint PropID_TipsStateRefreshed = 128;
	public const uint PropID_AllFileDownloaded = 256;
	public const uint PropID_DownloadCentreVisibleRefresh = 512;
	public const uint PropID_TagOptioanlPatchDownloadFinished = 1024;
	public const uint PropID_TagOptionalPatchDownloadDelete = 2048;
	public const uint PropID_TagOptionalPatchDownloadStart = 4096;
	public const uint PropID_CheckOptionalAutoDownload = 8192;
	public const uint PropID_OptionalDownloadFailed = 16384;
	public const uint PropID_OptionalDownloadPause = 32768;
	public const uint AbType_Multiplier = 100000;
	public const uint ResType_Multiplier = 1000;
	private bool m_AutoPopUpTaskClearFinished; // 0x48
	private const string DELTED_KEY = "_Deleted";
	private const string DELTED_KEYTAG = "_DeletedTag";
	private EModelDownloadState m_DownloadState; // 0x4C
	public const float DownloadSizeUnit = 0.0000009536743;
	public const string DOWNLOAD_PARTIAL_RESOURCES = "DownloadPartialResources";
	private const string OPTIONAL_EQUIPPED_OWN_WEK_LOG = "DownloadOptionalEquippedAndOwn_{0}_{1}";
	public const string OPTIONAL_LAST_CLEAR_TIME = "DownloadOptionalLastClearTime";
	private UIModelOptionalDownload.EOptionalLobbyResType m_CurOptionalLobbyResType; // 0x50
	private Nullable<bool> m_LocalClothReady; // 0x54
	private Nullable<bool> m_LocalPetSkinReady; // 0x56
	private Nullable<bool> m_HaveVersionUpdate; // 0x58
	private bool m_EnterLobby; // 0x5A
	[CompilerGenerated]
	private bool <InSpeedUp>k__BackingField; // 0x5B
	private uint m_SpeedUpDelayCall; // 0x5C
	private const float CHECK_NETWORK_TIME = 5;
	private string m_LastCacheNetworkType; // 0x60
	private uint m_CheckNetwork_DelayCallID; // 0x68
	public const uint OptionalReDefOwnedClothesId = 2;
	public const uint OptionalReDefEquipedClothesId = 1;
	private Dictionary<ResVersionInfo.FileInfo, int> m_SingleFileLastErrorMap; // 0x70
	private Dictionary<uint, ActivityClientInfo> m_ActivityInfoMap; // 0x78
	private Dictionary<uint, ClientActivityDesc> m_TagActivityInfoIdMap; // 0x80
	private List<uint> m_NeedDownloadCloths; // 0x88
	private Dictionary<uint, List<uint>> m_TagResDownloadTypesMap; // 0x90
	private Dictionary<uint, List<uint>> m_TaskResDownloadTypesMap; // 0x98
	private Dictionary<uint, List<uint>> m_ResTypeTagIDMap; // 0xA0
	private Dictionary<uint, DownloadInfoGroup> m_TabDownloadInfoMap; // 0xA8
	private Dictionary<uint, TagDownloadInfo> m_TagDownloadInfoItemMap; // 0xB0
	private string m_BundleNotReadyRoomScope; // 0xB8
	private readonly HashSet<string> m_BundleNotReadyRoomEntries; // 0xC0
	private Dictionary<uint, TaskDownloadInfo> m_TaskDownloadInfoItemMap; // 0xC8
	private List<uint> m_NormalPageShowTagList; // 0xD0
	private List<uint> m_RecommendPageShowTagList; // 0xD8
	private List<uint> m_AllPageShowTagList; // 0xE0
	private Dictionary<uint, List<ResVersionInfo.FileInfo>> m_NeedCheckDownloadingFilesByTypeDict; // 0xE8
	private ulong m_LastRepairTime; // 0xF0
	private uint m_RepairCount; // 0xF8
	private bool m_HasErrorOccur; // 0xFC
	private LinkedList<uint> m_PendingTag; // 0x100
	private LinkedList<uint> m_PendingTasks; // 0x108
	private List<uint> m_WhiteListOptionalRedefId; // 0x110
	private bool m_HaveInitWhiteListOptionalRes; // 0x118
	private uint m_UpdateProcessTagPengindCallId; // 0x11C
	public bool m_HaveShowAutoDownloadTips; // 0x120
	private BitArray m_BackgroundNotifiedFlag; // 0x128
	private const uint BK_NOTIFIED_FILE_INFO = 1;
	private const uint BK_NOTIFIED_SINGLE_DOWNLOAD = 2;
	private const uint BK_NOTIFIED_TAG_DOWNLOAD = 4;
	private const uint BK_NOTIFIED_TAGSINGLE_DOWNLOAD = 8;
	private const uint BK_NOTIFIED_DOWNLOADERROR = 16;
	private const uint BK_NOTIFIED_TASKSINGLE_DOWNLOAD = 32;
	public const string OptionalABDownLoadInfoKey = "OptionalABDownLoadInfoKey";
	private bool m_InWhiteListState; // 0x130
	public static bool EnableAutoDownload; // 0x8
	public bool RegisterUpdateAction; // 0x131
	public bool m_IsProduceDynamicPack; // 0x132
	private float m_LastErrMsgShowTime; // 0x134
	private ulong m_LastNotifyRewardServiceTagTime; // 0x138
	private const uint MAX_NOTIFYSERVICECDTIME = 600;
	private uint TotalTaskId; // 0x140
	private uint m_MaxTaskNum; // 0x144
	private bool m_LoginSuccess; // 0x148
	private bool m_ProduceTagDownloadInfo; // 0x149
	private List<uint> m_TempShowTagList; // 0x150
	public ResDownloadType CurNotifyResType; // 0x158
	private uint m_LastTask; // 0x15C
	private uint m_LastTag; // 0x160
	private bool m_UpdateProgressPause; // 0x164
	private Dictionary<uint, List<uint>> m_TypeCategoryOptionalIdsMap; // 0x168
	private List<ResVersionInfo.FileInfo> m_TempRecordFileInfoList; // 0x170
	private List<ResVersionInfo.FileInfo> m_TempRecordNeedDeletedFile; // 0x178
	private List<uint> m_OwnedProcessedVault; // 0x180
	private List<uint> m_EquipedProcessdVault; // 0x188
	private List<ResourceID> m_OwnedProcessedVaultRes; // 0x190
	private List<ResourceID> m_EquipedProcessValuetRes; // 0x198
	private List<uint> m_OverTimeNeedClearResType; // 0x1A0
	private List<UIModelOptionalDownload.RecordABPath> m_LocalRecordAbPath; // 0x1A8
	private Nullable<bool> m_UseHDAnim; // 0x1B0
	private Nullable<bool> m_UseHDEffect; // 0x1B2
	private uint m_DelayCallVersionCheck; // 0x1B4

	// Properties
	public EModelDownloadState DownloadState { get; set; }
	public bool InSpeedUp { get; set; }
	public List<uint> RecommendPageShowTagList { get; }
	public bool IsTagDownloadInfoReady { get; }
	public bool UseHDAnim { get; }
	public bool UseHDEffect { get; }

	// Methods

	// RVA: 0x4B46EBC Offset: 0x4B46EBC VA: 0x4B46EBC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B46F1C Offset: 0x4B46F1C VA: 0x4B46F1C Slot: 13
	public override void ClearCache() { }

	// RVA: 0x4B4709C Offset: 0x4B4709C VA: 0x4B4709C
	public EModelDownloadState get_DownloadState() { }

	// RVA: 0x4B470F4 Offset: 0x4B470F4 VA: 0x4B470F4
	private void set_DownloadState(EModelDownloadState value) { }

	[CompilerGenerated]
	// RVA: 0x4B474D4 Offset: 0x4B474D4 VA: 0x4B474D4
	public bool get_InSpeedUp() { }

	[CompilerGenerated]
	// RVA: 0x4B474DC Offset: 0x4B474DC VA: 0x4B474DC
	private void set_InSpeedUp(bool value) { }

	// RVA: 0x4B474E4 Offset: 0x4B474E4 VA: 0x4B474E4
	public List<uint> get_RecommendPageShowTagList() { }

	// RVA: 0x4B475B0 Offset: 0x4B475B0 VA: 0x4B475B0
	private uint GetNewTaskId() { }

	// RVA: 0x4B47774 Offset: 0x4B47774 VA: 0x4B47774 Slot: 4
	public override void Init() { }

	// RVA: 0x4B49B90 Offset: 0x4B49B90 VA: 0x4B49B90
	public bool get_IsTagDownloadInfoReady() { }

	// RVA: 0x4B49BF0 Offset: 0x4B49BF0 VA: 0x4B49BF0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4B4A51C Offset: 0x4B4A51C VA: 0x4B4A51C
	public void VoiceContextClearLastLangFile() { }

	// RVA: 0x4B4A7E0 Offset: 0x4B4A7E0 VA: 0x4B4A7E0
	public void LocContextClearLastLangFile() { }

	// RVA: 0x4B4AAA4 Offset: 0x4B4AAA4 VA: 0x4B4AAA4 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4B4AD4C Offset: 0x4B4AD4C VA: 0x4B4AD4C
	public bool NetWordIsWiFi() { }

	// RVA: 0x4B4AE00 Offset: 0x4B4AE00 VA: 0x4B4AE00
	public void SetUserInWhileListState(bool state) { }

	// RVA: 0x4B4AE60 Offset: 0x4B4AE60 VA: 0x4B4AE60
	public bool CheckMapResInWhileList(uint mapConfigId) { }

	// RVA: 0x4B4B208 Offset: 0x4B4B208 VA: 0x4B4B208 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B4B660 Offset: 0x4B4B660 VA: 0x4B4B660
	public void RestLastErrMsgShowTime() { }

	// RVA: 0x4B4B6B8 Offset: 0x4B4B6B8 VA: 0x4B4B6B8
	public void InitTagDownloadInfoFormLogRecord(uint tagID, bool ismanaual, EoptionalTagDownloadTypeEntry entry) { }

	// RVA: 0x4B4B818 Offset: 0x4B4B818 VA: 0x4B4B818
	public static string GetPackNameByDownloadType(ResDownloadType type) { }

	// RVA: 0x4B4C224 Offset: 0x4B4C224 VA: 0x4B4C224
	public void HintWithErrorCode(ResErrorCode error) { }

	// RVA: 0x4B4C628 Offset: 0x4B4C628 VA: 0x4B4C628
	public void CheckOptionalVersionInLauncher(bool parellelForEach = false) { }

	// RVA: 0x4B4D7F8 Offset: 0x4B4D7F8 VA: 0x4B4D7F8
	public bool CheckPlayerCanRepair() { }

	// RVA: 0x4B4D8A8 Offset: 0x4B4D8A8 VA: 0x4B4D8A8
	public void RepairTargetContextFileinfo() { }

	// RVA: 0x4B4DA2C Offset: 0x4B4DA2C VA: 0x4B4DA2C
	private void InitFileinfoIsOldResourceTag() { }

	// RVA: 0x4B4DAE8 Offset: 0x4B4DAE8 VA: 0x4B4DAE8
	public void CheckOptionalVersion() { }

	// RVA: 0x4B4DC74 Offset: 0x4B4DC74 VA: 0x4B4DC74
	public void CheckOptionalVersionWithCallback(Action checked_callback) { }

	// RVA: 0x4B4DE54 Offset: 0x4B4DE54 VA: 0x4B4DE54
	private void ClearUpdatedResDownloadTypeAutoDownloadTag(List<uint> resdownloadtype_List) { }

	// RVA: 0x4B4C7CC Offset: 0x4B4C7CC VA: 0x4B4C7CC
	private void onVersionChecked(bool autoDownload = true) { }

	// RVA: 0x4B4F250 Offset: 0x4B4F250 VA: 0x4B4F250
	private void CheckNeedDelete() { }

	// RVA: 0x4B4FF3C Offset: 0x4B4FF3C VA: 0x4B4FF3C
	public void OnEnterLobby() { }

	// RVA: 0x4B4E85C Offset: 0x4B4E85C VA: 0x4B4E85C
	private bool CheckShowAutoDownloadTips() { }

	// RVA: 0x4B502B8 Offset: 0x4B502B8 VA: 0x4B502B8
	public void CheckOwenOrEquipedClothesOnEnterLobby() { }

	// RVA: 0x4B518C8 Offset: 0x4B518C8 VA: 0x4B518C8
	public void ReStartAndCheckEquippedDynamicDownloadInfo() { }

	// RVA: 0x4B4E314 Offset: 0x4B4E314 VA: 0x4B4E314
	public void CheckNeedDownload() { }

	// RVA: 0x4B51A84 Offset: 0x4B51A84 VA: 0x4B51A84
	public void PrepareForBackGroundDownload() { }

	// RVA: 0x4B51E24 Offset: 0x4B51E24 VA: 0x4B51E24
	private void InvokeBackGroundNotification(ResErrorCode errorCode, ResDownloadType type) { }

	// RVA: 0x4B52154 Offset: 0x4B52154 VA: 0x4B52154
	public void UnPrepareForBackGroundDownload() { }

	// RVA: 0x4B52214 Offset: 0x4B52214 VA: 0x4B52214
	public bool GetAutoDownloadFlag() { }

	// RVA: 0x4B52534 Offset: 0x4B52534 VA: 0x4B52534
	public void CheckAutoResumeResDownloadType() { }

	// RVA: 0x4B5273C Offset: 0x4B5273C VA: 0x4B5273C
	private bool ShouldSuppressAutoDownloadInLowSpecSocialArea() { }

	// RVA: 0x4B52830 Offset: 0x4B52830 VA: 0x4B52830
	public void PauseAllDownloadOnEnterLowSpecSocialAreaIfNeeded() { }

	// RVA: 0x4B4E574 Offset: 0x4B4E574 VA: 0x4B4E574
	public void CheckAutoDownload() { }

	// RVA: 0x4B50BD8 Offset: 0x4B50BD8 VA: 0x4B50BD8
	public void CheckAndAutoDownload(List<uint> tags) { }

	// RVA: 0x4B53408 Offset: 0x4B53408 VA: 0x4B53408
	private void StartAutoDownloadByTag(TagDownloadInfo tagDownloadInfo) { }

	// RVA: 0x4B54498 Offset: 0x4B54498 VA: 0x4B54498
	private List<string> GetAbPathsWithDependencies(IEnumerable<string> abPaths) { }

	// RVA: 0x4B54EE0 Offset: 0x4B54EE0 VA: 0x4B54EE0
	private void AddAbPathWithDirectDependencies(string abPath, List<string> result, HashSet<string> added) { }

	// RVA: 0x4B54C3C Offset: 0x4B54C3C VA: 0x4B54C3C
	private void AddAbPathWithDependencies(string abPath, List<string> result, HashSet<string> added, HashSet<string> visiting) { }

	// RVA: 0x4B552C8 Offset: 0x4B552C8 VA: 0x4B552C8
	public void DownloadMutileRes(List<ResourceID> download_resList, bool downloadAllResOfGameMode = true, bool downloadInGame = false, bool ismanualDownload = false) { }

	// RVA: 0x4B55A50 Offset: 0x4B55A50 VA: 0x4B55A50
	public void DownloadMultiRes(List<string> fileNameList, bool downloadAllResOfGameMode = true, bool downloadInGame = false, bool ismanualDownload = false) { }

	// RVA: 0x4B539F4 Offset: 0x4B539F4 VA: 0x4B539F4
	private void StartDownloadMutileFileByTag(List<string> ab_path, bool downloadAllResOfGameMode = true, bool ismanualDownload = false) { }

	// RVA: 0x4B56AD0 Offset: 0x4B56AD0 VA: 0x4B56AD0
	public void ManaualPauseDownloadByTagWithoutRemoveTag(uint tag) { }

	// RVA: 0x4B56ED8 Offset: 0x4B56ED8 VA: 0x4B56ED8
	public void RecordTempPauseDownloadFilesByTag(uint tagID) { }

	// RVA: 0x4B56B40 Offset: 0x4B56B40 VA: 0x4B56B40
	private void PriorityOfCurSingleFileDownload(TagDownloadInfo tagDownloadInfo) { }

	// RVA: 0x4B5616C Offset: 0x4B5616C VA: 0x4B5616C
	private TagDownloadInfo GetEffectiveTagId(List<uint> tag_list) { }

	[IDTag(1)]
	// RVA: 0x4B57FCC Offset: 0x4B57FCC VA: 0x4B57FCC
	public bool IsOptionalPackedRes(ResourceID id) { }

	[IDTag(0)]
	// RVA: 0x4B5807C Offset: 0x4B5807C VA: 0x4B5807C
	public bool IsOptionalPackedRes(string ab_path) { }

	// RVA: 0x4B56368 Offset: 0x4B56368 VA: 0x4B56368
	public void DownloadAllFileByResType(ResDownloadType type, bool manaualDownload = false, EoptionalTagDownloadTypeEntry entry = 0) { }

	// RVA: 0x4B5817C Offset: 0x4B5817C VA: 0x4B5817C
	private void StartDownloadAll(ResUpdateDownloadContext context, bool isBackgroundThread = false) { }

	// RVA: 0x4B58474 Offset: 0x4B58474 VA: 0x4B58474
	public void PauseDownload(bool need_auto_resume = false) { }

	// RVA: 0x4B58A2C Offset: 0x4B58A2C VA: 0x4B58A2C
	public void CheckAllFileStatesByFileName(string file_name) { }

	// RVA: 0x4B58AF4 Offset: 0x4B58AF4 VA: 0x4B58AF4
	public void CheckAllFileStatesByContextType(ResDownloadType context_type) { }

	// RVA: 0x4B58C74 Offset: 0x4B58C74 VA: 0x4B58C74
	public void NotifyServieTag(uint[] tagIds, Action<HttpErrorCode, object> onFinished) { }

	// RVA: 0x4B58EC4 Offset: 0x4B58EC4 VA: 0x4B58EC4
	private void OnFileDownloadedNotify(ResErrorCode error, ResDownloadType type, ResVersionInfo.FileInfo file_info, bool is_in_background) { }

	// RVA: 0x4B59420 Offset: 0x4B59420 VA: 0x4B59420
	private void OnSingleFileDownloadedFinished(ResErrorCode error, ResDownloadType type, ResVersionInfo.FileInfo file_info, bool is_in_background) { }

	// RVA: 0x4B59CB0 Offset: 0x4B59CB0 VA: 0x4B59CB0
	public void SetAutoPopUpClearTaskFinished() { }

	// RVA: 0x4B4EB14 Offset: 0x4B4EB14 VA: 0x4B4EB14
	public void StartAutoClear() { }

	// RVA: 0x4B59DB4 Offset: 0x4B59DB4 VA: 0x4B59DB4
	public void AutoClear() { }

	// RVA: 0x4B5A984 Offset: 0x4B5A984 VA: 0x4B5A984
	public void DelFileGradually(List<ResVersionInfo.FileInfo> realNeedDelFile) { }

	// RVA: 0x4B5B38C Offset: 0x4B5B38C VA: 0x4B5B38C
	public void LogAutoClearFile(List<ResVersionInfo.FileInfo> needDelFile) { }

	// RVA: 0x4B5AA94 Offset: 0x4B5AA94 VA: 0x4B5AA94
	private void RefreshFileBelongTagDownloadState(List<ResVersionInfo.FileInfo> needDelFiles) { }

	// RVA: 0x4B5B87C Offset: 0x4B5B87C VA: 0x4B5B87C
	private void OnDeletedFinished(ResDownloadType type, List<string> fileInfoNames, uint deleted_tag) { }

	// RVA: 0x4B5BFB4 Offset: 0x4B5BFB4 VA: 0x4B5BFB4
	private void OnDownloadedFinished(ResErrorCode error, ResDownloadType type) { }

	// RVA: 0x4B5C5C0 Offset: 0x4B5C5C0 VA: 0x4B5C5C0
	private void RefreshRepairErrorCode(ResErrorCode error) { }

	// RVA: 0x4B46F88 Offset: 0x4B46F88 VA: 0x4B46F88
	private void ClearNetWorkTypeCache() { }

	// RVA: 0x4B472D0 Offset: 0x4B472D0 VA: 0x4B472D0
	private void CacheNetWorkType() { }

	// RVA: 0x4B5C6F4 Offset: 0x4B5C6F4 VA: 0x4B5C6F4
	private void OnNetWorkCheck() { }

	// RVA: 0x4B5C900 Offset: 0x4B5C900 VA: 0x4B5C900
	public bool CheckErrorWithDownloadInfo() { }

	// RVA: 0x4B4E8C4 Offset: 0x4B4E8C4 VA: 0x4B4E8C4
	public void RefreshDownloadInfoList(bool need_add_fileinfo = false) { }

	[IDTag(1)]
	// RVA: 0x4B5CAF8 Offset: 0x4B5CAF8 VA: 0x4B5CAF8
	public long GetZipSizeWithResID(List<ResourceID> res_id_list, HashSet<ResVersionInfo.FileInfo> added_file_list) { }

	[IDTag(1)]
	// RVA: 0x4B5D1C0 Offset: 0x4B5D1C0 VA: 0x4B5D1C0
	public void GetZipInfoWithResID(ResourceID res_id, ref HashSet<ResVersionInfo.FileInfo> added_file_list, ref HashSet<ResVersionInfo.FileInfo> except_flie_list) { }

	[IDTag(0)]
	// RVA: 0x4B5D658 Offset: 0x4B5D658 VA: 0x4B5D658
	public void GetZipInfoWithResID(ResourceID res_id, ref HashSet<ResVersionInfo.FileInfo> added_file_list) { }

	[IDTag(0)]
	// RVA: 0x4B5CD08 Offset: 0x4B5CD08 VA: 0x4B5CD08
	public long GetZipSizeWithResID(ResourceID res_id, HashSet<ResVersionInfo.FileInfo> added_file_list) { }

	// RVA: 0x4B5DA8C Offset: 0x4B5DA8C VA: 0x4B5DA8C
	public List<ResVersionInfo.FileInfo> FileInfosByResourceIds(List<ResourceID> resIds) { }

	// RVA: 0x4B5E3EC Offset: 0x4B5E3EC VA: 0x4B5E3EC
	public float EstimateRemainDownloadedSize(List<ResourceID> resIds) { }

	[IDTag(1)]
	// RVA: 0x4B5E4C4 Offset: 0x4B5E4C4 VA: 0x4B5E4C4
	public bool NeedSecondConfirmForDownloadSingleFile(List<ResourceID> res_id_list) { }

	[IDTag(0)]
	// RVA: 0x4B5E680 Offset: 0x4B5E680 VA: 0x4B5E680
	public bool NeedSecondConfirmForDownloadSingleFile(ResourceID res_id) { }

	// RVA: 0x4B58340 Offset: 0x4B58340 VA: 0x4B58340
	public void ClearDeletedType(ResDownloadType type) { }

	// RVA: 0x4B5329C Offset: 0x4B5329C VA: 0x4B5329C
	public bool HasBeingDeletedTag(uint tag) { }

	// RVA: 0x4B5B5C4 Offset: 0x4B5B5C4 VA: 0x4B5B5C4
	public void DeletedTag(uint tag) { }

	// RVA: 0x4B4E188 Offset: 0x4B4E188 VA: 0x4B4E188
	public void ClearDeletedTag(uint tag) { }

	// RVA: 0x4B5E7EC Offset: 0x4B5E7EC VA: 0x4B5E7EC
	public bool HaveFinishedOptionalDownloadActivity() { }

	// RVA: 0x4B5EA64 Offset: 0x4B5EA64 VA: 0x4B5EA64
	public void UpdateActivityStateWithTagId(uint tagId, ClientActivityDesc activit_desc) { }

	// RVA: 0x4B5EBD0 Offset: 0x4B5EBD0 VA: 0x4B5EBD0
	public void RecheckActivityState(bool foreceRefresh = false) { }

	// RVA: 0x4B5ED28 Offset: 0x4B5ED28 VA: 0x4B5ED28
	private List<uint> GetAllNeedNotifyDownloadFinishedTagIDList() { }

	// RVA: 0x4B5F190 Offset: 0x4B5F190 VA: 0x4B5F190
	public ResourceID GetTagActivityResouceIcon(uint tagId, out uint rewardNum) { }

	// RVA: 0x4B5F388 Offset: 0x4B5F388 VA: 0x4B5F388
	public ClientActivityDesc GetTagActivityDescInfo(uint tagId) { }

	// RVA: 0x4B5F480 Offset: 0x4B5F480 VA: 0x4B5F480
	public EActivity.State GetActivityStateByTagId(uint tagId, out bool have_activity_info) { }

	// RVA: 0x4B5F5D4 Offset: 0x4B5F5D4 VA: 0x4B5F5D4
	public void AwardByTagId(uint tagId) { }

	// RVA: 0x4B49204 Offset: 0x4B49204 VA: 0x4B49204
	private float GetTargetUnzipSpeed(bool is_speed_up) { }

	// RVA: 0x4B5F70C Offset: 0x4B5F70C VA: 0x4B5F70C
	public void StartSpeedUp() { }

	// RVA: 0x4B5F8D4 Offset: 0x4B5F8D4 VA: 0x4B5F8D4
	public void BackToNormalSpeed() { }

	// RVA: 0x4B5F9C8 Offset: 0x4B5F9C8 VA: 0x4B5F9C8
	public bool IsTipsStateReady() { }

	// RVA: 0x4B5FA70 Offset: 0x4B5FA70 VA: 0x4B5FA70
	public void SetLocalClothReadyState(bool is_ready, List<uint> need_download_list) { }

	// RVA: 0x4B5FC64 Offset: 0x4B5FC64 VA: 0x4B5FC64
	public void SetLocalPetSkinReadyState(bool is_ready) { }

	// RVA: 0x4B5FE18 Offset: 0x4B5FE18 VA: 0x4B5FE18
	public void DownloadFilesQuickly(List<ResourceID> reslist) { }

	// RVA: 0x4B5FED0 Offset: 0x4B5FED0 VA: 0x4B5FED0
	public EDownloadContextState GetDownloadContextStateByType(ResDownloadType type) { }

	// RVA: 0x4B5FF98 Offset: 0x4B5FF98 VA: 0x4B5FF98
	public bool IsMapDownloading(List<ResourceID> mapRes) { }

	// RVA: 0x4B60264 Offset: 0x4B60264 VA: 0x4B60264
	public bool IsUGCMapDownloading(UGCSimpleDownloadTask resDownloadTask) { }

	// RVA: 0x4B4B75C Offset: 0x4B4B75C VA: 0x4B4B75C
	public TagDownloadInfo GetDownloadInfoByTag(uint tagId) { }

	// RVA: 0x4B60560 Offset: 0x4B60560 VA: 0x4B60560
	public uint GetOptionalLobbyResTag(UIModelOptionalDownload.EOptionalLobbyResType abType, uint abId) { }

	// RVA: 0x4B605E4 Offset: 0x4B605E4 VA: 0x4B605E4
	public bool GetAbIdFromTag(out uint abId, uint tag, UIModelOptionalDownload.EOptionalLobbyResType abType, ResDownloadType resType = 17) { }

	// RVA: 0x4B606E8 Offset: 0x4B606E8 VA: 0x4B606E8
	public bool IsLobbySocialAreaDeleteProtectedTag(uint tagId) { }

	[IDTag(1)]
	// RVA: 0x4B60814 Offset: 0x4B60814 VA: 0x4B60814
	public List<ResVersionInfo.FileInfo> GetOptionalLobbyResFileInfo(UIModelOptionalDownload.EOptionalLobbyResType abType, uint abId) { }

	[IDTag(0)]
	// RVA: 0x4B60950 Offset: 0x4B60950 VA: 0x4B60950
	public List<ResVersionInfo.FileInfo> GetOptionalLobbyResFileInfo(uint abId) { }

	// RVA: 0x4B60A30 Offset: 0x4B60A30 VA: 0x4B60A30
	public bool IsOptionalLobbyResDownloaded(UIModelOptionalDownload.EOptionalLobbyResType abType, uint abId, bool isShowPop = true) { }

	// RVA: 0x4B60E88 Offset: 0x4B60E88 VA: 0x4B60E88
	public bool IsForceAllFileDownloadRes(List<ResourceID> needDownloadRes, ref ResDownloadType resType) { }

	// RVA: 0x4B61544 Offset: 0x4B61544 VA: 0x4B61544
	public void LogMultiRegionMapNotReady(uint mapConfigID, EBundleNotReadyBlockScene scene, string roomScope) { }

	// RVA: 0x4B637C8 Offset: 0x4B637C8 VA: 0x4B637C8
	public static void LogMultiRegionLauncherNotReady(MutliRegionResDownloadContext context) { }

	// RVA: 0x4B64264 Offset: 0x4B64264 VA: 0x4B64264
	private static string GetBundleNotReadyKey(EventLogger.EventTypeBundleNotReadyBlock.MissingBundleInfo info) { }

	// RVA: 0x4B629A8 Offset: 0x4B629A8 VA: 0x4B629A8
	private static void AddBundleNotReadyFiles(List<ResVersionInfo.FileInfo> target, IEnumerable<ResVersionInfo.FileInfo> source) { }

	// RVA: 0x4B62DEC Offset: 0x4B62DEC VA: 0x4B62DEC
	private static EventLogger.EventTypeBundleNotReadyBlock.MissingBundleInfo CreateBundleNotReadyInfo(uint tagID, string packageName, List<ResVersionInfo.FileInfo> files, List<uint> knownTypes, EDownloadContextState tagState) { }

	// RVA: 0x4B64330 Offset: 0x4B64330 VA: 0x4B64330
	public void OptionalMapDownload(uint mapconfigId, EBundleNotReadyBlockScene blockScene = 1) { }

	// RVA: 0x4B64AEC Offset: 0x4B64AEC VA: 0x4B64AEC
	public void StartDownloadMapRelativeRes(uint mapConfigID, bool needShowPopUpWnd = false, EoptionalTagDownloadTypeEntry formEntry = 0) { }

	// RVA: 0x4B650E4 Offset: 0x4B650E4 VA: 0x4B650E4
	public List<ResVersionInfo.FileInfo> GetTagDownloadInfoFilesByMapconfigId(uint mapConfigID) { }

	// RVA: 0x4B65B70 Offset: 0x4B65B70 VA: 0x4B65B70
	public List<ResVersionInfo.FileInfo> GetMainTagFileInfosByMapconfigId(uint mapConfigID) { }

	// RVA: 0x4B66408 Offset: 0x4B66408 VA: 0x4B66408
	public List<ResVersionInfo.FileInfo> GetDLCTagFileInfosByMapconfigId(uint mapConfigID) { }

	// RVA: 0x4B66790 Offset: 0x4B66790 VA: 0x4B66790
	public List<ResVersionInfo.FileInfo> GetAllFileInfoByOptionalResdefID(uint optionalReDefID) { }

	// RVA: 0x4B66A20 Offset: 0x4B66A20 VA: 0x4B66A20
	public List<ResVersionInfo.FileInfo> GetAllFileDownloadResFileInfo(ResDownloadType resType) { }

	// RVA: 0x4B66CC4 Offset: 0x4B66CC4 VA: 0x4B66CC4
	public List<ResVersionInfo.FileInfo> GetMapAllFileInfoByMapConfigId(uint mapConfigId, ResDownloadType type = 0) { }

	// RVA: 0x4B66B60 Offset: 0x4B66B60 VA: 0x4B66B60
	public List<ResVersionInfo.FileInfo> GetAllFileDownloadResTagFileInfo(ResDownloadType resType) { }

	// RVA: 0x4B67430 Offset: 0x4B67430 VA: 0x4B67430
	public float GetAllFileDownloadResSize(ResDownloadType resType) { }

	// RVA: 0x4B67524 Offset: 0x4B67524 VA: 0x4B67524
	public bool IsAllTagFileDownloaded(ResDownloadType resType, bool isShowPop = true, EoptionalTagDownloadTypeEntry downloadEntry = 0) { }

	// RVA: 0x4B67874 Offset: 0x4B67874 VA: 0x4B67874
	public bool IsAllFileDownloaded(ResDownloadType resType, bool isShowPop = true, EoptionalTagDownloadTypeEntry entry = 0) { }

	// RVA: 0x4B49C70 Offset: 0x4B49C70 VA: 0x4B49C70
	private void SendOptionalDownloadInfoLog() { }

	// RVA: 0x4B67CC4 Offset: 0x4B67CC4 VA: 0x4B67CC4
	private bool AddToPendingDownloadByTask(uint taskId, bool isAddFirst = false) { }

	// RVA: 0x4B683F4 Offset: 0x4B683F4 VA: 0x4B683F4
	private void AddToTaskDownloadInfoItemMap(uint taskId, TaskDownloadInfo taskDownloadInfo) { }

	// RVA: 0x4B6808C Offset: 0x4B6808C VA: 0x4B6808C
	protected bool PendingTaskListContainsTask(uint taskId) { }

	// RVA: 0x4B684E0 Offset: 0x4B684E0 VA: 0x4B684E0
	public TaskDownloadInfo GetDownloadInfoByTask(uint taskId) { }

	// RVA: 0x4B68244 Offset: 0x4B68244 VA: 0x4B68244
	private string FormatTaskQueueDesc(uint taskId) { }

	// RVA: 0x4B6859C Offset: 0x4B6859C VA: 0x4B6859C
	private void RemoveFromPendingTasks(uint taskId, bool cleanupMultiTagTask = false) { }

	// RVA: 0x4B68740 Offset: 0x4B68740 VA: 0x4B68740
	private void RemoveFromPendingTasksByTag(uint tag) { }

	// RVA: 0x4B68808 Offset: 0x4B68808 VA: 0x4B68808
	public uint GetDownloadingTaskId() { }

	// RVA: 0x4B688C4 Offset: 0x4B688C4 VA: 0x4B688C4
	public void UpdateProcessTaskPendingList(bool is_BackGroundDownload = false) { }

	// RVA: 0x4B694C8 Offset: 0x4B694C8 VA: 0x4B694C8
	public void ProduceOwnedDynamicTaskDownloadInfo(bool forceNeedAll = false) { }

	// RVA: 0x4B6CDA0 Offset: 0x4B6CDA0 VA: 0x4B6CDA0
	private uint ProduceTaskDownloadInfoByTag(uint tag, List<ResVersionInfo.FileInfo> fileInfo_List, List<uint> resDownloadTypeList) { }

	// RVA: 0x4B6DC20 Offset: 0x4B6DC20 VA: 0x4B6DC20
	private uint ProduceTaskDownloadInfoByMultiFiles(List<ResVersionInfo.FileInfo> fileInfo_List) { }

	// RVA: 0x4B6DF1C Offset: 0x4B6DF1C VA: 0x4B6DF1C
	private uint FindPendingMultiTagTaskWithSamePack(List<ResVersionInfo.FileInfo> fileInfoList) { }

	// RVA: 0x4B6E0F4 Offset: 0x4B6E0F4 VA: 0x4B6E0F4
	private bool IsSameFileInfoList(List<ResVersionInfo.FileInfo> left, List<ResVersionInfo.FileInfo> right) { }

	// RVA: 0x4B6A46C Offset: 0x4B6A46C VA: 0x4B6A46C
	public ResErrorCode OnTaskSingleFileDownloadFinished(TaskDownloadInfo taskDownloadInfo, bool is_background = false) { }

	// RVA: 0x4B6A9F0 Offset: 0x4B6A9F0 VA: 0x4B6A9F0
	private void CleanupCompletedMultiTagTask(TaskDownloadInfo downloadInfo) { }

	// RVA: 0x4B6E48C Offset: 0x4B6E48C VA: 0x4B6E48C
	private ResErrorCode GetResErrorCodeByTask(uint taskId) { }

	// RVA: 0x4B6E708 Offset: 0x4B6E708 VA: 0x4B6E708
	private void DownloadEngineRunningTaskContextCallBack(ResUpdateDownloadContext runningContext, ResErrorCode error, bool is_BackgroundDownload) { }

	// RVA: 0x4B55B14 Offset: 0x4B55B14 VA: 0x4B55B14
	private void StartDownloadMutileFileByTask(List<string> ab_path, bool downloadAllResOfGameMode = true, bool ismanualDownload = false) { }

	// RVA: 0x4B6ECB0 Offset: 0x4B6ECB0 VA: 0x4B6ECB0
	public bool IsAllShowTagInTaskPending(List<uint> tagList) { }

	// RVA: 0x4B6EEB0 Offset: 0x4B6EEB0 VA: 0x4B6EEB0
	public void PauseAllTasks() { }

	// RVA: 0x4B56C1C Offset: 0x4B56C1C VA: 0x4B56C1C
	private bool AddToPendingDownloadByTag(uint tag, bool isAddFirst = false) { }

	// RVA: 0x4B6F200 Offset: 0x4B6F200 VA: 0x4B6F200
	private void RemoveFromPendingTag(uint tag) { }

	// RVA: 0x4B5B6D0 Offset: 0x4B5B6D0 VA: 0x4B5B6D0
	public EDownloadContextState IsPendingOrDownloadingByTag(uint tag) { }

	// RVA: 0x4B6F2CC Offset: 0x4B6F2CC VA: 0x4B6F2CC
	private bool TaskPackOverlapsTagPack(TaskDownloadInfo taskDownloadInfo, TagDownloadInfo tagDownloadInfo) { }

	// RVA: 0x4B6F4B8 Offset: 0x4B6F4B8 VA: 0x4B6F4B8
	private void PauseOverlappingMultiTagTasks(TagDownloadInfo tagDownloadInfo, bool notify = false) { }

	// RVA: 0x4B56928 Offset: 0x4B56928 VA: 0x4B56928
	protected bool PendingTagListContainsTag(uint tag) { }

	// RVA: 0x4B567E4 Offset: 0x4B567E4 VA: 0x4B567E4
	public uint GetDownloadingTagId() { }

	// RVA: 0x4B6F6EC Offset: 0x4B6F6EC VA: 0x4B6F6EC
	public void PendingDownloadClick(uint tag) { }

	// RVA: 0x4B5775C Offset: 0x4B5775C VA: 0x4B5775C
	public void UpdateProcessTagPendingList(bool is_BackGroundDownload = false) { }

	// RVA: 0x4B6FFFC Offset: 0x4B6FFFC VA: 0x4B6FFFC
	private void CheckTagNeedRestartDownload() { }

	// RVA: 0x4B702D4 Offset: 0x4B702D4 VA: 0x4B702D4
	private void ClearTagNeedPauseDownloadingFileInfos() { }

	// RVA: 0x4B5C2CC Offset: 0x4B5C2CC VA: 0x4B5C2CC
	private void DownloadEngineRunningContextCallBack(ResUpdateDownloadContext runningContext, ResErrorCode error, bool is_BackgroundDownload) { }

	// RVA: 0x4B6A094 Offset: 0x4B6A094 VA: 0x4B6A094
	private void SendEventLog_OptionalBundleDownload(uint bundleId, string packageName, List<uint> resDownloadTypeList, ResErrorCode lastErrorCode) { }

	// RVA: 0x4B69B7C Offset: 0x4B69B7C VA: 0x4B69B7C
	public ResErrorCode OnTagDownloadFinished(uint tag, bool is_background = false) { }

	// RVA: 0x4B6F9D4 Offset: 0x4B6F9D4 VA: 0x4B6F9D4
	public ResErrorCode OnTagSingleFileDownloadFinished(TagDownloadInfo tagDownloadInfo, bool is_background = false) { }

	// RVA: 0x4B704D0 Offset: 0x4B704D0 VA: 0x4B704D0
	private ResErrorCode GetResErrorCodeByTag(uint tag) { }

	// RVA: 0x4B7074C Offset: 0x4B7074C VA: 0x4B7074C
	private void InitTagDownloadInfoMap() { }

	// RVA: 0x4B7080C Offset: 0x4B7080C VA: 0x4B7080C
	private void ProduceDynamicDownloadInfo(bool forceRefresh = false) { }

	// RVA: 0x4B751E0 Offset: 0x4B751E0 VA: 0x4B751E0
	public void RecordDownloadInfoDownloadedSizeForDeleted() { }

	// RVA: 0x4B6D918 Offset: 0x4B6D918 VA: 0x4B6D918
	private List<ResVersionInfo.FileInfo> GetEffectiveAbPath(List<ResVersionInfo.FileInfo> fileinfo_list) { }

	// RVA: 0x4B74D1C Offset: 0x4B74D1C VA: 0x4B74D1C
	public void InitTagDownloadInfoShowState() { }

	// RVA: 0x4B4AF50 Offset: 0x4B4AF50 VA: 0x4B4AF50
	private bool CheckOptionalShowStateIsOpenForWhiteList(uint tagID) { }

	// RVA: 0x4B75428 Offset: 0x4B75428 VA: 0x4B75428
	private void AddTypeTagPair(uint TypeId, uint TagId) { }

	// RVA: 0x4B75620 Offset: 0x4B75620 VA: 0x4B75620
	public void InitTabDownloadInfo(bool login = false) { }

	// RVA: 0x4B504F0 Offset: 0x4B504F0 VA: 0x4B504F0
	public void ProduceOwnedDynamicDownloadInfo(bool forceNeedAll = false) { }

	// RVA: 0x4B763F8 Offset: 0x4B763F8 VA: 0x4B763F8
	private void ProduceTagDownloadInfo(uint tag, List<ResVersionInfo.FileInfo> fileInfo_List, List<uint> resDownloadTypeList) { }

	// RVA: 0x4B610F8 Offset: 0x4B610F8 VA: 0x4B610F8
	public bool GetResourceAbNames(List<ResourceID> resources, ref HashSet<string> abNameList) { }

	[IDTag(0)]
	// RVA: 0x4B716B4 Offset: 0x4B716B4 VA: 0x4B716B4
	private List<ResVersionInfo.FileInfo> InitFileInfoInContext(List<string> abPath_List, ResDownloadType type, uint tag, bool isRecommend = false) { }

	[IDTag(1)]
	// RVA: 0x4B71A8C Offset: 0x4B71A8C VA: 0x4B71A8C
	private List<ResVersionInfo.FileInfo> InitFileInfoInContext(List<ResourceID> resId_List, ResDownloadType type, uint tag, bool isRecommend = false) { }

	// RVA: 0x4B6C1E0 Offset: 0x4B6C1E0 VA: 0x4B6C1E0
	private void ClearTagTableByTag(uint tag) { }

	// RVA: 0x4B6C3F0 Offset: 0x4B6C3F0 VA: 0x4B6C3F0
	private List<ResVersionInfo.FileInfo> InitMutilFileInfoList(List<string> ab_patchList, uint tag, ref List<uint> resDownloadTypeList, bool onlyShowUnLoad = false) { }

	// RVA: 0x4B5374C Offset: 0x4B5374C VA: 0x4B5374C
	public void StartDownloadByTag(uint tag, bool manualDownload = false, bool ChangeDownloadStateMode = false, EoptionalTagDownloadTypeEntry entryType = 0) { }

	// RVA: 0x4B76870 Offset: 0x4B76870 VA: 0x4B76870
	private void NotifyStartDownload(uint tag) { }

	// RVA: 0x4B6F824 Offset: 0x4B6F824 VA: 0x4B6F824
	private void StartDownloadByTagForPendingProcess(uint tag, bool isBackgroundThread = false) { }

	// RVA: 0x4B69228 Offset: 0x4B69228 VA: 0x4B69228
	private void StartDownloadByTaskForPendingProcess(uint taskId, bool isBackgroundThread = false) { }

	// RVA: 0x4B76BAC Offset: 0x4B76BAC VA: 0x4B76BAC
	public void StartDownloadByType(uint type) { }

	// RVA: 0x4B76C88 Offset: 0x4B76C88 VA: 0x4B76C88
	private void StartDownloadBatch(List<uint> tagList, bool addFirst = false) { }

	// RVA: 0x4B57EF0 Offset: 0x4B57EF0 VA: 0x4B57EF0
	public void PauseDownloadByTagForTagPendingUpdateProcess(uint tag) { }

	// RVA: 0x4B6914C Offset: 0x4B6914C VA: 0x4B6914C
	public void PauseDownloadByTaskForTaskPendingUpdateProcess(uint taskId) { }

	// RVA: 0x4B7703C Offset: 0x4B7703C VA: 0x4B7703C
	private void PauseDownloadByTag(uint tag, bool notify = true) { }

	// RVA: 0x4B6F088 Offset: 0x4B6F088 VA: 0x4B6F088
	private void PauseDownloadByTask(uint taskId, bool notify = true, bool cleanupMultiTag = true) { }

	// RVA: 0x4B576E8 Offset: 0x4B576E8 VA: 0x4B576E8
	public void ManaualPauseDownloadByTag(uint tag) { }

	// RVA: 0x4B77218 Offset: 0x4B77218 VA: 0x4B77218
	public void BeginForceTutorialDownload(uint tutorialTag) { }

	// RVA: 0x4B777D4 Offset: 0x4B777D4 VA: 0x4B777D4
	public void PauseDownloadByType(uint type) { }

	// RVA: 0x4B779EC Offset: 0x4B779EC VA: 0x4B779EC
	public void PendingDownloadByType(uint type) { }

	// RVA: 0x4B5BF10 Offset: 0x4B5BF10 VA: 0x4B5BF10
	public void RefreshTag(uint tag) { }

	// RVA: 0x4B77BC8 Offset: 0x4B77BC8 VA: 0x4B77BC8
	public float GetAllDownloadedSizeMB_2() { }

	// RVA: 0x4B78018 Offset: 0x4B78018 VA: 0x4B78018
	public float GetAllDownloadedSizeMB() { }

	// RVA: 0x4B780DC Offset: 0x4B780DC VA: 0x4B780DC
	public float GetAllDownloadedSizeMB_OLD() { }

	// RVA: 0x4B78194 Offset: 0x4B78194 VA: 0x4B78194
	public float GetDownloadedSizeWithoutRepeatByTagList(List<uint> tagList) { }

	// RVA: 0x4B78614 Offset: 0x4B78614 VA: 0x4B78614
	public float GetTagAllDownloadedSizeMBByTagList(List<uint> tagList, EDownloadCentreDownloadState state = 0) { }

	// RVA: 0x4B78840 Offset: 0x4B78840 VA: 0x4B78840
	public void DeleteFileByTagList(List<uint> tagList) { }

	// RVA: 0x4B4F41C Offset: 0x4B4F41C VA: 0x4B4F41C
	public void DeleteFileByTag(uint tag, bool deleteRecommend = false) { }

	// RVA: 0x4B52D54 Offset: 0x4B52D54 VA: 0x4B52D54
	private List<uint> GetDownloadSortedTagList(List<uint> need_sort_list) { }

	// RVA: 0x4B789D8 Offset: 0x4B789D8 VA: 0x4B789D8
	public int AutoDownloadSort(TagDownloadInfo x, TagDownloadInfo y) { }

	// RVA: 0x4B78ADC Offset: 0x4B78ADC VA: 0x4B78ADC
	public DownloadInfoGroup GetTabDownloadInfoByTypeId(uint type) { }

	// RVA: 0x4B78BA0 Offset: 0x4B78BA0 VA: 0x4B78BA0
	public void DownloadAllTagDownloadInfo(bool downloadAll = false) { }

	// RVA: 0x4B78E18 Offset: 0x4B78E18 VA: 0x4B78E18
	private void RefreshTagPauseAutoDownloadStateForBatchStop(uint tag) { }

	// RVA: 0x4B52988 Offset: 0x4B52988 VA: 0x4B52988
	private void PausePendingTagDownloadInfoOnEnterLowSpecSocialArea() { }

	// RVA: 0x4B78EF0 Offset: 0x4B78EF0 VA: 0x4B78EF0
	private void PausePendingTaskDownloadInfoOnEnterLowSpecSocialArea() { }

	// RVA: 0x4B586BC Offset: 0x4B586BC VA: 0x4B586BC
	public void PauseAllTagDownloadInfo(bool showTips = false) { }

	// RVA: 0x4B79268 Offset: 0x4B79268 VA: 0x4B79268
	public bool isDownloadCentreAllShowDownloadedByPageState(bool isOtherPage = false) { }

	// RVA: 0x4B79588 Offset: 0x4B79588 VA: 0x4B79588
	public bool isDownloadCentreAllShowInPendingByPageState(bool isOtherPage = false) { }

	// RVA: 0x4B79938 Offset: 0x4B79938 VA: 0x4B79938
	public bool NothingInDownload() { }

	// RVA: 0x4B79A48 Offset: 0x4B79A48 VA: 0x4B79A48
	public bool CheckTagIsNormalPage(uint tagId) { }

	// RVA: 0x4B75DF0 Offset: 0x4B75DF0 VA: 0x4B75DF0
	private void InitShowTagList() { }

	// RVA: 0x4B79328 Offset: 0x4B79328 VA: 0x4B79328
	public List<uint> GetAllShowTagList(bool otherPage = false) { }

	// RVA: 0x4B79B08 Offset: 0x4B79B08 VA: 0x4B79B08
	public List<uint> GetAllOtherPageShowTag() { }

	// RVA: 0x4B79B60 Offset: 0x4B79B60 VA: 0x4B79B60
	public bool CheckTagDownloadInfoHaveReward(List<uint> needCheckTagId) { }

	// RVA: 0x4B7971C Offset: 0x4B7971C VA: 0x4B7971C
	public bool IsAllShowTagInTagPending(List<uint> tagList) { }

	// RVA: 0x4B7939C Offset: 0x4B7939C VA: 0x4B7939C
	public bool IsAllShowTagDownloadFinished(List<uint> tagList) { }

	// RVA: 0x4B79D24 Offset: 0x4B79D24 VA: 0x4B79D24
	public List<uint> GetDownloadOptionalRedefIdListByType(uint type) { }

	// RVA: 0x4B79DE0 Offset: 0x4B79DE0 VA: 0x4B79DE0
	public List<uint> GetTabDownloadInfoIds() { }

	// RVA: 0x4B78D58 Offset: 0x4B78D58 VA: 0x4B78D58
	public bool CheckCanDownloadAll(bool isOtherPage = false) { }

	// RVA: 0x4B7A114 Offset: 0x4B7A114 VA: 0x4B7A114
	public bool GetTotalDownloadBtnShowStateByTagList(List<uint> needCheckTagList) { }

	// RVA: 0x4B628F8 Offset: 0x4B628F8 VA: 0x4B628F8
	public bool IsTargetOptionalRedefInfoIsDownloaded(uint optionalRedefId) { }

	// RVA: 0x4B59D0C Offset: 0x4B59D0C VA: 0x4B59D0C
	public static float GetFreeStorageWithMB() { }

	// RVA: 0x4B76674 Offset: 0x4B76674 VA: 0x4B76674
	private void AddTagResDownloadType(uint tag, ResDownloadType type) { }

	// RVA: 0x4B6D71C Offset: 0x4B6D71C VA: 0x4B6D71C
	public void AddTaskResDownloadType(uint taskId, ResDownloadType type) { }

	// RVA: 0x4B7A6A0 Offset: 0x4B7A6A0 VA: 0x4B7A6A0
	private void AddResDownloadTypeTagDetail(uint tag, ResDownloadType type) { }

	// RVA: 0x4B71628 Offset: 0x4B71628 VA: 0x4B71628
	private void InitTagResTypeMapDict(uint tag, ResDownloadType type) { }

	// RVA: 0x4B7A89C Offset: 0x4B7A89C VA: 0x4B7A89C
	public EDownloadContextState GetAbStateByFileName(string file_fullName) { }

	// RVA: 0x4B7AC68 Offset: 0x4B7AC68 VA: 0x4B7AC68
	public EDownloadShowState GetFileInfoListDownloadStateInGameRes(List<ResVersionInfo.FileInfo> fileInfoList) { }

	// RVA: 0x4B602FC Offset: 0x4B602FC VA: 0x4B602FC
	public EDownloadShowState GetFileInfoListDownloadState(List<ResVersionInfo.FileInfo> fileInfoList) { }

	// RVA: 0x4B7AEA8 Offset: 0x4B7AEA8 VA: 0x4B7AEA8
	public EDownloadShowState GetFileInfoListDownloadStateForTask(List<ResVersionInfo.FileInfo> fileInfoList) { }

	// RVA: 0x4B7B104 Offset: 0x4B7B104 VA: 0x4B7B104
	private bool IsFileInfoInPendingTaskQueue(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x4B7ABC0 Offset: 0x4B7ABC0 VA: 0x4B7ABC0
	private EDownloadContextState GetProvityDownloadstate(EDownloadContextState old_state, EDownloadContextState new_state) { }

	// RVA: 0x4B55670 Offset: 0x4B55670 VA: 0x4B55670
	public void DownloadResForInGame(List<string> fileNameList, Action downloadFinishedCallback) { }

	// RVA: 0x4B7A5D8 Offset: 0x4B7A5D8 VA: 0x4B7A5D8
	private bool HaveEnoughStorage(long require_size) { }

	// RVA: 0x4B7B344 Offset: 0x4B7B344 VA: 0x4B7B344
	private void RefreshOwnedProcessedVaultRes(List<ResourceID> add_res) { }

	// RVA: 0x4B6D6C4 Offset: 0x4B6D6C4 VA: 0x4B6D6C4
	public List<ResourceID> GetPlayerOwnedVaultResList() { }

	// RVA: 0x4B6D284 Offset: 0x4B6D284 VA: 0x4B6D284
	public void RefreshOwnedNewVaultResList() { }

	// RVA: 0x4B7B5A8 Offset: 0x4B7B5A8 VA: 0x4B7B5A8
	public void OwnedNewValutWeaponOptionalRes(List<ResourceID> optional_weapon_res) { }

	// RVA: 0x4B7B8B0 Offset: 0x4B7B8B0 VA: 0x4B7B8B0
	public static bool IsValidBundleItem(CSSharedItemData itemData) { }

	// RVA: 0x4B7B908 Offset: 0x4B7B908 VA: 0x4B7B908
	public List<ResourceID> ItemOptionalResReallyNeedDownload(CSSharedItemData itemData) { }

	// RVA: 0x4B7B7FC Offset: 0x4B7B7FC VA: 0x4B7B7FC
	public void ItemOptionalRes(CSSharedItemData itemData, List<ResourceID> optionalRes) { }

	// RVA: 0x4B71E64 Offset: 0x4B71E64 VA: 0x4B71E64
	public static void ItemOptionalResStatic(CSSharedItemData itemData, List<ResourceID> optionalRes, bool needAllClothesRes = false) { }

	// RVA: 0x4B7BC64 Offset: 0x4B7BC64 VA: 0x4B7BC64
	private static void AddBackPackMaterialRefRes(List<ResourceID> back_pack_res, uint item_id) { }

	[IDTag(1)]
	// RVA: 0x4B7BF20 Offset: 0x4B7BF20 VA: 0x4B7BF20
	private static void AddRecipeAbResIds(List<ResourceID> dst, int[] recipes) { }

	[IDTag(0)]
	// RVA: 0x4B7C00C Offset: 0x4B7C00C VA: 0x4B7C00C
	private static void AddRecipeAbResIds(List<ResourceID> dst, int recipe) { }

	// RVA: 0x4B7BBC0 Offset: 0x4B7BBC0 VA: 0x4B7BBC0
	public bool NeedDownloadRes(ResourceID resId) { }

	// RVA: 0x4B5DD7C Offset: 0x4B5DD7C VA: 0x4B5DD7C
	public HashSet<string> AbNamesOfResourceIds(List<ResourceID> resIds) { }

	// RVA: 0x4B7C0D8 Offset: 0x4B7C0D8 VA: 0x4B7C0D8
	public void RecordEquippedAndOwnedLogInfo() { }

	// RVA: 0x4B7C2E8 Offset: 0x4B7C2E8 VA: 0x4B7C2E8
	public void UpdatePGCTagDownloadInfo(UIModelMapOpeningInfo.PGCMapInfo pgcMapInfo) { }

	// RVA: 0x4B6AB30 Offset: 0x4B6AB30 VA: 0x4B6AB30
	public List<ResourceID> GetCurrentAvatarResourceId() { }

	// RVA: 0x4B6AC70 Offset: 0x4B6AC70 VA: 0x4B6AC70
	public List<ResourceID> GetEquipedClothesResourceID(bool needAll = false) { }

	// RVA: 0x4B6BAF0 Offset: 0x4B6BAF0 VA: 0x4B6BAF0
	public List<ResourceID> GetEquipedWeaponSkinResource() { }

	// RVA: 0x4B6B964 Offset: 0x4B6B964 VA: 0x4B6B964
	public List<ResourceID> GetShowInLobbyWeaponSkin() { }

	// RVA: 0x4B6AEF8 Offset: 0x4B6AEF8 VA: 0x4B6AEF8
	public List<ResourceID> GetAvatarEquipedCollection() { }

	// RVA: 0x4B7CA48 Offset: 0x4B7CA48 VA: 0x4B7CA48
	private void SetAvatarEquipedSkinInfo(List<uint> equipedItems, uint singleSkinID, uint subType) { }

	// RVA: 0x4B7CC5C Offset: 0x4B7CC5C VA: 0x4B7CC5C
	private void SetAvatarEquipedSlotInfo(List<uint> equipedItems, uint singleSkinID, uint subType) { }

	// RVA: 0x4B7CE64 Offset: 0x4B7CE64 VA: 0x4B7CE64
	public List<ResourceID> GetHDLobbyWeaponRackResource() { }

	// RVA: 0x4B7D0C0 Offset: 0x4B7D0C0 VA: 0x4B7D0C0
	public List<ResourceID> GetHDLobbyOtherShowResouce() { }

	// RVA: 0x4B4B308 Offset: 0x4B4B308 VA: 0x4B4B308
	public void WriteUseAbPathFileInfoLocal() { }

	// RVA: 0x4B7D3C0 Offset: 0x4B7D3C0 VA: 0x4B7D3C0
	private void RefreshLocalAbRecordInfo(string abPath) { }

	// RVA: 0x4B7D988 Offset: 0x4B7D988 VA: 0x4B7D988
	private void LoadLocalRecordAbPathInfo() { }

	// RVA: 0x4B7DC98 Offset: 0x4B7DC98 VA: 0x4B7DC98
	private List<UIModelOptionalDownload.RecordABPath> ParseRecordFile(string content) { }

	// RVA: 0x4B7D814 Offset: 0x4B7D814 VA: 0x4B7D814
	private string GetOptionalAbRecordPath() { }

	// RVA: 0x4B7D2E0 Offset: 0x4B7D2E0 VA: 0x4B7D2E0
	private bool CheckTypeNeedClearOverTimeUnUse(ResDownloadType resType) { }

	// RVA: 0x4B493F8 Offset: 0x4B493F8 VA: 0x4B493F8
	public void InitNeedAutoClearOptionalTypeOverTime(string setting) { }

	// RVA: 0x4B497C4 Offset: 0x4B497C4 VA: 0x4B497C4
	public void InitNeedAutoClearOptionalTypeUnOwn(string setting) { }

	// RVA: 0x4B7E114 Offset: 0x4B7E114 VA: 0x4B7E114
	public bool get_UseHDAnim() { }

	// RVA: 0x4B7E4A8 Offset: 0x4B7E4A8 VA: 0x4B7E4A8
	public bool get_UseHDEffect() { }

	// RVA: 0x4B75388 Offset: 0x4B75388 VA: 0x4B75388
	public uint GetOptionalHDResTag(UIModelOptionalDownload.EHDResType resType) { }

	// RVA: 0x4B7E1B4 Offset: 0x4B7E1B4 VA: 0x4B7E1B4
	private void RefreshHDAnimFlag() { }

	// RVA: 0x4B7E548 Offset: 0x4B7E548 VA: 0x4B7E548
	private void RefreshHDEffectFlag() { }

	// RVA: 0x4B7E740 Offset: 0x4B7E740 VA: 0x4B7E740
	public void ResetHDAnimFlag() { }

	// RVA: 0x4B7E808 Offset: 0x4B7E808 VA: 0x4B7E808
	public void ResetHDEffectFlag() { }

	// RVA: 0x4B7E8D0 Offset: 0x4B7E8D0 VA: 0x4B7E8D0
	public void ResetHDResFlag() { }

	// RVA: 0x4B7E938 Offset: 0x4B7E938 VA: 0x4B7E938
	public void ProcessMapVersion(GetMapVersionDescNtf mapVersionInfo) { }

	// RVA: 0x4B7EE80 Offset: 0x4B7EE80 VA: 0x4B7EE80
	public void .ctor() { }

	// RVA: 0x4B7F87C Offset: 0x4B7F87C VA: 0x4B7F87C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4B7F8D4 Offset: 0x4B7F8D4 VA: 0x4B7F8D4
	private void <CheckOptionalVersionInLauncher>b__115_0(ResErrorCode error) { }

	[CompilerGenerated]
	// RVA: 0x4B7FBAC Offset: 0x4B7FBAC VA: 0x4B7FBAC
	private void <RepairTargetContextFileinfo>b__117_0(ResErrorCode errorCode) { }

	[CompilerGenerated]
	// RVA: 0x4B7FCE4 Offset: 0x4B7FCE4 VA: 0x4B7FCE4
	private void <CheckOptionalVersion>b__119_0(ResErrorCode error) { }

	[CompilerGenerated]
	// RVA: 0x4B7FEB4 Offset: 0x4B7FEB4 VA: 0x4B7FEB4
	private void <onVersionChecked>b__122_0() { }

	[CompilerGenerated]
	// RVA: 0x4B7FFA8 Offset: 0x4B7FFA8 VA: 0x4B7FFA8
	private void <OnEnterLobby>b__124_0() { }

	[CompilerGenerated]
	// RVA: 0x4B8009C Offset: 0x4B8009C VA: 0x4B8009C
	private void <PrepareForBackGroundDownload>b__129_0(ResUpdateDownloadContext context, ResErrorCode errorCode, bool isBackground) { }

	[CompilerGenerated]
	// RVA: 0x4B800A0 Offset: 0x4B800A0 VA: 0x4B800A0
	private void <PrepareForBackGroundDownload>b__129_1(ResDownloadType type, ResErrorCode errorCode) { }

	[CompilerGenerated]
	// RVA: 0x4B800E0 Offset: 0x4B800E0 VA: 0x4B800E0
	private void <CheckAndAutoDownload>b__137_0() { }

	[CompilerGenerated]
	// RVA: 0x4B801D8 Offset: 0x4B801D8 VA: 0x4B801D8
	private void <CheckAndAutoDownload>b__137_2() { }

	[CompilerGenerated]
	// RVA: 0x4B802D0 Offset: 0x4B802D0 VA: 0x4B802D0
	private void <CheckAndAutoDownload>b__137_1() { }

	[CompilerGenerated]
	// RVA: 0x4B803C4 Offset: 0x4B803C4 VA: 0x4B803C4
	private void <StartSpeedUp>b__194_0() { }

	[CompilerGenerated]
	// RVA: 0x4B803D0 Offset: 0x4B803D0 VA: 0x4B803D0
	private bool <LogMultiRegionMapNotReady>b__211_2(EventLogger.EventTypeBundleNotReadyBlock.MissingBundleInfo info) { }

	// RVA: 0x4B80488 Offset: 0x4B80488 VA: 0x4B80488
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x4B80490 Offset: 0x4B80490 VA: 0x4B80490
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4B80498 Offset: 0x4B80498 VA: 0x4B80498
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4B804A0 Offset: 0x4B804A0 VA: 0x4B804A0
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4B804A8 Offset: 0x4B804A8 VA: 0x4B804A8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EOptionalLobbyResType // TypeDefIndex: 26695
{

	// Fields
	public int value__; // 0x0
	public const UIModelOptionalDownload.EOptionalLobbyResType None = 0;
	public const UIModelOptionalDownload.EOptionalLobbyResType BigEvent = 1;
	public const UIModelOptionalDownload.EOptionalLobbyResType VirtualBrand = 2;
	public const UIModelOptionalDownload.EOptionalLobbyResType FullHD = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RecordABPath // TypeDefIndex: 26696
{

	// Fields
	public string AbName; // 0x10
	public DateTime useTime; // 0x18

	// Methods

	// RVA: 0x4B867EC Offset: 0x4B867EC VA: 0x4B867EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TempWriteUseAbPath // TypeDefIndex: 26697
{

	// Fields
	public List<UIModelOptionalDownload.RecordABPath> TempRecordAbPath; // 0x10
	public string WriteLocalPath; // 0x18

	// Methods

	// RVA: 0x4B867F4 Offset: 0x4B867F4 VA: 0x4B867F4
	public void .ctor(List<UIModelOptionalDownload.RecordABPath> originalData, string path) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHDResType // TypeDefIndex: 26698
{

	// Fields
	public int value__; // 0x0
	public const UIModelOptionalDownload.EHDResType NONE = 0;
	public const UIModelOptionalDownload.EHDResType ANIMATION = 1;
	public const UIModelOptionalDownload.EHDResType LOBBY = 2;
	public const UIModelOptionalDownload.EHDResType EFFECT = 4;
	public const UIModelOptionalDownload.EHDResType FFO_ANIMATION = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26699
{

	// Fields
	public static readonly UIModelOptionalDownload.<>c <>9; // 0x0
	public static Action <>9__129_2; // 0x8
	public static Action <>9__165_1; // 0x10
	public static Func<List<ResVersionInfo.FileInfo>, IEnumerable<ResVersionInfo.FileInfo>> <>9__211_0; // 0x18
	public static Func<ResVersionInfo.FileInfo, string> <>9__211_1; // 0x20
	public static Func<KeyValuePair<uint, List<ResVersionInfo.FileInfo>>, bool> <>9__212_0; // 0x28
	public static Func<KeyValuePair<uint, List<ResVersionInfo.FileInfo>>, IEnumerable<ResVersionInfo.FileInfo>> <>9__212_1; // 0x30
	public static Func<ResVersionInfo.FileInfo, string> <>9__212_2; // 0x38
	public static Func<uint, bool> <>9__215_0; // 0x40
	public static WaitCallback <>9__379_0; // 0x48

	// Methods

	// RVA: 0x4B86AC0 Offset: 0x4B86AC0 VA: 0x4B86AC0
	private static void .cctor() { }

	// RVA: 0x4B86B24 Offset: 0x4B86B24 VA: 0x4B86B24
	public void .ctor() { }

	// RVA: 0x4B86B2C Offset: 0x4B86B2C VA: 0x4B86B2C
	internal void <PrepareForBackGroundDownload>b__129_2() { }

	// RVA: 0x4B86C20 Offset: 0x4B86C20 VA: 0x4B86C20
	internal void <OnDeletedFinished>b__165_1() { }

	// RVA: 0x4B86C94 Offset: 0x4B86C94 VA: 0x4B86C94
	internal IEnumerable<ResVersionInfo.FileInfo> <LogMultiRegionMapNotReady>b__211_0(List<ResVersionInfo.FileInfo> files) { }

	// RVA: 0x4B86C9C Offset: 0x4B86C9C VA: 0x4B86C9C
	internal string <LogMultiRegionMapNotReady>b__211_1(ResVersionInfo.FileInfo file) { }

	// RVA: 0x4B86CB4 Offset: 0x4B86CB4 VA: 0x4B86CB4
	internal bool <LogMultiRegionLauncherNotReady>b__212_0(KeyValuePair<uint, List<ResVersionInfo.FileInfo>> tag) { }

	// RVA: 0x4B86CF8 Offset: 0x4B86CF8 VA: 0x4B86CF8
	internal IEnumerable<ResVersionInfo.FileInfo> <LogMultiRegionLauncherNotReady>b__212_1(KeyValuePair<uint, List<ResVersionInfo.FileInfo>> tag) { }

	// RVA: 0x4B86D38 Offset: 0x4B86D38 VA: 0x4B86D38
	internal string <LogMultiRegionLauncherNotReady>b__212_2(ResVersionInfo.FileInfo file) { }

	// RVA: 0x4B86D50 Offset: 0x4B86D50 VA: 0x4B86D50
	internal bool <CreateBundleNotReadyInfo>b__215_0(uint type) { }

	// RVA: 0x4B86D5C Offset: 0x4B86D5C VA: 0x4B86D5C
	internal void <WriteUseAbPathFileInfoLocal>b__379_0(object Object) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 26700
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public Action checked_callback; // 0x18

	// Methods

	// RVA: 0x4B872BC Offset: 0x4B872BC VA: 0x4B872BC
	public void .ctor() { }

	// RVA: 0x4B872C4 Offset: 0x4B872C4 VA: 0x4B872C4
	internal void <CheckOptionalVersionWithCallback>b__0(ResErrorCode error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass156_0 // TypeDefIndex: 26701
{

	// Fields
	public Action<HttpErrorCode, object> onFinished; // 0x10

	// Methods

	// RVA: 0x4B87480 Offset: 0x4B87480 VA: 0x4B87480
	public void .ctor() { }

	// RVA: 0x4B87488 Offset: 0x4B87488 VA: 0x4B87488
	internal void <NotifyServieTag>b__0(HttpErrorCode error, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass157_0 // TypeDefIndex: 26702
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public ResDownloadType type; // 0x18
	public ResVersionInfo.FileInfo file_info; // 0x20

	// Methods

	// RVA: 0x4B874A4 Offset: 0x4B874A4 VA: 0x4B874A4
	public void .ctor() { }

	// RVA: 0x4B874AC Offset: 0x4B874AC VA: 0x4B874AC
	internal void <OnFileDownloadedNotify>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass158_0 // TypeDefIndex: 26703
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public ResErrorCode error; // 0x18
	public ResDownloadType type; // 0x1C
	public ResVersionInfo.FileInfo file_info; // 0x20
	public ResUpdateDownloadContext context; // 0x28

	// Methods

	// RVA: 0x4B878B0 Offset: 0x4B878B0 VA: 0x4B878B0
	public void .ctor() { }

	// RVA: 0x4B878B8 Offset: 0x4B878B8 VA: 0x4B878B8
	internal void <OnSingleFileDownloadedFinished>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass165_0 // TypeDefIndex: 26704
{

	// Fields
	public ResDownloadType type; // 0x10
	public List<string> fileInfoNames; // 0x18
	public UIModelOptionalDownload <>4__this; // 0x20

	// Methods

	// RVA: 0x4B87EE8 Offset: 0x4B87EE8 VA: 0x4B87EE8
	public void .ctor() { }

	// RVA: 0x4B87EF0 Offset: 0x4B87EF0 VA: 0x4B87EF0
	internal void <OnDeletedFinished>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass166_0 // TypeDefIndex: 26705
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public ResErrorCode error; // 0x18

	// Methods

	// RVA: 0x4B88278 Offset: 0x4B88278 VA: 0x4B88278
	public void .ctor() { }

	// RVA: 0x4B88280 Offset: 0x4B88280 VA: 0x4B88280
	internal void <OnDownloadedFinished>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 26706
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public ResErrorCode lastError; // 0x18

	// Methods

	// RVA: 0x4B883FC Offset: 0x4B883FC VA: 0x4B883FC
	public void .ctor() { }

	// RVA: 0x4B88404 Offset: 0x4B88404 VA: 0x4B88404
	internal void <OnTaskSingleFileDownloadFinished>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass268_0 // TypeDefIndex: 26707
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public uint tag; // 0x18
	public ResErrorCode lastError; // 0x1C

	// Methods

	// RVA: 0x4B885F8 Offset: 0x4B885F8 VA: 0x4B885F8
	public void .ctor() { }

	// RVA: 0x4B88600 Offset: 0x4B88600 VA: 0x4B88600
	internal void <OnTagDownloadFinished>b__0() { }

	// RVA: 0x4B8888C Offset: 0x4B8888C VA: 0x4B8888C
	internal void <OnTagDownloadFinished>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass269_0 // TypeDefIndex: 26708
{

	// Fields
	public UIModelOptionalDownload <>4__this; // 0x10
	public ResErrorCode lastError; // 0x18

	// Methods

	// RVA: 0x4B88910 Offset: 0x4B88910 VA: 0x4B88910
	public void .ctor() { }

	// RVA: 0x4B88918 Offset: 0x4B88918 VA: 0x4B88918
	internal void <OnTagSingleFileDownloadFinished>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass401_0 // TypeDefIndex: 26709
{

	// Fields
	public List<uint> needGetVersionType; // 0x10
	public UIModelOptionalDownload <>4__this; // 0x18
	public Action<ResErrorCode> <>9__1; // 0x20

	// Methods

	// RVA: 0x4B88B0C Offset: 0x4B88B0C VA: 0x4B88B0C
	public void .ctor() { }

	// RVA: 0x4B88B14 Offset: 0x4B88B14 VA: 0x4B88B14
	internal void <ProcessMapVersion>b__0() { }

	// RVA: 0x4B88C14 Offset: 0x4B88C14 VA: 0x4B88C14
	internal void <ProcessMapVersion>b__1(ResErrorCode result) { }
}
