// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLeaderboardButtonHudRepItem // TypeDefIndex: 14032
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1035000;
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
	// RVA: 0x725188C Offset: 0x725188C VA: 0x725188C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7251894 Offset: 0x7251894 VA: 0x7251894
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x725189C Offset: 0x725189C VA: 0x725189C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x72518A4 Offset: 0x72518A4 VA: 0x72518A4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x72518AC Offset: 0x72518AC VA: 0x72518AC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7251A0C Offset: 0x7251A0C VA: 0x7251A0C
	public void OnDestroy() { }

	// RVA: 0x7251B04 Offset: 0x7251B04 VA: 0x7251B04
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
