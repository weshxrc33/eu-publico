// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicRaceLibrary : RaceLibrary // TypeDefIndex: 639
{

	// Fields
	public bool dynamicallyAddFromResources; // 0x30
	[Tooltip("Limit the Global Library search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesFolderPath; // 0x38
	public bool dynamicallyAddFromAssetBundles; // 0x40
	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundleNamesToSearch; // 0x48
	public Dictionary<string, List<string>> assetBundlesUsedDict; // 0x50
	private bool allStartingAssetsAdded; // 0x58
	[HideInInspector]
	public bool downloadAssetsEnabled; // 0x59

	// Methods

	// RVA: 0x62A7A98 Offset: 0x62A7A98 VA: 0x62A7A98
	public void Awake() { }

	// RVA: 0x62A7A9C Offset: 0x62A7A9C VA: 0x62A7A9C
	public void Start() { }

	// RVA: 0x62A7B50 Offset: 0x62A7B50 VA: 0x62A7B50
	private void OnDestroy() { }

	// RVA: 0x62A7B54 Offset: 0x62A7B54 VA: 0x62A7B54
	public void ClearEditorAddedAssets() { }

	// RVA: 0x62A7B58 Offset: 0x62A7B58 VA: 0x62A7B58
	public void UpdateDynamicRaceLibrary(bool downloadAssets, Nullable<int> raceHash) { }

	// RVA: 0x62A7D68 Offset: 0x62A7D68 VA: 0x62A7D68
	public void UpdateDynamicRaceLibrary(string raceName) { }

	// RVA: 0x62A7E9C Offset: 0x62A7E9C VA: 0x62A7E9C
	private void AddRaces(RaceData[] races) { }

	// RVA: 0x62A8284 Offset: 0x62A8284 VA: 0x62A8284 Slot: 4
	public override void AddRace(RaceData race) { }

	// RVA: 0x62A8788 Offset: 0x62A8788 VA: 0x62A8788 Slot: 5
	public override RaceData GetRace(string raceName) { }

	// RVA: 0x62A8790 Offset: 0x62A8790 VA: 0x62A8790
	public RaceData GetRace(string raceName, bool allowUpdate = true) { }

	// RVA: 0x62A8A3C Offset: 0x62A8A3C VA: 0x62A8A3C Slot: 6
	public override RaceData GetRace(int nameHash) { }

	// RVA: 0x62A8A44 Offset: 0x62A8A44 VA: 0x62A8A44
	public RaceData GetRace(int nameHash, bool allowUpdate = true) { }

	// RVA: 0x62A8D28 Offset: 0x62A8D28 VA: 0x62A8D28
	public RaceData[] GetAllRacesBase() { }

	// RVA: 0x62A8D30 Offset: 0x62A8D30 VA: 0x62A8D30 Slot: 7
	public override RaceData[] GetAllRaces() { }

	// RVA: 0x62A8D5C Offset: 0x62A8D5C VA: 0x62A8D5C
	public string GetOriginatingAssetBundle(string raceName) { }

	// RVA: 0x62A8FFC Offset: 0x62A8FFC VA: 0x62A8FFC
	public void .ctor() { }
}
