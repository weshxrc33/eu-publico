// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCItemGeneratorRepItem // TypeDefIndex: 14025
{

	// Fields
	public const int PROP_ID_ITEMID = -187000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnItemIDChangeEvent; // 0x18
	[CompilerGenerated]
	private int <ItemID>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int ItemID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724F950 Offset: 0x724F950 VA: 0x724F950
	public int get_ItemID() { }

	[CompilerGenerated]
	// RVA: 0x724F958 Offset: 0x724F958 VA: 0x724F958
	private void set_ItemID(int value) { }

	[CompilerGenerated]
	// RVA: 0x724F960 Offset: 0x724F960 VA: 0x724F960
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724F968 Offset: 0x724F968 VA: 0x724F968
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724F970 Offset: 0x724F970 VA: 0x724F970
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724FAD0 Offset: 0x724FAD0 VA: 0x724FAD0
	public void OnDestroy() { }

	// RVA: 0x724FBC8 Offset: 0x724FBC8 VA: 0x724FBC8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
