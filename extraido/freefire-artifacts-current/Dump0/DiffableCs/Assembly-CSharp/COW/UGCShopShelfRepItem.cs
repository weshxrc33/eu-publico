// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCShopShelfRepItem // TypeDefIndex: 14109
{

	// Fields
	public const int PROP_ID_NAME = -72000;
	public const int PROP_ID_SHOPITEMLIST = -72001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnNameChangeEvent; // 0x18
	public Action<List<object>> OnShopItemListChangeEvent; // 0x20
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<object> <ShopItemList>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string Name { get; set; }
	public List<object> ShopItemList { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779C730 Offset: 0x779C730 VA: 0x779C730
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x779C738 Offset: 0x779C738 VA: 0x779C738
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x779C740 Offset: 0x779C740 VA: 0x779C740
	public List<object> get_ShopItemList() { }

	[CompilerGenerated]
	// RVA: 0x779C748 Offset: 0x779C748 VA: 0x779C748
	private void set_ShopItemList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779C750 Offset: 0x779C750 VA: 0x779C750
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779C758 Offset: 0x779C758 VA: 0x779C758
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779C760 Offset: 0x779C760 VA: 0x779C760
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779C91C Offset: 0x779C91C VA: 0x779C91C
	public void OnDestroy() { }

	// RVA: 0x779CA24 Offset: 0x779CA24 VA: 0x779CA24
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
