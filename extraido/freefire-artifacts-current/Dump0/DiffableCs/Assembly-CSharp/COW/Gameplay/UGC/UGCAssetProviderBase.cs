// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCAssetProviderBase // TypeDefIndex: 33252
{

	// Fields
	protected UGCAssetExplorer _explorer; // 0x10

	// Properties
	public abstract EUGCAssetProviderType ProviderId { get; }
	public abstract string DisplayName { get; }

	// Methods

	//  Slot: 4
	public abstract EUGCAssetProviderType get_ProviderId();

	//  Slot: 5
	public abstract string get_DisplayName();

	// RVA: 0x58ED410 Offset: 0x58ED410 VA: 0x58ED410 Slot: 6
	public virtual void Initialize(UGCAssetExplorer explorer) { }

	// RVA: 0x58ED478 Offset: 0x58ED478 VA: 0x58ED478 Slot: 7
	public virtual void Shutdown() { }

	//  Slot: 8
	public abstract UGCAssetMetadata GetAssetMetadata(string assetId);

	//  Slot: 9
	public abstract void PrepareAssetForLoad(UGCAssetRef asset);

	//  Slot: 10
	public abstract bool DeleteAsset(UGCAssetRef asset);

	//  Slot: 11
	public abstract bool IsPackageAsset(UGCAssetRef asset);

	//  Slot: 12
	public abstract bool IsAssetInUse(UGCAssetRef asset, bool IgnorePackage = false);

	//  Slot: 13
	public abstract bool RenameAsset(UGCAssetRef asset, string newName);

	//  Slot: 14
	public abstract bool TryCreatePreview(string assetId, UGCPreviewOptions options, out UGCPreview preview);

	// RVA: 0x58ED4E0 Offset: 0x58ED4E0 VA: 0x58ED4E0 Slot: 15
	public virtual long EstimateAssetMemoryUsage(string assetId) { }

	// RVA: 0x58ED5B8 Offset: 0x58ED5B8 VA: 0x58ED5B8 Slot: 16
	public virtual bool CanAssetUpload(UGCAssetRef asset) { }

	// RVA: 0x58ED614 Offset: 0x58ED614 VA: 0x58ED614 Slot: 17
	public virtual long EstimatePreviewMemoryUsage(string assetId, UGCPreviewOptions options) { }

	// RVA: 0x58ED6F4 Offset: 0x58ED6F4 VA: 0x58ED6F4 Slot: 18
	public virtual void Tick(float deltaTime) { }

	// RVA: 0x58ED764 Offset: 0x58ED764 VA: 0x58ED764 Slot: 19
	public virtual void EnsureAssetsForQuery(UGCQuery query) { }

	// RVA: 0x58ED7C0 Offset: 0x58ED7C0 VA: 0x58ED7C0 Slot: 20
	public virtual void ProcessPendingPackageData() { }

	// RVA: 0x58ED814 Offset: 0x58ED814 VA: 0x58ED814 Slot: 21
	public virtual List<UGCCustomLevelObjectEditorPackageInfo> GetMergeReourceContentData(HashSet<string> assetIds) { }

	// RVA: 0x58ED87C Offset: 0x58ED87C VA: 0x58ED87C
	protected void RegisterAsset(UGCAssetMetadata assetMetadata) { }

	// RVA: 0x58ED8FC Offset: 0x58ED8FC VA: 0x58ED8FC
	protected void UnregisterAsset(string assetId) { }

	// RVA: 0x58EDA44 Offset: 0x58EDA44 VA: 0x58EDA44
	protected void .ctor() { }
}
