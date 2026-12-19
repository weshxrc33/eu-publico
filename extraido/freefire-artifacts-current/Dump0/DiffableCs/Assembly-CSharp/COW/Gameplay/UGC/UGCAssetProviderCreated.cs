// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public sealed class UGCAssetProviderCreated : UGCAssetProviderBase // TypeDefIndex: 33246
{

	// Fields
	private readonly EUGCAssetProviderType _providerId; // 0x18
	private readonly Texture2D _fallbackIcon; // 0x20
	private readonly Dictionary<string, UGCAssetMetadata> _assetIdToMeta; // 0x28
	private readonly Dictionary<string, UGCPreview> _uuidToUGCPreview; // 0x30
	private readonly Dictionary<string, UGCCustomLevelObjectEditorPackageInfo> _uuidToPackageInfo; // 0x38
	private readonly HashSet<string> _packageAssetIds; // 0x40
	private Dictionary<string, UGCAssetProviderCreated.LocalFileStamp> _localFileStamps; // 0x48
	private float _lastEnsureAssetsCheckTime; // 0x50

	// Properties
	public override EUGCAssetProviderType ProviderId { get; }
	public override string DisplayName { get; }

	// Methods

	// RVA: 0x58DFF5C Offset: 0x58DFF5C VA: 0x58DFF5C
	public void .ctor(EUGCAssetProviderType providerId, Texture2D fallbackIcon) { }

	// RVA: 0x58E0154 Offset: 0x58E0154 VA: 0x58E0154 Slot: 4
	public override EUGCAssetProviderType get_ProviderId() { }

	// RVA: 0x58E01B4 Offset: 0x58E01B4 VA: 0x58E01B4 Slot: 5
	public override string get_DisplayName() { }

	// RVA: 0x58E02AC Offset: 0x58E02AC VA: 0x58E02AC
	public List<FileInfo> GetCreatedFileInfos() { }

	// RVA: 0x58E06BC Offset: 0x58E06BC VA: 0x58E06BC Slot: 6
	public override void Initialize(UGCAssetExplorer explorer) { }

	// RVA: 0x58E0D6C Offset: 0x58E0D6C VA: 0x58E0D6C Slot: 19
	public override void EnsureAssetsForQuery(UGCQuery query) { }

	// RVA: 0x58E07E8 Offset: 0x58E07E8 VA: 0x58E07E8
	private void RefreshAssetsFromLocalFiles(bool useThrottle) { }

	// RVA: 0x58E1298 Offset: 0x58E1298 VA: 0x58E1298
	private void ScanSingleFile(FileInfo fileInfo) { }

	// RVA: 0x58E0DF4 Offset: 0x58E0DF4 VA: 0x58E0DF4
	private void RemoveAssetsByPath(string filePath) { }

	// RVA: 0x58E1B10 Offset: 0x58E1B10 VA: 0x58E1B10 Slot: 10
	public override bool DeleteAsset(UGCAssetRef asset) { }

	// RVA: 0x58E1E38 Offset: 0x58E1E38 VA: 0x58E1E38 Slot: 11
	public override bool IsPackageAsset(UGCAssetRef asset) { }

	// RVA: 0x58E1E9C Offset: 0x58E1E9C VA: 0x58E1E9C Slot: 13
	public override bool RenameAsset(UGCAssetRef asset, string newName) { }

	// RVA: 0x58E1914 Offset: 0x58E1914 VA: 0x58E1914
	private UGCPreview CreatePreview(IGADFDKGMEI template) { }

	// RVA: 0x58E15C8 Offset: 0x58E15C8 VA: 0x58E15C8
	private UGCAssetMetadata BuildAssetMetadata(IGADFDKGMEI template, FileInfo fileInfo) { }

	// RVA: 0x58E244C Offset: 0x58E244C VA: 0x58E244C Slot: 8
	public override UGCAssetMetadata GetAssetMetadata(string assetId) { }

	// RVA: 0x58E2530 Offset: 0x58E2530 VA: 0x58E2530 Slot: 9
	public override void PrepareAssetForLoad(UGCAssetRef asset) { }

	// RVA: 0x58E2594 Offset: 0x58E2594 VA: 0x58E2594 Slot: 21
	public override List<UGCCustomLevelObjectEditorPackageInfo> GetMergeReourceContentData(HashSet<string> assetIds) { }

	// RVA: 0x58E2890 Offset: 0x58E2890 VA: 0x58E2890 Slot: 14
	public override bool TryCreatePreview(string assetId, UGCPreviewOptions options, out UGCPreview preview) { }

	// RVA: 0x58E2A48 Offset: 0x58E2A48 VA: 0x58E2A48 Slot: 12
	public override bool IsAssetInUse(UGCAssetRef asset, bool IgnorePackage = false) { }

	// RVA: 0x58E2AC0 Offset: 0x58E2AC0 VA: 0x58E2AC0 Slot: 16
	public override bool CanAssetUpload(UGCAssetRef asset) { }

	// RVA: 0x58E2B94 Offset: 0x58E2B94 VA: 0x58E2B94
	public void <>iFixBaseProxy_Initialize(UGCAssetExplorer P0) { }

	// RVA: 0x58E2B9C Offset: 0x58E2B9C VA: 0x58E2B9C
	public void <>iFixBaseProxy_EnsureAssetsForQuery(UGCQuery P0) { }

	// RVA: 0x58E2BA4 Offset: 0x58E2BA4 VA: 0x58E2BA4
	public List<UGCCustomLevelObjectEditorPackageInfo> <>iFixBaseProxy_GetMergeReourceContentData(HashSet<string> P0) { }

	// RVA: 0x58E2BAC Offset: 0x58E2BAC VA: 0x58E2BAC
	public bool <>iFixBaseProxy_CanAssetUpload(UGCAssetRef P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LocalFileStamp // TypeDefIndex: 33245
{

	// Fields
	public long Size; // 0x10
	public DateTime LastWriteTimeUtc; // 0x18

	// Methods

	// RVA: 0x58E0DEC Offset: 0x58E0DEC VA: 0x58E0DEC
	public void .ctor() { }
}
