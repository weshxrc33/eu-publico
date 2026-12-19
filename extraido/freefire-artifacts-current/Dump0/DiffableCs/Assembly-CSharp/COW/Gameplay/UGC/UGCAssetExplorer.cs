// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public sealed class UGCAssetExplorer // TypeDefIndex: 33251
{

	// Fields
	private readonly Dictionary<string, UGCAssetMetadata> _assetIndex; // 0x10
	private readonly Dictionary<int, UGCAssetProviderBase> _providerIdToProvider; // 0x18
	private readonly Dictionary<string, UGCPreview> _previewCache; // 0x20
	private readonly List<UGCAssetProviderBase> _providers; // 0x28
	private long _maxPreviewCacheMemoryBytes; // 0x30
	private long _previewCacheMemoryThresholdBytes; // 0x38
	private float _memoryCleanupInterval; // 0x40
	public int _MaxTextureSize; // 0x44
	private UGCPreviewOptions _previewOptions; // 0x48
	private long _currentPreviewCacheMemoryBytes; // 0x50
	private float _lastMemoryCleanupTime; // 0x58
	private readonly List<KeyValuePair<string, long>> _previewMemoryUsage; // 0x60
	private Dictionary<int, string> _assetTypeIconResNameMaps; // 0x68
	private static string _defaultIconResName; // 0x0

	// Properties
	public static string DefaultIconResName { get; }

	// Methods

	// RVA: 0x58E23A0 Offset: 0x58E23A0 VA: 0x58E23A0
	public static string get_DefaultIconResName() { }

	// RVA: 0x58E8824 Offset: 0x58E8824 VA: 0x58E8824
	public void Initialize(EUGCAssetProviderType providerType) { }

	// RVA: 0x58E8E20 Offset: 0x58E8E20 VA: 0x58E8E20
	public void Destroy() { }

	// RVA: 0x58E9178 Offset: 0x58E9178 VA: 0x58E9178
	public void RegisterAsset(UGCAssetMetadata assetMetadata) { }

	// RVA: 0x58E94B4 Offset: 0x58E94B4 VA: 0x58E94B4
	public void UnregisterAsset(UGCAssetRef asset) { }

	// RVA: 0x58E9AC4 Offset: 0x58E9AC4 VA: 0x58E9AC4
	public void UpdateAsset(UGCAssetMetadata assetMetadata) { }

	// RVA: 0x58E8AC8 Offset: 0x58E8AC8 VA: 0x58E8AC8
	public void RegisterProvider(UGCAssetProviderBase provider) { }

	// RVA: 0x58E9BB4 Offset: 0x58E9BB4 VA: 0x58E9BB4
	public bool TryGetProvider(EUGCAssetProviderType providerId, out UGCAssetProviderBase provider) { }

	// RVA: -1 Offset: -1
	public bool TryGetProvider<T>(EUGCAssetProviderType providerId, out T provider) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C1834 Offset: 0x79C1834 VA: 0x79C1834
	|-UGCAssetExplorer.TryGetProvider<object>
	*/

	// RVA: 0x58E9CA0 Offset: 0x58E9CA0 VA: 0x58E9CA0
	public List<UGCAssetMetadata> Query(UGCQuery query) { }

	// RVA: 0x58EA4EC Offset: 0x58EA4EC VA: 0x58EA4EC
	public void PreRegisterAssetToUGCResourceManager(UGCAssetRef asset) { }

	// RVA: 0x58EA6F4 Offset: 0x58EA6F4 VA: 0x58EA6F4
	public UGCAssetMetadata GetMetadata(UGCAssetRef asset) { }

	// RVA: 0x58EA870 Offset: 0x58EA870 VA: 0x58EA870
	public bool IsAssetInUse(UGCAssetRef asset, bool IgnorePackage = false) { }

	// RVA: 0x58EA9A4 Offset: 0x58EA9A4 VA: 0x58EA9A4
	public bool CanAssetUpload(UGCAssetRef asset) { }

	// RVA: 0x58EAAD0 Offset: 0x58EAAD0 VA: 0x58EAAD0
	public bool DeleteAsset(UGCAssetRef asset) { }

	// RVA: 0x58EACF8 Offset: 0x58EACF8 VA: 0x58EACF8
	public bool RenameAsset(UGCAssetRef asset, string newName) { }

	// RVA: 0x58EAF70 Offset: 0x58EAF70 VA: 0x58EAF70
	public bool IsPackageAsset(UGCAssetRef asset) { }

	// RVA: 0x58EB0E8 Offset: 0x58EB0E8 VA: 0x58EB0E8
	public bool TryGetPreview(UGCAssetRef asset, out UGCPreview preview, bool useCache = true, bool autoCreatePreview = true) { }

	// RVA: 0x58EB59C Offset: 0x58EB59C VA: 0x58EB59C
	public UGCPreview GeneratePreviewData(UGCAssetRef asset) { }

	// RVA: 0x58EBCFC Offset: 0x58EBCFC VA: 0x58EBCFC
	public void SetPreviewAsMesh(UGCPreview preview, Mesh previewMesh) { }

	// RVA: 0x58EBABC Offset: 0x58EBABC VA: 0x58EBABC
	public UGCPreview CreatePreview(UGCAssetRef asset) { }

	// RVA: 0x58EBE5C Offset: 0x58EBE5C VA: 0x58EBE5C
	public void SetPreviewAsGameObject(UGCPreview preview, GameObject previewGameObject) { }

	// RVA: 0x58EBF6C Offset: 0x58EBF6C VA: 0x58EBF6C
	private void SetPreviewAsTexture(UGCPreview preview, Texture2D originalTexture) { }

	// RVA: 0x58EBBC4 Offset: 0x58EBBC4 VA: 0x58EBBC4
	private void SetPreviewAsIcon(UGCPreview preview) { }

	// RVA: 0x58EC488 Offset: 0x58EC488 VA: 0x58EC488
	private Texture2D ScaleTexture(Texture2D source, int maxSize) { }

	// RVA: 0x58EC880 Offset: 0x58EC880 VA: 0x58EC880
	public List<UGCCustomLevelObjectEditorPackageInfo> GetMergeReourceContentData(HashSet<string> assetIds) { }

	// RVA: 0x58ECB50 Offset: 0x58ECB50 VA: 0x58ECB50
	public void ProcessAllProvidersPendingPackageData() { }

	// RVA: 0x58E93D0 Offset: 0x58E93D0 VA: 0x58E93D0
	private string GetAssetKey(UGCAssetRef asset) { }

	// RVA: 0x58EB280 Offset: 0x58EB280 VA: 0x58EB280
	private string GetPreviewCacheKey(UGCAssetRef asset) { }

	// RVA: 0x58EA1C4 Offset: 0x58EA1C4 VA: 0x58EA1C4
	private bool MatchesQuery(UGCAssetMetadata asset, UGCQuery query) { }

	// RVA: 0x58E95F4 Offset: 0x58E95F4 VA: 0x58E95F4
	private void CleanupPreviewCache(UGCAssetRef asset) { }

	// RVA: 0x58E92A0 Offset: 0x58E92A0 VA: 0x58E92A0
	private void CalculateAssetMemoryEstimation(UGCAssetMetadata assetMetadata) { }

	// RVA: 0x58EB48C Offset: 0x58EB48C VA: 0x58EB48C
	private void UpdatePreviewAccessStats(string cacheKey) { }

	// RVA: 0x58ECDF0 Offset: 0x58ECDF0 VA: 0x58ECDF0
	public static string FormatBytes(long bytes) { }

	// RVA: 0x58ED018 Offset: 0x58ED018 VA: 0x58ED018
	public void .ctor() { }

	// RVA: 0x58ED288 Offset: 0x58ED288 VA: 0x58ED288
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 33250
{

	// Fields
	public UGCAssetExplorer <>4__this; // 0x10
	public UGCPreview preview; // 0x18

	// Methods

	// RVA: 0x58ED2F4 Offset: 0x58ED2F4 VA: 0x58ED2F4
	public void .ctor() { }

	// RVA: 0x58ED2FC Offset: 0x58ED2FC VA: 0x58ED2FC
	internal void <GeneratePreviewData>b__0(bool succ, UGCMesh resObj) { }

	// RVA: 0x58ED3CC Offset: 0x58ED3CC VA: 0x58ED3CC
	internal void <GeneratePreviewData>b__1(bool succ, UGCTexture resObj) { }
}
