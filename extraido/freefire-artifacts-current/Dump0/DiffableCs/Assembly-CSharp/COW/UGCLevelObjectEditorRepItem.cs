// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLevelObjectEditorRepItem // TypeDefIndex: 14033
{

	// Fields
	public const int PROP_ID_SHOPITEMID = -16005;
	public const int PROP_ID_SHOPITEMVERSION = -16006;
	public const int PROP_ID_EDITSTATE = -16007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<long> OnShopItemIDChangeEvent; // 0x18
	public Action<int> OnShopItemVersionChangeEvent; // 0x20
	public Action<int> OnEditStateChangeEvent; // 0x28
	[CompilerGenerated]
	private long <ShopItemID>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <ShopItemVersion>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <EditState>k__BackingField; // 0x3C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public long ShopItemID { get; set; }
	public int ShopItemVersion { get; set; }
	public int EditState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7251C0C Offset: 0x7251C0C VA: 0x7251C0C
	public long get_ShopItemID() { }

	[CompilerGenerated]
	// RVA: 0x7251C14 Offset: 0x7251C14 VA: 0x7251C14
	private void set_ShopItemID(long value) { }

	[CompilerGenerated]
	// RVA: 0x7251C1C Offset: 0x7251C1C VA: 0x7251C1C
	public int get_ShopItemVersion() { }

	[CompilerGenerated]
	// RVA: 0x7251C24 Offset: 0x7251C24 VA: 0x7251C24
	private void set_ShopItemVersion(int value) { }

	[CompilerGenerated]
	// RVA: 0x7251C2C Offset: 0x7251C2C VA: 0x7251C2C
	public int get_EditState() { }

	[CompilerGenerated]
	// RVA: 0x7251C34 Offset: 0x7251C34 VA: 0x7251C34
	private void set_EditState(int value) { }

	[CompilerGenerated]
	// RVA: 0x7251C3C Offset: 0x7251C3C VA: 0x7251C3C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7251C44 Offset: 0x7251C44 VA: 0x7251C44
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7251C4C Offset: 0x7251C4C VA: 0x7251C4C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7251DF4 Offset: 0x7251DF4 VA: 0x7251DF4
	public void OnDestroy() { }

	// RVA: 0x7251F0C Offset: 0x7251F0C VA: 0x7251F0C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
