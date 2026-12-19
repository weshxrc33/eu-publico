// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCProjectileTrajectoryRepItem // TypeDefIndex: 14095
{

	// Fields
	public const int PROP_ID_STARTPOINT = -458000;
	public const int PROP_ID_INITIALVELOCITY = -458001;
	public const int PROP_ID_CUSTOMGRAVITY = -458002;
	public const int PROP_ID_DRAGCOEFFICIENT = -458003;
	public const int PROP_ID_ACCELERATION = -458004;
	public const int PROP_ID_DURATIONTIMEMS = -458005;
	public const int PROP_ID_LAYERMASK = -458006;
	public const int PROP_ID_CUSTOMMATERIAL = -458007;
	public const int PROP_ID_WIDTH = -458008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<Vector3> OnStartPointChangeEvent; // 0x18
	public Action<Vector3> OnInitialVelocityChangeEvent; // 0x20
	public Action<float> OnCustomGravityChangeEvent; // 0x28
	public Action<float> OnDragCoefficientChangeEvent; // 0x30
	public Action<Vector3> OnAccelerationChangeEvent; // 0x38
	public Action<int> OnDurationTimeMSChangeEvent; // 0x40
	public Action<List<object>> OnLayerMaskChangeEvent; // 0x48
	public Action<string> OnCustomMaterialChangeEvent; // 0x50
	public Action<float> OnWidthChangeEvent; // 0x58
	[CompilerGenerated]
	private Vector3 <StartPoint>k__BackingField; // 0x60
	[CompilerGenerated]
	private Vector3 <InitialVelocity>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <CustomGravity>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <DragCoefficient>k__BackingField; // 0x7C
	[CompilerGenerated]
	private Vector3 <Acceleration>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <DurationTimeMS>k__BackingField; // 0x8C
	[CompilerGenerated]
	private List<object> <LayerMask>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <CustomMaterial>k__BackingField; // 0x98
	[CompilerGenerated]
	private float <Width>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA8

	// Properties
	public Vector3 StartPoint { get; set; }
	public Vector3 InitialVelocity { get; set; }
	public float CustomGravity { get; set; }
	public float DragCoefficient { get; set; }
	public Vector3 Acceleration { get; set; }
	public int DurationTimeMS { get; set; }
	public List<object> LayerMask { get; set; }
	public string CustomMaterial { get; set; }
	public float Width { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7797268 Offset: 0x7797268 VA: 0x7797268
	public Vector3 get_StartPoint() { }

	[CompilerGenerated]
	// RVA: 0x7797274 Offset: 0x7797274 VA: 0x7797274
	private void set_StartPoint(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7797280 Offset: 0x7797280 VA: 0x7797280
	public Vector3 get_InitialVelocity() { }

	[CompilerGenerated]
	// RVA: 0x779728C Offset: 0x779728C VA: 0x779728C
	private void set_InitialVelocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7797298 Offset: 0x7797298 VA: 0x7797298
	public float get_CustomGravity() { }

	[CompilerGenerated]
	// RVA: 0x77972A0 Offset: 0x77972A0 VA: 0x77972A0
	private void set_CustomGravity(float value) { }

	[CompilerGenerated]
	// RVA: 0x77972A8 Offset: 0x77972A8 VA: 0x77972A8
	public float get_DragCoefficient() { }

	[CompilerGenerated]
	// RVA: 0x77972B0 Offset: 0x77972B0 VA: 0x77972B0
	private void set_DragCoefficient(float value) { }

	[CompilerGenerated]
	// RVA: 0x77972B8 Offset: 0x77972B8 VA: 0x77972B8
	public Vector3 get_Acceleration() { }

	[CompilerGenerated]
	// RVA: 0x77972C4 Offset: 0x77972C4 VA: 0x77972C4
	private void set_Acceleration(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77972D0 Offset: 0x77972D0 VA: 0x77972D0
	public int get_DurationTimeMS() { }

	[CompilerGenerated]
	// RVA: 0x77972D8 Offset: 0x77972D8 VA: 0x77972D8
	private void set_DurationTimeMS(int value) { }

	[CompilerGenerated]
	// RVA: 0x77972E0 Offset: 0x77972E0 VA: 0x77972E0
	public List<object> get_LayerMask() { }

	[CompilerGenerated]
	// RVA: 0x77972E8 Offset: 0x77972E8 VA: 0x77972E8
	private void set_LayerMask(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77972F0 Offset: 0x77972F0 VA: 0x77972F0
	public string get_CustomMaterial() { }

	[CompilerGenerated]
	// RVA: 0x77972F8 Offset: 0x77972F8 VA: 0x77972F8
	private void set_CustomMaterial(string value) { }

	[CompilerGenerated]
	// RVA: 0x7797300 Offset: 0x7797300 VA: 0x7797300
	public float get_Width() { }

	[CompilerGenerated]
	// RVA: 0x7797308 Offset: 0x7797308 VA: 0x7797308
	private void set_Width(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797310 Offset: 0x7797310 VA: 0x7797310
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7797318 Offset: 0x7797318 VA: 0x7797318
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7797320 Offset: 0x7797320 VA: 0x7797320
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77975D8 Offset: 0x77975D8 VA: 0x77975D8
	public void OnDestroy() { }

	// RVA: 0x7797750 Offset: 0x7797750 VA: 0x7797750
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
