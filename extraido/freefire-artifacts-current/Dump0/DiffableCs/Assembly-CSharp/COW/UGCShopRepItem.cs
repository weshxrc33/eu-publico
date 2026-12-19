// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCShopRepItem // TypeDefIndex: 14108
{

	// Fields
	public const int PROP_ID_NAME = -73000;
	public const int PROP_ID_SHOPSHELFLIST = -73001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnNameChangeEvent; // 0x18
	public Action<List<object>> OnShopShelfListChangeEvent; // 0x20
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<object> <ShopShelfList>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string Name { get; set; }
	public List<object> ShopShelfList { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779C2EC Offset: 0x779C2EC VA: 0x779C2EC
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x779C2F4 Offset: 0x779C2F4 VA: 0x779C2F4
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x779C2FC Offset: 0x779C2FC VA: 0x779C2FC
	public List<object> get_ShopShelfList() { }

	[CompilerGenerated]
	// RVA: 0x779C304 Offset: 0x779C304 VA: 0x779C304
	private void set_ShopShelfList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779C30C Offset: 0x779C30C VA: 0x779C30C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779C314 Offset: 0x779C314 VA: 0x779C314
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779C31C Offset: 0x779C31C VA: 0x779C31C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779C4D8 Offset: 0x779C4D8 VA: 0x779C4D8
	public void OnDestroy() { }

	// RVA: 0x779C5E0 Offset: 0x779C5E0 VA: 0x779C5E0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
