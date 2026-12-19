// Dll : Assembly-CSharp.dll
// Namespace: 
public class UMAAssetIndexer : MonoBehaviour, ISerializationCallbackReceiver // TypeDefIndex: 653
{

	// Fields
	public static string SortOrder; // 0x0
	public static string[] SortOrders; // 0x8
	public static Dictionary<Type, Type> TypeToLookup; // 0x10
	public static Type[] Types; // 0x18
	public bool NoSaveObjectRefs; // 0x20
	public List<string> IndexedTypeNames; // 0x28
	public List<UMAAssetIndexer.AssetItem> Items; // 0x30
	public UMAMeshAsset BaseMaleBone; // 0x38
	public UMAMeshAsset BaseFemaleBone; // 0x40
	internal Dictionary<Type, Dictionary<string, UMAAssetIndexer.AssetItem>> TypeLookup; // 0x48
	private static GameObject theIndex; // 0x20
	private static UMAAssetIndexer theIndexer; // 0x28

	// Properties
	public static bool IsInstanceLoaded { get; }
	public static UMAAssetIndexer Instance { get; }

	// Methods

	// RVA: 0x62AF0E8 Offset: 0x62AF0E8 VA: 0x62AF0E8
	private static Type GetAssetType(int typeIndex) { }

	// RVA: 0x62AF180 Offset: 0x62AF180 VA: 0x62AF180
	private static int GetAssetTypeIndex(Type type) { }

	// RVA: 0x62AF4EC Offset: 0x62AF4EC VA: 0x62AF4EC
	public static bool get_IsInstanceLoaded() { }

	// RVA: 0x62AF5B8 Offset: 0x62AF5B8 VA: 0x62AF5B8
	public static UMAAssetIndexer get_Instance() { }

	// RVA: 0x62AF93C Offset: 0x62AF93C VA: 0x62AF93C
	public static void Cleanup() { }

	// RVA: 0x62AFA78 Offset: 0x62AFA78 VA: 0x62AFA78
	public void ClearResourceRef() { }

	// RVA: -1 Offset: -1
	public UMAAssetIndexer.AssetItem GetAssetItem<T>(string Name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EB8D8 Offset: 0x79EB8D8 VA: 0x79EB8D8
	|-UMAAssetIndexer.GetAssetItem<object>
	|
	|-RVA: 0x79EBBA4 Offset: 0x79EBBA4 VA: 0x79EBBA4
	|-UMAAssetIndexer.GetAssetItem<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public List<T> GetAllAssets<T>(string[] foldersToSearch) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EAF74 Offset: 0x79EAF74 VA: 0x79EAF74
	|-UMAAssetIndexer.GetAllAssets<object>
	*/

	// RVA: -1 Offset: -1
	public T GetAsset<T>(int nameHash, string[] foldersToSearch) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EB3A4 Offset: 0x79EB3A4 VA: 0x79EB3A4
	|-UMAAssetIndexer.GetAsset<object>
	*/

	// RVA: 0x62B003C Offset: 0x62B003C VA: 0x62B003C
	private void GetEvilAssetNameAndHash(Type type, Object o, ref string assetName, ref int assetHash) { }

	// RVA: -1 Offset: -1
	public T GetAsset<T>(string name, string[] foldersToSearch) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EB758 Offset: 0x79EB758 VA: 0x79EB758
	|-UMAAssetIndexer.GetAsset<object>
	*/

	// RVA: 0x62B0194 Offset: 0x62B0194 VA: 0x62B0194
	private bool AssetFolderCheck(UMAAssetIndexer.AssetItem itemToCheck, string[] foldersToSearch) { }

	// RVA: 0x62B0238 Offset: 0x62B0238 VA: 0x62B0238
	public void AddAsset(Type type, string Name, string Path, Object o, bool SkipBundleCheck = false) { }

	// RVA: 0x62B03FC Offset: 0x62B03FC VA: 0x62B03FC
	private void AddAssetItem(UMAAssetIndexer.AssetItem ai, bool SkipBundleCheck = false) { }

	// RVA: 0x62B0868 Offset: 0x62B0868 VA: 0x62B0868
	internal void UpdateDictionaries(bool SkipBundleCheck = false) { }

	// RVA: 0x62B0B6C Offset: 0x62B0B6C VA: 0x62B0B6C
	public void CreateLookupDictionary(Type type) { }

	// RVA: 0x62B0CC0 Offset: 0x62B0CC0 VA: 0x62B0CC0
	private void UpdateList(bool beforeSerialize = false) { }

	// RVA: 0x62AFE8C Offset: 0x62AFE8C VA: 0x62AFE8C
	public Dictionary<string, UMAAssetIndexer.AssetItem> GetAssetDictionary(Type type) { }

	// RVA: 0x62B0FF0 Offset: 0x62B0FF0 VA: 0x62B0FF0
	public void RebuildIndex() { }

	// RVA: 0x62B1160 Offset: 0x62B1160 VA: 0x62B1160
	public UMAMeshData GetBaseBoneData(bool isMale) { }

	// RVA: 0x62B1264 Offset: 0x62B1264 VA: 0x62B1264 Slot: 4
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x62B126C Offset: 0x62B126C VA: 0x62B126C Slot: 5
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x62B1320 Offset: 0x62B1320 VA: 0x62B1320
	public void .ctor() { }

	// RVA: 0x62B145C Offset: 0x62B145C VA: 0x62B145C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAssetItemType // TypeDefIndex: 651
{

	// Fields
	public int value__; // 0x0
	public const UMAAssetIndexer.EAssetItemType EAssetItemType_Slot = 0;
	public const UMAAssetIndexer.EAssetItemType EAssetItemType_Overlay = 1;
	public const UMAAssetIndexer.EAssetItemType EAssetItemType_Race = 2;
	public const UMAAssetIndexer.EAssetItemType EAssetItemType_TextRecipe = 3;
	public const UMAAssetIndexer.EAssetItemType EAssetItemType_WardrobeRecipe = 4;
	public const UMAAssetIndexer.EAssetItemType EAssetItemType_MAX = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AssetItem // TypeDefIndex: 652
{

	// Fields
	public string _QualifiedName; // 0x10
	public int _TypeIndex; // 0x18
	public string _Name; // 0x20
	public Object m_Item; // 0x28
	public string _Path; // 0x30

	// Properties
	public Object _Item { get; }
	public Type _Type { get; }
	public string _AssetBaseName { get; }
	public string AssetName { get; }
	public string EvilName { get; }

	// Methods

	// RVA: 0x62B191C Offset: 0x62B191C VA: 0x62B191C
	public Object get__Item() { }

	// RVA: 0x62B06D4 Offset: 0x62B06D4 VA: 0x62B06D4
	public Type get__Type() { }

	// RVA: 0x62B1924 Offset: 0x62B1924 VA: 0x62B1924
	public string get__AssetBaseName() { }

	// RVA: 0x62B19B4 Offset: 0x62B19B4 VA: 0x62B19B4
	public string get_AssetName() { }

	// RVA: 0x62B1158 Offset: 0x62B1158 VA: 0x62B1158
	public string get_EvilName() { }

	// RVA: 0x62B19D0 Offset: 0x62B19D0 VA: 0x62B19D0
	public static string GetEvilName(Object o) { }

	// RVA: 0x62B02D0 Offset: 0x62B02D0 VA: 0x62B02D0
	public void .ctor(Type Type, string Name, string Path, Object Item) { }

	// RVA: 0x62B1B7C Offset: 0x62B1B7C VA: 0x62B1B7C
	public void .ctor(Type Type, Object Item) { }
}
