// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResUpdateDownloadEngine : TSingleton<ResUpdateDownloadEngine> // TypeDefIndex: 39211
{

	// Fields
	public Dictionary<uint, string> VersionMap; // 0x10
	public Dictionary<uint, string[]> LoginDownloadMap; // 0x18
	private Dictionary<string, uint> m_FileNameMap; // 0x20
	private Dictionary<string, ResVersionInfo.FileInfo> m_IndexFileinfoMap; // 0x28
	private Dictionary<uint, ResUpdateDownloadContext> m_DownloadContextMap; // 0x30
	private LinkedList<ResUpdateDownloadContext> m_PendingDownloadContext; // 0x38
	private LinkedList<ResUpdateDownloadContext> m_PendingDownloadInGameContext; // 0x40
	private bool m_UpdateDownloadInSys; // 0x48
	private Thread m_DownloadBackgroundThread; // 0x50
	public Action<ResUpdateDownloadContext, ResErrorCode, bool> PendingContextChangeNotify; // 0x58
	private Dictionary<ResVersionInfo.FileInfo, ResFileLoader> m_LoaderInfoMap; // 0x60
	[CompilerGenerated]
	private ResHotUpdaterContext <HotUpdaterContext>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <CDNAddr>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <EnableBackgroundDownload>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <CahcedBackgroundFlag>k__BackingField; // 0x79
	public Action BackgroundDownloadStart; // 0x80
	public Action<ResDownloadType, ResErrorCode> BackgroundDownloadFinishedCallback; // 0x88
	public int UnZipBuffSize; // 0x90
	public bool OptimizeUnzipLoaderRead; // 0x94
	public bool NeedInitFileLength; // 0x95
	public int MultiDownloadGCIndex; // 0x98
	public bool EnableClearMemWhenAutoPause; // 0x9C
	public bool EnableRepairHashCheck; // 0x9D
	public bool EnablelABFileFindOptimize; // 0x9E
	private const int BASE_UNZIP_SIZE = 102400;
	private int m_BackgroundThreadSleepTime; // 0xA0
	private bool m_SkipVersionCheck; // 0xA4
	private bool m_SaveFileInfosWithoutFiles; // 0xA5
	public bool EtcButAstcAb; // 0xA6
	public bool NeedRepairToETC; // 0xA7
	private List<EventLogger.FileInfoEncryptResult> m_DecryptResults; // 0xA8
	private List<EventLogger.FileInfoEncryptResult> m_EncryptResults; // 0xB0
	private bool m_FileInfoEncryptLogReady; // 0xB8
	public bool EnableVersionCheckRowUpdate; // 0xB9
	public static string UsedAstcAbOnEtc; // 0x0
	public string PersistentDataPath; // 0xC0
	public bool EnableReuseMemUseMap; // 0xC8
	private bool m_ContextMapInited; // 0xC9
	private bool m_EnableBackGroundOptimize; // 0xCA
	private DateTime m_StartTime; // 0xD0
	private bool m_NeedClearBuff; // 0xD8
	private bool m_OnApplicationPuased; // 0xD9
	private ResUpdateDownloadEngine.VersionCheckState m_VersionCheckState; // 0xDC
	private ResErrorCode m_VersionCheckErrorCode; // 0xE0
	private bool m_VersionRepairSuccess; // 0xE4
	private List<ResUpdateDownloadContext> m_VersionCheckTasks; // 0xE8
	private List<ResUpdateDownloadContext> m_VersionCheckTasksNeedRemove; // 0xF0
	private Action<ResErrorCode> m_FinishedCallBack; // 0xF8
	private ResVersionInfo.FileInfo m_RunningFileinfo; // 0x100
	private ResVersionInfo.FileInfo m_RuningInGameFileinfo; // 0x108
	private HashSet<ResVersionInfo.FileInfo> m_InPendingFileinfo; // 0x110
	private HashSet<ResVersionInfo.FileInfo> m_InPendingInGameFileinfo; // 0x118
	private ResUpdateDownloadContext m_RunningContext; // 0x120
	private ResUpdateDownloadContext m_RunningContextInGame; // 0x128
	private List<ResVersionInfo.FileInfo> m_FileinfosNeedAddToDownload; // 0x130
	private List<ResVersionInfo.FileInfo> m_FileinfosNeedAddToDownloadInGame; // 0x138
	private List<ResVersionInfo.FileInfo> m_FileinfosNeedRemoveFromDownload; // 0x140
	private List<ResVersionInfo.FileInfo> m_FileinfosNeedDelete; // 0x148
	private List<ResUpdateDownloadContext> m_NeedRemoveFromPendingContext; // 0x150
	private Dictionary<uint, List<string>> m_TransferMainToBackThreadNeedAddToDownloadDict; // 0x158
	private Dictionary<uint, List<string>> m_TransferMainToBackThreadFileinfossNeedRemoveFromDownloadDict; // 0x160
	private Dictionary<uint, List<string>> m_TransferMainToBackThreadFileinfosNeedDeleteDict; // 0x168
	private List<ResUpdateDownloadContext> m_TransferMainToBackThreadNeedRemoveFromPendingContext; // 0x170
	private Action<ResErrorCode, ResDownloadType> m_DownloadFinishedCallBack; // 0x178
	private ResUpdateDownloadContext.SingleFileFinishedCallBack m_SingleFileDownloadFinishedCallBack; // 0x180
	private bool m_DownloadInGameres; // 0x188
	private uint m_DeletedTag; // 0x18C
	private uint m_RunningTag; // 0x190
	private List<ResVersionInfo.FileInfo> m_ProtectedFileinfos; // 0x198
	private Action<ResDownloadType, List<string>, uint> m_DeletedCallBack; // 0x1A0
	private bool m_MutiledThreadPaused; // 0x1A8
	private bool m_MutiledThreadManualPaused; // 0x1A9
	private bool m_MutiledThreadNeedAutoResume; // 0x1AA
	private static bool s_MergeGcCalls; // 0x8
	private static bool s_PendingGcCall; // 0x9
	private List<ResVersionInfo.FileInfo> m_protectedTempFileinfos; // 0x1B0
	private int m_TotalNeedCheckTypeCount; // 0x1B8
	private int m_HaveCheckedTypeCount; // 0x1BC
	private Dictionary<string, List<string>> m_ABPathStringListDict; // 0x1C0
	private List<uint> m_ForceRefreshResType; // 0x1C8
	private List<ResVersionInfo.FileInfo> m_TempRealNeedCheckSizeFileList; // 0x1D0
	private HashSet<string> m_LoginFileInfoName; // 0x1D8

	// Properties
	public ResHotUpdaterContext HotUpdaterContext { get; set; }
	public string CDNAddr { get; set; }
	public bool EnableBackgroundDownload { get; set; }
	public bool CahcedBackgroundFlag { get; set; }
	public string PlatformIdentifierForOptionals { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72409B0 Offset: 0x72409B0 VA: 0x72409B0
	public ResHotUpdaterContext get_HotUpdaterContext() { }

	[CompilerGenerated]
	// RVA: 0x72409B8 Offset: 0x72409B8 VA: 0x72409B8
	private void set_HotUpdaterContext(ResHotUpdaterContext value) { }

	[CompilerGenerated]
	// RVA: 0x72409C0 Offset: 0x72409C0 VA: 0x72409C0
	public string get_CDNAddr() { }

	[CompilerGenerated]
	// RVA: 0x72409C8 Offset: 0x72409C8 VA: 0x72409C8
	public void set_CDNAddr(string value) { }

	[CompilerGenerated]
	// RVA: 0x72409D0 Offset: 0x72409D0 VA: 0x72409D0
	public bool get_EnableBackgroundDownload() { }

	[CompilerGenerated]
	// RVA: 0x72409D8 Offset: 0x72409D8 VA: 0x72409D8
	public void set_EnableBackgroundDownload(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72409E0 Offset: 0x72409E0 VA: 0x72409E0
	public bool get_CahcedBackgroundFlag() { }

	[CompilerGenerated]
	// RVA: 0x72409E8 Offset: 0x72409E8 VA: 0x72409E8
	public void set_CahcedBackgroundFlag(bool value) { }

	// RVA: 0x72409F0 Offset: 0x72409F0 VA: 0x72409F0
	public void AddFileInfoEncryptResult(bool isEncrypt, int resDownloadType, int errCode, int version) { }

	// RVA: 0x7240C88 Offset: 0x7240C88 VA: 0x7240C88
	public void SendFileInfoEncryptLog() { }

	// RVA: 0x7234088 Offset: 0x7234088 VA: 0x7234088
	public string get_PlatformIdentifierForOptionals() { }

	// RVA: 0x7240FC8 Offset: 0x7240FC8 VA: 0x7240FC8
	public void Init(ResHotUpdaterContext updater_context, int multi_download_gc_index, bool need_init_file_length, int backgroundSleepTime = 10, bool skipVersion = false, bool saveFilesState = false) { }

	// RVA: 0x72411A8 Offset: 0x72411A8 VA: 0x72411A8
	public void InitGameVar(bool enableAstcAbForEtc = true, bool enabelRepairHashCheck = true, bool enableFileFindOptimize = false, bool enableVersionCheckRowErrorUpdate = false, bool reuseMemUseMap = true, bool optimizeUnziploaderRead = false, bool enableBackGroundOptimize = false) { }

	// RVA: 0x7241570 Offset: 0x7241570 VA: 0x7241570
	public bool IsASTCSupport() { }

	// RVA: 0x72416FC Offset: 0x72416FC VA: 0x72416FC
	public void StartBackGroundThread() { }

	// RVA: 0x7241838 Offset: 0x7241838 VA: 0x7241838
	public void StopBackGroundThread() { }

	// RVA: 0x72419A8 Offset: 0x72419A8 VA: 0x72419A8
	public void BackgroundThread() { }

	// RVA: 0x724241C Offset: 0x724241C VA: 0x724241C
	private void DisposeAllContextLoader() { }

	// RVA: 0x7242998 Offset: 0x7242998 VA: 0x7242998
	public void SetVersionMap(Dictionary<uint, string> version_map) { }

	// RVA: 0x72429A0 Offset: 0x72429A0 VA: 0x72429A0
	public void RefreshVersionMap(uint downloadType, string remoteVersion) { }

	// RVA: 0x7242A74 Offset: 0x7242A74 VA: 0x7242A74
	public void SetLoginDownloadPackMap(Dictionary<uint, string[]> login_download_map) { }

	// RVA: 0x7242A7C Offset: 0x7242A7C VA: 0x7242A7C
	public void SetSpeedScale(float speed_scale) { }

	// RVA: 0x7231C70 Offset: 0x7231C70 VA: 0x7231C70
	public bool AddToPendingDownload(ResUpdateDownloadContext context, bool isAddFirst = false) { }

	// RVA: 0x7231BE8 Offset: 0x7231BE8 VA: 0x7231BE8
	public void PauseDownloadByType(ResDownloadType type, bool isPause, bool need_auto_resume = false) { }

	// RVA: 0x7243088 Offset: 0x7243088 VA: 0x7243088
	public void PauseDownloadByTypeList(List<uint> typeList, bool isPause, bool need_auto_resume = false, bool manualPuse = false, bool InGameDownloadNeedStart = false) { }

	// RVA: 0x7242F58 Offset: 0x7242F58 VA: 0x7242F58
	public void PauseDownloadByType(ResUpdateDownloadContext context, bool isPause, bool need_auto_resume = false, bool manualPause = false, bool InGameDownloadNeedStart = false) { }

	// RVA: 0x722CB74 Offset: 0x722CB74 VA: 0x722CB74
	public ResUpdateDownloadContext GetRunningDownloadContext() { }

	// RVA: 0x72432E8 Offset: 0x72432E8 VA: 0x72432E8
	public ResUpdateDownloadContext GetRunningInGameDownloadContext() { }

	// RVA: 0x72432F0 Offset: 0x72432F0 VA: 0x72432F0
	private void RefreshRunningContextInGame() { }

	// RVA: 0x7238AD0 Offset: 0x7238AD0 VA: 0x7238AD0
	public bool IsInPendingDownloadContext(ResUpdateDownloadContext context) { }

	// RVA: 0x7242B0C Offset: 0x7242B0C VA: 0x7242B0C
	public ResUpdateDownloadContext GetDownloadContextByType(ResDownloadType type, string param = "") { }

	// RVA: 0x7243388 Offset: 0x7243388 VA: 0x7243388
	public ResUpdateDownloadContext GetDownloadContextByFileName(string fileName) { }

	// RVA: 0x72434C8 Offset: 0x72434C8 VA: 0x72434C8
	public void StartGetLocalVersionInfo(List<uint> type_list, Action<ResErrorCode> finished_callback, bool parellelForEach = false) { }

	// RVA: 0x7243860 Offset: 0x7243860 VA: 0x7243860
	public void Update(float time) { }

	// RVA: 0x72440B0 Offset: 0x72440B0 VA: 0x72440B0
	public void ChangeUpdateDownloadState(bool downloadInSys = true) { }

	// RVA: 0x7232F50 Offset: 0x7232F50 VA: 0x7232F50
	public bool AddToInGamePending(ResUpdateDownloadContext context, bool isAddFirst = false) { }

	// RVA: 0x7238A64 Offset: 0x7238A64 VA: 0x7238A64
	public void RegistFileNameToEngine(string full_name, ResDownloadType type) { }

	// RVA: 0x72389A4 Offset: 0x72389A4 VA: 0x72389A4
	public void RegisterFileIndexToEngine(string abIdex, ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x72433F0 Offset: 0x72433F0 VA: 0x72433F0
	public ResDownloadType GetDownloadTypeByFileName(string full_name) { }

	// RVA: 0x72440B8 Offset: 0x72440B8 VA: 0x72440B8
	public string GetLocalPathByPlatfrom(string full_name) { }

	// RVA: 0x7244160 Offset: 0x7244160 VA: 0x7244160
	public ResVersionInfo.FileInfo GetLocalFileInfo(string full_name) { }

	// RVA: 0x7244214 Offset: 0x7244214 VA: 0x7244214
	public ResVersionInfo.FileInfo GetLocalFileInfoWithContext(string full_name, out ResUpdateDownloadContext download_context) { }

	// RVA: 0x72442E8 Offset: 0x72442E8 VA: 0x72442E8
	public bool IsIndexFileinfoMapReady() { }

	// RVA: 0x72442F8 Offset: 0x72442F8 VA: 0x72442F8
	public ResVersionInfo.FileInfo GetLocalFileInfoByAbIndex(string abIdex) { }

	// RVA: 0x7244370 Offset: 0x7244370 VA: 0x7244370
	public void OnApplicationPaused(bool is_paused) { }

	// RVA: 0x7244500 Offset: 0x7244500 VA: 0x7244500
	public bool GetApplicationPuasedState() { }

	// RVA: 0x722DF64 Offset: 0x722DF64 VA: 0x722DF64
	public bool RegisterLoader(ResVersionInfo.FileInfo fileInfo, ResFileLoader loader) { }

	// RVA: 0x722DEC4 Offset: 0x722DEC4 VA: 0x722DEC4
	public ResFileLoader GetLoaderByFileInfo(ResVersionInfo.FileInfo info) { }

	// RVA: 0x7231080 Offset: 0x7231080 VA: 0x7231080
	public void UnRegisterLoader(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7244508 Offset: 0x7244508 VA: 0x7244508
	public long FileDownloadedAndZipSize(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7244700 Offset: 0x7244700 VA: 0x7244700
	public long FileNeedDownloadAndZipSize(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x724472C Offset: 0x724472C VA: 0x724472C
	public long FileNeedDownloadSize(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x723B1C8 Offset: 0x723B1C8 VA: 0x723B1C8
	public float DownloadedSizeInfo(List<ResVersionInfo.FileInfo> fileInfos, out float estimateRemainDownloadSize, out long totalNeedDownloadSize) { }

	// RVA: 0x72447E0 Offset: 0x72447E0 VA: 0x72447E0
	public void OnApplicationQuit() { }

	// RVA: 0x7244B24 Offset: 0x7244B24 VA: 0x7244B24
	public void InitFileIsOldResource(List<string> ab_Name_List) { }

	// RVA: 0x7244CF8 Offset: 0x7244CF8 VA: 0x7244CF8
	public void UnRegisterInGameDownloadRes() { }

	// RVA: 0x7244DD8 Offset: 0x7244DD8 VA: 0x7244DD8
	public void InvokeBackgroundDownloadFinishedCallBack(ResDownloadType type, ResErrorCode error) { }

	// RVA: 0x7244DF4 Offset: 0x7244DF4 VA: 0x7244DF4
	public void StartTask() { }

	// RVA: 0x7244E0C Offset: 0x7244E0C VA: 0x7244E0C
	public ResUpdateDownloadEngine.VersionCheckState GetVersionCheckState() { }

	// RVA: 0x7243580 Offset: 0x7243580 VA: 0x7243580
	public void InitVersionCheckDownloadType(List<uint> resTypeList, Action<ResErrorCode> finishedCallBack, bool parellelForEach = false) { }

	// RVA: 0x7244E14 Offset: 0x7244E14 VA: 0x7244E14
	public void StopVersionCheckState() { }

	// RVA: 0x7243B58 Offset: 0x7243B58 VA: 0x7243B58
	public void UpdateForVersionCheckQuick() { }

	// RVA: 0x7243F20 Offset: 0x7243F20 VA: 0x7243F20
	public void UpdateForVersionCheck() { }

	// RVA: 0x7244FB4 Offset: 0x7244FB4 VA: 0x7244FB4
	private void UpdateVersionCheckErrorCode(ResErrorCode error) { }

	// RVA: 0x72420F4 Offset: 0x72420F4 VA: 0x72420F4
	private void UpdateRefresThreadTransferContent(bool isBackground = false) { }

	// RVA: 0x72456FC Offset: 0x72456FC VA: 0x72456FC
	private void RefreshDownloadingInGameFileinfoContent() { }

	// RVA: 0x7244FCC Offset: 0x7244FCC VA: 0x7244FCC
	private void RefreshDownloadingFileinfoContent() { }

	// RVA: 0x7245790 Offset: 0x7245790 VA: 0x7245790
	private void RefreshInPendingInGameFileinfosContent() { }

	// RVA: 0x7245060 Offset: 0x7245060 VA: 0x7245060
	private void RefreshInPendingFileinfosContent() { }

	// RVA: 0x7247D54 Offset: 0x7247D54 VA: 0x7247D54
	public bool IsFileInfoDownloading(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7247E48 Offset: 0x7247E48 VA: 0x7247E48
	public bool IsFileInfoInGameDownloading(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7247F3C Offset: 0x7247F3C VA: 0x7247F3C
	public bool IsFileInfoInPendingInGame(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x724806C Offset: 0x724806C VA: 0x724806C
	public bool IsFileInfoInPending(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x724819C Offset: 0x724819C VA: 0x724819C
	public void StartDownloadMutileFileInfo(List<ResVersionInfo.FileInfo> needDownloadFiles, bool isPriorityMode = false) { }

	// RVA: 0x7248560 Offset: 0x7248560 VA: 0x7248560
	public void StartDownloadMutileFileinfoInGame(List<ResVersionInfo.FileInfo> needDownloadFileInGameRes) { }

	// RVA: 0x7248838 Offset: 0x7248838 VA: 0x7248838
	public void PauseDownloadMutileFileinfo(List<ResVersionInfo.FileInfo> needPauseFiles) { }

	// RVA: 0x723D44C Offset: 0x723D44C VA: 0x723D44C
	public void DeleteMutileFileinfo(List<ResVersionInfo.FileInfo> needDeleteFiles, uint deleted_tag, uint running_tag = 0, List<ResVersionInfo.FileInfo> protected_fileinfos) { }

	// RVA: 0x7247190 Offset: 0x7247190 VA: 0x7247190
	private void UpdateFileinfoDownload() { }

	// RVA: 0x7245BF8 Offset: 0x7245BF8 VA: 0x7245BF8
	private void UpdateContextRemoveFromPending() { }

	// RVA: 0x72461D8 Offset: 0x72461D8 VA: 0x72461D8
	private void UpdateFileinfoPauseDownload() { }

	// RVA: 0x7248B48 Offset: 0x7248B48 VA: 0x7248B48
	public static void GcCollect() { }

	// RVA: 0x7246924 Offset: 0x7246924 VA: 0x7246924
	private void UpdateFileDelete() { }

	// RVA: 0x7247C9C Offset: 0x7247C9C VA: 0x7247C9C
	private void UpdateAddFileInfo() { }

	// RVA: 0x7248C0C Offset: 0x7248C0C VA: 0x7248C0C
	public void SetDownloadFinishedCallBack(Action<ResErrorCode, ResDownloadType> finishedCallBack) { }

	// RVA: 0x7248C18 Offset: 0x7248C18 VA: 0x7248C18
	public void SetSingleDownloadFinishedCallBack(ResUpdateDownloadContext.SingleFileFinishedCallBack callBack) { }

	// RVA: 0x7248C24 Offset: 0x7248C24 VA: 0x7248C24
	public void SetDeleteResFileCallBack(Action<ResDownloadType, List<string>, uint> deletedCallBack) { }

	// RVA: 0x7248C30 Offset: 0x7248C30 VA: 0x7248C30
	public void RepairTargetLocalVersionInfo(List<uint> typeList, Action<ResErrorCode> finishedCallBack) { }

	// RVA: 0x72425D0 Offset: 0x72425D0 VA: 0x72425D0
	private void DisposeAllLoaderInCache() { }

	// RVA: 0x7248ED4 Offset: 0x7248ED4 VA: 0x7248ED4
	public void ClearHaveCheckedTypeCount() { }

	// RVA: 0x7248EDC Offset: 0x7248EDC VA: 0x7248EDC
	public float GetVersionRepairProgress() { }

	// RVA: 0x7248EF4 Offset: 0x7248EF4 VA: 0x7248EF4
	public bool CheckVersionRepairSuccess() { }

	// RVA: 0x7248EFC Offset: 0x7248EFC VA: 0x7248EFC
	public void RegisterABFileResPathStringMapping(string abFileName, string resAbPath) { }

	// RVA: 0x7249140 Offset: 0x7249140 VA: 0x7249140
	public void ReleaseLoadedFilePathRes(List<string> needReleaseFile) { }

	// RVA: 0x7249418 Offset: 0x7249418 VA: 0x7249418
	public List<string> GetLoadedAbPathList() { }

	// RVA: 0x72496BC Offset: 0x72496BC VA: 0x72496BC
	public void RegisterStreamingFileinfo(ResHotUpdater.LocalStreamFileInfo fileInfo) { }

	// RVA: 0x724978C Offset: 0x724978C VA: 0x724978C
	public void RegisterForceRefreshResType(List<uint> resType) { }

	// RVA: 0x7234ED0 Offset: 0x7234ED0 VA: 0x7234ED0
	public bool CheckFileNeedForceRefresh(ResDownloadType resType) { }

	// RVA: 0x7249964 Offset: 0x7249964 VA: 0x7249964
	public void GetAllShowDownloadTypeFileDownloadedSize(List<uint> downloadTypeList, out float downloadedSize) { }

	// RVA: 0x7249B2C Offset: 0x7249B2C VA: 0x7249B2C
	public void GetFileInfoDownloadedSizeWithoutLoginDownload(List<ResVersionInfo.FileInfo> fileinfoList, out float downloadedSize) { }

	// RVA: 0x72338F4 Offset: 0x72338F4 VA: 0x72338F4
	public void RegisterLoginFileName(string fileinfoName) { }

	// RVA: 0x7244754 Offset: 0x7244754 VA: 0x7244754
	public bool CheckFileInfoIsInLoginDownload(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7249DC8 Offset: 0x7249DC8 VA: 0x7249DC8
	public void .ctor() { }

	// RVA: 0x724A22C Offset: 0x724A22C VA: 0x724A22C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x724A298 Offset: 0x724A298 VA: 0x724A298
	private void <InitVersionCheckDownloadType>b__113_0(uint resType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VersionCheckState // TypeDefIndex: 39210
{

	// Fields
	public int value__; // 0x0
	public const ResUpdateDownloadEngine.VersionCheckState None = 0;
	public const ResUpdateDownloadEngine.VersionCheckState Start = 1;
	public const ResUpdateDownloadEngine.VersionCheckState End = 2;
}
