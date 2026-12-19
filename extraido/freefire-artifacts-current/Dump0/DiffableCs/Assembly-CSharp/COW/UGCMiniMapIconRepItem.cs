// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMiniMapIconRepItem // TypeDefIndex: 14050
{

	// Fields
	public const int PROP_ID_ICONPATH = -274000;
	public const int PROP_ID_SCALE = -274001;
	public const int PROP_ID_OFFSET = -274002;
	public const int PROP_ID_FOLLOWTARGET = -274003;
	public const int PROP_ID_DEPTH = -274004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnIconPathChangeEvent; // 0x18
	public Action<float> OnScaleChangeEvent; // 0x20
	public Action<Vector3> OnOffsetChangeEvent; // 0x28
	public Action<string> OnFollowTargetChangeEvent; // 0x30
	public Action<int> OnDepthChangeEvent; // 0x38
	[CompilerGenerated]
	private string <IconPath>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <Scale>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x4C
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <Depth>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string IconPath { get; set; }
	public float Scale { get; set; }
	public Vector3 Offset { get; set; }
	public string FollowTarget { get; set; }
	public int Depth { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72564F4 Offset: 0x72564F4 VA: 0x72564F4
	public string get_IconPath() { }

	[CompilerGenerated]
	// RVA: 0x72564FC Offset: 0x72564FC VA: 0x72564FC
	private void set_IconPath(string value) { }

	[CompilerGenerated]
	// RVA: 0x7256504 Offset: 0x7256504 VA: 0x7256504
	public float get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x725650C Offset: 0x725650C VA: 0x725650C
	private void set_Scale(float value) { }

	[CompilerGenerated]
	// RVA: 0x7256514 Offset: 0x7256514 VA: 0x7256514
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7256520 Offset: 0x7256520 VA: 0x7256520
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x725652C Offset: 0x725652C VA: 0x725652C
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x7256534 Offset: 0x7256534 VA: 0x7256534
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x725653C Offset: 0x725653C VA: 0x725653C
	public int get_Depth() { }

	[CompilerGenerated]
	// RVA: 0x7256544 Offset: 0x7256544 VA: 0x7256544
	private void set_Depth(int value) { }

	[CompilerGenerated]
	// RVA: 0x725654C Offset: 0x725654C VA: 0x725654C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7256554 Offset: 0x7256554 VA: 0x7256554
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725655C Offset: 0x725655C VA: 0x725655C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x725677C Offset: 0x725677C VA: 0x725677C
	public void OnDestroy() { }

	// RVA: 0x72568B4 Offset: 0x72568B4 VA: 0x72568B4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
