// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NetworkDownloadEngine : MonoBehaviour // TypeDefIndex: 39302
{

	// Fields
	public static string CDNAddr; // 0x0
	public static bool OpenCDNDownloadSupportAstc; // 0x8
	public static uint LoadImmediatelyTimeout; // 0xC
	public static int DefaultTextureSize; // 0x10
	protected const long HTTP_OK = 200;
	protected const long HTTP_PartialOK = 206;
	protected const long HTTP_FORBIDDEN = 403;
	protected const long HTTP_NOT_FOUND = 404;
	private static NetworkDownloadEngine _instance; // 0x18
	private static int MAX_TEXTURE_SIZE; // 0x20
	private const int MAX_TEXTURE_SIZE_MB = 1048576;
	private static int MAX_DATA_SIZE; // 0x24
	private const int KTX_HEADER_SIZE = 12;
	private const int PVR_HEADER_SIZE = 52;
	private const int ASTC_HEADER_SIZE = 16;
	private const int FF_TAIL_LENGTH = 8;
	public const string REGEX_TEXTURE_END = "\\.((png?$)|(jpg?$)|(ktx?$)|(pvr?$)|(astc?$))";
	public const string REGEX_PLATFORM_TEXTURE_SURFFIX = "\\.(ff)?$";
	public const string REGEX_PLATFORM_TEXTURE_SURFFIX_EXTEND = "\\.(ff_extend)?$";
	public const string REGEX_PLATFORM_TEXTURE_ZIP_SURFFIX = "\\.(zip)?$";
	public const string REGEX_PLATFORM_TEXTURE_LOBBY_SURFFIX = "\\.(lobby)?$";
	public const string REGEX_ABSOLUTE_URL_SURFFIX = "^((https://)|(http://))";
	public const string REGEX_TEXTURE_CONTAIN_FF = "(.*_ffsize_)(\\d+)_(\\d+)(.*)";
	public const string STR_TEXTURE_CONTAIN_FF_SIZE = "_ffsize_";
	public const string STR_TEXTURE_KTX_END = ".ktx";
	public const string STR_TEXTURE_ASTC_END = ".astc";
	public const string STR_TEXTURE_JPG_END = ".jpg";
	public const string STR_TEXTURE_PNG_END = ".png";
	public const string STR_TEXTURE_PVR_END = ".pvr";
	public const string STR_PLATFORM_TEXTURE_SURFFIX = ".ff";
	public const string STR_PLATFORM_TEXTURE_SURFFIX_EXTEND = ".ff_extend";
	public const string STR_PLATFORM_TEXTURE_ZIP_SURFFIX = ".zip";
	public const string STR_PLATFORM_TEXTURE_LOBBY_SURFFIX = ".lobby";
	public const string STR_ABSOLUTE_URL_HTTP_SURFFIX = "http";
	private string m_CurrentVersionFolder; // 0x20
	private string ICONCDN_FLOADER; // 0x28
	private const string IMAGECAHCE_FOLDER = "ImageCache";
	private const string PREF_KEY_CURRENTVERSIONFOLDER = "CurrentVersionFolder";
	private const string PREF_KEY_CDNTEXTURESTROAGE = "CDNTextureStroage";
	private const string ZIPCAHCE_FOLDER = "zip";
	public static int MAX_MULTI_DOWNLOAD; // 0x28
	public static int MAX_MULTI_CDNICON_DOWNLOAD; // 0x2C
	public static int MAX_LOAD_CDN_NUM; // 0x30
	public static int MAX_PRELOAD_NUM; // 0x34
	public static int MIN_DOWNLOAD_CDN_SIZEBYTES; // 0x38
	public const string DOWNLOADED_CDNIMAGE_CACHE_KEY = "DownloadedCDNImageCacheKey";
	private Dictionary<string, ResultTextureInfo> m_LoadedImageCache; // 0x30
	private List<string> m_NeedRemoveFromCacheUrl; // 0x38
	private const uint LOW_MEMORY_LEVEL = 0;
	private Queue<NetworkDownloadEngine.DownloadTextureInfo> m_NeedDownloadUrls; // 0x40
	private Queue<NetworkDownloadEngine.DownloadTextureInfo> m_NeedDownloadCDNICONUrls; // 0x48
	private Queue<NetworkDownloadEngine.DownloadTextureInfo> m_NeedPreDownloadCDNIconUrls; // 0x50
	private Queue<NetworkDownloadEngine.DownloadTextureInfo> m_NeedLoadUrls; // 0x58
	private HashSet<NetworkDownloadEngine.DownloadTextureInfo> m_RunningDownloadUrls; // 0x60
	private HashSet<UnityWebRequest> m_RunningOptimizedRequests; // 0x68
	private bool m_EnableCNDDownloadHandlerSafeRelease; // 0x70
	private static bool m_CDNSupportASTC; // 0x3C
	private int m_DownloadRecordNum; // 0x74
	private int m_DownloadCDNRecordNum; // 0x78
	private int m_LoadRecordNum; // 0x7C
	private int m_PreLoadRecordNum; // 0x80
	private string image_CachePath; // 0x88
	private string image_ZipCachePath; // 0x90
	private string image_Icon_CachePath; // 0x98
	private static readonly ulong PTR_SIZE_2; // 0x40
	private static readonly ulong PTR_SIZE_3; // 0x48
	private static readonly ulong PTR_SIZE_4; // 0x50
	private byte[] GIF_FILE_HEAD; // 0xA0
	private Dictionary<string, List<NetworkDownloadEngine.OnDowloadFinished>> m_DownloadCallbackDictionary; // 0xA8
	private Dictionary<string, List<NetworkDownloadEngine.OnDownloadFailed>> m_DownloadFailCallbackDictionary; // 0xB0
	private static readonly HashSet<string> s_LowResUnavailableUrls; // 0x58
	private const int MAX_LOWRES_UNAVAILABLE_CACHE = 512;
	private const string STR_LOW_RES_SUFFIX = "_lowest";
	private static int s_UseLowResCDNImageCached; // 0x60
	private static readonly int[] PNG_HEADER; // 0x68
	private static readonly int[] KTX_HEADER; // 0x70
	private static readonly int[] ASTC_HEADER; // 0x78
	private static readonly int[] PVR_HEADER; // 0x80
	private static byte[] ShortPaddingBuffer; // 0x88
	private static byte[] m_WriteFileBuffer; // 0x90
	private List<NetworkDownloadEngine.OnDowloadFinished> m_DownloadFinishedTempCallBackList; // 0xB8

	// Properties
	public static NetworkDownloadEngine Instance { get; }
	public string ImageCachePath { get; }
	public string ImageIconCDNCachePath { get; }
	public string ImageZipCachePath { get; }

	// Methods

	// RVA: 0x72A5F68 Offset: 0x72A5F68 VA: 0x72A5F68
	public static NetworkDownloadEngine get_Instance() { }

	// RVA: 0x72A855C Offset: 0x72A855C VA: 0x72A855C
	public string get_ImageCachePath() { }

	// RVA: 0x72A8820 Offset: 0x72A8820 VA: 0x72A8820
	public string get_ImageIconCDNCachePath() { }

	// RVA: 0x72A8998 Offset: 0x72A8998 VA: 0x72A8998
	public string get_ImageZipCachePath() { }

	// RVA: 0x72A818C Offset: 0x72A818C VA: 0x72A818C
	private void Init() { }

	// RVA: 0x72A9058 Offset: 0x72A9058 VA: 0x72A9058
	public void InitGamvarDef(float androidCDNTextureStroage, float iosCDNTextureStroage, bool enableCNDDownloadHandlerSafeRelease) { }

	// RVA: 0x72A91D0 Offset: 0x72A91D0 VA: 0x72A91D0
	private void OnDisable() { }

	// RVA: 0x72A9880 Offset: 0x72A9880 VA: 0x72A9880
	private void OnDestroy() { }

	// RVA: 0x72A86EC Offset: 0x72A86EC VA: 0x72A86EC
	private void GenerateCurrentVersionFolder() { }

	// RVA: 0x72A99D4 Offset: 0x72A99D4 VA: 0x72A99D4
	public bool CheckImageLoadSuccess(string url, bool useOriginUrl = false, ETextureUsageType textureType = 0) { }

	// RVA: 0x72A8B30 Offset: 0x72A8B30 VA: 0x72A8B30
	private void ClearCacheByVersion() { }

	// RVA: 0x72A9DB4 Offset: 0x72A9DB4 VA: 0x72A9DB4
	public void ClearIconCDNCache() { }

	// RVA: 0x72A9F5C Offset: 0x72A9F5C VA: 0x72A9F5C
	public void SetIconMAXDownloadNum(int num) { }

	// RVA: 0x72A9BD8 Offset: 0x72A9BD8 VA: 0x72A9BD8
	private void DeleteCacheWalker(DirectoryInfo folderInfo) { }

	[IDTag(1)]
	// RVA: 0x72AA028 Offset: 0x72AA028 VA: 0x72AA028
	public string GetDownloadedImageFileName(string name) { }

	[IDTag(0)]
	// RVA: 0x72AA0C4 Offset: 0x72AA0C4 VA: 0x72AA0C4
	public string GetDownloadedImageFileName(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72A63FC Offset: 0x72A63FC VA: 0x72A63FC
	public string GetModifyUrl(string url, ref ETextureInfoFormat format, bool useOrigin = false, ETextureUsageType textureType = 0) { }

	// RVA: 0x72AAAB4 Offset: 0x72AAAB4 VA: 0x72AAAB4
	public static void RefreshLowResCDNImageState() { }

	// RVA: 0x72AAB68 Offset: 0x72AAB68 VA: 0x72AAB68
	public static bool IsLowResCDNImageDevice() { }

	// RVA: 0x72AADD0 Offset: 0x72AADD0 VA: 0x72AADD0
	public static bool ShouldUseLowResCDNImage() { }

	// RVA: 0x72AAC8C Offset: 0x72AAC8C VA: 0x72AAC8C
	private static bool IsLowMemoryDeviceForLowResImage() { }

	// RVA: 0x72AAEC0 Offset: 0x72AAEC0 VA: 0x72AAEC0
	public static bool IsLowResCandidateUrl(string url, ETextureUsageType textureType) { }

	// RVA: 0x72AB1A8 Offset: 0x72AB1A8 VA: 0x72AB1A8
	private static bool TryGetLowResInsertIndex(string url, out int insertIndex) { }

	// RVA: 0x72AB2F4 Offset: 0x72AB2F4 VA: 0x72AB2F4
	public static string BuildLowResUrl(string url) { }

	// RVA: 0x72AB418 Offset: 0x72AB418 VA: 0x72AB418
	private string ResolveLowResUrlCore(string originUrl, ETextureUsageType textureType, bool isCdnIcon, bool useOriginUrl) { }

	// RVA: 0x72AB57C Offset: 0x72AB57C VA: 0x72AB57C
	private bool ApplyLowResPolicy(NetworkDownloadEngine.DownloadTextureInfo info, bool useOriginUrl) { }

	// RVA: 0x72ABA00 Offset: 0x72ABA00 VA: 0x72ABA00
	private static void MarkLowResRequest(NetworkDownloadEngine.DownloadTextureInfo info, string lowUrl) { }

	// RVA: 0x72ABA7C Offset: 0x72ABA7C VA: 0x72ABA7C
	private static void RestoreLowResLogicalSize(NetworkDownloadEngine.DownloadTextureInfo info, Texture2D texture, ref int logicalWidth, ref int logicalHeight) { }

	// RVA: 0x72AB790 Offset: 0x72AB790 VA: 0x72AB790
	private bool HasImageCache(NetworkDownloadEngine.DownloadTextureInfo info, bool lowResSlot) { }

	// RVA: 0x72ABC28 Offset: 0x72ABC28 VA: 0x72ABC28
	private void DeleteCachedImageFile(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72AC1A8 Offset: 0x72AC1A8 VA: 0x72AC1A8
	private bool TryRecoverFromInvalidLocalImage(NetworkDownloadEngine.DownloadTextureInfo info, ResultTextureInfo invalidTexture, bool decodeFailed) { }

	// RVA: 0x72ACA94 Offset: 0x72ACA94 VA: 0x72ACA94
	private static string GetDownloadUrl(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72ACB18 Offset: 0x72ACB18 VA: 0x72ACB18
	private static bool IsLowResMissingResponse(NetworkDownloadEngine.DownloadTextureInfo info, long responseCode) { }

	// RVA: 0x72AC34C Offset: 0x72AC34C VA: 0x72AC34C
	private static bool TryFallbackToOriginUrl(NetworkDownloadEngine.DownloadTextureInfo info, bool forceFallback) { }

	// RVA: 0x72AC6C4 Offset: 0x72AC6C4 VA: 0x72AC6C4
	private void RequeueDownloadAfterFallback(NetworkDownloadEngine.DownloadTextureInfo info) { }

	[IDTag(1)]
	// RVA: 0x72ACD5C Offset: 0x72ACD5C VA: 0x72ACD5C
	public void RegisterDownloadTexture(string url, float targetWidth, float targetHeight, NetworkDownloadEngine.OnDowloadFinished finishedCallBack, bool needCache, NetworkDownloadEngine.OnDownloadFailed failedCallBack, bool isReadable = false, bool sameToLastUrl = false, uint endTime = 520093696, bool useOriginUrl = false, ETextureUsageType textureUsageType = 0, bool loadImmediately = false) { }

	[IDTag(0)]
	// RVA: 0x72AEA34 Offset: 0x72AEA34 VA: 0x72AEA34
	public void RegisterDownloadTexture(DownloadTextureReqInfo reqInfo) { }

	// RVA: 0x72AD8A4 Offset: 0x72AD8A4 VA: 0x72AD8A4
	private bool CheckUrlIsDownloading(string url) { }

	[IDTag(1)]
	// RVA: 0x72AF264 Offset: 0x72AF264 VA: 0x72AF264
	public void DownloadMultiTextures(List<string> url_list, bool needCache = false, List<uint> end_timeList) { }

	[IDTag(0)]
	// RVA: 0x72AF6DC Offset: 0x72AF6DC VA: 0x72AF6DC
	public void DownloadMultiTextures(List<NetworkDownloadEngine.DownloadTextureInfo> downloadMutileInfos) { }

	// RVA: 0x72AFA58 Offset: 0x72AFA58 VA: 0x72AFA58
	public bool CheckUrlNeedDownload(string url, uint endTime = 520158976, bool useOrigin = false) { }

	[IDTag(1)]
	// RVA: 0x72AFC88 Offset: 0x72AFC88 VA: 0x72AFC88
	private bool CheckIsNeedDownload(string url, uint endTime = 520093696, bool isIconCDN = false) { }

	[IDTag(0)]
	// RVA: 0x72ACCE4 Offset: 0x72ACCE4 VA: 0x72ACCE4
	private bool CheckIsNeedDownload(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72AFDD4 Offset: 0x72AFDD4 VA: 0x72AFDD4
	public void UnRegisterCallBack(string url, NetworkDownloadEngine.OnDowloadFinished download_callback, bool useOriginalUrl, NetworkDownloadEngine.OnDownloadFailed download_failedCallBack, bool unRegisterInDestory = false, bool forceClear = false, bool releaseUnused = false, ETextureUsageType textureUsageType = 0) { }

	// RVA: 0x72B0118 Offset: 0x72B0118 VA: 0x72B0118
	public void ReleaseUnuserCdnTexture(bool forceClear = false) { }

	// RVA: 0x72AF5EC Offset: 0x72AF5EC VA: 0x72AF5EC
	public bool NeedClearCDN() { }

	// RVA: 0x72B05E0 Offset: 0x72B05E0 VA: 0x72B05E0
	public void ClearImageTextureCache(EClearTextureCacheType type) { }

	// RVA: 0x72A9328 Offset: 0x72A9328 VA: 0x72A9328
	private void StopCDNCoroutines(EClearTextureCacheType type) { }

	// RVA: 0x72B0E88 Offset: 0x72B0E88 VA: 0x72B0E88
	private void ReleaseOptimizedRequest(UnityWebRequest request) { }

	// RVA: 0x72B112C Offset: 0x72B112C VA: 0x72B112C
	public void ClearLoadedTextureCache() { }

	// RVA: 0x72B15B0 Offset: 0x72B15B0 VA: 0x72B15B0
	public static void gunZipData(byte[] data, string filePath) { }

	[IteratorStateMachine]
	// RVA: 0x72B1748 Offset: 0x72B1748 VA: 0x72B1748
	private IEnumerator DownloadImage(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72B1820 Offset: 0x72B1820 VA: 0x72B1820
	private bool CheckIsGIFFormat(byte[] data) { }

	// RVA: 0x72B18F4 Offset: 0x72B18F4 VA: 0x72B18F4
	private string CreateFolderWithEndTimeAndPath(uint timeStamp, string cachePath) { }

	// RVA: 0x72A9AD0 Offset: 0x72A9AD0 VA: 0x72A9AD0
	private void DeleteDownloadedCDNImageCacheInfoData() { }

	// RVA: 0x72A8D6C Offset: 0x72A8D6C VA: 0x72A8D6C
	private void DeleteDownloadedCDNImageCacheData() { }

	// RVA: 0x72B1BC0 Offset: 0x72B1BC0 VA: 0x72B1BC0
	private TextureFormat CheckTextureFormatWithBytesAndUrl(byte[] bytes, NetworkDownloadEngine.DownloadTextureInfo info, out bool isPngOrJpeg) { }

	[IDTag(0)]
	// RVA: 0x72B2340 Offset: 0x72B2340 VA: 0x72B2340
	private bool CheckDataHeaderIsPvr(byte[] data) { }

	[IDTag(1)]
	// RVA: 0x72B24B8 Offset: 0x72B24B8 VA: 0x72B24B8
	private bool CheckDataHeaderIsPvr(IntPtr p, int data_size) { }

	// RVA: 0x72B21D8 Offset: 0x72B21D8 VA: 0x72B21D8
	private TextureFormat CheckDataHeaderIsEtc(byte[] data) { }

	// RVA: 0x72B26A0 Offset: 0x72B26A0 VA: 0x72B26A0
	private bool CheckHeaderDataisEtc(IntPtr p, int download_size) { }

	[IDTag(0)]
	// RVA: 0x72B1F9C Offset: 0x72B1F9C VA: 0x72B1F9C
	private TextureFormat CheckDataHeadIsAstc(byte[] bytes) { }

	[IDTag(1)]
	// RVA: 0x72B2890 Offset: 0x72B2890 VA: 0x72B2890
	private TextureFormat CheckDataHeadIsAstc(IntPtr p, int download_size) { }

	// RVA: 0x72B2B50 Offset: 0x72B2B50 VA: 0x72B2B50
	private ResultTextureInfo CreateTexture2DWithByte(byte[] data, NetworkDownloadEngine.DownloadTextureInfo info) { }

	[IDTag(1)]
	// RVA: 0x72B4590 Offset: 0x72B4590 VA: 0x72B4590
	private bool GetModifyTextureSizeForFF(string url, IntPtr shared_data, int download_size, int texture_size, ETextureType ffType, ETextureUsageType type, out int FFwidth, out int FFheight, out TextureSizeOtherInfo OtherInfo) { }

	// RVA: 0x72B4AF0 Offset: 0x72B4AF0 VA: 0x72B4AF0
	private int GetSharedShortDataInfoBySizeWithDataIndex(IntPtr shared_data, int data_size, int data_index) { }

	[IDTag(0)]
	// RVA: 0x72B4298 Offset: 0x72B4298 VA: 0x72B4298
	private bool GetModifyTextureSizeForFF(string url, byte[] data, int texture_size, ETextureType ffType, ETextureUsageType usageType, out int FFwidth, out int FFheight, out TextureSizeOtherInfo OtherInfo) { }

	// RVA: 0x72B4C90 Offset: 0x72B4C90 VA: 0x72B4C90
	private int GetArrayShortDataInfoBySizeWithDataIndex(byte[] data, int data_index) { }

	// RVA: 0x72B48E8 Offset: 0x72B48E8 VA: 0x72B48E8
	public bool GetModifyTextureSizeForFFFromUrl(string url, out int width, out int height) { }

	[IteratorStateMachine]
	// RVA: 0x72B4DE0 Offset: 0x72B4DE0 VA: 0x72B4DE0
	private IEnumerator LoadLocalImage(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72ADE74 Offset: 0x72ADE74 VA: 0x72ADE74
	private bool LoadLocalImage_Immediately(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72B4EB8 Offset: 0x72B4EB8 VA: 0x72B4EB8
	private void NotifyTextureCreate(NetworkDownloadEngine.DownloadTextureInfo info, ResultTextureInfo textureInfo) { }

	// RVA: 0x72B5234 Offset: 0x72B5234 VA: 0x72B5234
	private TextureFormat CheckTextureFormatWithPtrAndUrl(IntPtr bytes, int download_size, NetworkDownloadEngine.DownloadTextureInfo info, out bool isEffectiveRGB32) { }

	// RVA: 0x72B56C4 Offset: 0x72B56C4 VA: 0x72B56C4
	private ResultTextureInfo CreateTexture2DWithSharedData(IntPtr shared_data, int download_size, NetworkDownloadEngine.DownloadTextureInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x72B6B34 Offset: 0x72B6B34 VA: 0x72B6B34
	private IEnumerator DownloadImage_Optimized(NetworkDownloadEngine.DownloadTextureInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x72B6C0C Offset: 0x72B6C0C VA: 0x72B6C0C
	private IEnumerator LoadLocalImage_Optimized(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72B6CE4 Offset: 0x72B6CE4 VA: 0x72B6CE4
	private void LateUpdate() { }

	// RVA: 0x72AC584 Offset: 0x72AC584 VA: 0x72AC584
	private void RemoveFromRuningDownloadQueue(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72B73A4 Offset: 0x72B73A4 VA: 0x72B73A4
	public bool CheckUrlIsInLoadOrDownload(string url) { }

	// RVA: 0x72ACBC4 Offset: 0x72ACBC4 VA: 0x72ACBC4
	public static ETextureType CheckIsFFImageUrl(string url) { }

	// RVA: 0x72AA298 Offset: 0x72AA298 VA: 0x72AA298
	public static string CheckAndModifyUrlWithPlatFormSuffix(string url, ref ETextureInfoFormat format, ETextureUsageType eTextureType) { }

	// RVA: 0x72AB11C Offset: 0x72AB11C VA: 0x72AB11C
	public static bool IsZip(string url) { }

	// RVA: 0x72AA8B0 Offset: 0x72AA8B0 VA: 0x72AA8B0
	public static string FixedUrlWithRelativePath(string url) { }

	// RVA: 0x72B3CD0 Offset: 0x72B3CD0 VA: 0x72B3CD0
	private void RecordCDNDownloadFailedInfo(NetworkDownloadEngine.DownloadTextureInfo info, long responseCode, string fail_reason) { }

	// RVA: 0x72AC808 Offset: 0x72AC808 VA: 0x72AC808
	public void AddCDNDownfailEvent(NetworkDownloadEngine.DownloadTextureInfo info) { }

	// RVA: 0x72AD600 Offset: 0x72AD600 VA: 0x72AD600
	private bool ProcessDownloadfinishedCallBack(List<NetworkDownloadEngine.OnDowloadFinished> downloadFinishedCallBack, ResultTextureInfo resultTexture) { }

	[IDTag(0)]
	// RVA: 0x72B4068 Offset: 0x72B4068 VA: 0x72B4068
	private int CalAstcSizeByHeader(byte[] data, out int width, out int height) { }

	[IDTag(1)]
	// RVA: 0x72B68AC Offset: 0x72B68AC VA: 0x72B68AC
	private int CalAstcSizeByHeader(IntPtr p, int download_size, out int width, out int height) { }

	[IDTag(0)]
	// RVA: 0x72B3AB0 Offset: 0x72B3AB0 VA: 0x72B3AB0
	private int CalETCSizeByHeader(byte[] data, out int width, out int height, out int data_index) { }

	[IDTag(1)]
	// RVA: 0x72B6360 Offset: 0x72B6360 VA: 0x72B6360
	private int CalETCSizeByHeader(IntPtr p, int data_size, out int width, out int height, out int data_index) { }

	[IDTag(0)]
	// RVA: 0x72B3E54 Offset: 0x72B3E54 VA: 0x72B3E54
	private int CalPvrSizeByHeader(byte[] data, out int width, out int height, out int meta_data_size) { }

	[IDTag(1)]
	// RVA: 0x72B6624 Offset: 0x72B6624 VA: 0x72B6624
	private int CalPvrSizeByHeader(IntPtr p, int data_size, out int width, out int height, out int meta_data_size) { }

	// RVA: 0x72A6C6C Offset: 0x72A6C6C VA: 0x72A6C6C
	public void DeleteSpecificUrlLoadedCache(string url) { }

	// RVA: 0x72A6DEC Offset: 0x72A6DEC VA: 0x72A6DEC
	public void DeleteSpecificUrlLocalCache(string url, bool useOriginal = false, ETextureUsageType textureType = 0, uint endTime = 533200896) { }

	// RVA: 0x72ABEE0 Offset: 0x72ABEE0 VA: 0x72ABEE0
	public string GetLocalCDNURLPath(NetworkDownloadEngine.DownloadTextureInfo info, bool forWebRequest) { }

	// RVA: 0x72B769C Offset: 0x72B769C VA: 0x72B769C
	private void WriteSharedDataToFileStream(IntPtr sharedData, int dataSize, FileStream fileStream) { }

	// RVA: 0x72B780C Offset: 0x72B780C VA: 0x72B780C
	private void SetLength(IntPtr sharedData, int length) { }

	// RVA: 0x72B7A1C Offset: 0x72B7A1C VA: 0x72B7A1C
	public void .ctor() { }

	// RVA: 0x72B7DE4 Offset: 0x72B7DE4 VA: 0x72B7DE4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DownloadTextureInfo // TypeDefIndex: 39294
{

	// Fields
	public string Url; // 0x10
	public string Name; // 0x18
	public bool NeedCache; // 0x20
	public Vector2 TragetSize; // 0x24
	public ETextureInfoFormat ReqTextureFormat; // 0x2C
	public ETextureInfoDownloadType DownloadType; // 0x30
	public bool IsReadable; // 0x34
	public uint EndTime; // 0x38
	public bool ReleaseTextureAfterLoad; // 0x3C
	public bool IsCDNIcon; // 0x3D
	public ETextureUsageType TextureUsageType; // 0x40
	public ETextureType FFType; // 0x44
	public double downloadCDNTimeDetal; // 0x48
	public int DownloadCDNSize; // 0x50
	private double dateTimeBegin; // 0x58
	public int downloadFailType; // 0x60
	public string downloadFailReason; // 0x68
	public long WwwResponseCode; // 0x70
	public bool LoadTextureImmediately; // 0x78
	public Coroutine RunningCoroutine; // 0x80
	public UnityWebRequest RunningWebRequest; // 0x88
	public string DownloadUrl; // 0x90
	public bool LowResCacheSlot; // 0x98
	public bool LowResFallbackTried; // 0x99
	public bool SuppressFailNotify; // 0x9A

	// Methods

	// RVA: 0x72B80CC Offset: 0x72B80CC VA: 0x72B80CC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x72B81C8 Offset: 0x72B81C8 VA: 0x72B81C8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x72B8324 Offset: 0x72B8324 VA: 0x72B8324
	public void RecordTextureDownloadBeginTime() { }

	// RVA: 0x72B83DC Offset: 0x72B83DC VA: 0x72B83DC
	public void RecordTextureDownloadFinished(uint responseCode) { }

	// RVA: 0x72B759C Offset: 0x72B759C VA: 0x72B759C
	public void SetTextureDownloadFailedInfo(int fail_type, string fail_reason) { }

	// RVA: 0x72ADE64 Offset: 0x72ADE64 VA: 0x72ADE64
	public void .ctor() { }

	// RVA: 0x72B84C4 Offset: 0x72B84C4 VA: 0x72B84C4
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x72B84CC Offset: 0x72B84CC VA: 0x72B84CC
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnDowloadFinished : MulticastDelegate // TypeDefIndex: 39295
{

	// Methods

	// RVA: 0x72B88A4 Offset: 0x72B88A4 VA: 0x72B88A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72B89C8 Offset: 0x72B89C8 VA: 0x72B89C8 Slot: 13
	public virtual void Invoke(ResultTextureInfo texture);

	// RVA: 0x72B89DC Offset: 0x72B89DC VA: 0x72B89DC Slot: 14
	public virtual IAsyncResult BeginInvoke(ResultTextureInfo texture, AsyncCallback callback, object object);

	// RVA: 0x72B8A2C Offset: 0x72B8A2C VA: 0x72B8A2C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnDownloadFailed : MulticastDelegate // TypeDefIndex: 39296
{

	// Methods

	// RVA: 0x72B8CB0 Offset: 0x72B8CB0 VA: 0x72B8CB0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72B8DD4 Offset: 0x72B8DD4 VA: 0x72B8DD4 Slot: 13
	public virtual void Invoke(CDNDownloadFailedInfo info);

	// RVA: 0x72B8DE8 Offset: 0x72B8DE8 VA: 0x72B8DE8 Slot: 14
	public virtual IAsyncResult BeginInvoke(CDNDownloadFailedInfo info, AsyncCallback callback, object object);

	// RVA: 0x72B8E38 Offset: 0x72B8E38 VA: 0x72B8E38 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CNDDownloadHanlder : DownloadHandlerScript // TypeDefIndex: 39297
{

	// Fields
	private const int MEM_POOL_MAX_SIZE = 5;
	private static KeyValuePair<IntPtr, int>[] REUSED_MEM_POOL; // 0x0
	private static Queue<KeyValuePair<IntPtr, int>> legacyReusedMemoryPool; // 0x8
	private static bool useReusedMemoryRingPool; // 0x10
	private static int reusedMemoryHead; // 0x14
	private static int reusedMemoryCount; // 0x18
	private IntPtr download_data; // 0x18
	private IntPtr managed_download_data; // 0x20
	private readonly int memory_capacity; // 0x28
	private readonly int memory_allocation_size; // 0x2C
	private readonly bool enable_safe_release; // 0x30
	private int disposed; // 0x34
	private int download_size; // 0x38

	// Properties
	private static int ReusedMemoryCount { get; }

	// Methods

	// RVA: 0x72B8E44 Offset: 0x72B8E44 VA: 0x72B8E44
	private static int get_ReusedMemoryCount() { }

	// RVA: 0x72B8F08 Offset: 0x72B8F08 VA: 0x72B8F08
	public static void InitializeMemoryPool(bool requestedRingPool) { }

	// RVA: 0x72B9288 Offset: 0x72B9288 VA: 0x72B9288
	private static KeyValuePair<IntPtr, int> DequeueReusedMemory() { }

	// RVA: 0x72B9164 Offset: 0x72B9164 VA: 0x72B9164
	private static void EnqueueReusedMemory(KeyValuePair<IntPtr, int> memory) { }

	// RVA: 0x72B9394 Offset: 0x72B9394 VA: 0x72B9394
	public void .ctor(bool enableSafeRelease) { }

	// RVA: 0x72B9720 Offset: 0x72B9720 VA: 0x72B9720
	public static void ClearMemoryCache() { }

	// RVA: 0x72B97F0 Offset: 0x72B97F0 VA: 0x72B97F0
	public void ClearMemoryData() { }

	// RVA: 0x72B99D8 Offset: 0x72B99D8 VA: 0x72B99D8 Slot: 5
	public override void Dispose() { }

	// RVA: 0x72B9C10 Offset: 0x72B9C10 VA: 0x72B9C10 Slot: 7
	protected override byte[] GetData() { }

	// RVA: 0x72B9C70 Offset: 0x72B9C70 VA: 0x72B9C70
	public void GetMemoryData(out IntPtr out_mem, out int size) { }

	// RVA: 0x72B9CF8 Offset: 0x72B9CF8 VA: 0x72B9CF8 Slot: 9
	protected override bool ReceiveData(byte[] remote_data, int dataLength) { }

	// RVA: 0x72BA058 Offset: 0x72BA058 VA: 0x72BA058
	public void <>iFixBaseProxy_Dispose() { }

	// RVA: 0x72BA060 Offset: 0x72BA060 VA: 0x72BA060
	public byte[] <>iFixBaseProxy_GetData() { }

	// RVA: 0x72BA068 Offset: 0x72BA068 VA: 0x72BA068
	public bool <>iFixBaseProxy_ReceiveData(byte[] P0, int P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownloadImage>d__132 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39298
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDownloadEngine <>4__this; // 0x20
	public NetworkDownloadEngine.DownloadTextureInfo info; // 0x28
	private UnityWebRequest <www>5__2; // 0x30
	private DownloadHandlerBuffer <texDl>5__3; // 0x38
	private byte[] <texData>5__4; // 0x40
	private string <fileFolderPath>5__5; // 0x48
	private string <bZipFolderPath>5__6; // 0x50
	private WWW <www_o>5__7; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72BA070 Offset: 0x72BA070 VA: 0x72BA070
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72BA09C Offset: 0x72BA09C VA: 0x72BA09C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72BA0A0 Offset: 0x72BA0A0 VA: 0x72BA0A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72BBF84 Offset: 0x72BBF84 VA: 0x72BBF84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72BBF8C Offset: 0x72BBF8C VA: 0x72BBF8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72BBFCC Offset: 0x72BBFCC VA: 0x72BBFCC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownloadImage_Optimized>d__162 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39299
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDownloadEngine <>4__this; // 0x20
	public NetworkDownloadEngine.DownloadTextureInfo info; // 0x28
	private bool <safeRelease>5__2; // 0x30
	private UnityWebRequest <www>5__3; // 0x38
	private NetworkDownloadEngine.CNDDownloadHanlder <texDl>5__4; // 0x40
	private bool <handlerAttached>5__5; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72BBFD4 Offset: 0x72BBFD4 VA: 0x72BBFD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72BC000 Offset: 0x72BC000 VA: 0x72BC000 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72BC018 Offset: 0x72BC018 VA: 0x72BC018 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x72BDB6C Offset: 0x72BDB6C VA: 0x72BDB6C
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x72BDD20 Offset: 0x72BDD20 VA: 0x72BDD20 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72BDD28 Offset: 0x72BDD28 VA: 0x72BDD28 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72BDD68 Offset: 0x72BDD68 VA: 0x72BDD68 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadLocalImage>d__155 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39300
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDownloadEngine <>4__this; // 0x20
	public NetworkDownloadEngine.DownloadTextureInfo info; // 0x28
	private string <filePath>5__2; // 0x30
	private WWW <www>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72BDD70 Offset: 0x72BDD70 VA: 0x72BDD70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72BDD9C Offset: 0x72BDD9C VA: 0x72BDD9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72BDDA0 Offset: 0x72BDDA0 VA: 0x72BDDA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72BE3D4 Offset: 0x72BE3D4 VA: 0x72BE3D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72BE3DC Offset: 0x72BE3DC VA: 0x72BE3DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72BE41C Offset: 0x72BE41C VA: 0x72BE41C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadLocalImage_Optimized>d__163 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39301
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDownloadEngine <>4__this; // 0x20
	public NetworkDownloadEngine.DownloadTextureInfo info; // 0x28
	private bool <safeRelease>5__2; // 0x30
	private string <filePath>5__3; // 0x38
	private UnityWebRequest <www>5__4; // 0x40
	private NetworkDownloadEngine.CNDDownloadHanlder <texDl>5__5; // 0x48
	private bool <handlerAttached>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72BE424 Offset: 0x72BE424 VA: 0x72BE424
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72BE450 Offset: 0x72BE450 VA: 0x72BE450 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72BE468 Offset: 0x72BE468 VA: 0x72BE468 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x72BF1B0 Offset: 0x72BF1B0 VA: 0x72BF1B0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x72BF364 Offset: 0x72BF364 VA: 0x72BF364 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72BF36C Offset: 0x72BF36C VA: 0x72BF36C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72BF3AC Offset: 0x72BF3AC VA: 0x72BF3AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
