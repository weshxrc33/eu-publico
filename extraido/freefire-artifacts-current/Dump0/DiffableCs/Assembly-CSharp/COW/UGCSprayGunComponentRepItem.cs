// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSprayGunComponentRepItem // TypeDefIndex: 14122
{

	// Fields
	public const int PROP_ID_SPRAYCOLOR = -238000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnSprayColorChangeEvent; // 0x18
	[CompilerGenerated]
	private int <SprayColor>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int SprayColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A16C4 Offset: 0x77A16C4 VA: 0x77A16C4
	public int get_SprayColor() { }

	[CompilerGenerated]
	// RVA: 0x77A16CC Offset: 0x77A16CC VA: 0x77A16CC
	private void set_SprayColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A16D4 Offset: 0x77A16D4 VA: 0x77A16D4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A16DC Offset: 0x77A16DC VA: 0x77A16DC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A16E4 Offset: 0x77A16E4 VA: 0x77A16E4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A1844 Offset: 0x77A1844 VA: 0x77A1844
	public void OnDestroy() { }

	// RVA: 0x77A193C Offset: 0x77A193C VA: 0x77A193C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
