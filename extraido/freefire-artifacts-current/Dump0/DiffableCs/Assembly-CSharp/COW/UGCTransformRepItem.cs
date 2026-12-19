// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTransformRepItem // TypeDefIndex: 14141
{

	// Fields
	public const int PROP_ID_POSITION = -97000;
	public const int PROP_ID_ROTATION = -97001;
	public const int PROP_ID_SCALE = -97002;
	public const int PROP_ID_PARENT = -97003;
	public const int PROP_ID_ROTATIONQ = -97004;
	public const int PROP_ID_LOCALPOSITION = -97005;
	public const int PROP_ID_LOCALROTATIONQ = -97006;
	public const int PROP_ID_LOCALROTATION = -97007;
	public const int PROP_ID_LOCALSCALE = -97008;
	public const int PROP_ID_UP = -97009;
	public const int PROP_ID_RIGHT = -97010;
	public const int PROP_ID_FORWARD = -97011;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnParentChangeEvent; // 0x18
	public Action<Vector3> OnLocalPositionChangeEvent; // 0x20
	public Action<Quaternion> OnLocalRotationQChangeEvent; // 0x28
	public Action<Vector3> OnLocalScaleChangeEvent; // 0x30
	public Action<Vector3> OnUpChangeEvent; // 0x38
	public Action<Vector3> OnRightChangeEvent; // 0x40
	public Action<Vector3> OnForwardChangeEvent; // 0x48
	[CompilerGenerated]
	private string <Parent>k__BackingField; // 0x50
	[CompilerGenerated]
	private Vector3 <LocalPosition>k__BackingField; // 0x58
	[CompilerGenerated]
	private Quaternion <LocalRotationQ>k__BackingField; // 0x64
	[CompilerGenerated]
	private Vector3 <LocalScale>k__BackingField; // 0x74
	[CompilerGenerated]
	private Vector3 <Up>k__BackingField; // 0x80
	[CompilerGenerated]
	private Vector3 <Right>k__BackingField; // 0x8C
	[CompilerGenerated]
	private Vector3 <Forward>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA8

	// Properties
	public string Parent { get; set; }
	public Vector3 LocalPosition { get; set; }
	public Quaternion LocalRotationQ { get; set; }
	public Vector3 LocalScale { get; set; }
	public Vector3 Up { get; set; }
	public Vector3 Right { get; set; }
	public Vector3 Forward { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A9260 Offset: 0x77A9260 VA: 0x77A9260
	public string get_Parent() { }

	[CompilerGenerated]
	// RVA: 0x77A9268 Offset: 0x77A9268 VA: 0x77A9268
	private void set_Parent(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A9270 Offset: 0x77A9270 VA: 0x77A9270
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A927C Offset: 0x77A927C VA: 0x77A927C
	private void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A9288 Offset: 0x77A9288 VA: 0x77A9288
	public Quaternion get_LocalRotationQ() { }

	[CompilerGenerated]
	// RVA: 0x77A9294 Offset: 0x77A9294 VA: 0x77A9294
	private void set_LocalRotationQ(Quaternion value) { }

	[CompilerGenerated]
	// RVA: 0x77A92A0 Offset: 0x77A92A0 VA: 0x77A92A0
	public Vector3 get_LocalScale() { }

	[CompilerGenerated]
	// RVA: 0x77A92AC Offset: 0x77A92AC VA: 0x77A92AC
	private void set_LocalScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A92B8 Offset: 0x77A92B8 VA: 0x77A92B8
	public Vector3 get_Up() { }

	[CompilerGenerated]
	// RVA: 0x77A92C4 Offset: 0x77A92C4 VA: 0x77A92C4
	private void set_Up(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A92D0 Offset: 0x77A92D0 VA: 0x77A92D0
	public Vector3 get_Right() { }

	[CompilerGenerated]
	// RVA: 0x77A92DC Offset: 0x77A92DC VA: 0x77A92DC
	private void set_Right(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A92E8 Offset: 0x77A92E8 VA: 0x77A92E8
	public Vector3 get_Forward() { }

	[CompilerGenerated]
	// RVA: 0x77A92F4 Offset: 0x77A92F4 VA: 0x77A92F4
	private void set_Forward(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A9300 Offset: 0x77A9300 VA: 0x77A9300
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A9308 Offset: 0x77A9308 VA: 0x77A9308
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A9310 Offset: 0x77A9310 VA: 0x77A9310
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A957C Offset: 0x77A957C VA: 0x77A957C
	public void OnDestroy() { }

	// RVA: 0x77A96D4 Offset: 0x77A96D4 VA: 0x77A96D4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
