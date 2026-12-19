// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class DynamicAssetLoader : MonoBehaviour // TypeDefIndex: 1065
{

	// Fields
	private static DynamicAssetLoader _instance; // 0x0
	[HideInInspector]
	public bool isInitialized; // 0x20
	[Space]
	public RaceData placeholderRace; // 0x28
	public UMATextRecipe placeholderWardrobeRecipe; // 0x30
	public SlotDataAsset placeholderSlot; // 0x38
	public OverlayDataAsset placeholderOverlay; // 0x40
	[HideInInspector]
	public bool debugOnFail; // 0x48

	// Properties
	public static DynamicAssetLoader Instance { get; set; }

	// Methods

	// RVA: 0x18AEBC0 Offset: 0x18AEBC0 VA: 0x18AEBC0
	public static DynamicAssetLoader get_Instance() { }

	// RVA: 0x18B152C Offset: 0x18B152C VA: 0x18B152C
	public static void set_Instance(DynamicAssetLoader value) { }

	// RVA: 0x18B1588 Offset: 0x18B1588 VA: 0x18B1588
	private void Awake() { }

	// RVA: 0x18B172C Offset: 0x18B172C VA: 0x18B172C
	private void Start() { }

	// RVA: 0x18B173C Offset: 0x18B173C VA: 0x18B173C
	private void OnDestroy() { }

	// RVA: 0x18B160C Offset: 0x18B160C VA: 0x18B160C
	private void StartCO() { }

	// RVA: 0x18B13B0 Offset: 0x18B13B0 VA: 0x18B13B0
	public static DynamicAssetLoader FindInstance() { }

	// RVA: -1 Offset: -1 Slot: 4
	public virtual bool AddAssets<T>(ref Dictionary<string, List<string>> assetBundlesUsedDict, bool searchResources, bool searchBundles, bool downloadAssetsEnabled, string bundlesToSearch = "", string resourcesFolderPath = "", Nullable<int> assetNameHash, string assetName = "", Action<T[]> callback, bool forceDownloadAll = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FCEA0 Offset: 0x78FCEA0 VA: 0x78FCEA0
	|-DynamicAssetLoader.AddAssets<object>
	*/

	// RVA: -1 Offset: -1
	public bool AddAssets<T>(bool searchResources, bool searchBundles, bool downloadAssetsEnabled, string bundlesToSearch = "", string resourcesFolderPath = "", Nullable<int> assetNameHash, string assetName = "", Action<T[]> callback, bool forceDownloadAll = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FCD78 Offset: 0x78FCD78 VA: 0x78FCD78
	|-DynamicAssetLoader.AddAssets<object>
	*/

	// RVA: -1 Offset: -1
	public bool AddAssetsFromResourcesIndex<T>(ref List<T> assetsToReturn, string[] resourcesFolderPathArray, Nullable<int> assetNameHash, string assetName = "") { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FD248 Offset: 0x78FD248 VA: 0x78FD248
	|-DynamicAssetLoader.AddAssetsFromResourcesIndex<object>
	*/

	// RVA: 0x18B1818 Offset: 0x18B1818 VA: 0x18B1818
	private string[] SearchStringToArray(string searchString = "") { }

	// RVA: 0x18B19C0 Offset: 0x18B19C0 VA: 0x18B19C0 Slot: 5
	public virtual void AddWardrobeRecipes(Action<UMAWardrobeRecipe[]> callback) { }

	// RVA: 0x18B1AD8 Offset: 0x18B1AD8 VA: 0x18B1AD8
	public void .ctor() { }
}
