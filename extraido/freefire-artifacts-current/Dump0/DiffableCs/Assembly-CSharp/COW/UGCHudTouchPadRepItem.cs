// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudTouchPadRepItem // TypeDefIndex: 14016
{

	// Fields
	public const int PROP_ID_ALPHA = -387000;
	public const int PROP_ID_ALLOWPRESSEDOUTSIDE = -387001;
	public const int PROP_ID_DISABLECOLLIDER = -387002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAlphaChangeEvent; // 0x18
	public Action<bool> OnAllowPressedOutsideChangeEvent; // 0x20
	public Action<bool> OnDisableColliderChangeEvent; // 0x28
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <AllowPressedOutside>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <DisableCollider>k__BackingField; // 0x35
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public float Alpha { get; set; }
	public bool AllowPressedOutside { get; set; }
	public bool DisableCollider { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724C598 Offset: 0x724C598 VA: 0x724C598
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x724C5A0 Offset: 0x724C5A0 VA: 0x724C5A0
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x724C5A8 Offset: 0x724C5A8 VA: 0x724C5A8
	public bool get_AllowPressedOutside() { }

	[CompilerGenerated]
	// RVA: 0x724C5B0 Offset: 0x724C5B0 VA: 0x724C5B0
	private void set_AllowPressedOutside(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724C5B8 Offset: 0x724C5B8 VA: 0x724C5B8
	public bool get_DisableCollider() { }

	[CompilerGenerated]
	// RVA: 0x724C5C0 Offset: 0x724C5C0 VA: 0x724C5C0
	private void set_DisableCollider(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724C5C8 Offset: 0x724C5C8 VA: 0x724C5C8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724C5D0 Offset: 0x724C5D0 VA: 0x724C5D0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724C5D8 Offset: 0x724C5D8 VA: 0x724C5D8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724C78C Offset: 0x724C78C VA: 0x724C78C
	public void OnDestroy() { }

	// RVA: 0x724C8A4 Offset: 0x724C8A4 VA: 0x724C8A4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
