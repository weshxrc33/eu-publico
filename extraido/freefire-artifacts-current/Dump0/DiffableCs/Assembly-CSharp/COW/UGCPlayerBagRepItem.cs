// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayerBagRepItem // TypeDefIndex: 14080
{

	// Fields
	public const int PROP_ID_OWNER = -315000;
	public const int PROP_ID_MAXCAPACITY = -315001;
	public const int PROP_ID_CURCAPACITY = -315002;
	public const int PROP_ID_ALLITEMGOODSTYPE = -315003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnOwnerChangeEvent; // 0x18
	public Action<int> OnMaxCapacityChangeEvent; // 0x20
	public Action<int> OnCurCapacityChangeEvent; // 0x28
	public Action<List<object>> OnAllItemGoodsTypeChangeEvent; // 0x30
	[CompilerGenerated]
	private string <Owner>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <MaxCapacity>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <CurCapacity>k__BackingField; // 0x44
	[CompilerGenerated]
	private List<object> <AllItemGoodsType>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string Owner { get; set; }
	public int MaxCapacity { get; set; }
	public int CurCapacity { get; set; }
	public List<object> AllItemGoodsType { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777DA28 Offset: 0x777DA28 VA: 0x777DA28
	public string get_Owner() { }

	[CompilerGenerated]
	// RVA: 0x777DA30 Offset: 0x777DA30 VA: 0x777DA30
	private void set_Owner(string value) { }

	[CompilerGenerated]
	// RVA: 0x777DA38 Offset: 0x777DA38 VA: 0x777DA38
	public int get_MaxCapacity() { }

	[CompilerGenerated]
	// RVA: 0x777DA40 Offset: 0x777DA40 VA: 0x777DA40
	private void set_MaxCapacity(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DA48 Offset: 0x777DA48 VA: 0x777DA48
	public int get_CurCapacity() { }

	[CompilerGenerated]
	// RVA: 0x777DA50 Offset: 0x777DA50 VA: 0x777DA50
	private void set_CurCapacity(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DA58 Offset: 0x777DA58 VA: 0x777DA58
	public List<object> get_AllItemGoodsType() { }

	[CompilerGenerated]
	// RVA: 0x777DA60 Offset: 0x777DA60 VA: 0x777DA60
	private void set_AllItemGoodsType(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777DA68 Offset: 0x777DA68 VA: 0x777DA68
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777DA70 Offset: 0x777DA70 VA: 0x777DA70
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777DA78 Offset: 0x777DA78 VA: 0x777DA78
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777DC7C Offset: 0x777DC7C VA: 0x777DC7C
	public void OnDestroy() { }

	// RVA: 0x777DDA4 Offset: 0x777DDA4 VA: 0x777DDA4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
