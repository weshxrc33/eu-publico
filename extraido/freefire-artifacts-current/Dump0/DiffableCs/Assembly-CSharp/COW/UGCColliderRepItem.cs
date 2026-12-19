// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCColliderRepItem // TypeDefIndex: 13953
{

	// Fields
	public const int PROP_ID_COLLIDABLE = -165000;
	public const int PROP_ID_ISTRIGGER = -165001;
	public const int PROP_ID_PHYSICALLAYER = -165002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnCollidableChangeEvent; // 0x18
	public Action<bool> OnIsTriggerChangeEvent; // 0x20
	public Action<int> OnPhysicalLayerChangeEvent; // 0x28
	[CompilerGenerated]
	private bool <Collidable>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsTrigger>k__BackingField; // 0x31
	[CompilerGenerated]
	private int <PhysicalLayer>k__BackingField; // 0x34
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public bool Collidable { get; set; }
	public bool IsTrigger { get; set; }
	public int PhysicalLayer { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB42BC Offset: 0x6EB42BC VA: 0x6EB42BC
	public bool get_Collidable() { }

	[CompilerGenerated]
	// RVA: 0x6EB42C4 Offset: 0x6EB42C4 VA: 0x6EB42C4
	private void set_Collidable(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB42CC Offset: 0x6EB42CC VA: 0x6EB42CC
	public bool get_IsTrigger() { }

	[CompilerGenerated]
	// RVA: 0x6EB42D4 Offset: 0x6EB42D4 VA: 0x6EB42D4
	private void set_IsTrigger(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB42DC Offset: 0x6EB42DC VA: 0x6EB42DC
	public int get_PhysicalLayer() { }

	[CompilerGenerated]
	// RVA: 0x6EB42E4 Offset: 0x6EB42E4 VA: 0x6EB42E4
	private void set_PhysicalLayer(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB42EC Offset: 0x6EB42EC VA: 0x6EB42EC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB42F4 Offset: 0x6EB42F4 VA: 0x6EB42F4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB42FC Offset: 0x6EB42FC VA: 0x6EB42FC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB44B0 Offset: 0x6EB44B0 VA: 0x6EB44B0
	public void OnDestroy() { }

	// RVA: 0x6EB45C8 Offset: 0x6EB45C8 VA: 0x6EB45C8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
