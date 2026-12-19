// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCUIInternalPurchaseHudRepItem // TypeDefIndex: 14157
{

	// Fields
	public const int PROP_ID_OPENSTATE = -469000;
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
	// RVA: 0x77B0410 Offset: 0x77B0410 VA: 0x77B0410
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77B0418 Offset: 0x77B0418 VA: 0x77B0418
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B0420 Offset: 0x77B0420 VA: 0x77B0420
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B0428 Offset: 0x77B0428 VA: 0x77B0428
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B0430 Offset: 0x77B0430 VA: 0x77B0430
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B0590 Offset: 0x77B0590 VA: 0x77B0590
	public void OnDestroy() { }

	// RVA: 0x77B0688 Offset: 0x77B0688 VA: 0x77B0688
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
