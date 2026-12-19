// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAmmoRepItem // TypeDefIndex: 13922
{

	// Fields
	public const int PROP_ID_COUNT = -172000;
	public const int PROP_ID_AMMOTYPE = -172001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnCountChangeEvent; // 0x18
	public Action<int> OnAmmoTypeChangeEvent; // 0x20
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <AmmoType>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int Count { get; set; }
	public int AmmoType { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EA9E00 Offset: 0x6EA9E00 VA: 0x6EA9E00
	public int get_Count() { }

	[CompilerGenerated]
	// RVA: 0x6EA9E08 Offset: 0x6EA9E08 VA: 0x6EA9E08
	private void set_Count(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EA9E10 Offset: 0x6EA9E10 VA: 0x6EA9E10
	public int get_AmmoType() { }

	[CompilerGenerated]
	// RVA: 0x6EA9E18 Offset: 0x6EA9E18 VA: 0x6EA9E18
	private void set_AmmoType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EA9E20 Offset: 0x6EA9E20 VA: 0x6EA9E20
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EA9E28 Offset: 0x6EA9E28 VA: 0x6EA9E28
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EA9E30 Offset: 0x6EA9E30 VA: 0x6EA9E30
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EA9FC0 Offset: 0x6EA9FC0 VA: 0x6EA9FC0
	public void OnDestroy() { }

	// RVA: 0x6EAA0C8 Offset: 0x6EAA0C8 VA: 0x6EAA0C8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
