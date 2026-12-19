// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResourceManager : TSingleton<ResourceManager> // TypeDefIndex: 39269
{

	// Fields
	private const int CapacityResourcePaths = 20000;
	private const int CapacityResourceMappingAB = 4000;
	public const uint SpriteInCDNIconRes = 100000000;
	public const uint CDNSpriteSplitAlphaBasicBeginResID = 268465451;
	private uint CDNSpriteSplitAlphaBasicResID; // 0x10
	public const uint CDNSpriteWithoutAlphaBasicBeginResID = 268457505;
	private uint CDNSpriteWithoutAlphaBasicResID; // 0x14
	private const int CapacityResourceAnoymousMapping = 65000;
	private const int CapacityResourceAnoymousNameMapping = 100;
	private const int CapacityNameMapping = 10000;
	private const int CapacityLoadedResources = 500;
	private const int CapacityPreLoadedResources = 500;
	public const string StreamAbDirName = "streaming";
	public static string StreamAbDir; // 0x0
	public const string ResconfPath = "Config/Resconf";
	public const string ResconfAudioPath = "Config/Resconf_Audio";
	public const string ResconfUIPath = "Config/Resconf_UI";
	public const string ResconfPVSPath = "Config/Resconf_PVS";
	public const string LangResourceMapPath = "Config/Resconf_LangResourceMap";
	public const string LangResourceMapHotupdatePath = "Config/Resconf_LangResourceMapHotupdate";
	public const string BaseResconfPath = "Config/SplitedResconfs/BaseResconf";
	public const string PartialResconfPath = "Config/SplitedResconfs/PartialResconf";
	public const string UIResconfPath = "Config/SplitedResconfs/UIResconf";
	public const string StrBytesPath = "Config/SplitedResconfs/ResconfStrs";
	public const string PreloadconfPath = "Config/Preloadconf";
	public readonly List<string> SubResconfPaths; // 0x18
	public const string ResconfPathHD = "HD/Config/Resconf";
	public const string WwiseResconfPathHD = "HD/Config/Resconf_Wwise";
	protected ResourceID m_ResourcePathsStartID; // 0x20
	protected ResourceID m_ResourcePathsNextID; // 0x24
	public static bool CollectionQualityIsEffect; // 0x8
	protected List<string> m_ResourcePathsList; // 0x28
	private List<short> m_ResourcePathsIndexList; // 0x30
	private Dictionary<ResourceID, string> m_CachedResourcePath; // 0x38
	private int m_ResconfVersion; // 0x40
	private bool m_HasResourceIndexAB; // 0x44
	private ResourceID m_ResourceCompactMappingStartID; // 0x48
	private ResourceID m_ResourceCompactMappingNextID; // 0x4C
	private List<uint> m_CompactMappings; // 0x50
	private List<string> m_AbNames; // 0x58
	protected List<string> m_CompactMappingUrls; // 0x60
	private List<short> m_CompactMappingUrlsIndex; // 0x68
	private List<string> m_CompactMappingStreamAbs; // 0x70
	private List<MethodInfo> m_CompactMappingModifiers; // 0x78
	private ResourceManager.ResourceConfigStreamAB m_TmpConfigAb; // 0x80
	private Dictionary<string, uint> m_LangResourceMap; // 0x88
	private ResourceID m_ResourceMappingABStartID; // 0x90
	private ResourceID m_ResourceMappingABNextID; // 0x94
	private List<ResourceManager.ResourceConfigAB> m_ResourceMappingABList; // 0x98
	private Dictionary<string, ResourceID> m_AbToPlaceholderReses; // 0xA0
	private Dictionary<int, ResourceID> m_dictAnonymousResNameHash2ID; // 0xA8
	private Dictionary<int, ResourceID> m_dictAnonymousResNameHash2IDTmp; // 0xB0
	private Dictionary<string, ResourceID> m_dictAnonymousResColHashName2ID; // 0xB8
	private Dictionary<string, ResourceID> m_dictAnonymousResColHashName2IDTmp; // 0xC0
	protected IntervalTreeDic<string> m_NameMappingTree; // 0xC8
	private Dictionary<ResourceID, string> m_NameMapping; // 0xD0
	private List<string> m_ABLoadFailed_Pathes; // 0xD8
	private Dictionary<ResourceManager.PreloadResKey, ResourceID[]> m_AudioPreloadResource; // 0xE0
	private Dictionary<string, List<string>> m_ResconfDependencies; // 0xE8
	private Dictionary<ResourceManager.PreloadResKey, ResourceManager.PreloadResourceInfo[]> m_PreloadResource; // 0xF0
	private Dictionary<ResourceManager.PreloadResKey, ResourceID[]> m_PreloadResource_PlayerAnimators; // 0xF8
	private HashSet<ResourceID> m_PreloadResourceID; // 0x100
	private Dictionary<ResourceManager.PreloadResKey, int[]> m_PreloadUmas; // 0x108
	private bool m_HasInited; // 0x110
	private bool m_HasParsed; // 0x111
	private AssetBundleManifest m_ABManifest; // 0x118
	private bool m_UseAssetBundle; // 0x120
	public uint LoadErrorSizePackTimes; // 0x124
	public int m_SyncLoadTickCount; // 0x128
	public List<string> m_CurFrameSyncLoad; // 0x130
	public float m_CurFrameSyncLoadTime; // 0x138
	public List<string> m_LastFrameSyncLoad; // 0x140
	public float m_LastFrameSyncLoadTime; // 0x148
	private const int RefOwnerMaskAll = 15;
	private const int RefOwnerMaskCountRefs = 11;
	private const int RefOwnerMaskNoCountRefs = 4;
	public int BundleRefsGeneration; // 0x14C
	private Dictionary<string, Object> m_LoadedResources; // 0x150
	private Dictionary<string, ResourceManager.AssetBundleWithRefs> m_ResourceBundle; // 0x158
	private Dictionary<string, Object> m_DontDestroyLoadedResources; // 0x160
	private Dictionary<string, AssetBundle> m_DontDestroyResourceBundle; // 0x168
	private Dictionary<string, Object> m_PreLoadedResources; // 0x170
	private Dictionary<string, AssetBundle> m_PreLoadedResourceBundles; // 0x178
	private Dictionary<string, string> m_StreamAbs; // 0x180
	private string[] mPersisitResources; // 0x188
	private GIEBCJDKJJF ResQualityLevel; // 0x190
	private const GIEBCJDKJJF DefaultQualityLevel = 5;
	public static bool UseSceneFolderAB; // 0x9
	public static bool EnableRecordLoadABFailed; // 0xA
	private Type mResIDType; // 0x198
	private Dictionary<string, FieldInfo> mResIDFieldInfos; // 0x1A0
	private List<ResourceRefCache> m_RefCaches; // 0x1A8
	private ResourceManager.ELoadedByAvatarType m_LoadedByAvatarType; // 0x1B0
	private bool m_UseStrBytes; // 0x1B1
	private bool m_UsingPackedNames; // 0x1B2
	private PackedStrings m_PackedNames; // 0x1B8
	private IntervalTree m_NameIndexTree; // 0x1C0
	private Dictionary<ResourceID, string> m_CachedResourceNames; // 0x1C8
	private Dictionary<ResourceID, string> m_AdditionalResourceNames; // 0x1D0
	private bool m_UsingPackedUrls; // 0x1D8
	private PackedResconfUrls m_PackedUrls; // 0x1E0
	private PackedStringsFile m_StrBytesFile; // 0x1E8
	private const int StrBytesCachePageCnt = 16;
	private bool m_IsFrontEndGame; // 0x1F0
	private ResourceManager.EIngameCollectionResOption m_IngameCollectionResOption; // 0x1F4
	private bool hasSetRecommondedQuality; // 0x1F8
	private GIEBCJDKJJF m_RecommondedQuality; // 0x1FC
	private ResourceID m_PreloadedCabinResID; // 0x200
	private int m_RegisterThreadCount; // 0x204
	private List<string> m_cacheLoadedSceneList; // 0x208
	private List<ResourceID> m_OriginalIDWithOutAlphaSplit; // 0x210
	private static HashSet<string> DontDestroyAbNames; // 0x10
	private Dictionary<string, bool> m_CommonAbDestroy; // 0x218
	private int[] m_texturIDPropertys; // 0x220
	private readonly LinkedList<ResourceManager.ResAsyncRequest> mResAsyncRequestList; // 0x228
	private bool mPendingCleanUp; // 0x230
	public const uint InvalidTicket = 0;
	public const uint InstantCallTicket = 1;
	private static uint ticketGen; // 0x18
	private readonly List<ResourceManager.ResAsyncRequest> mResAsyncRequestPool; // 0x238
	private bool mTempDisablePooling; // 0x240
	private List<ResourceManager.ResAsyncRequest> requestsToRemove; // 0x248
	private int m_AsyncLoadCount; // 0x250
	private FTimer m_CallBackTimer; // 0x258
	private ResourceManager.AsyncLoadPriorityList asyncLoadPriorityList; // 0x260
	private readonly LinkedList<ResourceManager.ResAsyncRequestV2> mResAsyncRequestListV2; // 0x268
	private readonly List<ResourceManager.ResAsyncRequestV2> mResAsyncRequestPoolV2; // 0x270
	private Dictionary<string, AsyncOperation> mAsyncLoadingAbs; // 0x278
	private List<string> finishedDeps; // 0x280
	private List<string> abDeps; // 0x288
	private List<ResourceManager.ResAsyncRequestV2> mRequestsToRemoveV2; // 0x290
	private const int kLoadingLoadOperationExtractAwakeQueue = 4;
	private float m_LastPauseTime; // 0x298
	private float m_PauseTime; // 0x29C
	private bool m_PauseAsyncLoading; // 0x2A0
	private float m_LastPauseAsyncLoadingTime; // 0x2A4
	private float m_PauseAsyncLoadingTime; // 0x2A8
	public static string UILauncherPopupMessageURL; // 0x20
	public static string UILauncherURL; // 0x28
	public static string UIFFLogoURL; // 0x30
	public static string MaxLoGoURL; // 0x38
	public static string UIWebViewWindowLiteURL; // 0x40
	public static string UILauncherDotURL; // 0x48
	public static string LocGlobalURL; // 0x50
	public static string LocLauncherURL; // 0x58
	public static string LocAbConfURL; // 0x60
	public static string UILauncherReviewBgURL; // 0x68
	public static string LocHiFontURL; // 0x70
	public static string LocBnFontURL; // 0x78
	public static string LocHiFontABURL; // 0x80
	public static string LocHiFontABResURL; // 0x88
	public static string LocBnFontABURL; // 0x90
	public static string LocBnFontABResURL; // 0x98
	public const bool AdditiveHotupdate = true;
	public const string ResconfHotupdate = "Config/ResconfHotupdate";
	public StringBuilder SpriteRepeatNameInfo; // 0x2B0
	public const string IsIngameCollectionRes_JsonName = "IsIngameCollectionRes";
	public const string IsLobbyShowHighQualityRes_JsonName = "IsLobbyShowHighQualityRes";
	private bool m_EnableResourceMapping; // 0x2B8
	private Dictionary<string, string> m_DependenceAbs; // 0x2C0
	private const string DisableOptResconfTxtParseGcKeyPrefix = "DISABLE_OPT_RESCONF_TXT_PARSE_GC";
	public const bool HdBuildUseStrBytes = false;
	public const bool HdBuildStrBytesIncludeHdResconf = false;
	private bool m_OptParseAndAddMember; // 0x2C8
	private MutableString m_NameStr; // 0x2D0
	private MutableString m_urlStr; // 0x2D8
	private bool m_NeedResIDToName; // 0x2E0
	private const string OptGcInProgressKey = "DISABLE_OPT_RESCONF_TXT_PARSE_GC_IN_PROGRESS";
	private uint m_LastAtlasCompactMapping; // 0x2E4
	private static bool AssertNoOverwriteNameForResId; // 0xA0
	private bool m_UsingNameMappingTree; // 0x2E8
	private List<List<string>> m_NameMappingNames; // 0x2F0
	private List<IntervalNode> m_NameMappingRanges; // 0x2F8
	private int m_NameMappingCurrentRangeIdx; // 0x300
	private uint m_NameMappingCurrentRangeStartId; // 0x304
	private uint m_NameMappingCurrentRangeNextId; // 0x308
	private List<string> m_NameMappingCurrentRangeNames; // 0x310
	private List<KeyValuePair<ResourceManager.PreloadAssetKey, List<string>>> m_PreloadAssetsList; // 0x318
	private List<KeyValuePair<ResourceManager.PreloadAssetKey, List<string>>> m_PreloadAssetsAudio; // 0x320
	private List<KeyValuePair<ResourceManager.PreloadAssetKey, List<string>>> m_PreloadAnimators; // 0x328
	private List<KeyValuePair<ResourceManager.PreloadAssetKey, List<string>>> m_PreloadUmasTmpList; // 0x330
	private const string LazyStrBytesPrefsKey = "RESCONF_STRS_LAZY_LOAD";
	protected static List<string> m_ResourceShortPathList; // 0xA8
	protected bool m_NeedCompressString; // 0x338
	protected bool m_NeedCompressResoucePathFromMemory; // 0x339
	private StringBuilder m_StringBuilder; // 0x340
	private Dictionary<ResourceID, ResourceID> m_dictRegionalReplacementRes; // 0x348
	private List<string> m_RegionalReplacementResList; // 0x350
	private Dictionary<string, string> ABPath2Uri; // 0x358
	private List<ResourceManager.DataUGCAsyncAssetBundle> m_ugcAsyncCoroutinue; // 0x360

	// Properties
	private uint CDNSpriteResIDWithSplitAlpha { get; }
	private uint CDNSpriteResIDWithOutSplitAlpha { get; }
	public ResourceID ResourcePathsNextID { get; }
	public ResourceManager.ELoadedByAvatarType LoadedByAvatarType { get; }
	private int StrReadFails { get; }
	public GIEBCJDKJJF RecommondedQuality { get; }
	public bool ResconfHasParsed { get; }
	public bool Inited { get; }
	public int LoadedAbCount { get; }
	private int[] m_TextureIDPropertys { get; }
	public static uint NewTicket { get; }

	// Methods

	// RVA: 0x7258000 Offset: 0x7258000 VA: 0x7258000
	private uint get_CDNSpriteResIDWithSplitAlpha() { }

	// RVA: 0x7258060 Offset: 0x7258060 VA: 0x7258060
	private uint get_CDNSpriteResIDWithOutSplitAlpha() { }

	// RVA: 0x72580C0 Offset: 0x72580C0 VA: 0x72580C0
	public ResourceID get_ResourcePathsNextID() { }

	// RVA: 0x7258120 Offset: 0x7258120 VA: 0x7258120
	public ResourceManager.ELoadedByAvatarType get_LoadedByAvatarType() { }

	// RVA: 0x7258178 Offset: 0x7258178 VA: 0x7258178
	private int get_StrReadFails() { }

	// RVA: 0x72581E8 Offset: 0x72581E8 VA: 0x72581E8
	public void SetLoadedByAvatarType(bool isLocalAvatar, bool isPreviewAvatar) { }

	// RVA: 0x7258308 Offset: 0x7258308 VA: 0x7258308
	public void ResetLoadedByAvatarType() { }

	// RVA: 0x7258360 Offset: 0x7258360 VA: 0x7258360
	public void SetResQualityLevel(GIEBCJDKJJF q) { }

	// RVA: 0x72583C0 Offset: 0x72583C0 VA: 0x72583C0
	public GIEBCJDKJJF GetResQualityLevel() { }

	// RVA: 0x7258418 Offset: 0x7258418 VA: 0x7258418
	public void SetIsFrontEndGame(bool val) { }

	// RVA: 0x7258478 Offset: 0x7258478 VA: 0x7258478
	public void SetIngameCollectionResOption(ResourceManager.EIngameCollectionResOption opt) { }

	// RVA: 0x72584D8 Offset: 0x72584D8 VA: 0x72584D8
	public GIEBCJDKJJF get_RecommondedQuality() { }

	// RVA: 0x7258598 Offset: 0x7258598 VA: 0x7258598
	public bool Init(bool useAssetBundle, string[] dontDestoryResources) { }

	// RVA: 0x7258CF0 Offset: 0x7258CF0 VA: 0x7258CF0
	public bool get_ResconfHasParsed() { }

	// RVA: 0x7258D48 Offset: 0x7258D48 VA: 0x7258D48
	public bool get_Inited() { }

	// RVA: 0x7258DA0 Offset: 0x7258DA0 VA: 0x7258DA0
	public void Cleanup(Type ResID) { }

	// RVA: 0x725A3BC Offset: 0x725A3BC VA: 0x725A3BC
	private void ResetResourceIdFieldValues(Type ResID) { }

	// RVA: 0x725A5F8 Offset: 0x725A5F8 VA: 0x725A5F8
	public void ClearForReparseResconf() { }

	// RVA: 0x725A6C4 Offset: 0x725A6C4 VA: 0x725A6C4
	private void UnloadAllAbs() { }

	// RVA: 0x725AA54 Offset: 0x725AA54 VA: 0x725AA54
	protected void ResetAllFields() { }

	// RVA: 0x725B0AC Offset: 0x725B0AC VA: 0x725B0AC
	public uint GetLangResourceMap(string url) { }

	// RVA: 0x725B1B0 Offset: 0x725B1B0 VA: 0x725B1B0
	private void LoadLangResourceMap() { }

	// RVA: 0x725B8C8 Offset: 0x725B8C8 VA: 0x725B8C8
	public ResourceID GetPreloadedCabinResID() { }

	// RVA: 0x725B928 Offset: 0x725B928 VA: 0x725B928
	public void PreloadCabin() { }

	// RVA: 0x725BDC0 Offset: 0x725BDC0 VA: 0x725BDC0
	public void RemoveDontDestroyRes(ResourceID resourceID) { }

	// RVA: 0x7258AF0 Offset: 0x7258AF0 VA: 0x7258AF0
	public void LoadPersisitResource(string[] dontDestoryResources) { }

	// RVA: 0x725C734 Offset: 0x725C734 VA: 0x725C734
	public void SwapAndReleaseAnoymousMappingTmp() { }

	// RVA: 0x725C9A4 Offset: 0x725C9A4 VA: 0x725C9A4
	public void UnregisterAnoymousMappingTmp() { }

	// RVA: 0x725CC6C Offset: 0x725CC6C VA: 0x725CC6C
	public void RegisterAnoymousMappingTmp() { }

	// RVA: 0x725CCCC Offset: 0x725CCCC VA: 0x725CCCC
	public void ResetRegisterAnoymousMappingTmp() { }

	// RVA: 0x725CD30 Offset: 0x725CD30 VA: 0x725CD30
	public bool GetResourceMappingState() { }

	// RVA: 0x725C5C8 Offset: 0x725C5C8 VA: 0x725C5C8
	private void LoadDontDestoryResource(string resPath) { }

	// RVA: 0x725D8A4 Offset: 0x725D8A4 VA: 0x725D8A4
	public bool PoolContainsRes(ResourceID id) { }

	// RVA: 0x725D96C Offset: 0x725D96C VA: 0x725D96C
	public GIEBCJDKJJF GetHighResFallbackOverrideQuality(ResourceID resID, bool enableFallback) { }

	// RVA: 0x725DB4C Offset: 0x725DB4C VA: 0x725DB4C
	private GIEBCJDKJJF GetHighResFallbackOverrideQualityInternal(ResourceID resID) { }

	// RVA: 0x725DA90 Offset: 0x725DA90 VA: 0x725DA90
	public static bool ShouldEnableHighResFallback(bool enableFallback) { }

	// RVA: 0x725DCC4 Offset: 0x725DCC4 VA: 0x725DCC4
	private bool TryGetHighQualitySetting(ResourceID resID, out ResourceManager.EResourceConfigLevelSetting highSetting, out bool isIngameCollectionRes) { }

	// RVA: 0x725E040 Offset: 0x725E040 VA: 0x725E040
	private static bool IsHighQuality(GIEBCJDKJJF quality) { }

	// RVA: 0x725E0A8 Offset: 0x725E0A8 VA: 0x725E0A8
	public Object PoolGetRes(ResourceID id, Transform tranformParent, bool enableHighResFallback = false) { }

	// RVA: 0x725E174 Offset: 0x725E174 VA: 0x725E174
	public bool PoolReturnRes(ResourceID id, Object obj, bool worldPositionStays = true) { }

	// RVA: 0x725E240 Offset: 0x725E240 VA: 0x725E240
	public string GetResourceAbName(ResourceID id) { }

	// RVA: 0x725E594 Offset: 0x725E594 VA: 0x725E594
	public string GetResourceStreamAbName(ResourceID id) { }

	[IDTag(1)]
	// RVA: 0x725E908 Offset: 0x725E908 VA: 0x725E908
	public Object GetResource(ResourceID id, bool notUsingABForcefully = false, Type type, bool noCache = false, GIEBCJDKJJF override_quality = 5, bool dontDestroy = false, bool dontDestroyIfInAb = false) { }

	[IDTag(3)]
	// RVA: 0x725EC24 Offset: 0x725EC24 VA: 0x725EC24
	public Object GetResource(string resPath, bool notUsingABForcefully = false, bool noCache = false, bool dontDestroy = false) { }

	[IDTag(0)]
	// RVA: 0x725EA34 Offset: 0x725EA34 VA: 0x725EA34
	private Object GetResource(string resPath, ResourceManager.ELoadAbOption abOpt, string ab = "", Type type, bool noCache = false, bool dontDestroy = false, ResourceID id) { }

	// RVA: 0x725EDB0 Offset: 0x725EDB0 VA: 0x725EDB0
	private void RecordSyncLoadInfo(float time, string url) { }

	// RVA: 0x725EFA0 Offset: 0x725EFA0 VA: 0x725EFA0
	private void ReportIOFailedLogs(string name) { }

	// RVA: 0x725CD88 Offset: 0x725CD88 VA: 0x725CD88
	private Object GetResourceInternal(string resPath, ResourceManager.ELoadAbOption abOpt = 0, string abPath = "", bool dontDestroy = false, Type type, bool noCache = false, ResourceManager.ERefOwner refOwner = 0, bool isPreloadRes = false, ResourceID resID) { }

	// RVA: 0x725FBD8 Offset: 0x725FBD8 VA: 0x725FBD8
	public bool isAbStreamFile(string abPath) { }

	// RVA: 0x725FCD0 Offset: 0x725FCD0 VA: 0x725FCD0
	private AssetBundle LoadABImpl(string abPath) { }

	// RVA: 0x725FFBC Offset: 0x725FFBC VA: 0x725FFBC
	public uint GetPlayerLoadErrorPackSize() { }

	[IDTag(0)]
	// RVA: 0x7260020 Offset: 0x7260020 VA: 0x7260020
	private AssetBundle GetLoadedAssetBundle(string resPath, bool dontDestroy, out ResourceManager.AssetBundleWithRefs abWithRefs) { }

	// RVA: 0x725F564 Offset: 0x725F564 VA: 0x725F564
	private AssetBundle LoadABWithoutLoadingAssets(string resPath, bool dontDestroy, out ResourceManager.AssetBundleWithRefs abWithRefs) { }

	// RVA: 0x7260600 Offset: 0x7260600 VA: 0x7260600
	public int get_LoadedAbCount() { }

	// RVA: 0x72606C0 Offset: 0x72606C0 VA: 0x72606C0
	public void RemoveSceneAB(string abPath) { }

	// RVA: 0x7260858 Offset: 0x7260858 VA: 0x7260858
	public void OnLoadSceneFinish(string scenePath, bool useAB) { }

	// RVA: 0x7260978 Offset: 0x7260978 VA: 0x7260978
	public void RecordABLoadFailed(string ab_path) { }

	// RVA: 0x7260B48 Offset: 0x7260B48 VA: 0x7260B48
	public List<string> GetABLoadFailedPathes() { }

	// RVA: 0x7260BA0 Offset: 0x7260BA0 VA: 0x7260BA0
	public void ClearABLoadFailedPathes() { }

	[IDTag(0)]
	// RVA: 0x7260C48 Offset: 0x7260C48 VA: 0x7260C48
	public AsyncOperation StartLoadingSceneAsync(string scenePath, string abPath = "", LoadSceneMode mode = 0, bool notUsingABForcefully = false, bool forceSync = false) { }

	// RVA: 0x7261074 Offset: 0x7261074 VA: 0x7261074
	public AssetBundle LoadSceneABWithoutLoadingAssets(string abPath) { }

	// RVA: 0x7261360 Offset: 0x7261360 VA: 0x7261360
	public static string GetStreamABPathByABPath(string ab_path) { }

	// RVA: 0x72613F0 Offset: 0x72613F0 VA: 0x72613F0
	public string GetSceneStreamABPath(ResourceID id) { }

	// RVA: 0x726151C Offset: 0x726151C VA: 0x726151C
	public bool IsResourceUseAB(ResourceID id, ref string abPath) { }

	// RVA: 0x72615FC Offset: 0x72615FC VA: 0x72615FC
	public string IsMapHasPatch(ResourceID mapSceneID) { }

	// RVA: 0x72617BC Offset: 0x72617BC VA: 0x72617BC
	public void FinishLoadingScene(ResourceID id) { }

	[IDTag(1)]
	// RVA: 0x72618A8 Offset: 0x72618A8 VA: 0x72618A8
	public AsyncOperation StartLoadingSceneAsync(ResourceID id, LoadSceneMode mode = 0, bool notUsingABForcefully = false, bool need_modify = false) { }

	// RVA: 0x72619B4 Offset: 0x72619B4 VA: 0x72619B4
	public AsyncOperation UnloadSceneAsync(ResourceID id, bool checkIsLoaded = false) { }

	[IDTag(2)]
	// RVA: 0x7261D84 Offset: 0x7261D84 VA: 0x7261D84
	private ResourceManager.PreloadResourceInfo[] GetPreladResources(Dictionary<ResourceManager.PreloadResKey, ResourceManager.PreloadResourceInfo[]> preloadResource, Enum gametype, Enum modetype, int mapid = -1, int graphicsetting = -1) { }

	[IDTag(0)]
	// RVA: 0x7262418 Offset: 0x7262418 VA: 0x7262418
	private ResourceManager.PreloadResourceInfo[] GetPreladResources(Dictionary<ResourceManager.PreloadResKey, ResourceManager.PreloadResourceInfo[]> preloadResource, Enum gametypeormode, int mapid = -1, int graphicsetting = -1) { }

	[IDTag(1)]
	// RVA: 0x7262748 Offset: 0x7262748 VA: 0x7262748
	private ResourceID[] GetPreladResources(Dictionary<ResourceManager.PreloadResKey, ResourceID[]> preloadResource, Enum gametypeormode, Enum subtype, int mapid = -1, int graphicsetting = -1) { }

	// RVA: 0x72628FC Offset: 0x72628FC VA: 0x72628FC
	private static void GetPreloadResourceInternal(Dictionary<ResourceManager.PreloadResKey, ResourceID[]> preloadResource, Enum gametypeormode, Enum subtype, int mapid, int graphicsetting, List<ResourceID> result) { }

	[IDTag(3)]
	// RVA: 0x7262D20 Offset: 0x7262D20 VA: 0x7262D20
	private List<int> GetPreladResources(Dictionary<ResourceManager.PreloadResKey, int[]> preloadResource, Enum gametypeormode, int mapid = -1, int graphicsetting = -1) { }

	[IDTag(1)]
	// RVA: 0x7262BB4 Offset: 0x7262BB4 VA: 0x7262BB4
	private static void AddResourceIDNoDuplicated(List<ResourceID> result, ResourceID[] ret) { }

	[IDTag(0)]
	// RVA: 0x72622A4 Offset: 0x72622A4 VA: 0x72622A4
	private static void AddResourceIDNoDuplicated(List<ResourceManager.PreloadResourceInfo> result, ResourceManager.PreloadResourceInfo[] ret) { }

	[IDTag(2)]
	// RVA: 0x7263030 Offset: 0x7263030 VA: 0x7263030
	private static void AddResourceIDNoDuplicated(List<int> result, int[] ret) { }

	// RVA: 0x72631A4 Offset: 0x72631A4 VA: 0x72631A4
	private int GetInstantCountFromResultArray(ResourceManager.PreloadResourceInfo[] ret, ResourceID resource) { }

	// RVA: 0x7263304 Offset: 0x7263304 VA: 0x7263304
	public int GetPreloadResourcePoolInstantCount(ResourceID resource, Enum gametypeormode, int mapid = -1, int graphicsetting = -1) { }

	// RVA: 0x72635D8 Offset: 0x72635D8 VA: 0x72635D8
	private static void GetPreloadResourcePoolDic(Dictionary<ResourceID, ResourceManager.PreloadResourceInfo> result, ResourceManager.PreloadResourceInfo[] ret) { }

	// RVA: 0x7263734 Offset: 0x7263734 VA: 0x7263734
	private ResourceID[] GetPreladResourceNoDuplicated(ResourceManager.PreloadResourceInfo[] preloadArray) { }

	// RVA: 0x7263920 Offset: 0x7263920 VA: 0x7263920
	public void SetPreloadResource(ResourceID[] preloadResource) { }

	[IDTag(1)]
	// RVA: 0x72639E4 Offset: 0x72639E4 VA: 0x72639E4
	public ResourceID[] GetPreloadResource(Enum gametype, Enum modetype, int mapid = -1, int graphicsetting = -1, Dictionary<ResourceID, ResourceManager.PreloadResourceInfo> preloadpoolinitdic) { }

	[IDTag(0)]
	// RVA: 0x7263AF8 Offset: 0x7263AF8 VA: 0x7263AF8
	public ResourceID[] GetPreloadResource(Enum gametypeormode, int mapid = -1, int graphicsetting = -1, Dictionary<ResourceID, ResourceManager.PreloadResourceInfo> preloadpoolinitdic) { }

	// RVA: 0x7263BF4 Offset: 0x7263BF4 VA: 0x7263BF4
	public ResourceID[] GetPreloadAudioResource(Enum gametypeormode, int mapid = -1, int graphicsetting = -1) { }

	// RVA: 0x7263C8C Offset: 0x7263C8C VA: 0x7263C8C
	public ResourceID[] GetPreloadPlayerAnimatorsResource(Enum key, Enum gamemode, int mapid = -1, int graphicsetting = -1) { }

	// RVA: 0x7263D30 Offset: 0x7263D30 VA: 0x7263D30
	public List<int> GetPreloadUmaResources(Enum gametypeormode, int mapid = -1, int graphicsetting = -1) { }

	[IDTag(1)]
	// RVA: 0x7263DC4 Offset: 0x7263DC4 VA: 0x7263DC4
	public string GetPath(ResourceID resourceID, GIEBCJDKJJF rq) { }

	[IDTag(0)]
	// RVA: 0x7263E80 Offset: 0x7263E80 VA: 0x7263E80
	public string GetPath(ResourceID resourceID) { }

	// RVA: 0x7263F50 Offset: 0x7263F50 VA: 0x7263F50
	public List<ResourceID> GetResourceIDs() { }

	// RVA: 0x72642D4 Offset: 0x72642D4 VA: 0x72642D4
	public bool CheckNeedAlphaSplit(ResourceID id) { }

	// RVA: 0x726437C Offset: 0x726437C VA: 0x726437C
	public ResourceID GetItemSpriteCDNResourceIDByItemID(uint itemID, bool withOutAlphaSplit = false) { }

	// RVA: 0x726454C Offset: 0x726454C VA: 0x726454C
	public ResourceID GetIconCDNResourceIDAnonymous(bool splitAlpha = false) { }

	// RVA: 0x72646A0 Offset: 0x72646A0 VA: 0x72646A0
	public bool CheckThisCDNSpriteResNeedSplitAlpha(ResourceID resID) { }

	// RVA: 0x726477C Offset: 0x726477C VA: 0x726477C
	public string GetAtlasOrSpriteResourceIDName(ResourceID ResID, bool InLogErr = true) { }

	// RVA: 0x7264AA0 Offset: 0x7264AA0 VA: 0x7264AA0
	private bool TryGetAnonymousResourceIDByName(string strResid, int hashKey, out ResourceID ret) { }

	// RVA: 0x7264BA8 Offset: 0x7264BA8 VA: 0x7264BA8
	public ResourceID GetResourceIDByName(Type ResID, string strResid, bool InLogErr = true, bool needReflect = true) { }

	// RVA: 0x725FA28 Offset: 0x725FA28 VA: 0x725FA28
	private static bool IsPathWithSuffix(string url) { }

	// RVA: 0x7264D94 Offset: 0x7264D94 VA: 0x7264D94
	public AsyncOperation ClearAllLoadedResource(bool includingPreloadResource = true, bool clearPool = true, bool unloadAb = true, bool cancelAsyncs = true) { }

	// RVA: 0x7264F9C Offset: 0x7264F9C VA: 0x7264F9C
	public void ClearLoadedResourceRefs() { }

	[IDTag(2)]
	// RVA: 0x7265024 Offset: 0x7265024 VA: 0x7265024
	public void ClearResource(ResourceID id, bool isUnloadAsset = true) { }

	[IDTag(1)]
	// RVA: 0x7265270 Offset: 0x7265270 VA: 0x7265270
	private void ClearResource(ResourceManager.ResourceConfigAB config, bool isUnloadAsset = true) { }

	[IDTag(0)]
	// RVA: 0x726535C Offset: 0x726535C VA: 0x726535C
	private bool ClearResource(string path, bool isUnloadAsset = true) { }

	// RVA: 0x7265698 Offset: 0x7265698 VA: 0x7265698
	private bool ClearPreLoadedResources(string path) { }

	// RVA: 0x7265498 Offset: 0x7265498 VA: 0x7265498
	public bool ClearLoadedResources(string path, bool isUnloadAsset = true) { }

	// RVA: 0x7265738 Offset: 0x7265738 VA: 0x7265738
	public void ClearPreloadResources() { }

	// RVA: 0x72592F8 Offset: 0x72592F8 VA: 0x72592F8
	private void ClearAllLoadedResourceInternal(bool includingPreloadResource, bool clearPool = true, bool unloadAb = true) { }

	// RVA: 0x7260728 Offset: 0x7260728 VA: 0x7260728
	public void UnloadBundleResourceByPath(string path, bool unloadLoadedAssets = false) { }

	// RVA: 0x7265848 Offset: 0x7265848 VA: 0x7265848
	public bool ForceUnloadPrefabReferenceAssets(ResourceID id) { }

	// RVA: 0x725ED10 Offset: 0x725ED10 VA: 0x725ED10
	public bool CheckIsPreloadRes(ResourceID id) { }

	// RVA: 0x7265B0C Offset: 0x7265B0C VA: 0x7265B0C
	public bool PreloadResouce(ResourceID id) { }

	// RVA: 0x7265CEC Offset: 0x7265CEC VA: 0x7265CEC
	private void PreloadAbInNeed(string abPath) { }

	[IDTag(0)]
	// RVA: 0x725B83C Offset: 0x725B83C VA: 0x725B83C
	public Object GetResourceNoCache(ResourceID id) { }

	[IDTag(1)]
	// RVA: 0x7265E40 Offset: 0x7265E40 VA: 0x7265E40
	public Object GetResourceByNameAndAb(string resPath, string abPath, bool preload, bool noCache, ResourceManager.ERefOwner refOwner) { }

	[IDTag(1)]
	// RVA: 0x726606C Offset: 0x726606C VA: 0x726606C
	protected Object GetResourceNoCache(string path, bool notUsingABForcefully = false) { }

	// RVA: 0x72660F0 Offset: 0x72660F0 VA: 0x72660F0
	public ResourceID AddPlaceholderResForAb(string ab) { }

	// RVA: 0x726635C Offset: 0x726635C VA: 0x726635C
	public ResourceID GetPlaceholderResForAb(string ab) { }

	// RVA: 0x725F1A8 Offset: 0x725F1A8 VA: 0x725F1A8
	private bool LoadResconfDependenciesInNeed(string ab, bool recursive = false) { }

	// RVA: 0x7266470 Offset: 0x7266470 VA: 0x7266470
	private bool InDontDestroyAbs(string ab) { }

	[IDTag(2)]
	// RVA: 0x72666A4 Offset: 0x72666A4 VA: 0x72666A4
	public bool NeedDownloadOptionalBundle(bool assertInSingleBundle, ResourceID[] ids) { }

	[IDTag(1)]
	// RVA: 0x72668CC Offset: 0x72668CC VA: 0x72668CC
	public bool NeedDownloadOptionalBundle(ResourceID id) { }

	[IDTag(0)]
	// RVA: 0x7266EE8 Offset: 0x7266EE8 VA: 0x7266EE8
	public bool NeedDownloadOptionalBundle(string ab) { }

	// RVA: 0x7267158 Offset: 0x7267158 VA: 0x7267158
	public List<string> GetResourceDependencies(string ab) { }

	// RVA: 0x726721C Offset: 0x726721C VA: 0x726721C
	public static Object InstantObj(Object obj, Transform trans, bool stayworldpos = false) { }

	// RVA: 0x7267380 Offset: 0x7267380 VA: 0x7267380
	public static GameObject InstantPrefab(Object obj, Transform parent, bool setPosAndRot = false, Vector3 pos, Quaternion rot) { }

	// RVA: 0x72674C4 Offset: 0x72674C4 VA: 0x72674C4
	public static GameObject Instant(Object obj, Transform parent, bool setPosAndRot = false, Vector3 pos, Quaternion rot, bool CollectionIsEffect = false) { }

	// RVA: 0x7267914 Offset: 0x7267914 VA: 0x7267914
	public static void InstantAsync(GameObject obj, Action<GameObject> onCompleted, Transform parent, bool setPosAndRot = false, Vector3 pos, Quaternion rot) { }

	// RVA: 0x7267CAC Offset: 0x7267CAC VA: 0x7267CAC
	public static GameObject InstantByResId(ResourceID resId, Transform parent, bool setPosAndRot = false, Vector3 pos, Quaternion rot, GIEBCJDKJJF quality = 5) { }

	// RVA: 0x7267EC0 Offset: 0x7267EC0 VA: 0x7267EC0
	private int[] get_m_TextureIDPropertys() { }

	// RVA: 0x726808C Offset: 0x726808C VA: 0x726808C
	public void UnLoadResource(ResourceID resId) { }

	// RVA: 0x72690FC Offset: 0x72690FC VA: 0x72690FC
	public void UnloadAnimClip(ResourceID resId, bool includeAnimRef = true) { }

	// RVA: 0x7269364 Offset: 0x7269364 VA: 0x7269364
	public void UnloadSplashTexture() { }

	// RVA: 0x72694F0 Offset: 0x72694F0 VA: 0x72694F0
	public ResourceRefCache CreateRefCache() { }

	// RVA: 0x7269620 Offset: 0x7269620 VA: 0x7269620
	public void ReleaseRefCache(ResourceRefCache cache) { }

	// RVA: 0x725E2EC Offset: 0x725E2EC VA: 0x725E2EC
	private bool TryGetResourceConfigAB(ResourceID resourceID, out ResourceManager.ELoadAbOption opt, out string ab) { }

	// RVA: 0x725E640 Offset: 0x725E640 VA: 0x725E640
	private bool TryGetResourceStreamAB(ResourceID resourceID, out bool isAb, out string streamAb) { }

	// RVA: 0x7266B98 Offset: 0x7266B98 VA: 0x7266B98
	private bool TryGetResourceConfigABOrStreamAB(ResourceID resourceID, out ResourceManager.ELoadAbOption opt, out string ab, out bool isAb, out string streamAb) { }

	[IDTag(0)]
	// RVA: 0x72696C8 Offset: 0x72696C8 VA: 0x72696C8
	private string GetResourcePath(ResourceID resourceID, string respath, short indexer) { }

	[IDTag(1)]
	// RVA: 0x72699C8 Offset: 0x72699C8 VA: 0x72699C8
	private string GetResourcePath(ResourceID resourceID, uint index, bool compact) { }

	// RVA: 0x725DEEC Offset: 0x725DEEC VA: 0x725DEEC
	private GIEBCJDKJJF GetDefaultQuality(GIEBCJDKJJF quality, bool isIngameCollectionRes) { }

	// RVA: 0x7269BA4 Offset: 0x7269BA4 VA: 0x7269BA4
	public GIEBCJDKJJF GetLobbyResQuality() { }

	// RVA: 0x725BEAC Offset: 0x725BEAC VA: 0x725BEAC
	public bool TryGetResourceConfigABOrUrl(ResourceID resourceID, GIEBCJDKJJF quality, out ResourceManager.ELoadAbOption opt, out string ab, out string url, out ResourceManager.ResourceConfigAB cfg) { }

	// RVA: 0x7269D6C Offset: 0x7269D6C VA: 0x7269D6C
	public bool IsLobbyShowHighQualityRes(ResourceID resourceID) { }

	// RVA: 0x72601B0 Offset: 0x72601B0 VA: 0x72601B0
	private ResourceManager.AssetBundleWithRefs GetResourceBundleWithRefs(string abPath) { }

	// RVA: 0x7269FE0 Offset: 0x7269FE0 VA: 0x7269FE0
	public void AddAbRefCount(ResourceManager.ERefOwner owner, string ab, short delta) { }

	// RVA: 0x726A08C Offset: 0x726A08C VA: 0x726A08C
	public int UnloadUnRefedAbs(ResourceManager.ERefOwner owner) { }

	// RVA: 0x726A588 Offset: 0x726A588 VA: 0x726A588
	private void SetAndUsePackedUrls(PackedResconfUrls r) { }

	// RVA: 0x726A680 Offset: 0x726A680 VA: 0x726A680
	private void SetAndUsePackedNames(PackedStrings r, IntervalTree tree) { }

	// RVA: 0x726A7C4 Offset: 0x726A7C4 VA: 0x726A7C4
	private void ClearMemForPackedNameUrls() { }

	// RVA: 0x725A294 Offset: 0x725A294 VA: 0x725A294
	private void ClearPackedUrlAndNames() { }

	// RVA: 0x726AA04 Offset: 0x726AA04 VA: 0x726AA04
	public void OnManualGC(bool emergency) { }

	// RVA: 0x726AAD8 Offset: 0x726AAD8 VA: 0x726AAD8
	private void ResetTicketGen() { }

	// RVA: 0x725BB1C Offset: 0x725BB1C VA: 0x725BB1C
	public static uint get_NewTicket() { }

	// RVA: 0x726AB8C Offset: 0x726AB8C VA: 0x726AB8C
	private void RecycleRequest(ResourceManager.ResAsyncRequest request) { }

	// RVA: 0x726AD68 Offset: 0x726AD68 VA: 0x726AD68
	private ResourceManager.ResAsyncRequest PoolGetRequest(ResourceID resID, string resPath, ResourceManager.ELoadAbOption abOpt, string abPath, Type type, bool preload, bool noCache, bool noDestroy, ResourceManager.ERefOwner refOwner) { }

	[IDTag(2)]
	// RVA: 0x725BBB4 Offset: 0x725BBB4 VA: 0x725BBB4
	public uint GetResource(uint ticket, ResourceID id, Action<uint, bool, Object> callback, bool notUsingABForcefully = false, Type type, bool noCache = false, bool isPreload = false, ResourceManager.LoadPriority loadPriority = 1, bool dontDestroy = false, GIEBCJDKJJF quality = 5) { }

	[IDTag(4)]
	// RVA: 0x726B580 Offset: 0x726B580 VA: 0x726B580
	public uint GetResource(uint ticket, string resPath, Action<uint, bool, Object> callback, bool notUsingABForcefully = false, bool noCache = false, ResourceManager.LoadPriority loadPriority = 1) { }

	[IDTag(2)]
	// RVA: 0x726B820 Offset: 0x726B820 VA: 0x726B820
	public uint GetResourceByNameAndAb(uint ticket, string resPath, string abPath, Action<uint, bool, Object> callback, bool preload, bool noCache, ResourceManager.ERefOwner refOwner, ResourceManager.LoadPriority loadPriority = 1) { }

	// RVA: 0x726BB00 Offset: 0x726BB00 VA: 0x726BB00
	public void CancelAsyncResLoad(uint ticket) { }

	// RVA: 0x726028C Offset: 0x726028C VA: 0x726028C
	public void UpdateAsyncLoadingRes() { }

	// RVA: 0x7259F0C Offset: 0x7259F0C VA: 0x7259F0C
	public void CleanUpAsyncLoadResRequests(bool cleanUpPool = false) { }

	// RVA: 0x726CD00 Offset: 0x726CD00 VA: 0x726CD00
	private void HandlePendingCleanUp() { }

	// RVA: 0x726D320 Offset: 0x726D320 VA: 0x726D320
	private void ClearListWithRecycle() { }

	// RVA: 0x726D440 Offset: 0x726D440 VA: 0x726D440
	private void PumpAsyncResLoadRequestQueue() { }

	[IDTag(1)]
	// RVA: 0x726DA00 Offset: 0x726DA00 VA: 0x726DA00
	public Object FindLoadedResource(ResourceID resId) { }

	[IDTag(0)]
	// RVA: 0x7265A14 Offset: 0x7265A14 VA: 0x7265A14
	private Object FindLoadedResource(string resPath) { }

	// RVA: 0x726B0A8 Offset: 0x726B0A8 VA: 0x726B0A8
	private uint EnqueueRequest(uint ticket, string resPath, Action<uint, bool, Object> callback, ResourceManager.ELoadAbOption abOpt, string abPath = "", Type type, bool preload = false, bool noCache = false, bool dontDestroy = false, ResourceManager.ERefOwner refOwner = 0, ResourceID resID) { }

	// RVA: 0x726D598 Offset: 0x726D598 VA: 0x726D598
	private AsyncOperation GetResourceAsyncImpl(ResourceManager.ResAsyncRequest req) { }

	[IDTag(1)]
	// RVA: 0x726C828 Offset: 0x726C828 VA: 0x726C828
	private void OnAsyncGetResCompleted(ResourceManager.ResAsyncRequest req) { }

	// RVA: 0x726DB88 Offset: 0x726DB88 VA: 0x726DB88
	private void RecycleRequestV2(ResourceManager.ResAsyncRequestV2 request) { }

	// RVA: 0x726DDDC Offset: 0x726DDDC VA: 0x726DDDC
	private AsyncOperation ReleaseAsyncOperation(AsyncOperation asyncOp) { }

	// RVA: 0x726DEA4 Offset: 0x726DEA4 VA: 0x726DEA4
	private ResourceManager.ResAsyncRequestV2.DependenciesLoadState UpdateDependenciesLoadState(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x726EDCC Offset: 0x726EDCC VA: 0x726EDCC
	private ResourceManager.ResAsyncRequestV2 PoolGetRequestV2(ResourceID resID, string resPath, ResourceManager.ELoadAbOption abOpt, string abPath, Type type, bool preload, bool noCache, bool noDestroy, ResourceManager.ERefOwner refOwner, ResourceManager.LoadPriority loadPriority, int resPathHash) { }

	[IDTag(0)]
	// RVA: 0x726AF54 Offset: 0x726AF54 VA: 0x726AF54
	public uint GetResourceV2(uint ticket, ResourceID id, Action<uint, bool, Object> callback, bool notUsingABForcefully = false, Type type, bool noCache = false, bool isPreload = false, ResourceManager.LoadPriority loadPriority = 1, bool dontDestroy = false, GIEBCJDKJJF quality = 5) { }

	[IDTag(1)]
	// RVA: 0x726B714 Offset: 0x726B714 VA: 0x726B714
	public uint GetResourceV2(uint ticket, string resPath, Action<uint, bool, Object> callback, bool notUsingABForcefully = false, bool noCache = false, ResourceManager.LoadPriority loadPriority = 1) { }

	// RVA: 0x726B9E4 Offset: 0x726B9E4 VA: 0x726B9E4
	public uint GetResourceByNameAndAbV2(uint ticket, string resPath, string abPath, Action<uint, bool, Object> callback, bool preload, bool noCache, ResourceManager.ERefOwner refOwner, ResourceManager.LoadPriority loadPriority = 1) { }

	// RVA: 0x726BD30 Offset: 0x726BD30 VA: 0x726BD30
	public void CancelAsyncResLoadV2(uint ticket) { }

	// RVA: 0x726F754 Offset: 0x726F754 VA: 0x726F754
	private void RecordRequestStartTime(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x726F7C0 Offset: 0x726F7C0 VA: 0x726F7C0
	private void RecordDependcyStartTime(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x7264EE8 Offset: 0x7264EE8 VA: 0x7264EE8
	private void ResetAsyncLoadCount() { }

	// RVA: 0x726F82C Offset: 0x726F82C VA: 0x726F82C
	private static bool TryGetAsyncOperationLoadingDebugInfo(AsyncOperation asyncOp, out string asyncOpInfo, out int loadingStage, out int preloadStatus, out bool isDone) { }

	// RVA: 0x726FCF0 Offset: 0x726FCF0 VA: 0x726FCF0
	private static string GetAsyncOperationLoadingQueueDebugInfo(AsyncOperation asyncOp) { }

	// RVA: 0x72700B4 Offset: 0x72700B4 VA: 0x72700B4
	private string AppendLoadingStageInfo(ResourceManager.ResAsyncRequestV2 req, string msg, bool includeDependencies) { }

	// RVA: 0x7270534 Offset: 0x7270534 VA: 0x7270534
	private void CheckRequestTimeOut(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x72709B4 Offset: 0x72709B4 VA: 0x72709B4
	public void ProcessPauseTime(bool paused) { }

	// RVA: 0x7270B40 Offset: 0x7270B40 VA: 0x7270B40
	private bool UpdateSingleRequest(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x7272090 Offset: 0x7272090 VA: 0x7272090
	public void PauseAsyncLoading() { }

	// RVA: 0x7272100 Offset: 0x7272100 VA: 0x7272100
	public void ResumeAsyncLoading() { }

	// RVA: 0x7272260 Offset: 0x7272260 VA: 0x7272260
	public void SetCallBackTime(uint milliSeconds) { }

	// RVA: 0x7272334 Offset: 0x7272334 VA: 0x7272334
	private void ProcessRequest() { }

	// RVA: 0x7272464 Offset: 0x7272464 VA: 0x7272464
	private void ScheduleLoader(ResourceManager.ResAsyncRequestV2 loader) { }

	// RVA: 0x726C064 Offset: 0x726C064 VA: 0x726C064
	public void UpdateAsyncLoadingResV2() { }

	// RVA: 0x726CEF8 Offset: 0x726CEF8 VA: 0x726CEF8
	public void CleanUpAsyncLoadResRequestsV2(bool cleanUpPool = false) { }

	// RVA: 0x72725A4 Offset: 0x72725A4 VA: 0x72725A4
	public bool UpdateLoadPriority(uint ticket, ResourceManager.LoadPriority loadPriority) { }

	// RVA: 0x7272820 Offset: 0x7272820 VA: 0x7272820
	public void EnqueueAsyncCallback(ResourceManager.LoadPriority pri, Action<uint, bool, Object> callback) { }

	// RVA: 0x726EFCC Offset: 0x726EFCC VA: 0x726EFCC
	private uint EnqueueRequestV2(uint ticket, string resPath, Action<uint, bool, Object> callback, ResourceManager.ELoadAbOption abOpt, string abPath = "", Type type, bool preload = false, bool noCache = false, bool dontDestroy = false, ResourceManager.ERefOwner refOwner = 0, ResourceManager.LoadPriority loadPriority = 1, ResourceID resID) { }

	// RVA: 0x7272AA0 Offset: 0x7272AA0 VA: 0x7272AA0
	private AsyncOperation LoadABWithoutLoadingAssetsAsync(string abPath) { }

	// RVA: 0x7272CC0 Offset: 0x7272CC0 VA: 0x7272CC0
	private void GetResconfDependencies(string ab, ref List<string> deps, bool includingSelf = false) { }

	// RVA: 0x7272F30 Offset: 0x7272F30 VA: 0x7272F30
	private bool LoadDependenciesAsync(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x7270E6C Offset: 0x7270E6C VA: 0x7270E6C
	private void StepToNextAsyncImpl(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x72733D0 Offset: 0x72733D0 VA: 0x72733D0
	private bool IsAbNeededByRequests(string abPath) { }

	// RVA: 0x726E558 Offset: 0x726E558 VA: 0x726E558
	private bool OnAssetBundleLoaded(string abPath, bool noDestroy, AsyncOperation asyncOp, ResourceManager.ResAsyncRequestV2.ReqState state) { }

	// RVA: 0x726E9C8 Offset: 0x726E9C8 VA: 0x726E9C8
	private bool OnAssetBundleLoaded_Web(string abPath, bool noDestroy, UnityWebRequestAsyncOperation cr, ResourceManager.ResAsyncRequestV2.ReqState state) { }

	[IDTag(0)]
	// RVA: 0x72719B8 Offset: 0x72719B8 VA: 0x72719B8
	private bool OnAsyncGetResCompleted(ResourceManager.ResAsyncRequestV2 req) { }

	// RVA: 0x7273538 Offset: 0x7273538 VA: 0x7273538
	public bool GetTicketState(uint ticket, out AsyncOperation op, out byte state, out string abPath) { }

	// RVA: 0x72736F8 Offset: 0x72736F8 VA: 0x72736F8
	public void PrintAsyncLoadingState() { }

	[IDTag(1)]
	// RVA: 0x7273A80 Offset: 0x7273A80 VA: 0x7273A80
	public AssetBundle GetLoadedAssetBundle(string abPath) { }

	// RVA: 0x7273B08 Offset: 0x7273B08 VA: 0x7273B08
	public static Object LauncherLoadResource(string path) { }

	// RVA: 0x7273B64 Offset: 0x7273B64 VA: 0x7273B64
	public static Object LauncherLoadLocFont(LocLang lang) { }

	// RVA: 0x7273CA4 Offset: 0x7273CA4 VA: 0x7273CA4
	public static Object LauncherLoadLocABResource(string ABpath, string resPath) { }

	// RVA: 0x7274280 Offset: 0x7274280 VA: 0x7274280
	public Texture2D GetOverrideTexture(string path) { }

	// RVA: 0x727443C Offset: 0x727443C VA: 0x727443C
	public Material GetOverrideMaterial(string path) { }

	// RVA: 0x7274668 Offset: 0x7274668 VA: 0x7274668
	public static Texture2D LoadHDTexture(string path) { }

	// RVA: 0x727475C Offset: 0x727475C VA: 0x727475C
	protected void InitNeedResIDToName() { }

	// RVA: 0x72747B0 Offset: 0x72747B0 VA: 0x72747B0
	private static string GetDisableKey() { }

	// RVA: 0x72748B0 Offset: 0x72748B0 VA: 0x72748B0
	private static bool IsOptResconfTxtParseGcEnabled() { }

	// RVA: 0x7274A10 Offset: 0x7274A10 VA: 0x7274A10
	private static void SetOptGcInProgress(bool inProgress) { }

	// RVA: 0x7274ABC Offset: 0x7274ABC VA: 0x7274ABC
	public bool ParseResourceConf(Type ResID, Type EnumGame, Type EnumMode, bool needLoadOldCsvResID = false) { }

	// RVA: 0x7275948 Offset: 0x7275948 VA: 0x7275948
	public void PostParseResconf() { }

	// RVA: 0x7275144 Offset: 0x7275144 VA: 0x7275144
	protected bool ParseResourceConfInternal(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, bool overwrite = false) { }

	// RVA: 0x7276040 Offset: 0x7276040 VA: 0x7276040
	private bool ParseResourceConfAsJson(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, TextReader tr, bool overwrite = false) { }

	// RVA: 0x727BD74 Offset: 0x727BD74 VA: 0x727BD74
	private bool LoadAndAskIsUsingSplitedResconfs() { }

	// RVA: 0x727C104 Offset: 0x727C104 VA: 0x727C104
	private void UnloadSplitedResconfs() { }

	// RVA: 0x7274F58 Offset: 0x7274F58 VA: 0x7274F58
	protected bool ParseSplitedResourceConf(Type ResID, Type EnumGame, Type EnumMode, string baseConfPath, List<string> subconfPaths, bool overwrite = false) { }

	// RVA: 0x727C670 Offset: 0x727C670 VA: 0x727C670
	private bool ParseResourceAndPreloadConf(Type ResID, Type EnumGame, Type EnumMode, bool overwrite = false) { }

	// RVA: 0x727C194 Offset: 0x727C194 VA: 0x727C194
	private bool ParseAllTypeResourceConf(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, bool overwrite = false) { }

	// RVA: 0x727C78C Offset: 0x727C78C VA: 0x727C78C
	private bool ParseAllTypeResourceConfAsJson(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, TextReader tr, bool overwrite = false) { }

	// RVA: 0x727EB9C Offset: 0x727EB9C VA: 0x727EB9C
	private bool ParsePartialResourceConfAsJson(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, JsonData JObjRoot, List<string> abNames, bool overwrite = false) { }

	// RVA: 0x727DC9C Offset: 0x727DC9C VA: 0x727DC9C
	private bool ParsePreloadConfAsJson(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, JsonData JObjRoot, bool overwrite = false) { }

	// RVA: 0x7279ACC Offset: 0x7279ACC VA: 0x7279ACC
	private void parseResourceTag(List<string> abs, Type ResID, JsonData dataWithTag, out string url, out string ab, out string stream_ab, out ResourceManager.ELoadAbOption isAB, out string deps, out ResourceManager.EResourceConfigLevelSetting lowSetting, out ResourceManager.EResourceConfigLevelSetting highSetting, out MethodInfo modifier, out bool nameHashCollided, out bool isIngameCollectionRes, out bool isLobbyShowHighQualityRes) { }

	// RVA: 0x727A7E4 Offset: 0x727A7E4 VA: 0x727A7E4
	private ResourceID parseAndAddResourceMapping(Type ResID, string strName, string url, string ab, string stream_ab, ResourceManager.ELoadAbOption isAB, ResourceManager.EResourceConfigLevelSetting lowSetting, ResourceManager.EResourceConfigLevelSetting highSetting, MethodInfo modifier, bool needResIDToName, bool overwrite, bool nameHashCollided, bool forAtlas, int abIdx = 0, short compressUrlIndex = -1, bool isBinaryConfig = false, bool encryption = false, bool isIngameCollectionRes = false, bool isLobbyShowHighQualityRes = false) { }

	// RVA: 0x7279560 Offset: 0x7279560 VA: 0x7279560
	public void AddResourceMapping(string resPath, ResourceID resourceID) { }

	// RVA: 0x727F300 Offset: 0x727F300 VA: 0x727F300
	public void AddResourceAnoymousMapping(string resName, int hashKey, bool anonymous, ResourceID resourceID, bool nameHashCollided) { }

	// RVA: 0x727BA18 Offset: 0x727BA18 VA: 0x727BA18
	public void AddResconfDependenciesInNeed(string ab, string deps) { }

	// RVA: 0x727FA74 Offset: 0x727FA74 VA: 0x727FA74
	protected void InitNameMappingTree(bool enable) { }

	// RVA: 0x727F538 Offset: 0x727F538 VA: 0x727F538
	private void AddNameMappingToTree(ResourceID IDdefined, string strName) { }

	// RVA: 0x727FBFC Offset: 0x727FBFC VA: 0x727FBFC
	private void SaveBackNameMappingCacheValues() { }

	// RVA: 0x727FCBC Offset: 0x727FCBC VA: 0x727FCBC
	private int CountNameMappingNames() { }

	// RVA: 0x7275B58 Offset: 0x7275B58 VA: 0x7275B58
	protected void PostAddNameMappingToTree() { }

	// RVA: 0x7274E30 Offset: 0x7274E30 VA: 0x7274E30
	protected void InitPreloadDics() { }

	// RVA: 0x72756F0 Offset: 0x72756F0 VA: 0x72756F0
	private void ParsePreloadResIds(Type EnumGame, Type EnumMode, bool overwrite) { }

	// RVA: 0x72803C4 Offset: 0x72803C4 VA: 0x72803C4
	private void ParsePreloadUmas(Type EnumGame, Type EnumMode, bool overwrite) { }

	// RVA: 0x727FDD0 Offset: 0x727FDD0 VA: 0x727FDD0
	private void AddPreloadList(Type EnumGame, Type EnumMode, List<KeyValuePair<ResourceManager.PreloadAssetKey, List<string>>> enumToResNames, Dictionary<ResourceManager.PreloadResKey, ResourceID[]> dst, bool forAudio = false, Dictionary<ResourceManager.PreloadResKey, ResourceManager.PreloadResourceInfo[]> dstcnt, Type EnumSubMode, bool overwrite = false) { }

	// RVA: 0x7281300 Offset: 0x7281300 VA: 0x7281300
	private static void AddPreloadDic(Dictionary<ResourceManager.PreloadResKey, ResourceID[]> dst, Dictionary<ResourceManager.PreloadResKey, ResourceManager.PreloadResourceInfo[]> dstcnt, int memoryLevel, List<ResourceID> resIDs, ref ResourceID[] resIDArray, ref ResourceManager.PreloadResourceInfo[] poolInstResArray, ResourceManager.PreloadAssetKey preloadKey, Enum itemEnum, Enum subModeEnum, bool overwrite = false) { }

	// RVA: 0x7280F60 Offset: 0x7280F60 VA: 0x7280F60
	private void ParseResNames(List<string> resNames, List<ResourceID> resIDs, bool forAudio = false) { }

	// RVA: 0x7274CA8 Offset: 0x7274CA8 VA: 0x7274CA8
	protected void InitResFieldsDict(Type ResID) { }

	// RVA: 0x727F220 Offset: 0x727F220 VA: 0x727F220
	private FieldInfo GetResFieldInfoByName(string name) { }

	// RVA: 0x7281BE8 Offset: 0x7281BE8 VA: 0x7281BE8
	public static List<string> parseJsonStrList(JsonData JObjRoot, string name) { }

	// RVA: 0x7279A10 Offset: 0x7279A10 VA: 0x7279A10
	public static List<string> ParseResourceAbNames(JsonData JObjRoot) { }

	// RVA: 0x7281E40 Offset: 0x7281E40 VA: 0x7281E40
	private static List<string> ParseStreamNameAbs(JsonData JObjRoot) { }

	// RVA: 0x7281EFC Offset: 0x7281EFC VA: 0x7281EFC
	private static List<string> ParseStreamAbPathes(JsonData JObjRoot) { }

	// RVA: 0x727918C Offset: 0x727918C VA: 0x727918C
	private static void ParseStreamAbs(JsonData JObjRoot, ref Dictionary<string, string> dst) { }

	// RVA: 0x7275FC0 Offset: 0x7275FC0 VA: 0x7275FC0
	private bool IsResourceConfInTxtFormat(TextReader tr) { }

	// RVA: 0x7281FB8 Offset: 0x7281FB8 VA: 0x7281FB8
	private int ParseResourceConfTxtVersion(string markLine) { }

	// RVA: 0x72777F4 Offset: 0x72777F4 VA: 0x72777F4
	private bool ParseResourceConfAsTxt(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, TextReader tr, bool overwrite = false) { }

	// RVA: 0x727CC78 Offset: 0x727CC78 VA: 0x727CC78
	private bool ParseAllTypeResourceConfAsTxt(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, TextReader tr, bool overwrite = false) { }

	// RVA: 0x72836A8 Offset: 0x72836A8 VA: 0x72836A8
	private bool ParsePartialResourceConfAsTxt(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, TextReader tr, List<string> abNames, bool overwrite = false) { }

	// RVA: 0x7283978 Offset: 0x7283978 VA: 0x7283978
	private static bool TryCreateMutableStringReader(TextReader tr, out TextReaderExt trExt) { }

	// RVA: 0x7283C20 Offset: 0x7283C20 VA: 0x7283C20
	private static bool TryGetStreamReaderPosition(StreamReader sr, out long position) { }

	// RVA: 0x7283F68 Offset: 0x7283F68 VA: 0x7283F68
	private static bool TryGetStreamReaderIntField(StreamReader sr, out int value, string[] names) { }

	// RVA: 0x7282D58 Offset: 0x7282D58 VA: 0x7282D58
	private bool ParsePreloadConfAsTxt(Type ResID, Type EnumGame, Type EnumMode, string jsonPath, TextReader tr, bool overwrite = false) { }

	[IDTag(1)]
	// RVA: 0x72821FC Offset: 0x72821FC VA: 0x72821FC
	public static List<string> ReadStringList(TextReader tr, string countKey) { }

	[IDTag(0)]
	// RVA: 0x72841D4 Offset: 0x72841D4 VA: 0x72841D4
	private static void ReadStringList(TextReader tr, List<string> ret, string countKey) { }

	// RVA: 0x7282CC4 Offset: 0x7282CC4 VA: 0x7282CC4
	private static int ReadCountLine(TextReader tr, string countKey) { }

	// RVA: 0x72822F8 Offset: 0x72822F8 VA: 0x72822F8
	private void ParseAndAddMember(TextReaderExt tr, Type ResID, List<string> abNames, bool overwrite, bool forAtlas) { }

	// RVA: 0x7284390 Offset: 0x7284390 VA: 0x7284390
	public void ParseResconfHotupdate(Type ResID, Type EnumGame, Type EnumMode) { }

	// RVA: 0x728452C Offset: 0x728452C VA: 0x728452C
	private bool DisableStrBytesForBuild() { }

	// RVA: 0x7282078 Offset: 0x7282078 VA: 0x7282078
	private void SetStrBytesFlagsForResconfBase(int option) { }

	// RVA: 0x7275620 Offset: 0x7275620 VA: 0x7275620
	private void PrepareStrBytesBeforeAdditionalResconfs() { }

	// RVA: 0x727937C Offset: 0x727937C VA: 0x727937C
	private void SetStrBytesFlagsForResconfHotupdate(int option) { }

	// RVA: 0x7275F2C Offset: 0x7275F2C VA: 0x7275F2C
	private void PrepareStrBytesForPostParse() { }

	// RVA: 0x7284580 Offset: 0x7284580 VA: 0x7284580
	private bool LoadStrBytes(bool loadNames) { }

	// RVA: 0x7285058 Offset: 0x7285058 VA: 0x7285058
	private static bool LazyStrBytesByGameVar() { }

	// RVA: 0x72846A0 Offset: 0x72846A0 VA: 0x72846A0
	private bool UseLazyStrBytes() { }

	// RVA: 0x7285104 Offset: 0x7285104 VA: 0x7285104
	public static void RecordLazyStrBytesGameVar() { }

	// RVA: 0x72851AC Offset: 0x72851AC VA: 0x72851AC
	private string GetStrBytesLocalPath() { }

	// RVA: 0x7284774 Offset: 0x7284774 VA: 0x7284774
	private bool LoadStrBytesLazy(bool loadNames) { }

	// RVA: 0x726A988 Offset: 0x726A988 VA: 0x726A988
	private void CloseStrBytesFile() { }

	// RVA: 0x7284B64 Offset: 0x7284B64 VA: 0x7284B64
	private bool LoadStrBytesFull(bool loadNames) { }

	// RVA: 0x72852D0 Offset: 0x72852D0 VA: 0x72852D0
	private void ReadResConfig(string configpath, ref List<string> reslist) { }

	// RVA: 0x7258928 Offset: 0x7258928 VA: 0x7258928
	private void InitResourceShortPathList() { }

	// RVA: 0x72855B8 Offset: 0x72855B8 VA: 0x72855B8
	public bool NeedCompressStringFromMemory() { }

	// RVA: 0x7269818 Offset: 0x7269818 VA: 0x7269818
	protected string DecompressResourcePath(string resPath, short index = -1) { }

	// RVA: 0x7285774 Offset: 0x7285774 VA: 0x7285774
	public ResourceID GetRegionalReplacementResId(ResourceID resId) { }

	// RVA: 0x7285BD8 Offset: 0x7285BD8 VA: 0x7285BD8
	public static GameObject InstantByRegionalResId(ResourceID resId, Transform parent, bool setPosAndRot = false, Vector3 pos, Quaternion rot, GIEBCJDKJJF quality = 5) { }

	// RVA: 0x7285D54 Offset: 0x7285D54 VA: 0x7285D54
	public ResourceID GetOrRegisterResourceID(string resName, string resPath, string resABPath = "") { }

	// RVA: 0x7285E34 Offset: 0x7285E34 VA: 0x7285E34
	public void AddDependency(string ab, string[] abDependencies) { }

	[IDTag(0)]
	// RVA: 0x7285F98 Offset: 0x7285F98 VA: 0x7285F98
	public uint GetResourceByNameAndAb(uint ticket, string resPath, string abPath, Action<uint, bool, Object> callback, bool preload = false, bool noCache = false, bool refOwner = false) { }

	// RVA: 0x728651C Offset: 0x728651C VA: 0x728651C
	public Object SyncLoadResourceByNameAndAb(string resPath, string abPath) { }

	// RVA: 0x7286A0C Offset: 0x7286A0C VA: 0x7286A0C
	public void MappingAssetBundleUri(string abPath, string uri) { }

	// RVA: 0x7286B1C Offset: 0x7286B1C VA: 0x7286B1C
	public void UnLoadAB(string resPath, bool isDeep = false) { }

	// RVA: 0x72861BC Offset: 0x72861BC VA: 0x72861BC
	private void AsyncLoadUGCAssetBundle(string abName, Action<AssetBundle> callback) { }

	// RVA: 0x7286684 Offset: 0x7286684 VA: 0x7286684
	private AssetBundle SyncLoadUGCAssetBundle(string abName) { }

	// RVA: 0x7286B94 Offset: 0x7286B94 VA: 0x7286B94
	private ResourceManager.DataUGCAsyncAssetBundle GetDataUGCAsyncAssetBundle(string abName) { }

	[IteratorStateMachine]
	// RVA: 0x7286C98 Offset: 0x7286C98 VA: 0x7286C98
	private IEnumerator CorAsyncLoadUGCAssetBundle(string abName, ResourceManager.DataUGCAsyncAssetBundle task) { }

	// RVA: 0x726C684 Offset: 0x726C684 VA: 0x726C684
	private void UpdateUGCAsyncLoading() { }

	// RVA: 0x7286D88 Offset: 0x7286D88 VA: 0x7286D88
	public void .ctor() { }

	// RVA: 0x7287C98 Offset: 0x7287C98 VA: 0x7287C98
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EResourceConfigLevelSetting // TypeDefIndex: 39242
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.EResourceConfigLevelSetting None = 0;
	public const ResourceManager.EResourceConfigLevelSetting Replace = 1;
	public const ResourceManager.EResourceConfigLevelSetting Hide = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELoadAbOption // TypeDefIndex: 39243
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.ELoadAbOption NotAb = 0;
	public const ResourceManager.ELoadAbOption AbWithName = 1;
	public const ResourceManager.ELoadAbOption AbWithPath = 2;
	public const ResourceManager.ELoadAbOption AbWithNameOrPath = 3;
	public const ResourceManager.ELoadAbOption StreamAb = 4;
	public const ResourceManager.ELoadAbOption StreamOptAb = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELoadedByAvatarType // TypeDefIndex: 39244
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.ELoadedByAvatarType None = 0;
	public const ResourceManager.ELoadedByAvatarType LocalAvatar = 1;
	public const ResourceManager.ELoadedByAvatarType PreviewAvatar = 2;
	public const ResourceManager.ELoadedByAvatarType TeammateAvatar = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EResIconInCDNType // TypeDefIndex: 39245
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.EResIconInCDNType Normal = 0;
	public const ResourceManager.EResIconInCDNType HeadPic = 1;
	public const ResourceManager.EResIconInCDNType BriefBanner = 2;
	public const ResourceManager.EResIconInCDNType BaseBanner = 3;
	public const ResourceManager.EResIconInCDNType BigIcon = 4;
	public const ResourceManager.EResIconInCDNType Portrait = 5;
	public const ResourceManager.EResIconInCDNType SharePortrait = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResourceConfigAB // TypeDefIndex: 39246
{

	// Fields
	public string m_path; // 0x10
	public string m_abPath; // 0x18
	public MethodInfo m_Modifier; // 0x20
	public short m_pathIndex; // 0x28
	public ResourceManager.EResourceConfigLevelSetting m_LevelLow; // 0x2A
	public ResourceManager.EResourceConfigLevelSetting m_LevelHigh; // 0x2B
	public ResourceManager.ELoadAbOption m_AbOption; // 0x2C
	public bool IsIngameCollectionRes; // 0x2D
	public bool IsLobbyShowHighQualityRes; // 0x2E

	// Properties
	public bool IsAb { get; }

	// Methods

	// RVA: 0x729C500 Offset: 0x729C500 VA: 0x729C500
	public bool get_IsAb() { }

	[IDTag(1)]
	// RVA: 0x729C560 Offset: 0x729C560 VA: 0x729C560
	public string GetPath(GIEBCJDKJJF s) { }

	[IDTag(0)]
	// RVA: 0x729C72C Offset: 0x729C72C VA: 0x729C72C
	public string GetPath() { }

	// RVA: 0x729C7C0 Offset: 0x729C7C0 VA: 0x729C7C0
	private static string AppendSuffix(ResourceManager.ELoadAbOption abOpt, string path, string suffix) { }

	// RVA: 0x729C930 Offset: 0x729C930 VA: 0x729C930
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ResourceConfigStreamAB : ResourceManager.ResourceConfigAB // TypeDefIndex: 39247
{

	// Fields
	public string m_streamABPath; // 0x30

	// Methods

	// RVA: 0x729C940 Offset: 0x729C940 VA: 0x729C940
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PreloadResKey : IComparable<ResourceManager.PreloadResKey>, IEquatable<ResourceManager.PreloadResKey>, IComparable // TypeDefIndex: 39248
{

	// Fields
	[CompilerGenerated]
	private int <ModeHash>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <ModeHash2>k__BackingField; // 0x14
	[CompilerGenerated]
	private short <MapId>k__BackingField; // 0x18
	[CompilerGenerated]
	private sbyte <GraphicSetting>k__BackingField; // 0x1A

	// Properties
	public int ModeHash { get; set; }
	public int ModeHash2 { get; set; }
	public short MapId { get; set; }
	public sbyte GraphicSetting { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x729C950 Offset: 0x729C950 VA: 0x729C950
	public int get_ModeHash() { }

	[CompilerGenerated]
	// RVA: 0x729C958 Offset: 0x729C958 VA: 0x729C958
	public void set_ModeHash(int value) { }

	[CompilerGenerated]
	// RVA: 0x729C960 Offset: 0x729C960 VA: 0x729C960
	public int get_ModeHash2() { }

	[CompilerGenerated]
	// RVA: 0x729C968 Offset: 0x729C968 VA: 0x729C968
	public void set_ModeHash2(int value) { }

	[CompilerGenerated]
	// RVA: 0x729C970 Offset: 0x729C970 VA: 0x729C970
	public short get_MapId() { }

	[CompilerGenerated]
	// RVA: 0x729C978 Offset: 0x729C978 VA: 0x729C978
	public void set_MapId(short value) { }

	[CompilerGenerated]
	// RVA: 0x729C980 Offset: 0x729C980 VA: 0x729C980
	public sbyte get_GraphicSetting() { }

	[CompilerGenerated]
	// RVA: 0x729C988 Offset: 0x729C988 VA: 0x729C988
	public void set_GraphicSetting(sbyte value) { }

	// RVA: 0x729C990 Offset: 0x729C990 VA: 0x729C990
	public void .ctor(Enum mode, short mapid, sbyte graphic, Enum mode2) { }

	[IDTag(0)]
	// RVA: 0x729CA84 Offset: 0x729CA84 VA: 0x729CA84 Slot: 4
	public int CompareTo(ResourceManager.PreloadResKey other) { }

	[IDTag(0)]
	// RVA: 0x729CBD0 Offset: 0x729CBD0 VA: 0x729CBD0 Slot: 5
	public bool Equals(ResourceManager.PreloadResKey other) { }

	[IDTag(1)]
	// RVA: 0x729CC88 Offset: 0x729CC88 VA: 0x729CC88 Slot: 0
	public override bool Equals(object obj) { }

	[IDTag(1)]
	// RVA: 0x729CDE8 Offset: 0x729CDE8 VA: 0x729CDE8 Slot: 6
	public int CompareTo(object rhs) { }

	// RVA: 0x729CF00 Offset: 0x729CF00 VA: 0x729CF00 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x729CF7C Offset: 0x729CF7C VA: 0x729CF7C
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x729CF84 Offset: 0x729CF84 VA: 0x729CF84
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PreloadResourceInfo // TypeDefIndex: 39249
{

	// Fields
	[CompilerGenerated]
	private ResourceID <ResouceId>k__BackingField; // 0x10
	[CompilerGenerated]
	private short <InitCount>k__BackingField; // 0x14

	// Properties
	public ResourceID ResouceId { get; set; }
	public short InitCount { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x729CF8C Offset: 0x729CF8C VA: 0x729CF8C
	public ResourceID get_ResouceId() { }

	[CompilerGenerated]
	// RVA: 0x729CF94 Offset: 0x729CF94 VA: 0x729CF94
	public void set_ResouceId(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x729CF9C Offset: 0x729CF9C VA: 0x729CF9C
	public short get_InitCount() { }

	[CompilerGenerated]
	// RVA: 0x729CFA4 Offset: 0x729CFA4 VA: 0x729CFA4
	public void set_InitCount(short value) { }

	// RVA: 0x729CFAC Offset: 0x729CFAC VA: 0x729CFAC
	public void .ctor(ResourceID resId, short count) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LoadPriority // TypeDefIndex: 39250
{

	// Fields
	public int value__; // 0x0
	public const ResourceManager.LoadPriority Low = 0;
	public const ResourceManager.LoadPriority Normal = 1;
	public const ResourceManager.LoadPriority High = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERefOwner // TypeDefIndex: 39251
{

	// Fields
	public int value__; // 0x0
	public const ResourceManager.ERefOwner None = 0;
	public const ResourceManager.ERefOwner Cached = 1;
	public const ResourceManager.ERefOwner AsyncLoad = 2;
	public const ResourceManager.ERefOwner Scene = 4;
	public const ResourceManager.ERefOwner Uma = 8;
	public const ResourceManager.ERefOwner UGC = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AssetWithRefs // TypeDefIndex: 39252
{

	// Fields
	public int RefOwners; // 0x10
	public int RefCount; // 0x14

	// Methods

	// RVA: 0x729CFE8 Offset: 0x729CFE8 VA: 0x729CFE8
	public bool IsRefedOtherThan(ResourceManager.ERefOwner owner) { }

	[IDTag(0)]
	// RVA: 0x729D06C Offset: 0x729D06C VA: 0x729D06C
	public static bool CountRefs(ResourceManager.ERefOwner owner) { }

	[IDTag(1)]
	// RVA: 0x729D0CC Offset: 0x729D0CC VA: 0x729D0CC
	private static int CountRefs(int ownerBits) { }

	// RVA: 0x729D12C Offset: 0x729D12C VA: 0x729D12C
	public bool HasRef(ResourceManager.ERefOwner owner) { }

	// RVA: 0x729D194 Offset: 0x729D194 VA: 0x729D194
	public void AddRefs(int ownerBits) { }

	// RVA: 0x729D254 Offset: 0x729D254 VA: 0x729D254
	public void AddRef(ResourceManager.ERefOwner owner, short delta = 1) { }

	// RVA: 0x729D3AC Offset: 0x729D3AC VA: 0x729D3AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AssetBundleWithRefs : ResourceManager.AssetWithRefs // TypeDefIndex: 39253
{

	// Fields
	public AssetBundle Bundle; // 0x18

	// Methods

	// RVA: 0x729D3B4 Offset: 0x729D3B4 VA: 0x729D3B4
	public void Reset() { }

	// RVA: 0x729D418 Offset: 0x729D418 VA: 0x729D418
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIngameCollectionResOption // TypeDefIndex: 39254
{

	// Fields
	public int value__; // 0x0
	public const ResourceManager.EIngameCollectionResOption Default = 0;
	public const ResourceManager.EIngameCollectionResOption ForceLow = 1;
	public const ResourceManager.EIngameCollectionResOption ForceHigh = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ResAsyncRequest // TypeDefIndex: 39256
{

	// Fields
	public ResourceID ResID; // 0x10
	public string ResPath; // 0x18
	public Type Type; // 0x20
	public ResourceManager.ELoadAbOption ABOption; // 0x28
	public string ABPath; // 0x30
	public bool Preload; // 0x38
	public bool NoCache; // 0x39
	public bool NoDestroy; // 0x3A
	public int RefOwners; // 0x3C
	public Dictionary<uint, Action<uint, bool, Object>> Callbacks; // 0x40
	public AsyncOperation AsyncOp; // 0x48
	public ResourceManager.ResAsyncRequest.ReqState State; // 0x50
	public Object CachedObj; // 0x58

	// Methods

	// RVA: 0x729D420 Offset: 0x729D420 VA: 0x729D420
	public void .ctor(ResourceID resID, string resPath, ResourceManager.ELoadAbOption abOpt, string abPath, Type type, bool preload, bool noCache, bool noDestroy, ResourceManager.ERefOwner refOwner) { }

	// RVA: 0x729D570 Offset: 0x729D570 VA: 0x729D570
	public void Init(ResourceID resID, string resPath, ResourceManager.ELoadAbOption abOpt, string abPath, Type type, bool preload, bool noCache, bool noDestroy, bool reInit, ResourceManager.ERefOwner refOwner) { }

	// RVA: 0x729D6F0 Offset: 0x729D6F0 VA: 0x729D6F0
	public void RegisterAction(uint ticket, Action<uint, bool, Object> callback) { }

	// RVA: 0x729D86C Offset: 0x729D86C VA: 0x729D86C
	public void UnregisterAction(uint ticket) { }

	// RVA: 0x729D950 Offset: 0x729D950 VA: 0x729D950
	public void InvokeActions(bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReqState // TypeDefIndex: 39255
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.ResAsyncRequest.ReqState Waiting = 0;
	public const ResourceManager.ResAsyncRequest.ReqState InProgress = 1;
	public const ResourceManager.ResAsyncRequest.ReqState Cached = 2;
	public const ResourceManager.ResAsyncRequest.ReqState Completed = 3;
	public const ResourceManager.ResAsyncRequest.ReqState Cancelled = 4;
	public const ResourceManager.ResAsyncRequest.ReqState Recycled = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ResAsyncRequestV2 // TypeDefIndex: 39259
{

	// Fields
	public ResourceManager.LoadPriority LoadPriority; // 0x10
	public float StartTimeStamp; // 0x14
	public float DependencyTimeStamp; // 0x18
	public bool Reported; // 0x1C
	public bool DependencyReported; // 0x1D
	public bool IsInPool; // 0x1E
	public ResourceID ResID; // 0x20
	public string ResPath; // 0x28
	public Type Type; // 0x30
	public ResourceManager.ELoadAbOption ABOption; // 0x38
	public string ABPath; // 0x40
	public bool Preload; // 0x48
	public bool NoCache; // 0x49
	public bool NoDestroy; // 0x4A
	public int RefOwners; // 0x4C
	public Dictionary<uint, Action<uint, bool, Object>> Callbacks; // 0x50
	private Dictionary<string, AsyncOperation> m_LoadingDependencies; // 0x58
	private List<string> m_AllDependentAbs; // 0x60
	public AsyncOperation AsyncOp; // 0x68
	public ResourceManager.ResAsyncRequestV2.ReqState State; // 0x70
	public Object CachedObj; // 0x78
	public float StartTime; // 0x80
	public int ResPathHash; // 0x84

	// Properties
	public Dictionary<string, AsyncOperation> LoadingDependencies { get; }
	public List<string> AllDependentAbs { get; }

	// Methods

	// RVA: 0x729DD88 Offset: 0x729DD88 VA: 0x729DD88
	public Dictionary<string, AsyncOperation> get_LoadingDependencies() { }

	// RVA: 0x729DE54 Offset: 0x729DE54 VA: 0x729DE54
	public List<string> get_AllDependentAbs() { }

	// RVA: 0x729DF20 Offset: 0x729DF20 VA: 0x729DF20
	public void .ctor(ResourceID resID, string resPath, ResourceManager.ELoadAbOption abOpt, string abPath, Type type, bool preload, bool noCache, bool noDestroy, ResourceManager.ERefOwner refOwner, ResourceManager.LoadPriority loadPriority, int resPathHash) { }

	// RVA: 0x729E080 Offset: 0x729E080 VA: 0x729E080
	public void Init(ResourceID resID, string resPath, ResourceManager.ELoadAbOption abOpt, string abPath, Type type, bool preload, bool noCache, bool noDestroy, bool reInit, ResourceManager.ERefOwner refOwner, ResourceManager.LoadPriority loadPriority, int resPathHash) { }

	// RVA: 0x729E294 Offset: 0x729E294 VA: 0x729E294
	public void RegisterAction(uint ticket, Action<uint, bool, Object> callback) { }

	// RVA: 0x729E434 Offset: 0x729E434 VA: 0x729E434
	public bool IsDependOnAb(string abPath) { }

	// RVA: 0x729E500 Offset: 0x729E500 VA: 0x729E500
	public void InvokeActions(bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReqState // TypeDefIndex: 39257
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.ResAsyncRequestV2.ReqState Waiting = 0;
	public const ResourceManager.ResAsyncRequestV2.ReqState LoadingDependencies = 1;
	public const ResourceManager.ResAsyncRequestV2.ReqState LoadingAb = 2;
	public const ResourceManager.ResAsyncRequestV2.ReqState WaitLoadingAb = 3;
	public const ResourceManager.ResAsyncRequestV2.ReqState InProgress = 4;
	public const ResourceManager.ResAsyncRequestV2.ReqState Cached = 5;
	public const ResourceManager.ResAsyncRequestV2.ReqState Completed = 6;
	public const ResourceManager.ResAsyncRequestV2.ReqState Cancelled = 7;
	public const ResourceManager.ResAsyncRequestV2.ReqState Failed = 8;
	public const ResourceManager.ResAsyncRequestV2.ReqState Recycled = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DependenciesLoadState // TypeDefIndex: 39258
{

	// Fields
	public byte value__; // 0x0
	public const ResourceManager.ResAsyncRequestV2.DependenciesLoadState Loading = 0;
	public const ResourceManager.ResAsyncRequestV2.DependenciesLoadState Completed = 1;
	public const ResourceManager.ResAsyncRequestV2.DependenciesLoadState Failed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AsyncLoadPriorityList // TypeDefIndex: 39261
{

	// Fields
	public ResourceManager.AsyncLoadPriorityList.AsyncRequestList mResAsyncRequestListV2High; // 0x10
	public ResourceManager.AsyncLoadPriorityList.AsyncRequestList mResAsyncRequestListV2Normal; // 0x18
	public ResourceManager.AsyncLoadPriorityList.AsyncRequestList mResAsyncRequestListV2Low; // 0x20

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x729EADC Offset: 0x729EADC VA: 0x729EADC
	public int get_Count() { }

	// RVA: 0x729ED2C Offset: 0x729ED2C VA: 0x729ED2C
	public bool IsEmpty() { }

	// RVA: 0x729EF94 Offset: 0x729EF94 VA: 0x729EF94
	public ResourceManager.ResAsyncRequestV2 First() { }

	// RVA: 0x729F11C Offset: 0x729F11C VA: 0x729F11C
	public void AddLast(ResourceManager.ResAsyncRequestV2 loader) { }

	// RVA: 0x729F434 Offset: 0x729F434 VA: 0x729F434
	public bool Remove(ResourceManager.ResAsyncRequestV2 loader) { }

	// RVA: 0x729F57C Offset: 0x729F57C VA: 0x729F57C
	public ResourceManager.ResAsyncRequestV2 Cancel(uint ticket) { }

	// RVA: 0x729F750 Offset: 0x729F750 VA: 0x729F750
	public void Clean(List<ResourceManager.ResAsyncRequestV2> requestsToRemoveV2) { }

	[IDTag(0)]
	// RVA: 0x729F9AC Offset: 0x729F9AC VA: 0x729F9AC
	public ResourceManager.ResAsyncRequestV2 Find(string resPath, string abPath, ResourceManager.ELoadAbOption abOpt, Type type, int resPathHash) { }

	[IDTag(1)]
	// RVA: 0x729FC9C Offset: 0x729FC9C VA: 0x729FC9C
	public ResourceManager.ResAsyncRequestV2 Find(uint ticket) { }

	// RVA: 0x729FE94 Offset: 0x729FE94 VA: 0x729FE94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AsyncRequestList // TypeDefIndex: 39260
{

	// Fields
	public List<ResourceManager.ResAsyncRequestV2> asyncRequestList; // 0x10

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x729ECA4 Offset: 0x729ECA4 VA: 0x729ECA4
	public int get_Count() { }

	// RVA: 0x729EF0C Offset: 0x729EF0C VA: 0x729EF0C
	public bool IsEmpty() { }

	// RVA: 0x729F01C Offset: 0x729F01C VA: 0x729F01C
	public ResourceManager.ResAsyncRequestV2 First() { }

	// RVA: 0x729F318 Offset: 0x729F318 VA: 0x729F318
	public void AddLast(ResourceManager.ResAsyncRequestV2 loader) { }

	// RVA: 0x729F4DC Offset: 0x729F4DC VA: 0x729F4DC
	public bool Remove(ResourceManager.ResAsyncRequestV2 loader) { }

	// RVA: 0x729F618 Offset: 0x729F618 VA: 0x729F618
	public ResourceManager.ResAsyncRequestV2 Cancel(uint ticket) { }

	// RVA: 0x729F7D8 Offset: 0x729F7D8 VA: 0x729F7D8
	public void Clean(List<ResourceManager.ResAsyncRequestV2> requestsToRemoveV2) { }

	[IDTag(0)]
	// RVA: 0x729FAB8 Offset: 0x729FAB8 VA: 0x729FAB8
	public ResourceManager.ResAsyncRequestV2 Find(string resPath, string abPath, ResourceManager.ELoadAbOption abOpt, Type type, int resPathHash) { }

	[IDTag(1)]
	// RVA: 0x729FD38 Offset: 0x729FD38 VA: 0x729FD38
	public ResourceManager.ResAsyncRequestV2 Find(uint ticket) { }

	// RVA: 0x72A00F4 Offset: 0x72A00F4 VA: 0x72A00F4 Slot: 3
	public override string ToString() { }

	// RVA: 0x72A0068 Offset: 0x72A0068 VA: 0x72A0068
	public void .ctor() { }

	// RVA: 0x72A02CC Offset: 0x72A02CC VA: 0x72A02CC
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PreloadAssetKey // TypeDefIndex: 39262
{

	// Fields
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <SubType>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <MapId>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <GraphicSetting>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <PoolInitCount>k__BackingField; // 0x30

	// Properties
	public string Name { get; set; }
	public string SubType { get; set; }
	public int MapId { get; set; }
	public string GraphicSetting { get; set; }
	public int PoolInitCount { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72A02D4 Offset: 0x72A02D4 VA: 0x72A02D4
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x72A02DC Offset: 0x72A02DC VA: 0x72A02DC
	public void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x72A02E4 Offset: 0x72A02E4 VA: 0x72A02E4
	public string get_SubType() { }

	[CompilerGenerated]
	// RVA: 0x72A02EC Offset: 0x72A02EC VA: 0x72A02EC
	public void set_SubType(string value) { }

	[CompilerGenerated]
	// RVA: 0x72A02F4 Offset: 0x72A02F4 VA: 0x72A02F4
	public int get_MapId() { }

	[CompilerGenerated]
	// RVA: 0x72A02FC Offset: 0x72A02FC VA: 0x72A02FC
	public void set_MapId(int value) { }

	[CompilerGenerated]
	// RVA: 0x72A0304 Offset: 0x72A0304 VA: 0x72A0304
	public string get_GraphicSetting() { }

	[CompilerGenerated]
	// RVA: 0x72A030C Offset: 0x72A030C VA: 0x72A030C
	public void set_GraphicSetting(string value) { }

	[CompilerGenerated]
	// RVA: 0x72A0314 Offset: 0x72A0314 VA: 0x72A0314
	public int get_PoolInitCount() { }

	[CompilerGenerated]
	// RVA: 0x72A031C Offset: 0x72A031C VA: 0x72A031C
	public void set_PoolInitCount(int value) { }

	// RVA: 0x72A0324 Offset: 0x72A0324 VA: 0x72A0324
	public void .ctor(string name, int mapid, string graphic, int poolinit, string subtype = "") { }

	// RVA: 0x72A03A0 Offset: 0x72A03A0 VA: 0x72A03A0 Slot: 2
	public override int GetHashCode() { }

	[IDTag(1)]
	// RVA: 0x72A0498 Offset: 0x72A0498 VA: 0x72A0498 Slot: 0
	public override bool Equals(object obj) { }

	[IDTag(0)]
	// RVA: 0x72A057C Offset: 0x72A057C VA: 0x72A057C
	public bool Equals(ResourceManager.PreloadAssetKey obj) { }

	// RVA: 0x72A0648 Offset: 0x72A0648 VA: 0x72A0648
	public int <>iFixBaseProxy_GetHashCode() { }

	// RVA: 0x72A0650 Offset: 0x72A0650 VA: 0x72A0650
	public bool <>iFixBaseProxy_Equals(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DataUGCAsyncAssetBundle // TypeDefIndex: 39263
{

	// Fields
	public string m_abName; // 0x10
	public IEnumerator m_corEnumerator; // 0x18
	public List<Action<AssetBundle>> m_callbacks; // 0x20

	// Methods

	// RVA: 0x72A0658 Offset: 0x72A0658 VA: 0x72A0658
	public void Resolve(AssetBundle ab) { }

	// RVA: 0x72A0748 Offset: 0x72A0748 VA: 0x72A0748
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39264
{

	// Fields
	public static readonly ResourceManager.<>c <>9; // 0x0
	public static Action<uint, bool, Object> <>9__152_0; // 0x8

	// Methods

	// RVA: 0x72A07D4 Offset: 0x72A07D4 VA: 0x72A07D4
	private static void .cctor() { }

	// RVA: 0x72A0838 Offset: 0x72A0838 VA: 0x72A0838
	public void .ctor() { }

	// RVA: 0x72A0840 Offset: 0x72A0840 VA: 0x72A0840
	internal void <PreloadCabin>b__152_0(uint ticket, bool success, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 39265
{

	// Fields
	public AsyncInstantiateOperation<GameObject> asyncInstantiate; // 0x10
	public GameObject obj; // 0x18
	public Action<GameObject> onCompleted; // 0x20

	// Methods

	// RVA: 0x72A0844 Offset: 0x72A0844 VA: 0x72A0844
	public void .ctor() { }

	// RVA: 0x72A084C Offset: 0x72A084C VA: 0x72A084C
	internal void <InstantAsync>b__0(AsyncOperation _) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass502_0 // TypeDefIndex: 39266
{

	// Fields
	public Object resObj; // 0x10
	public string resPath; // 0x18
	public Action<uint, bool, Object> callback; // 0x20
	public string abPath; // 0x28

	// Methods

	// RVA: 0x72A0A14 Offset: 0x72A0A14 VA: 0x72A0A14
	public void .ctor() { }

	// RVA: 0x72A0A1C Offset: 0x72A0A1C VA: 0x72A0A1C
	internal void <GetResourceByNameAndAb>b__0(AssetBundle assetBundle) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass512_0 // TypeDefIndex: 39267
{

	// Fields
	public int dependCount; // 0x10
	public Action<AssetBundle> <>9__0; // 0x18

	// Methods

	// RVA: 0x72A0BCC Offset: 0x72A0BCC VA: 0x72A0BCC
	public void .ctor() { }

	// RVA: 0x72A0BD4 Offset: 0x72A0BD4 VA: 0x72A0BD4
	internal void <CorAsyncLoadUGCAssetBundle>b__0(AssetBundle assetBundle) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CorAsyncLoadUGCAssetBundle>d__512 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39268
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ResourceManager <>4__this; // 0x20
	public string abName; // 0x28
	public ResourceManager.DataUGCAsyncAssetBundle task; // 0x30
	private ResourceManager.<>c__DisplayClass512_0 <>8__1; // 0x38
	private string <url>5__2; // 0x40
	private UnityWebRequest <request>5__3; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72A0BE4 Offset: 0x72A0BE4 VA: 0x72A0BE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72A0C10 Offset: 0x72A0C10 VA: 0x72A0C10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72A0D14 Offset: 0x72A0D14 VA: 0x72A0D14 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x72A15EC Offset: 0x72A15EC VA: 0x72A15EC
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x72A1700 Offset: 0x72A1700 VA: 0x72A1700 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72A1708 Offset: 0x72A1708 VA: 0x72A1708 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72A1748 Offset: 0x72A1748 VA: 0x72A1748 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
