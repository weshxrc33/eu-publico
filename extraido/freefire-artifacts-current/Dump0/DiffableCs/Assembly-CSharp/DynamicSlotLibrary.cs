// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicSlotLibrary : SlotLibrary // TypeDefIndex: 640
{

	// Fields
	public bool dynamicallyAddFromResources; // 0x30
	[Tooltip("Limit the Resources search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesFolderPath; // 0x38
	public bool dynamicallyAddFromAssetBundles; // 0x40
	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundleNamesToSearch; // 0x48
	public Dictionary<string, List<string>> assetBundlesUsedDict; // 0x50
	[HideInInspector]
	public bool downloadAssetsEnabled; // 0x58

	// Methods

	// RVA: 0x62A9184 Offset: 0x62A9184 VA: 0x62A9184
	public void Start() { }

	// RVA: 0x62A9238 Offset: 0x62A9238 VA: 0x62A9238
	private void OnDestroy() { }

	// RVA: 0x62A923C Offset: 0x62A923C VA: 0x62A923C
	public void ClearEditorAddedAssets() { }

	// RVA: 0x62A9240 Offset: 0x62A9240 VA: 0x62A9240
	public void UpdateDynamicSlotLibrary(Nullable<int> nameHash) { }

	// RVA: 0x62A938C Offset: 0x62A938C VA: 0x62A938C
	public void UpdateDynamicSlotLibrary(string slotName) { }

	// RVA: 0x62A94C0 Offset: 0x62A94C0 VA: 0x62A94C0 Slot: 12
	public override SlotDataAsset GetSlotDataAsset(string name) { }

	// RVA: 0x62A96F4 Offset: 0x62A96F4 VA: 0x62A96F4
	private void AddSlotAssets(SlotDataAsset[] slots) { }

	// RVA: 0x62A9770 Offset: 0x62A9770 VA: 0x62A9770 Slot: 6
	public override SlotData InstantiateSlot(string name) { }

	// RVA: 0x62A9AA0 Offset: 0x62A9AA0 VA: 0x62A9AA0 Slot: 7
	public override SlotData InstantiateSlot(int nameHash) { }

	// RVA: 0x62A9CD0 Offset: 0x62A9CD0 VA: 0x62A9CD0 Slot: 8
	public override SlotData InstantiateSlot(string name, List<OverlayData> overlayList) { }

	// RVA: 0x62A9EBC Offset: 0x62A9EBC VA: 0x62A9EBC Slot: 9
	public override SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList) { }

	// RVA: 0x62AA12C Offset: 0x62AA12C VA: 0x62AA12C
	public string GetOriginatingAssetBundle(string slotName) { }

	// RVA: 0x62AA488 Offset: 0x62AA488 VA: 0x62AA488
	public void .ctor() { }
}
