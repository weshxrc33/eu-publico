// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResHotUpdater : TSingleton<ResHotUpdater> // TypeDefIndex: 39197
{

	// Fields
	public static bool VersionToolsCompressCompulsoryAb; // 0x0
	public static bool SaveUnCompressedCompulsoryAbToPersistDir; // 0x1
	public static bool LoadLocalCompulsoryAbFromStreamDir; // 0x2
	public const string CHECK_PD_CACHE_FILE_KEY = "CHECK_PD_CACHE_FILE";
	public const string PD_CACHE_FAILED_TIMES = "PD_CACHE_INIT_FAILED_TIMES";
	public const int PD_CACHE_FAILED_MAX_TIMES = 3;
	private ResHotUpdaterContext m_Context; // 0x10
	private ResVersionInfo m_LocalVersionInfo; // 0x18
	private ResVersionInfo m_RemoteVersionInfo; // 0x20
	private Dictionary<uint, DownloadContext> m_DownloadContextMap; // 0x28
	private LinkedList<DownloadContext> m_PendingDownloadContext; // 0x30
	private ResErrorCode m_LastError; // 0x38
	[CompilerGenerated]
	private string <FakeVersion>k__BackingField; // 0x40
	public string VersionCode; // 0x48
	[CompilerGenerated]
	private string <OriginalVersion>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <NeedUpdate>k__BackingField; // 0x58
	public int FileCount; // 0x5C
	public List<string> FileException; // 0x60
	public string FileSimple; // 0x68
	public string FileHash; // 0x70
	public bool EnableUnzipLoaderReadOptimize; // 0x78
	public bool EnableResVersionInfoSaveFileOptimize; // 0x79
	public const string StreamOptionalPath = "streaming";
	public const string StreamFilePath = "streaming/fileinfo";
	public const string StreamOptionalStr = "optionalabs/";
	public const string StreamLoadSuccessPath = "contentcache/Optional/StreamOptional";
	public bool ShouldCheckABLoad; // 0x7A
	public bool ShouldCheckABExist; // 0x7B
	public bool ShouldCheckABSize; // 0x7C
	public bool ForceGetRemoteFileinfo; // 0x7D
	public string ShowCheckAbHotupdateHash; // 0x80
	private List<string> m_NeedHashCheckFiles; // 0x88
	private FileStream m_ABLoadRecordFile; // 0x90
	private StreamWriter m_ABLoadRecordWriter; // 0x98
	private HashSet<string> m_ABLoadRecordedPathes; // 0xA0
	private StringBuilder m_ABRecordPathCache; // 0xA8
	private const string ABLOADRECORD_FILEPATH = "contentcache/Optional/ABRecorder";
	private const string ExtraSoFilePath = "/font/";
	private HashSet<string> m_FileHashCodeSet; // 0xB0
	private float NextCheckTime; // 0xB8
	private bool useMultiThreadHash; // 0xBC
	private bool m_ContextInfoInited; // 0xBD
	private bool m_ClearFileInUpdateMajorVersion; // 0xBE
	private bool m_CopyAndUnzipProtect; // 0xBF
	private bool m_EnableDownloadVersionLocalFileinfoOptimize; // 0xC0
	private bool m_EnableDownloadVersionLoadLocalFileInfoOnce; // 0xC1
	public static List<uint> NeedCheckMapId; // 0x8
	private List<MapVersionInfo> m_MapVersionInfo; // 0xC8
	private bool m_HaveInitMapVersionInfo; // 0xD0
	private static Dictionary<uint, int[]> ResDownloadTypeArray; // 0x10
	protected bool m_InitFileInfoParseOptimize; // 0xD1
	protected bool m_EnableFileinfoParseOtimize; // 0xD2
	private Dictionary<string, ResHotUpdater.LocalStreamFileInfo> m_LocalStreamingFilesPathDict; // 0xD8
	private Dictionary<string, string> m_OptionalAbPathInfo; // 0xE0
	private uint m_finishedMoveFileCount; // 0xE8
	private const string LauncherLoadingIconCDNMove = "LauncherLoadingIconCDNMove";
	public uint MaxRetryCount; // 0xEC
	private const string IconCDNRelativePathInfo = "/IconCDNInfo";
	private List<string> m_InStreamingIconName; // 0xF0

	// Properties
	public ResHotUpdaterContext Context { get; }
	public ResErrorCode LastError { get; }
	public string FakeVersion { get; set; }
	public string Version { get; }
	public uint MajorVersion { get; }
	public string OptionalVersion { get; }
	public string PlatformIdentifier { get; }
	public string RemotePlatform { get; }
	public string ReleaseChannel { get; }
	public string AssetBundleManifestPath { get; }
	public string OriginalVersion { get; set; }
	public bool NeedUpdate { get; set; }
	public bool EnableDownloadVersionLocalFileinfoOptimize { get; }
	public bool EnableDownloadVersionLoadLocalFileInfoOnce { get; }
	public HashSet<string> FileHashCodeSet { get; }
	public bool ContextInfoInited { get; }

	// Methods

	// RVA: 0x721D090 Offset: 0x721D090 VA: 0x721D090
	public ResHotUpdaterContext get_Context() { }

	// RVA: 0x721D098 Offset: 0x721D098 VA: 0x721D098
	public ResErrorCode get_LastError() { }

	// RVA: 0x721D0A0 Offset: 0x721D0A0 VA: 0x721D0A0
	public void SetLastError(DownloadContext context, ResErrorCode error) { }

	[CompilerGenerated]
	// RVA: 0x721D24C Offset: 0x721D24C VA: 0x721D24C
	public string get_FakeVersion() { }

	[CompilerGenerated]
	// RVA: 0x721D254 Offset: 0x721D254 VA: 0x721D254
	public void set_FakeVersion(string value) { }

	// RVA: 0x721D25C Offset: 0x721D25C VA: 0x721D25C
	public string get_Version() { }

	// RVA: 0x721D2DC Offset: 0x721D2DC VA: 0x721D2DC
	public uint get_MajorVersion() { }

	// RVA: 0x721D2F4 Offset: 0x721D2F4 VA: 0x721D2F4
	public string get_OptionalVersion() { }

	// RVA: 0x721D354 Offset: 0x721D354 VA: 0x721D354
	public string get_PlatformIdentifier() { }

	// RVA: 0x721D398 Offset: 0x721D398 VA: 0x721D398
	public string get_RemotePlatform() { }

	// RVA: 0x721D3E4 Offset: 0x721D3E4 VA: 0x721D3E4
	public string get_ReleaseChannel() { }

	// RVA: 0x721D428 Offset: 0x721D428 VA: 0x721D428
	public string get_AssetBundleManifestPath() { }

	[CompilerGenerated]
	// RVA: 0x721D444 Offset: 0x721D444 VA: 0x721D444
	public string get_OriginalVersion() { }

	[CompilerGenerated]
	// RVA: 0x721D44C Offset: 0x721D44C VA: 0x721D44C
	private void set_OriginalVersion(string value) { }

	[CompilerGenerated]
	// RVA: 0x721D454 Offset: 0x721D454 VA: 0x721D454
	public bool get_NeedUpdate() { }

	[CompilerGenerated]
	// RVA: 0x721D45C Offset: 0x721D45C VA: 0x721D45C
	private void set_NeedUpdate(bool value) { }

	// RVA: 0x721D464 Offset: 0x721D464 VA: 0x721D464
	public bool get_EnableDownloadVersionLocalFileinfoOptimize() { }

	// RVA: 0x721D46C Offset: 0x721D46C VA: 0x721D46C
	public bool get_EnableDownloadVersionLoadLocalFileInfoOnce() { }

	// RVA: 0x721D474 Offset: 0x721D474 VA: 0x721D474
	public HashSet<string> get_FileHashCodeSet() { }

	// RVA: 0x721D510 Offset: 0x721D510 VA: 0x721D510
	public bool get_ContextInfoInited() { }

	// RVA: 0x721D518 Offset: 0x721D518 VA: 0x721D518
	public void Init(ResHotUpdaterContext context) { }

	// RVA: 0x721D62C Offset: 0x721D62C VA: 0x721D62C
	public void InitContextInfo(ResHotUpdaterContext context) { }

	// RVA: 0x721DB3C Offset: 0x721DB3C VA: 0x721DB3C
	public DownloadContext GetDownloadContextByType(ResDownloadType type) { }

	// RVA: 0x721CC08 Offset: 0x721CC08 VA: 0x721CC08
	public bool AddToPendingDownload(DownloadContext context, bool isAddFirst = false) { }

	// RVA: 0x721DC44 Offset: 0x721DC44 VA: 0x721DC44
	public void PauseDownloadByType(ResDownloadType type, bool isPause) { }

	// RVA: 0x721DC98 Offset: 0x721DC98 VA: 0x721DC98
	public void CleanTempCache(ResDownloadType type) { }

	// RVA: 0x721DE74 Offset: 0x721DE74 VA: 0x721DE74
	public void ClearSpecialSoFile() { }

	// RVA: 0x721DE78 Offset: 0x721DE78 VA: 0x721DE78
	private void ClearLocalExtraSoByPackageNameList(string packageNameList) { }

	// RVA: 0x721E1A8 Offset: 0x721E1A8 VA: 0x721E1A8
	public void ClearLocalFileInfo() { }

	// RVA: 0x721E438 Offset: 0x721E438 VA: 0x721E438
	public void ClearLocalVersionAndFileInfo() { }

	// RVA: 0x721E80C Offset: 0x721E80C VA: 0x721E80C
	public void CleanCache() { }

	// RVA: 0x721E998 Offset: 0x721E998 VA: 0x721E998
	public void StartGetLocalVersion() { }

	// RVA: 0x721EA9C Offset: 0x721EA9C VA: 0x721EA9C
	public void StartGetLocalFileInfo() { }

	// RVA: 0x721EB50 Offset: 0x721EB50 VA: 0x721EB50
	public bool InitLocalInfoWithNoCheck() { }

	// RVA: 0x721EBF0 Offset: 0x721EBF0 VA: 0x721EBF0
	public void InitGameVar(bool enableFileExistOptimize, bool should_use_internal_storage, bool enable_unzipLoader_read_optimize, bool enable_savefile_optimize, bool copyAndUnzipProtect, bool enable_load_local_fileinfo_optimize, bool enbale_downloadVersion_loadLocalFileinfo_once) { }

	// RVA: 0x721ECCC Offset: 0x721ECCC VA: 0x721ECCC
	public void StartVersionCheck(string remoteAbHotupdateAddr, string remoteAddr, string remoteVersion, bool enableAstcHotUpdate = false) { }

	// RVA: 0x721F4A0 Offset: 0x721F4A0 VA: 0x721F4A0
	public ResErrorCode GetDetailedDownloadError(string error) { }

	// RVA: 0x721F528 Offset: 0x721F528 VA: 0x721F528
	public void StartHotUpdateDownload(Action<ResErrorCode> onHotUpdateFinished) { }

	// RVA: 0x721F84C Offset: 0x721F84C VA: 0x721F84C
	public void Update(float time) { }

	// RVA: 0x721F934 Offset: 0x721F934 VA: 0x721F934
	public void ClearContextActionReference() { }

	// RVA: 0x721F99C Offset: 0x721F99C VA: 0x721F99C
	public void Clear() { }

	// RVA: 0x721FAE4 Offset: 0x721FAE4 VA: 0x721FAE4
	public static bool CheckFileTypeIsCompusoryType(ResFileType file_type) { }

	// RVA: 0x721FB00 Offset: 0x721FB00 VA: 0x721FB00
	public void WWWLoad(DownloadContext context, string path, Action<WWW, ResWWWFileLoader> onLoaded, bool isFromRemote, long totalSize = 0, bool includeVersionDir = true, ResVersionInfo.FileInfo file_info) { }

	// RVA: 0x721FEE4 Offset: 0x721FEE4 VA: 0x721FEE4
	public void Download(DownloadContext context, ResVersionInfo.FileInfo file_info, string path, Action<UnityWebRequest, ResWithTempFileLoader> onLoaded, bool isFromRemote) { }

	// RVA: 0x72204D8 Offset: 0x72204D8 VA: 0x72204D8
	public void BigFileDownload(DownloadContext context, ResVersionInfo.FileInfo file_info, string path, Action<UnityWebRequest, ResWithTempFileLoader> onLoaded) { }

	// RVA: 0x7220A10 Offset: 0x7220A10 VA: 0x7220A10
	public void Unzip(DownloadContext context, ResVersionInfo.FileInfo file_info, Action<string, ResUnzipFileLoader> onLoaded, bool addProgressSize = false, bool addFirst = false) { }

	// RVA: 0x7221158 Offset: 0x7221158 VA: 0x7221158
	public void HashExternalFile(DownloadContext context, string file_path, Action<string, ResHashFileLoader> onLoaded, bool addProgressSize = false, bool addFirst = false) { }

	// RVA: 0x7221520 Offset: 0x7221520 VA: 0x7221520
	public void AddHashExternalFileToMTQueue(DownloadContext context, string file_path, Action<string, ResHashFileLoader> onLoaded, bool addProgressSize = false, bool addFirst = false) { }

	// RVA: 0x72218C8 Offset: 0x72218C8 VA: 0x72218C8
	public void HashFile(DownloadContext context, ResVersionInfo.FileInfo file_info, Action<string, ResHashFileLoader> onLoaded, bool addProgressSize = false, bool addFirst = false) { }

	// RVA: 0x7221BA0 Offset: 0x7221BA0 VA: 0x7221BA0
	public void AddHashFileToMTQueue(DownloadContext context, ResVersionInfo.FileInfo file_info, Action<string, ResHashFileLoader> onLoaded, bool addProgressSize = false) { }

	// RVA: 0x7221E54 Offset: 0x7221E54 VA: 0x7221E54
	private string GetLocalPathByPlatform(string path, out bool is_optional) { }

	// RVA: 0x72221E8 Offset: 0x72221E8 VA: 0x72221E8
	public string ABLoaderPath() { }

	// RVA: 0x72222A0 Offset: 0x72222A0 VA: 0x72222A0
	public void InitABLoadRecordFileReady() { }

	// RVA: 0x7222500 Offset: 0x7222500 VA: 0x7222500
	public void AddABLoadRecorder(string path, bool is_from_async) { }

	// RVA: 0x72226D4 Offset: 0x72226D4 VA: 0x72226D4
	public void RemoveABLoadRecorder(string path, bool is_from_async) { }

	// RVA: 0x722286C Offset: 0x722286C VA: 0x722286C
	public AssetBundle LoadAssetBundle(string path, bool logError = true) { }

	// RVA: 0x7222EBC Offset: 0x7222EBC VA: 0x7222EBC
	public AsyncOperation LoadAssetBundleAsync(string path, bool logError = true) { }

	// RVA: 0x7222F8C Offset: 0x7222F8C VA: 0x7222F8C
	public void DeleteAb(string path) { }

	// RVA: 0x7222FDC Offset: 0x7222FDC VA: 0x7222FDC
	public string GetHotUpdateMovieUrl(ResourceID id) { }

	// RVA: 0x72231FC Offset: 0x72231FC VA: 0x72231FC
	public long GetTotalSizeInByte(ResDownloadType type = 1) { }

	// RVA: 0x722322C Offset: 0x722322C VA: 0x722322C
	public long GetTotalLoadedSizeInByte(ResDownloadType type = 1) { }

	// RVA: 0x722325C Offset: 0x722325C VA: 0x722325C
	public long GetTotalDownloadSizeInByte(ResDownloadType type = 1) { }

	// RVA: 0x7222114 Offset: 0x7222114 VA: 0x7222114
	public ResVersionInfo.FileInfo GetLocalFileInfo(string path) { }

	// RVA: 0x7223278 Offset: 0x7223278 VA: 0x7223278
	public bool ABFileExist(string ab_path) { }

	// RVA: 0x72234F0 Offset: 0x72234F0 VA: 0x72234F0
	public bool ABFileExist(ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x7222A04 Offset: 0x7222A04 VA: 0x7222A04
	public string GetLocalPathByPlatfrom(string path) { }

	// RVA: 0x7222C88 Offset: 0x7222C88 VA: 0x7222C88
	public bool CheckLocalFileSizeIsRight(string path) { }

	// RVA: 0x7220D70 Offset: 0x7220D70 VA: 0x7220D70
	public string GetLocalPathByPlatfromByFileInfo(ResVersionInfo.FileInfo fileInfo, ResVersionInfo.FileInfo.OpState targetState) { }

	// RVA: 0x7223528 Offset: 0x7223528 VA: 0x7223528
	private void ClearTempFile(string tempPath, string flagPath) { }

	// RVA: 0x7223690 Offset: 0x7223690 VA: 0x7223690
	private bool MoveTempFile(string relativePath, ResFileType type, string tempPath) { }

	// RVA: 0x7223A50 Offset: 0x7223A50 VA: 0x7223A50
	private bool SaveFile(string path, ResFileType type, byte[] content) { }

	// RVA: 0x7223E9C Offset: 0x7223E9C VA: 0x7223E9C
	private void onLocalVersionInfoLoaded(bool result) { }

	// RVA: 0x721F0B4 Offset: 0x721F0B4 VA: 0x721F0B4
	private void onRemoveVersionInfoLoaded(bool result) { }

	// RVA: 0x7224048 Offset: 0x7224048 VA: 0x7224048
	private void onLocalFileInfoLoaded_Pass(bool result) { }

	// RVA: 0x72241F4 Offset: 0x72241F4 VA: 0x72241F4
	private void onLocalFileInfoLoaded_Hotupdate(bool result) { }

	// RVA: 0x7224430 Offset: 0x7224430 VA: 0x7224430
	private void onRemoteFileInfoLoaded(bool result) { }

	// RVA: 0x7224DA0 Offset: 0x7224DA0 VA: 0x7224DA0
	public static bool IsOptionalMap(ResDownloadType type) { }

	// RVA: 0x7224DC0 Offset: 0x7224DC0 VA: 0x7224DC0
	public static ResDownloadType GetMapIdToOptionalResDownloadType(uint mapId) { }

	// RVA: 0x7224E28 Offset: 0x7224E28 VA: 0x7224E28
	public void InitMapVersionInfo(bool force = false) { }

	// RVA: 0x7225350 Offset: 0x7225350 VA: 0x7225350
	public List<MapVersionInfo> GetAllMapAvailableMapVersionInfo() { }

	// RVA: 0x7225358 Offset: 0x7225358 VA: 0x7225358
	public static ResDownloadType GetDefaultMapResType() { }

	// RVA: 0x7225360 Offset: 0x7225360 VA: 0x7225360
	public static bool IsOptionalPet(ResDownloadType type) { }

	// RVA: 0x7225370 Offset: 0x7225370 VA: 0x7225370
	public static int[] GetResFileTypeList(ResDownloadType type) { }

	// RVA: 0x7225A44 Offset: 0x7225A44 VA: 0x7225A44
	public bool GetEnableFileInfoParseOptimize() { }

	// RVA: 0x7225B38 Offset: 0x7225B38 VA: 0x7225B38
	public void SetEnableFileInfoParseOptimize(bool enableOtimize) { }

	// RVA: 0x7225BE0 Offset: 0x7225BE0 VA: 0x7225BE0
	public static int GetOptionalResDownloadTyepByFileType(ResFileType type) { }

	// RVA: 0x7224674 Offset: 0x7224674 VA: 0x7224674
	public bool CheckNeedDownloadByType(ResDownloadType type, bool useMultiThreadDownload = false) { }

	// RVA: 0x7225C04 Offset: 0x7225C04 VA: 0x7225C04
	private string ConvertSimpleName(string full_name) { }

	// RVA: 0x7226224 Offset: 0x7226224 VA: 0x7226224
	private void NotifyFileHashed(DownloadContext context, string hash_code, ResHashFileLoader hashFileLoader) { }

	// RVA: 0x7226500 Offset: 0x7226500 VA: 0x7226500
	private void NotifyFileHashedForHashCheck(DownloadContext context, string hash_code, ResHashFileLoader hashFileLoader, ResVersionInfo.FileInfo fileInfo) { }

	// RVA: 0x72268F8 Offset: 0x72268F8 VA: 0x72268F8
	public void FinalHash() { }

	// RVA: 0x722693C Offset: 0x722693C VA: 0x722693C
	private void NotifyFileUnZiped(DownloadContext context, string hash_code, ResUnzipFileLoader unzip_loader) { }

	// RVA: 0x7227078 Offset: 0x7227078 VA: 0x7227078
	private void NotifyFileDownloaded(ResErrorCode result, DownloadContext context, ResFileLoader loader) { }

	// RVA: 0x72271DC Offset: 0x72271DC VA: 0x72271DC
	public ResErrorCode SaveVersionInfo(ResDownloadType type) { }

	// RVA: 0x721F7AC Offset: 0x721F7AC VA: 0x721F7AC
	public void StartDownloadContextByType(uint[] type_list, Action<ResErrorCode, ResDownloadType> onDownloadFinished) { }

	// RVA: 0x72272A4 Offset: 0x72272A4 VA: 0x72272A4
	public void StartDownloadContextByType(ResDownloadType type, Action<ResErrorCode, ResDownloadType> onDownloadFinished) { }

	// RVA: 0x722745C Offset: 0x722745C VA: 0x722745C
	public void CheckHashFile(float cool_down_time = 0, ResDownloadType type = 1, Action<ResErrorCode, ResDownloadType> finished_callback) { }

	// RVA: 0x7227B68 Offset: 0x7227B68 VA: 0x7227B68
	public void HashPDCacheFiles(bool multiThreadHash = false) { }

	// RVA: 0x7227B6C Offset: 0x7227B6C VA: 0x7227B6C
	public bool CheckCopyAndUnzipFile(ResDownloadType type = 1, bool multiThreadHash = false) { }

	// RVA: 0x72282F0 Offset: 0x72282F0 VA: 0x72282F0
	private void LoadLocalAPKFile(DownloadContext context, ResVersionInfo.FileInfo fi, Action<string, ResUnzipFileLoader> onUnzipLoaded) { }

	// RVA: 0x72284FC Offset: 0x72284FC VA: 0x72284FC
	private bool CheckFileinfoExist(ResVersionInfo.FileInfo file_info) { }

	// RVA: 0x7228520 Offset: 0x7228520 VA: 0x7228520
	private bool CheckFileNeedHashCheckForNewDownload(ResVersionInfo.FileInfo fi, DownloadContext context) { }

	// RVA: 0x7228890 Offset: 0x7228890 VA: 0x7228890
	private void MultiTreadHashCheck(ResVersionInfo.FileInfo fi, DownloadContext context, Action<string, ResHashFileLoader> onHashFiled, bool multiThreadHash = false) { }

	// RVA: 0x7228840 Offset: 0x7228840 VA: 0x7228840
	private void MultiTreadHashCheckForForceHashCheck(ResVersionInfo.FileInfo fi, DownloadContext context, Action<string, ResHashFileLoader> onHashFiled, bool multiThreadHash = false) { }

	// RVA: 0x7228A74 Offset: 0x7228A74 VA: 0x7228A74
	public void BeginMTHashFinish() { }

	// RVA: 0x7228AB0 Offset: 0x7228AB0 VA: 0x7228AB0
	public void WaitForMTHashFinish() { }

	// RVA: 0x7228B5C Offset: 0x7228B5C VA: 0x7228B5C
	public bool ParseLocalStreamFile(string context) { }

	// RVA: 0x7229064 Offset: 0x7229064 VA: 0x7229064
	public void LoadStreamingFileInfo(DownloadContext context, Action<WWW, ResWWWFileLoader> onLoaded) { }

	// RVA: 0x7229280 Offset: 0x7229280 VA: 0x7229280
	public void CleanStreamOptionalCache() { }

	// RVA: 0x7229430 Offset: 0x7229430 VA: 0x7229430
	public bool CheckNeedLoadFormStreamingOptional() { }

	// RVA: 0x72294E4 Offset: 0x72294E4 VA: 0x72294E4
	public void LoadStreamingOptional() { }

	// RVA: 0x72295EC Offset: 0x72295EC VA: 0x72295EC
	public void LoadLocalOptionalStreamInfo() { }

	// RVA: 0x7229768 Offset: 0x7229768 VA: 0x7229768
	public bool CopyStreamingOptional(DownloadContext download_context) { }

	// RVA: 0x7229A58 Offset: 0x7229A58 VA: 0x7229A58
	public void WWWLoadLocalStreamingOptional(DownloadContext context, string path, Action<WWW, ResWWWFileLoader> onLoaded, long totalSize = 0, bool includeVersionDir = true, ResVersionInfo.FileInfo file_info) { }

	// RVA: 0x7229CDC Offset: 0x7229CDC VA: 0x7229CDC
	public bool SaveStreamingOptionalFile(string fileInfoFullName, byte[] content) { }

	// RVA: 0x722A3A0 Offset: 0x722A3A0 VA: 0x722A3A0
	private void RefreshFinishedFileCount() { }

	// RVA: 0x722A494 Offset: 0x722A494 VA: 0x722A494
	private bool CheckPlayerHaveMoveStreamingIcon() { }

	// RVA: 0x722A530 Offset: 0x722A530 VA: 0x722A530
	public void MoveStreamingIconIntoCache() { }

	// RVA: 0x722A6F8 Offset: 0x722A6F8 VA: 0x722A6F8
	private void LoadIconCDNStreamingFileInfo(DownloadContext context, Action<WWW, ResWWWFileLoader> onloaded) { }

	// RVA: 0x722A938 Offset: 0x722A938 VA: 0x722A938
	private bool ParseLocalStreamIconFile(string context) { }

	// RVA: 0x722AB3C Offset: 0x722AB3C VA: 0x722AB3C
	private bool CopyStreamingIconCDN(DownloadContext download_context) { }

	// RVA: 0x722AE44 Offset: 0x722AE44 VA: 0x722AE44
	private bool SaveStreamingIconCDNToCDNCache(string iconNameWithSurffix, byte[] content) { }

	// RVA: 0x722B2A4 Offset: 0x722B2A4 VA: 0x722B2A4
	public void .ctor() { }

	// RVA: 0x722B40C Offset: 0x722B40C VA: 0x722B40C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x722B83C Offset: 0x722B83C VA: 0x722B83C
	private void <StartHotUpdateDownload>b__99_0(ResErrorCode result, ResDownloadType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LocalStreamFileInfo : ResVersionInfo.FileInfo // TypeDefIndex: 39185
{

	// Fields
	public string LocalPath; // 0xA0

	// Methods

	// RVA: 0x722B984 Offset: 0x722B984 VA: 0x722B984
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass154_0 // TypeDefIndex: 39186
{

	// Fields
	public DownloadContext context; // 0x10
	public ResHotUpdater <>4__this; // 0x18

	// Methods

	// RVA: 0x722B98C Offset: 0x722B98C VA: 0x722B98C
	public void .ctor() { }

	// RVA: 0x722B994 Offset: 0x722B994 VA: 0x722B994
	internal void <CheckNeedDownloadByType>b__0(UnityWebRequest www, ResWithTempFileLoader loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass160_0 // TypeDefIndex: 39187
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext context; // 0x18

	// Methods

	// RVA: 0x722BE5C Offset: 0x722BE5C VA: 0x722BE5C
	public void .ctor() { }

	// RVA: 0x722BE64 Offset: 0x722BE64 VA: 0x722BE64
	internal void <NotifyFileDownloaded>b__0(string hashCode, ResUnzipFileLoader unzip_loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass164_0 // TypeDefIndex: 39188
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext context; // 0x18
	public Action<ResErrorCode, ResDownloadType> finished_callback; // 0x20

	// Methods

	// RVA: 0x722BE90 Offset: 0x722BE90 VA: 0x722BE90
	public void .ctor() { }

	// RVA: 0x722BE98 Offset: 0x722BE98 VA: 0x722BE98
	internal void <CheckHashFile>b__0(string hashCode, ResHashFileLoader hash_loader) { }

	// RVA: 0x722BEC4 Offset: 0x722BEC4 VA: 0x722BEC4
	internal void <CheckHashFile>b__1(ResErrorCode error_code, ResDownloadType download_type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass166_0 // TypeDefIndex: 39189
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext context; // 0x18

	// Methods

	// RVA: 0x722BF30 Offset: 0x722BF30 VA: 0x722BF30
	public void .ctor() { }

	// RVA: 0x722BF38 Offset: 0x722BF38 VA: 0x722BF38
	internal void <CheckCopyAndUnzipFile>b__0(string hashCode, ResUnzipFileLoader unzip_loader) { }

	// RVA: 0x722BF64 Offset: 0x722BF64 VA: 0x722BF64
	internal void <CheckCopyAndUnzipFile>b__1(string hashCode, ResHashFileLoader hash_loader) { }

	// RVA: 0x722BF90 Offset: 0x722BF90 VA: 0x722BF90
	internal void <CheckCopyAndUnzipFile>b__2(string hashCode, ResHashFileLoader hash_loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 39190
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext context; // 0x18
	public ResVersionInfo.FileInfo fi; // 0x20
	public Action<string, ResUnzipFileLoader> onUnzipLoaded; // 0x28

	// Methods

	// RVA: 0x722BFC0 Offset: 0x722BFC0 VA: 0x722BFC0
	public void .ctor() { }

	// RVA: 0x722BFC8 Offset: 0x722BFC8 VA: 0x722BFC8
	internal void <LoadLocalAPKFile>b__0(WWW www, ResWWWFileLoader loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass181_0 // TypeDefIndex: 39191
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext download_context; // 0x18

	// Methods

	// RVA: 0x722C388 Offset: 0x722C388 VA: 0x722C388
	public void .ctor() { }

	// RVA: 0x722C390 Offset: 0x722C390 VA: 0x722C390
	internal void <LoadStreamingOptional>b__0(WWW www, ResWWWFileLoader loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass183_0 // TypeDefIndex: 39192
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext download_context; // 0x18

	// Methods

	// RVA: 0x722C5A0 Offset: 0x722C5A0 VA: 0x722C5A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass183_1 // TypeDefIndex: 39193
{

	// Fields
	public ResHotUpdater.LocalStreamFileInfo streamfileinfo; // 0x10
	public ResHotUpdater.<>c__DisplayClass183_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x722C5A8 Offset: 0x722C5A8 VA: 0x722C5A8
	public void .ctor() { }

	// RVA: 0x722C5B0 Offset: 0x722C5B0 VA: 0x722C5B0
	internal void <CopyStreamingOptional>b__0(WWW www, ResWWWFileLoader loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass193_0 // TypeDefIndex: 39194
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext download_context; // 0x18

	// Methods

	// RVA: 0x722C838 Offset: 0x722C838 VA: 0x722C838
	public void .ctor() { }

	// RVA: 0x722C840 Offset: 0x722C840 VA: 0x722C840
	internal void <MoveStreamingIconIntoCache>b__0(WWW www, ResWWWFileLoader loader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass196_0 // TypeDefIndex: 39195
{

	// Fields
	public ResHotUpdater <>4__this; // 0x10
	public DownloadContext download_context; // 0x18

	// Methods

	// RVA: 0x722C960 Offset: 0x722C960 VA: 0x722C960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass196_1 // TypeDefIndex: 39196
{

	// Fields
	public string iconName; // 0x10
	public ResHotUpdater.<>c__DisplayClass196_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x722C968 Offset: 0x722C968 VA: 0x722C968
	public void .ctor() { }

	// RVA: 0x722C970 Offset: 0x722C970 VA: 0x722C970
	internal void <CopyStreamingIconCDN>b__0(WWW www, ResWWWFileLoader loader) { }
}
