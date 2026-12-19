// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicOverlayLibrary : OverlayLibrary // TypeDefIndex: 638
{

	// Fields
	public bool dynamicallyAddFromResources; // 0x36
	[Tooltip("Limit the Resources search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesFolderPath; // 0x38
	public bool dynamicallyAddFromAssetBundles; // 0x40
	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundleNamesToSearch; // 0x48
	public Dictionary<string, List<string>> assetBundlesUsedDict; // 0x50
	[HideInInspector]
	public bool downloadAssetsEnabled; // 0x58

	// Methods

	// RVA: 0x62A684C Offset: 0x62A684C VA: 0x62A684C
	public void Start() { }

	// RVA: 0x62A6900 Offset: 0x62A6900 VA: 0x62A6900
	private void OnDestroy() { }

	// RVA: 0x62A6904 Offset: 0x62A6904 VA: 0x62A6904
	public void ClearEditorAddedAssets() { }

	// RVA: 0x62A6908 Offset: 0x62A6908 VA: 0x62A6908
	public void UpdateDynamicOverlayLibrary(Nullable<int> nameHash) { }

	// RVA: 0x62A6A54 Offset: 0x62A6A54 VA: 0x62A6A54
	public void UpdateDynamicOverlayLibrary(string overlayName) { }

	// RVA: 0x62A6B88 Offset: 0x62A6B88 VA: 0x62A6B88
	private void AddOverlayAssets(OverlayDataAsset[] overlays) { }

	// RVA: 0x62A6C04 Offset: 0x62A6C04 VA: 0x62A6C04 Slot: 5
	public override OverlayData InstantiateOverlay(string name) { }

	// RVA: 0x62A6E78 Offset: 0x62A6E78 VA: 0x62A6E78 Slot: 6
	public override OverlayData InstantiateOverlay(int nameHash) { }

	// RVA: 0x62A7190 Offset: 0x62A7190 VA: 0x62A7190 Slot: 7
	public override OverlayData InstantiateOverlay(string name, Color color) { }

	// RVA: 0x62A73A8 Offset: 0x62A73A8 VA: 0x62A73A8 Slot: 8
	public override OverlayData InstantiateOverlay(int nameHash, Color color) { }

	// RVA: 0x62A7664 Offset: 0x62A7664 VA: 0x62A7664
	public string GetOriginatingAssetBundle(string overlayName) { }

	// RVA: 0x62A7904 Offset: 0x62A7904 VA: 0x62A7904
	public void .ctor() { }
}
