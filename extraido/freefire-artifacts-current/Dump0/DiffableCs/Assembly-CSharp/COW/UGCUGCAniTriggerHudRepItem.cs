// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCUGCAniTriggerHudRepItem // TypeDefIndex: 14154
{

	// Fields
	public const int PROP_ID_OPENSTATE = -365000;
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
	// RVA: 0x77AF34C Offset: 0x77AF34C VA: 0x77AF34C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AF354 Offset: 0x77AF354 VA: 0x77AF354
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AF35C Offset: 0x77AF35C VA: 0x77AF35C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AF364 Offset: 0x77AF364 VA: 0x77AF364
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AF36C Offset: 0x77AF36C VA: 0x77AF36C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AF4CC Offset: 0x77AF4CC VA: 0x77AF4CC
	public void OnDestroy() { }

	// RVA: 0x77AF5C4 Offset: 0x77AF5C4 VA: 0x77AF5C4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
