// Dll : Assembly-CSharp.dll
// Namespace: UMACharacterSystem
public class DynamicCharacterSystem : DynamicCharacterSystemBase // TypeDefIndex: 1058
{

	// Fields
	public Dictionary<int, UMATextRecipe> RecipeIndex; // 0x20
	public Dictionary<string, Dictionary<string, List<UMATextRecipe>>> Recipes; // 0x28
	public Dictionary<string, string> CharacterRecipes; // 0x30
	public bool initializeOnAwake; // 0x38
	[HideInInspector]
	public bool initialized; // 0x39
	private bool isInitializing; // 0x3A
	public bool dynamicallyAddFromResources; // 0x3B
	[Tooltip("Limit the Global Library search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesCharactersFolder; // 0x40
	[Tooltip("Limit the Global Library search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesRecipesFolder; // 0x48
	public bool dynamicallyAddFromAssetBundles; // 0x50
	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundlesForCharactersToSearch; // 0x58
	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundlesForRecipesToSearch; // 0x60
	[Tooltip("If true will automatically scan and add all UMATextRecipes from any downloaded bundles.")]
	public bool addAllRecipesFromDownloadedBundles; // 0x68
	[HideInInspector]
	public UMAContext context; // 0x70
	public Dictionary<string, List<string>> assetBundlesUsedDict; // 0x78
	[HideInInspector]
	public bool downloadAssetsEnabled; // 0x80
	public static bool ManulInit; // 0x0
	private static DynamicCharacterSystem m_Instance; // 0x8

	// Methods

	// RVA: 0x18AE420 Offset: 0x18AE420 VA: 0x18AE420
	private void OnDestroy() { }

	// RVA: 0x18AE4FC Offset: 0x18AE4FC VA: 0x18AE4FC Slot: 4
	public override void Awake() { }

	// RVA: 0x18AE628 Offset: 0x18AE628 VA: 0x18AE628 Slot: 6
	public override void Start() { }

	// RVA: 0x18AE6B0 Offset: 0x18AE6B0 VA: 0x18AE6B0
	public static void ResetManualInitAndEnsureInitd() { }

	// RVA: 0x18AE78C Offset: 0x18AE78C VA: 0x18AE78C Slot: 9
	public override void Init() { }

	// RVA: 0x18AECA4 Offset: 0x18AECA4 VA: 0x18AECA4
	public void EnsureRaceKey(string race) { }

	// RVA: 0x18AED88 Offset: 0x18AED88 VA: 0x18AED88
	public void RefreshRaceKeys() { }

	// RVA: 0x18AFC58 Offset: 0x18AFC58 VA: 0x18AFC58 Slot: 7
	public override void Refresh(bool forceUpdateRaceLibrary = true, string bundleToGather = "") { }

	// RVA: 0x18AECA0 Offset: 0x18AECA0 VA: 0x18AECA0
	private void GatherCharacterRecipes(string filename = "", string bundleToGather = "") { }

	// RVA: 0x18AFFB4 Offset: 0x18AFFB4 VA: 0x18AFFB4
	private void GatherRecipeFiles(int filenamehash = 0, string bundleToGather = "") { }

	// RVA: 0x18B0328 Offset: 0x18B0328 VA: 0x18B0328
	public void AddRecipesFromAB(UMATextRecipe[] uparts) { }

	// RVA: 0x18B0330 Offset: 0x18B0330 VA: 0x18B0330
	public void AddRecipe(UMATextRecipe upart) { }

	// RVA: 0x18AF388 Offset: 0x18AF388 VA: 0x18AF388
	public void AddRecipes(UMATextRecipe[] uparts, int filenamehash = 0) { }

	// RVA: 0x18B044C Offset: 0x18B044C VA: 0x18B044C
	public UMATextRecipe GetRecipe(int filenamehash, bool dynamicallyAdd = true) { }

	// RVA: 0x18B0534 Offset: 0x18B0534 VA: 0x18B0534
	public string GetOriginatingAssetBundle(string recipeName) { }

	// RVA: 0x18B0810 Offset: 0x18B0810 VA: 0x18B0810 Slot: 11
	public override List<string> GetRecipeNamesForRaceSlot(string race, string slot) { }

	// RVA: 0x18B0B50 Offset: 0x18B0B50 VA: 0x18B0B50 Slot: 12
	public override List<UMARecipeBase> GetRecipesForRaceSlot(string race, string slot) { }

	// RVA: 0x18B0E74 Offset: 0x18B0E74 VA: 0x18B0E74 Slot: 13
	public override bool CheckRecipeAvailability(string recipeName) { }

	// RVA: 0x18B0FF8 Offset: 0x18B0FF8 VA: 0x18B0FF8 Slot: 10
	public override UMARecipeBase GetBaseRecipe(int filename, bool dynamicallyAdd = true) { }

	// RVA: 0x18B0FFC Offset: 0x18B0FFC VA: 0x18B0FFC
	public void .ctor() { }
}
