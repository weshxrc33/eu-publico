// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceShopEditorManager : SingletonModule<UGCResourceShopEditorManager> // TypeDefIndex: 32949
{

	// Fields
	public static uint SHOP_LEVEL_OBJECT_CATEGORY; // 0x0
	public static uint TEMPLATE_LEVEL_OBJECT_CATEGORY; // 0x4
	private List<UGCResourceShopItem> m_LibraryItems; // 0x18
	public UGCResourceShopDisplayData SearchDisplayData; // 0x20
	public Dictionary<string, UGCResourceShopDisplayData> DisplayDataDictionary; // 0x28

	// Properties
	public List<UGCResourceShopItem> LibraryItems { get; }

	// Methods

	// RVA: 0x57B3D60 Offset: 0x57B3D60 VA: 0x57B3D60
	public List<UGCResourceShopItem> get_LibraryItems() { }

	// RVA: 0x57B3DC0 Offset: 0x57B3DC0 VA: 0x57B3DC0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x57B3E1C Offset: 0x57B3E1C VA: 0x57B3E1C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x57B3E7C Offset: 0x57B3E7C VA: 0x57B3E7C
	public void ClearData() { }

	// RVA: 0x57B3F30 Offset: 0x57B3F30 VA: 0x57B3F30
	public string GetDisPlayType(int mainCategory, int subCategory, int sortId) { }

	// RVA: 0x57B4054 Offset: 0x57B4054 VA: 0x57B4054
	public string ConvertShopItemShareCode(string source, bool withPrefix) { }

	// RVA: 0x57B4238 Offset: 0x57B4238 VA: 0x57B4238
	public static EShopMainCategory GetMainCategory(MFABJLNMPLP resourceType) { }

	// RVA: 0x57B42D0 Offset: 0x57B42D0 VA: 0x57B42D0
	public static MFABJLNMPLP GetResourceType(int mainCategory) { }

	// RVA: 0x57B4358 Offset: 0x57B4358 VA: 0x57B4358
	public void .ctor() { }

	// RVA: 0x57B4438 Offset: 0x57B4438 VA: 0x57B4438
	private static void .cctor() { }
}
