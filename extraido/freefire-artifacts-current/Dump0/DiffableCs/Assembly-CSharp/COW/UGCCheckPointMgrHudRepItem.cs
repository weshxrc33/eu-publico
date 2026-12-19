// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCheckPointMgrHudRepItem // TypeDefIndex: 13949
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1015000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public bool OpenState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB29B0 Offset: 0x6EB29B0 VA: 0x6EB29B0
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6EB29B8 Offset: 0x6EB29B8 VA: 0x6EB29B8
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB29C0 Offset: 0x6EB29C0 VA: 0x6EB29C0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB29C8 Offset: 0x6EB29C8 VA: 0x6EB29C8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB29D0 Offset: 0x6EB29D0 VA: 0x6EB29D0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB2B30 Offset: 0x6EB2B30 VA: 0x6EB2B30
	public void OnDestroy() { }

	// RVA: 0x6EB2C28 Offset: 0x6EB2C28 VA: 0x6EB2C28
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
