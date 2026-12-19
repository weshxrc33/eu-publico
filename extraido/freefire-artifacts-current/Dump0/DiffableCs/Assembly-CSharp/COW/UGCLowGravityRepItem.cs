// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLowGravityRepItem // TypeDefIndex: 14045
{

	// Fields
	public const int PROP_ID_JUMPHEIGHT = -152000;
	public const int PROP_ID_CUSTOMGRAVITY = -152001;
	public const int PROP_ID_SHOWORHIDE = -152002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnJumpHeightChangeEvent; // 0x18
	public Action<float> OnCustomGravityChangeEvent; // 0x20
	public Action<bool> OnShowOrHideChangeEvent; // 0x28
	[CompilerGenerated]
	private float <JumpHeight>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <CustomGravity>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <ShowOrHide>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public float JumpHeight { get; set; }
	public float CustomGravity { get; set; }
	public bool ShowOrHide { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7254E54 Offset: 0x7254E54 VA: 0x7254E54
	public float get_JumpHeight() { }

	[CompilerGenerated]
	// RVA: 0x7254E5C Offset: 0x7254E5C VA: 0x7254E5C
	private void set_JumpHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x7254E64 Offset: 0x7254E64 VA: 0x7254E64
	public float get_CustomGravity() { }

	[CompilerGenerated]
	// RVA: 0x7254E6C Offset: 0x7254E6C VA: 0x7254E6C
	private void set_CustomGravity(float value) { }

	[CompilerGenerated]
	// RVA: 0x7254E74 Offset: 0x7254E74 VA: 0x7254E74
	public bool get_ShowOrHide() { }

	[CompilerGenerated]
	// RVA: 0x7254E7C Offset: 0x7254E7C VA: 0x7254E7C
	private void set_ShowOrHide(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7254E84 Offset: 0x7254E84 VA: 0x7254E84
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7254E8C Offset: 0x7254E8C VA: 0x7254E8C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7254E94 Offset: 0x7254E94 VA: 0x7254E94
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7255048 Offset: 0x7255048 VA: 0x7255048
	public void OnDestroy() { }

	// RVA: 0x7255160 Offset: 0x7255160 VA: 0x7255160
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
