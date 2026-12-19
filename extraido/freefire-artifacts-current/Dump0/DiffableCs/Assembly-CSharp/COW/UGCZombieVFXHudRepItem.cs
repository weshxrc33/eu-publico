// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCZombieVFXHudRepItem // TypeDefIndex: 14171
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1038000;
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
	// RVA: 0x77B677C Offset: 0x77B677C VA: 0x77B677C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77B6784 Offset: 0x77B6784 VA: 0x77B6784
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B678C Offset: 0x77B678C VA: 0x77B678C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B6794 Offset: 0x77B6794 VA: 0x77B6794
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B679C Offset: 0x77B679C VA: 0x77B679C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B68FC Offset: 0x77B68FC VA: 0x77B68FC
	public void OnDestroy() { }

	// RVA: 0x77B69F4 Offset: 0x77B69F4 VA: 0x77B69F4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
