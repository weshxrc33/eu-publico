// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResUpdateDownloadContext : DownloadContext // TypeDefIndex: 39206
{

	// Fields
	public int MaxOptionalDownloadThreadCount; // 0x48
	public int MultiDownloadGCIndex; // 0x4C
	public int MaxRetryCount; // 0x50
	public string RemoteAddr; // 0x58
	public string AstcRemoteAddr; // 0x60
	public string LocalAddr; // 0x68
	public string TempCacheAddr; // 0x70
	public string VersionInfoPath; // 0x78
	public string FileInfoPath; // 0x80
	public string AssetBundlePrefix; // 0x88
	public bool SingleFileDownloadFinished; // 0x90
	protected EVersionCheckState m_VersionCheckState; // 0x94
	protected Action<ResDownloadType> m_OnVersionCheckFinished; // 0x98
	private ResUpdateDownloadContext.SingleFileFinishedCallBack m_SingleFileFinishedCallBack; // 0xA0
	private ResUpdateDownloadContext.SingleFileFinishedCallBack m_FileFinishedNotify; // 0xA8
	public List<ResVersionInfo.FileInfo> m_NeedRetryFileInfo; // 0xB0
	protected Dictionary<uint, List<ResVersionInfo.FileInfo>> m_TagFilesMap; // 0xB8
	private Dictionary<uint, int> m_TagDownloadStateMap; // 0xC0
	[CompilerGenerated]
	private string <CacheAddr>k__BackingField; // 0xC8
	[CompilerGenerated]
	private string <OldVersionCacheAddr>k__BackingField; // 0xD0
	[CompilerGenerated]
	private bool <NeedDownload>k__BackingField; // 0xD8
	[CompilerGenerated]
	private bool <NeedCheckVersion>k__BackingField; // 0xD9
	[CompilerGenerated]
	private bool <RunningCheckVersion>k__BackingField; // 0xDA
	[CompilerGenerated]
	private long <DownloadedSize>k__BackingField; // 0xE0
	[CompilerGenerated]
	private long <TotalZipSize>k__BackingField; // 0xE8
	[CompilerGenerated]
	private long <TotalSize>k__BackingField; // 0xF0
	[CompilerGenerated]
	private bool <NeedContinueWithDownloadAll>k__BackingField; // 0xF8
	public long m_StartDownloadSize; // 0x100
	[CompilerGenerated]
	private EDownloadContextMode <DownloadMode>k__BackingField; // 0x108
	public List<ResVersionInfo.FileInfo> LastInDownloadFileList; // 0x110
	public EVersionUpdateReason HaveVersionUpdate; // 0x118
	public bool NeedSkipVersion; // 0x11C
	public bool NeedAutoResume; // 0x11D
	public Action<ResDownloadType, ResErrorCode> BackGroundDownloadFinished; // 0x120
	protected HashSet<ResVersionInfo.FileInfo> m_DownloadingFileList; // 0x128
	protected Dictionary<ResVersionInfo.FileInfo, ResLoaderInfo> m_LoaderInfoMap; // 0x130
	protected DownloadVersionInfo m_LocalVersionInfo; // 0x138
	protected DownloadVersionInfo m_RemoteVersionInfo; // 0x140
	protected Dictionary<string, ResVersionInfo.FileInfo> m_RepairFileInfos; // 0x148
	protected bool RepairedToETC; // 0x150
	protected ResUpdateDownloadEngine m_OwnedEngine; // 0x158
	protected bool m_NeedCheckFileState; // 0x160
	protected List<string> m_NeedRemoveFilePathes; // 0x168
	protected int m_MaxLoaderCount; // 0x170
	protected bool m_ShouldOverrideWithFull; // 0x174
	protected bool m_ShoulClearMemWhenAutoPause; // 0x175
	protected bool m_SaveFileStateWithoutFiles; // 0x176
	protected bool m_EnableRepairHashCheck; // 0x177
	protected bool m_EnableABFileFindOptimize; // 0x178
	private bool m_RepairErrorFileinfo; // 0x179
	private bool m_NeedRecoverFromEncryption; // 0x17A
	protected List<string> m_LoginDownloadFileName; // 0x180
	private List<ResVersionInfo.FileInfo> m_LoginDownloadFileInfo; // 0x188

	// Properties
	public List<ResVersionInfo.FileInfo> NeedRetryFileInfo { get; }
	public bool IsPendding { get; }
	public bool IsIngamePendding { get; }
	public string CacheAddr { get; set; }
	public string OldVersionCacheAddr { get; set; }
	public bool NeedDownload { get; set; }
	public bool NeedCheckVersion { get; set; }
	public bool RunningCheckVersion { get; set; }
	public long DownloadedSize { get; set; }
	public long TotalZipSize { get; set; }
	public long TotalSize { get; set; }
	public bool NeedContinueWithDownloadAll { get; set; }
	public EDownloadContextMode DownloadMode { get; set; }
	public virtual bool SupportBackgroundDownload { get; }
	public string Version { get; }
	public uint VersionID { get; }
	public bool NeedRecoverFromEncryptionPerContext { get; set; }

	// Methods

	// RVA: 0x722CAF8 Offset: 0x722CAF8 VA: 0x722CAF8
	public EVersionCheckState GetVersionCheckState() { }

	// RVA: 0x722CB00 Offset: 0x722CB00 VA: 0x722CB00
	public void SetVersionCheckState(EVersionCheckState state) { }

	// RVA: 0x722CB08 Offset: 0x722CB08 VA: 0x722CB08
	public List<ResVersionInfo.FileInfo> get_NeedRetryFileInfo() { }

	// RVA: 0x722CB10 Offset: 0x722CB10 VA: 0x722CB10
	public bool get_IsPendding() { }

	// RVA: 0x722CCD0 Offset: 0x722CCD0 VA: 0x722CCD0
	public bool get_IsIngamePendding() { }

	[CompilerGenerated]
	// RVA: 0x722CD04 Offset: 0x722CD04 VA: 0x722CD04
	public string get_CacheAddr() { }

	[CompilerGenerated]
	// RVA: 0x722CD0C Offset: 0x722CD0C VA: 0x722CD0C
	protected void set_CacheAddr(string value) { }

	[CompilerGenerated]
	// RVA: 0x722CD14 Offset: 0x722CD14 VA: 0x722CD14
	public string get_OldVersionCacheAddr() { }

	[CompilerGenerated]
	// RVA: 0x722CD1C Offset: 0x722CD1C VA: 0x722CD1C
	protected void set_OldVersionCacheAddr(string value) { }

	[CompilerGenerated]
	// RVA: 0x722CD24 Offset: 0x722CD24 VA: 0x722CD24
	public bool get_NeedDownload() { }

	[CompilerGenerated]
	// RVA: 0x722CD2C Offset: 0x722CD2C VA: 0x722CD2C
	protected void set_NeedDownload(bool value) { }

	[CompilerGenerated]
	// RVA: 0x722CD34 Offset: 0x722CD34 VA: 0x722CD34
	public bool get_NeedCheckVersion() { }

	[CompilerGenerated]
	// RVA: 0x722CD3C Offset: 0x722CD3C VA: 0x722CD3C
	protected void set_NeedCheckVersion(bool value) { }

	[CompilerGenerated]
	// RVA: 0x722CD44 Offset: 0x722CD44 VA: 0x722CD44
	public bool get_RunningCheckVersion() { }

	[CompilerGenerated]
	// RVA: 0x722CD4C Offset: 0x722CD4C VA: 0x722CD4C
	protected void set_RunningCheckVersion(bool value) { }

	[CompilerGenerated]
	// RVA: 0x722CD54 Offset: 0x722CD54 VA: 0x722CD54
	public long get_DownloadedSize() { }

	[CompilerGenerated]
	// RVA: 0x722CD5C Offset: 0x722CD5C VA: 0x722CD5C
	protected void set_DownloadedSize(long value) { }

	[CompilerGenerated]
	// RVA: 0x722CD64 Offset: 0x722CD64 VA: 0x722CD64
	public long get_TotalZipSize() { }

	[CompilerGenerated]
	// RVA: 0x722CD6C Offset: 0x722CD6C VA: 0x722CD6C
	protected void set_TotalZipSize(long value) { }

	[CompilerGenerated]
	// RVA: 0x722CD74 Offset: 0x722CD74 VA: 0x722CD74
	public long get_TotalSize() { }

	[CompilerGenerated]
	// RVA: 0x722CD7C Offset: 0x722CD7C VA: 0x722CD7C
	protected void set_TotalSize(long value) { }

	[CompilerGenerated]
	// RVA: 0x722CD84 Offset: 0x722CD84 VA: 0x722CD84
	public bool get_NeedContinueWithDownloadAll() { }

	[CompilerGenerated]
	// RVA: 0x722CD8C Offset: 0x722CD8C VA: 0x722CD8C
	private void set_NeedContinueWithDownloadAll(bool value) { }

	[CompilerGenerated]
	// RVA: 0x722CD94 Offset: 0x722CD94 VA: 0x722CD94
	public EDownloadContextMode get_DownloadMode() { }

	[CompilerGenerated]
	// RVA: 0x722CD9C Offset: 0x722CD9C VA: 0x722CD9C
	protected void set_DownloadMode(EDownloadContextMode value) { }

	// RVA: 0x722CDA4 Offset: 0x722CDA4 VA: 0x722CDA4 Slot: 8
	public virtual bool get_SupportBackgroundDownload() { }

	// RVA: 0x722CDC0 Offset: 0x722CDC0 VA: 0x722CDC0
	public string get_Version() { }

	// RVA: 0x722CE20 Offset: 0x722CE20 VA: 0x722CE20
	public uint get_VersionID() { }

	// RVA: 0x722CE38 Offset: 0x722CE38 VA: 0x722CE38
	public void .ctor(ResUpdateDownloadEngine owned_engine, ResDownloadType type, int maxLoaderCountSimultaneously, bool saveFileVersionWithoutFiles = false) { }

	// RVA: 0x722D414 Offset: 0x722D414 VA: 0x722D414 Slot: 4
	public override void Clear() { }

	// RVA: 0x722D4F8 Offset: 0x722D4F8 VA: 0x722D4F8
	public void WWWLoad(string path, Action<WWW, ResWWWFileLoader> onLoaded, bool isFromRemote, long totalSize = 0, bool includeVersionDir = true, ResVersionInfo.FileInfo file_info) { }

	// RVA: 0x722D828 Offset: 0x722D828 VA: 0x722D828 Slot: 9
	public virtual void BigFileDownload(ResVersionInfo.FileInfo file_info, string path, Action<UnityWebRequest, ResWithTempFileLoader> onLoaded, bool addLoaderFirst = false) { }

	// RVA: 0x722E044 Offset: 0x722E044 VA: 0x722E044
	public void Unzip(ResVersionInfo.FileInfo file_info, Action<string, ResUnzipFileLoader> onLoaded, bool addProgressSize = false, bool addFirst = false, bool isBackGroundLoaderDownloadFinished = false) { }

	// RVA: 0x722E4E8 Offset: 0x722E4E8 VA: 0x722E4E8 Slot: 10
	public virtual string GetLocalPathByPlatfromByFileInfo(ResVersionInfo.FileInfo fileInfo, ResVersionInfo.FileInfo.OpState targetState, bool need_cache = true) { }

	// RVA: 0x722E7EC Offset: 0x722E7EC VA: 0x722E7EC
	protected bool SaveFile(string path, byte[] content) { }

	// RVA: 0x722EBA4 Offset: 0x722EBA4 VA: 0x722EBA4
	protected bool MoveTempFile(string relativePath, string tempPath) { }

	// RVA: 0x722EED0 Offset: 0x722EED0 VA: 0x722EED0
	protected void ClearTempFile(string tempPath, string flagPath) { }

	// RVA: 0x722F038 Offset: 0x722F038 VA: 0x722F038
	public void ClearAllTempFile() { }

	// RVA: 0x722F2B0 Offset: 0x722F2B0 VA: 0x722F2B0
	private void DeleteTempFiles(List<ResVersionInfo.FileInfo> fileInfos) { }

	// RVA: 0x722F620 Offset: 0x722F620 VA: 0x722F620
	public void CleanCache() { }

	// RVA: 0x722F82C Offset: 0x722F82C VA: 0x722F82C Slot: 11
	protected virtual void DeleteFilesCache(List<ResVersionInfo.FileInfo> needDeleteFiles) { }

	// RVA: 0x722FD28 Offset: 0x722FD28 VA: 0x722FD28
	public void CleanFiltCache() { }

	// RVA: 0x722FFA4 Offset: 0x722FFA4 VA: 0x722FFA4
	public void CleanCache(string file_name) { }

	// RVA: 0x723022C Offset: 0x723022C VA: 0x723022C
	public List<ResVersionInfo.FileInfo> CheckFilesInDownloading(List<ResVersionInfo.FileInfo> fileList) { }

	// RVA: 0x72304D4 Offset: 0x72304D4 VA: 0x72304D4
	public void PauseDownloadFile(List<string> fileNames) { }

	// RVA: 0x72307B0 Offset: 0x72307B0 VA: 0x72307B0
	public void DeleteFiles(List<string> fileNames, uint deleted_tag, uint m_runningTag = 0, List<ResVersionInfo.FileInfo> protected_fileinfos) { }

	// RVA: 0x72314F4 Offset: 0x72314F4 VA: 0x72314F4
	public void ClearFileState(List<string> fileinfoNames) { }

	// RVA: 0x7231510 Offset: 0x7231510 VA: 0x7231510 Slot: 12
	protected virtual void SaveLocalVersionInfo() { }

	// RVA: 0x7231530 Offset: 0x7231530 VA: 0x7231530 Slot: 13
	public virtual void DeleteAllFile() { }

	// RVA: 0x72315D8 Offset: 0x72315D8 VA: 0x72315D8
	public bool get_NeedRecoverFromEncryptionPerContext() { }

	// RVA: 0x72315E0 Offset: 0x72315E0 VA: 0x72315E0
	public void set_NeedRecoverFromEncryptionPerContext(bool value) { }

	// RVA: 0x72315E8 Offset: 0x72315E8 VA: 0x72315E8
	public void RepairContextFileInfoAndVersionInfo() { }

	// RVA: 0x72316B0 Offset: 0x72316B0 VA: 0x72316B0
	public void InitContextForMapUpdate() { }

	// RVA: 0x7231774 Offset: 0x7231774 VA: 0x7231774
	public void DeleleAllReplacedFiles() { }

	// RVA: 0x7231A70 Offset: 0x7231A70 VA: 0x7231A70 Slot: 6
	public override void StartDownload(Action<ResErrorCode, ResDownloadType> callback) { }

	// RVA: 0x7231A7C Offset: 0x7231A7C VA: 0x7231A7C
	public void StartDownload(bool need_add_first, Action<ResErrorCode, ResDownloadType> callback) { }

	// RVA: 0x7231D7C Offset: 0x7231D7C VA: 0x7231D7C
	public void StartDownloadAllFile(Action<ResErrorCode, ResDownloadType> callback, ResUpdateDownloadContext.SingleFileFinishedCallBack file_downloaded_notify, bool isBackgroundThread = false) { }

	// RVA: 0x7232090 Offset: 0x7232090 VA: 0x7232090
	public void StartDownloadFile(List<string> download_file_names, Action<ResErrorCode, ResDownloadType> callback, ResUpdateDownloadContext.SingleFileFinishedCallBack file_downloaded_notify, bool isBackgroundThread = false, bool isDownloadInGame = false, bool addFirst = false) { }

	// RVA: 0x7232984 Offset: 0x7232984 VA: 0x7232984
	public void PauseAndRemoveAllLoader() { }

	// RVA: 0x7232A0C Offset: 0x7232A0C VA: 0x7232A0C
	public void RegisterSteamingFileToLocal(ResHotUpdater.LocalStreamFileInfo streamingfileInfo) { }

	// RVA: 0x7232BCC Offset: 0x7232BCC VA: 0x7232BCC Slot: 5
	public override void PauseDownload(bool isPause, bool is_auto_pause = false) { }

	// RVA: 0x7232EE8 Offset: 0x7232EE8 VA: 0x7232EE8
	public List<ResVersionInfo.FileInfo> GetAllFileInfos() { }

	// RVA: 0x7232F08 Offset: 0x7232F08 VA: 0x7232F08
	public void SaveFileinfo() { }

	// RVA: 0x72327D0 Offset: 0x72327D0 VA: 0x72327D0
	private void StartDownloadInGame(bool addFirst = false) { }

	// RVA: 0x723305C Offset: 0x723305C VA: 0x723305C Slot: 14
	public virtual void InitLocalFileInfoState() { }

	// RVA: 0x723341C Offset: 0x723341C VA: 0x723341C
	public bool InitLocalFileInfoStateWithNoCheck() { }

	// RVA: 0x7233534 Offset: 0x7233534 VA: 0x7233534 Slot: 15
	public virtual void StartGetLocalVersion(Action<ResDownloadType> on_version_check_finished) { }

	// RVA: 0x72336D0 Offset: 0x72336D0 VA: 0x72336D0 Slot: 16
	protected virtual void InitLoginDownloadFileinfo() { }

	// RVA: 0x7230F04 Offset: 0x7230F04 VA: 0x7230F04
	public bool CheckFileInLoginDownload(string fileInfoName) { }

	// RVA: 0x7233978 Offset: 0x7233978 VA: 0x7233978 Slot: 17
	protected virtual void onLocalVersionInfoLoaded(bool result) { }

	// RVA: 0x7233B90 Offset: 0x7233B90 VA: 0x7233B90 Slot: 18
	public virtual void StartVersionCheck() { }

	// RVA: 0x72340E0 Offset: 0x72340E0 VA: 0x72340E0 Slot: 19
	protected virtual void onRemoteVersionInfoLoaded(bool result) { }

	// RVA: 0x7234F34 Offset: 0x7234F34 VA: 0x7234F34
	private void VersionPass() { }

	// RVA: 0x7234FE0 Offset: 0x7234FE0 VA: 0x7234FE0
	private bool CanStartAstcCheck() { }

	// RVA: 0x7235174 Offset: 0x7235174 VA: 0x7235174
	private void onLocalFileInfoLoaded_Pass(bool result) { }

	// RVA: 0x723548C Offset: 0x723548C VA: 0x723548C
	protected void onLocalFileInfoLoaded_Update(bool result) { }

	// RVA: 0x72356A0 Offset: 0x72356A0 VA: 0x72356A0 Slot: 20
	protected virtual void onRemoteFileInfoLoaded(bool result) { }

	// RVA: 0x723644C Offset: 0x723644C VA: 0x723644C Slot: 21
	protected virtual void UpdateLocalFileInfos(Dictionary<string, ResVersionInfo.FileInfo> remote_fileinfos, Dictionary<string, ResVersionInfo.FileInfo> local_fileinfos) { }

	// RVA: 0x723699C Offset: 0x723699C VA: 0x723699C
	private void RemoveTempFile(ResVersionInfo.FileInfo localFileInfo) { }

	// RVA: 0x7235AB0 Offset: 0x7235AB0 VA: 0x7235AB0
	private void AfterUpdateLocalFileInfo() { }

	// RVA: 0x7235B14 Offset: 0x7235B14 VA: 0x7235B14
	private void UpdateLocalFileInfosETC(Dictionary<string, ResVersionInfo.FileInfo> remote_fileinfos, Dictionary<string, ResVersionInfo.FileInfo> local_fileinfos) { }

	// RVA: 0x7235E20 Offset: 0x7235E20 VA: 0x7235E20
	private void UpdateLocalFileInfosASTC(Dictionary<string, ResVersionInfo.FileInfo> remote_fileinfos, Dictionary<string, ResVersionInfo.FileInfo> local_fileinfos) { }

	// RVA: 0x7236C30 Offset: 0x7236C30 VA: 0x7236C30 Slot: 22
	protected virtual void OnRemoteFileInfoLoadedForRepair(bool result) { }

	// RVA: 0x7237684 Offset: 0x7237684 VA: 0x7237684
	private void AfterRepairFileinfoVersionCheck() { }

	// RVA: 0x7237E0C Offset: 0x7237E0C VA: 0x7237E0C
	private void AfterRepairFileInfo() { }

	// RVA: 0x72379A0 Offset: 0x72379A0 VA: 0x72379A0
	private void RepairFileInfo(Dictionary<string, ResVersionInfo.FileInfo> remote_fileinfos, Dictionary<string, ResVersionInfo.FileInfo> local_fileinfos) { }

	// RVA: 0x7237ED0 Offset: 0x7237ED0 VA: 0x7237ED0
	private void RepairFileInfoETC(Dictionary<string, ResVersionInfo.FileInfo> remote_fileinfos, Dictionary<string, ResVersionInfo.FileInfo> local_fileinfos) { }

	// RVA: 0x72381E8 Offset: 0x72381E8 VA: 0x72381E8
	private void RepairFileInfoASTC(Dictionary<string, ResVersionInfo.FileInfo> remote_fileinfos, Dictionary<string, ResVersionInfo.FileInfo> local_fileinfos) { }

	// RVA: 0x723872C Offset: 0x723872C VA: 0x723872C Slot: 23
	protected virtual void onVersionChecked() { }

	// RVA: 0x72387D4 Offset: 0x72387D4 VA: 0x72387D4
	private void RegisterFileInfoAndIndexToEngine() { }

	// RVA: 0x7232C18 Offset: 0x7232C18 VA: 0x7232C18
	public void CheckFileStates() { }

	// RVA: 0x7233198 Offset: 0x7233198 VA: 0x7233198
	protected void RegisterFileToEngine() { }

	// RVA: 0x7231124 Offset: 0x7231124 VA: 0x7231124
	public void CheckNeedDownload(bool refresh_last_download = false) { }

	// RVA: 0x7238B58 Offset: 0x7238B58 VA: 0x7238B58
	private void UpdateNeedDownloadSize(ResVersionInfo.FileInfo fileInfo, bool is_unzip = false) { }

	// RVA: 0x7236F5C Offset: 0x7236F5C VA: 0x7236F5C
	private void RefreshFileinfoFileStateAfterVersionCheck(Dictionary<string, ResVersionInfo.FileInfo> remote_files, Dictionary<string, ResVersionInfo.FileInfo> local_files, Action onHashCheckFinished) { }

	// RVA: 0x7238D20 Offset: 0x7238D20 VA: 0x7238D20
	public void HashFile(ResVersionInfo.FileInfo file_info, ResVersionInfo.FileInfo.OpState needCheckState, Action<string, ResHashFileLoader> onLoaded, bool addProgressSize = false, bool addFirst = false) { }

	// RVA: 0x7238F8C Offset: 0x7238F8C VA: 0x7238F8C
	private void NotifyFileHashed(string hash_code, ResHashFileLoader hashFileLoader) { }

	// RVA: 0x7239020 Offset: 0x7239020 VA: 0x7239020
	protected void NotifyFileDownloaded(ResErrorCode result, ResFileLoader loader) { }

	// RVA: 0x72392BC Offset: 0x72392BC VA: 0x72392BC
	protected void NotifyFileUnZipped(string hash_code, ResUnzipFileLoader unzip_loader) { }

	// RVA: 0x7239A04 Offset: 0x7239A04 VA: 0x7239A04
	public ResVersionInfo.FileInfo GetCurrentDownloadFileInfo() { }

	// RVA: 0x72327BC Offset: 0x72327BC VA: 0x72327BC
	public void UpdateLastError(ResErrorCode error) { }

	// RVA: 0x7239A18 Offset: 0x7239A18 VA: 0x7239A18
	public ResErrorCode GetDetailedDownloadError(string error) { }

	// RVA: 0x7239AA0 Offset: 0x7239AA0 VA: 0x7239AA0 Slot: 24
	public virtual ResVersionInfo.FileInfo GetLocalFileInfo(string path, bool exceptLoginFile = false, bool isForDeleteCase = false) { }

	// RVA: 0x7239B70 Offset: 0x7239B70 VA: 0x7239B70
	public bool FileExist(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7239BA8 Offset: 0x7239BA8 VA: 0x7239BA8
	public string GetLocalPathByPlatfrom(string path) { }

	// RVA: 0x7239C8C Offset: 0x7239C8C VA: 0x7239C8C Slot: 7
	public override void InvokeFinishCallBack() { }

	// RVA: 0x7232738 Offset: 0x7232738 VA: 0x7232738
	protected bool HaveEnoughStorage(long require_size) { }

	// RVA: 0x7239D44 Offset: 0x7239D44 VA: 0x7239D44
	public ResLoaderInfo GetLoaderByFileInfo(ResVersionInfo.FileInfo info) { }

	// RVA: 0x7239DC8 Offset: 0x7239DC8 VA: 0x7239DC8
	public HashSet<ResVersionInfo.FileInfo> GetReadyForDownloadingFileinfos() { }

	// RVA: 0x7239DD0 Offset: 0x7239DD0 VA: 0x7239DD0
	public long GetTotalSizeInByte() { }

	// RVA: 0x7239DE8 Offset: 0x7239DE8 VA: 0x7239DE8
	public long GetTotalLoadedSizeInByte() { }

	// RVA: 0x7239E00 Offset: 0x7239E00 VA: 0x7239E00 Slot: 25
	public virtual float GetFileDownloadProcess() { }

	// RVA: 0x7239ED4 Offset: 0x7239ED4 VA: 0x7239ED4
	public void AddTagFilesPair(uint tag, List<ResVersionInfo.FileInfo> fileInfoList, bool isRecommend = false) { }

	// RVA: 0x723A270 Offset: 0x723A270 VA: 0x723A270
	public void AddTagFilesPair(uint tag, ResVersionInfo.FileInfo fileInfo, bool isRecommend = false) { }

	// RVA: 0x723A538 Offset: 0x723A538 VA: 0x723A538
	public void RemoveTagFilePair(uint tag, ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x723A634 Offset: 0x723A634 VA: 0x723A634
	public void ClearFileInfoInTagFileMaps(IEnumerable<ResVersionInfo.FileInfo> fileInfos, uint tag) { }

	// RVA: 0x723A9E4 Offset: 0x723A9E4 VA: 0x723A9E4
	public List<uint> GetTagListByModeAllFile() { }

	// RVA: 0x723AC68 Offset: 0x723AC68 VA: 0x723AC68
	public bool AddTagDownloadStatePair(uint tag, EDownloadContextMode eDownloadContextState = 1) { }

	// RVA: 0x723AD0C Offset: 0x723AD0C VA: 0x723AD0C
	public void RemoveTagDownloadStatePair(uint tag) { }

	// RVA: 0x723ADAC Offset: 0x723ADAC VA: 0x723ADAC
	public List<ResVersionInfo.FileInfo> FileInfosByTag(uint tag) { }

	// RVA: 0x723AE28 Offset: 0x723AE28 VA: 0x723AE28
	public float GetTagFileDownloadedSize(uint tag, bool excludeDeleting = false) { }

	// RVA: 0x723B430 Offset: 0x723B430 VA: 0x723B430
	public bool IsTagContainRecommendFile(uint tag) { }

	// RVA: 0x723B5CC Offset: 0x723B5CC VA: 0x723B5CC
	public long GetTotalTagZipSize(uint tag, ref bool isRecommend, ref long TotalOutSize) { }

	// RVA: 0x723B824 Offset: 0x723B824 VA: 0x723B824
	public bool GetTagFileDownloadState(uint tag) { }

	// RVA: 0x723B9D0 Offset: 0x723B9D0 VA: 0x723B9D0
	public void ClearFileTagTable(uint tag) { }

	// RVA: 0x723BB90 Offset: 0x723BB90 VA: 0x723BB90 Slot: 26
	protected virtual string GetFileRelativePath(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x723BC0C Offset: 0x723BC0C VA: 0x723BC0C
	public void StartDownloadLoginFile(Action<ResErrorCode, ResDownloadType> call_back) { }

	[CompilerGenerated]
	// RVA: 0x723BCBC Offset: 0x723BCBC VA: 0x723BCBC
	private void <StartDownloadFile>b__126_0(UnityWebRequest www, ResWithTempFileLoader loader) { }

	[CompilerGenerated]
	// RVA: 0x723C104 Offset: 0x723C104 VA: 0x723C104
	private void <StartDownloadFile>b__126_1(string hashCode, ResUnzipFileLoader unzip_loader) { }

	[CompilerGenerated]
	// RVA: 0x723C108 Offset: 0x723C108 VA: 0x723C108
	private void <NotifyFileDownloaded>b__166_0(string hashCode, ResUnzipFileLoader unzip_loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SingleFileFinishedCallBack : MulticastDelegate // TypeDefIndex: 39202
{

	// Methods

	// RVA: 0x723C19C Offset: 0x723C19C VA: 0x723C19C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x723C240 Offset: 0x723C240 VA: 0x723C240 Slot: 13
	public virtual void Invoke(ResErrorCode error_code, ResDownloadType type, ResVersionInfo.FileInfo file_info, bool is_from_background);

	// RVA: 0x723C254 Offset: 0x723C254 VA: 0x723C254 Slot: 14
	public virtual IAsyncResult BeginInvoke(ResErrorCode error_code, ResDownloadType type, ResVersionInfo.FileInfo file_info, bool is_from_background, AsyncCallback callback, object object);

	// RVA: 0x723C368 Offset: 0x723C368 VA: 0x723C368 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 39203
{

	// Fields
	public string fileName; // 0x10

	// Methods

	// RVA: 0x722F618 Offset: 0x722F618 VA: 0x722F618
	public void .ctor() { }

	// RVA: 0x723C374 Offset: 0x723C374 VA: 0x723C374
	internal bool <DeleteTempFiles>b__0(ResVersionInfo.FileInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 39204
{

	// Fields
	public string fileName; // 0x10

	// Methods

	// RVA: 0x722FD20 Offset: 0x722FD20 VA: 0x722FD20
	public void .ctor() { }

	// RVA: 0x723C398 Offset: 0x723C398 VA: 0x723C398
	internal bool <DeleteFilesCache>b__0(ResVersionInfo.FileInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass163_0 // TypeDefIndex: 39205
{

	// Fields
	public ResUpdateDownloadContext <>4__this; // 0x10
	public Action onHashCheckFinished; // 0x18

	// Methods

	// RVA: 0x7238D18 Offset: 0x7238D18 VA: 0x7238D18
	public void .ctor() { }

	// RVA: 0x723C3BC Offset: 0x723C3BC VA: 0x723C3BC
	internal void <RefreshFileinfoFileStateAfterVersionCheck>b__0(string hashCode, ResHashFileLoader hash_loader) { }

	// RVA: 0x723C3D4 Offset: 0x723C3D4 VA: 0x723C3D4
	internal void <RefreshFileinfoFileStateAfterVersionCheck>b__1(ResErrorCode error, ResDownloadType type) { }
}
