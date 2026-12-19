// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFiveSecondCountDownHudRepItem // TypeDefIndex: 13979
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1042000;
	public const int PROP_ID_LOCALPOSITION = -1042001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<Vector3> OnLocalPositionChangeEvent; // 0x20
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x28
	[CompilerGenerated]
	private Vector3 <LocalPosition>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public bool OpenState { get; set; }
	public Vector3 LocalPosition { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCD1DC Offset: 0x6FCD1DC VA: 0x6FCD1DC
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FCD1E4 Offset: 0x6FCD1E4 VA: 0x6FCD1E4
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD1EC Offset: 0x6FCD1EC VA: 0x6FCD1EC
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	// RVA: 0x6FCD1F8 Offset: 0x6FCD1F8 VA: 0x6FCD1F8
	private void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6FCD204 Offset: 0x6FCD204 VA: 0x6FCD204
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCD20C Offset: 0x6FCD20C VA: 0x6FCD20C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCD214 Offset: 0x6FCD214 VA: 0x6FCD214
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCD3A8 Offset: 0x6FCD3A8 VA: 0x6FCD3A8
	public void OnDestroy() { }

	// RVA: 0x6FCD4B0 Offset: 0x6FCD4B0 VA: 0x6FCD4B0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
