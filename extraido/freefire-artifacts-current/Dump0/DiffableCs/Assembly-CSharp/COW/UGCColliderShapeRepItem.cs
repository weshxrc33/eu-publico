// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCColliderShapeRepItem // TypeDefIndex: 13954
{

	// Fields
	public const int PROP_ID_COLLIDERID = -186000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnColliderIDChangeEvent; // 0x18
	[CompilerGenerated]
	private string <ColliderID>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string ColliderID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB4724 Offset: 0x6EB4724 VA: 0x6EB4724
	public string get_ColliderID() { }

	[CompilerGenerated]
	// RVA: 0x6EB472C Offset: 0x6EB472C VA: 0x6EB472C
	private void set_ColliderID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4734 Offset: 0x6EB4734 VA: 0x6EB4734
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB473C Offset: 0x6EB473C VA: 0x6EB473C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB4744 Offset: 0x6EB4744 VA: 0x6EB4744
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB48C0 Offset: 0x6EB48C0 VA: 0x6EB48C0
	public void OnDestroy() { }

	// RVA: 0x6EB49B8 Offset: 0x6EB49B8 VA: 0x6EB49B8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
