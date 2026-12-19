// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public sealed class UGCAssetProviderStore : UGCAssetProviderBase // TypeDefIndex: 33249
{

	// Fields
	private readonly EUGCAssetProviderType _providerId; // 0x18
	private readonly Texture2D _fallbackIcon; // 0x20
	private readonly Dictionary<string, UGCAssetMetadata> _assetIdToMeta; // 0x28
	private readonly Dictionary<string, UGCPreview> _uuidToUGCPreview; // 0x30
	private readonly Dictionary<string, UGCCustomLevelObjectEditorPackageInfo> _uuidToPackageInfo; // 0x38
	private readonly HashSet<string> _packageAssetIds; // 0x40
	private readonly Dictionary<string, UGCResourceShopMetaData> _pendingPackageDatas; // 0x48
	private Dictionary<string, UGCAssetProviderStore.LocalFileStamp> _localFileStamps; // 0x50
	private Dictionary<string, UGCAssetProviderStore.LocalFileStamp> _nextLocalFileStamps; // 0x58
	private readonly List<KeyValuePair<string, UGCResourceIndexEntry>> _indexEntriesScratch; // 0x60
	private float _lastEnsureAssetsCheckTime; // 0x68
	private Dictionary<ulong, int> _mapDepVersions; // 0x70
	private ResCollectingContext _localFileResRefInProject; // 0x78
	private int m_lastUpdateResCollectingContextFrameCount; // 0x80

	// Properties
	private Dictionary<ulong, int> MapDepVersions { get; }
	public override EUGCAssetProviderType ProviderId { get; }
	public override string DisplayName { get; }

	// Methods

	// RVA: 0x58E2BB4 Offset: 0x58E2BB4 VA: 0x58E2BB4
	private Dictionary<ulong, int> get_MapDepVersions() { }

	// RVA: 0x58E2EE8 Offset: 0x58E2EE8 VA: 0x58E2EE8
	public void .ctor(EUGCAssetProviderType providerId, Texture2D fallbackIcon) { }

	// RVA: 0x58E319C Offset: 0x58E319C VA: 0x58E319C Slot: 4
	public override EUGCAssetProviderType get_ProviderId() { }

	// RVA: 0x58E31FC Offset: 0x58E31FC VA: 0x58E31FC Slot: 5
	public override string get_DisplayName() { }

	// RVA: 0x58E32F4 Offset: 0x58E32F4 VA: 0x58E32F4
	private bool IsAssetTypeInBlockList(UGCCustomLevelObjectEditorPackageInfo packageInfo, string assetUUID, MFABJLNMPLP assetType) { }

	// RVA: 0x58E33E0 Offset: 0x58E33E0 VA: 0x58E33E0 Slot: 6
	public override void Initialize(UGCAssetExplorer explorer) { }

	// RVA: 0x58E3FEC Offset: 0x58E3FEC VA: 0x58E3FEC Slot: 19
	public override void EnsureAssetsForQuery(UGCQuery query) { }

	// RVA: 0x58E2C3C Offset: 0x58E2C3C VA: 0x58E2C3C
	private static Dictionary<ulong, int> TryGetMapDependencyVersions() { }

	// RVA: 0x58E406C Offset: 0x58E406C VA: 0x58E406C
	private static bool TrySelectIndexEntryForResourceId(ulong resourceId, List<UGCAssetProviderStore.IndexFileCandidate> candidates, Dictionary<ulong, int> mapDepVersions, out UGCAssetProviderStore.IndexFileCandidate selected) { }

	// RVA: 0x58E3550 Offset: 0x58E3550 VA: 0x58E3550
	private void RefreshAssetsFromLocalFiles(bool useThrottle) { }

	// RVA: 0x58E4718 Offset: 0x58E4718 VA: 0x58E4718
	private void ScanSingleFile(FileInfo fileInfo, UGCResourceIndexEntry entry) { }

	// RVA: 0x58E4334 Offset: 0x58E4334 VA: 0x58E4334
	private void RemoveAssetsByPath(string filePath) { }

	// RVA: 0x58E5A54 Offset: 0x58E5A54 VA: 0x58E5A54 Slot: 10
	public override bool DeleteAsset(UGCAssetRef asset) { }

	// RVA: 0x58E6140 Offset: 0x58E6140 VA: 0x58E6140 Slot: 11
	public override bool IsPackageAsset(UGCAssetRef asset) { }

	// RVA: 0x58E63A0 Offset: 0x58E63A0 VA: 0x58E63A0 Slot: 13
	public override bool RenameAsset(UGCAssetRef asset, string newName) { }

	[IDTag(2)]
	// RVA: 0x58E6418 Offset: 0x58E6418 VA: 0x58E6418
	private UGCPreview CreatePreview(UGCVFSFileBaseInfo info) { }

	[IDTag(1)]
	// RVA: 0x58E591C Offset: 0x58E591C VA: 0x58E591C
	private UGCPreview CreatePreview(IGADFDKGMEI uGCTemplate) { }

	[IDTag(0)]
	// RVA: 0x58E650C Offset: 0x58E650C VA: 0x58E650C
	private UGCPreview CreatePreview(UGCCustomLevelObjectEditorManifest.LibraryItem item, UGCAssetMetadata metadata, UGCCustomLevelObjectEditorPackageInfo packageInfo) { }

	// RVA: 0x58E55B0 Offset: 0x58E55B0 VA: 0x58E55B0
	private UGCStoreMetadata BuildAssetMetadata(IGADFDKGMEI template, FileInfo fileInfo, UGCResourceIndexEntry entry) { }

	// RVA: 0x58E4D48 Offset: 0x58E4D48 VA: 0x58E4D48
	private void RegisterManifestLibraryItemRecursive(UGCCustomLevelObjectEditorPackageInfo packageInfo, UGCCustomLevelObjectEditorManifest.LibraryItem item, FileInfo fileInfo, UGCResourceIndexEntry entry) { }

	// RVA: 0x58E6A6C Offset: 0x58E6A6C VA: 0x58E6A6C
	private bool GetPackageFileSize(KMNIGEHBLMD downloadDesc, string PackageUUID, out int fileSize) { }

	// RVA: 0x58E6980 Offset: 0x58E6980 VA: 0x58E6980
	private string BuildManifestAssetId(UGCCustomLevelObjectEditorManifest.ManifestData manifest, UGCCustomLevelObjectEditorManifest.LibraryItem item) { }

	// RVA: 0x58E67CC Offset: 0x58E67CC VA: 0x58E67CC
	private MFABJLNMPLP GetResourceTypeFromManifestItem(UGCCustomLevelObjectEditorManifest.LibraryItem item) { }

	// RVA: 0x58E6C80 Offset: 0x58E6C80 VA: 0x58E6C80 Slot: 8
	public override UGCAssetMetadata GetAssetMetadata(string assetId) { }

	// RVA: 0x58E6D64 Offset: 0x58E6D64 VA: 0x58E6D64 Slot: 9
	public override void PrepareAssetForLoad(UGCAssetRef asset) { }

	// RVA: 0x58E6DC8 Offset: 0x58E6DC8 VA: 0x58E6DC8 Slot: 21
	public override List<UGCCustomLevelObjectEditorPackageInfo> GetMergeReourceContentData(HashSet<string> assetIds) { }

	// RVA: 0x58E5424 Offset: 0x58E5424 VA: 0x58E5424
	private void QueueStorePendingPackageDataFromLocalFile(UGCResourceIndexEntry entry) { }

	// RVA: 0x58E70C4 Offset: 0x58E70C4 VA: 0x58E70C4 Slot: 20
	public override void ProcessPendingPackageData() { }

	// RVA: 0x58E7E44 Offset: 0x58E7E44 VA: 0x58E7E44 Slot: 14
	public override bool TryCreatePreview(string assetId, UGCPreviewOptions options, out UGCPreview preview) { }

	// RVA: 0x58E7FFC Offset: 0x58E7FFC VA: 0x58E7FFC
	public ResCollectingContext GetLocalFileResRefInProject() { }

	// RVA: 0x58E80D4 Offset: 0x58E80D4 VA: 0x58E80D4 Slot: 12
	public override bool IsAssetInUse(UGCAssetRef asset, bool IgnorePackage = false) { }

	// RVA: 0x58E87C8 Offset: 0x58E87C8 VA: 0x58E87C8
	public void <>iFixBaseProxy_Initialize(UGCAssetExplorer P0) { }

	// RVA: 0x58E87D0 Offset: 0x58E87D0 VA: 0x58E87D0
	public void <>iFixBaseProxy_EnsureAssetsForQuery(UGCQuery P0) { }

	// RVA: 0x58E87D8 Offset: 0x58E87D8 VA: 0x58E87D8
	public List<UGCCustomLevelObjectEditorPackageInfo> <>iFixBaseProxy_GetMergeReourceContentData(HashSet<string> P0) { }

	// RVA: 0x58E87E0 Offset: 0x58E87E0 VA: 0x58E87E0
	public void <>iFixBaseProxy_ProcessPendingPackageData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LocalFileStamp // TypeDefIndex: 33247
{

	// Fields
	public string FilePath; // 0x10
	public long Size; // 0x18
	public DateTime LastWriteTimeUtc; // 0x20

	// Methods

	// RVA: 0x58E432C Offset: 0x58E432C VA: 0x58E432C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct IndexFileCandidate // TypeDefIndex: 33248
{

	// Fields
	public string IndexKey; // 0x0
	public UGCResourceIndexEntry Entry; // 0x8
	public FileInfo FileInfo; // 0x10
}
