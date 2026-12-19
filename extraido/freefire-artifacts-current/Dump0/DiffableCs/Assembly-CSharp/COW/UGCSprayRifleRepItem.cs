// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSprayRifleRepItem // TypeDefIndex: 14124
{

	// Fields
	public const int PROP_ID_INITIALSPEED = -239000;
	public const int PROP_ID_ACCELERATION = -239001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnInitialSpeedChangeEvent; // 0x18
	public Action<Vector3> OnAccelerationChangeEvent; // 0x20
	[CompilerGenerated]
	private float <InitialSpeed>k__BackingField; // 0x28
	[CompilerGenerated]
	private Vector3 <Acceleration>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public float InitialSpeed { get; set; }
	public Vector3 Acceleration { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A2234 Offset: 0x77A2234 VA: 0x77A2234
	public float get_InitialSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77A223C Offset: 0x77A223C VA: 0x77A223C
	private void set_InitialSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A2244 Offset: 0x77A2244 VA: 0x77A2244
	public Vector3 get_Acceleration() { }

	[CompilerGenerated]
	// RVA: 0x77A2250 Offset: 0x77A2250 VA: 0x77A2250
	private void set_Acceleration(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A225C Offset: 0x77A225C VA: 0x77A225C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A2264 Offset: 0x77A2264 VA: 0x77A2264
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A226C Offset: 0x77A226C VA: 0x77A226C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A2400 Offset: 0x77A2400 VA: 0x77A2400
	public void OnDestroy() { }

	// RVA: 0x77A2508 Offset: 0x77A2508 VA: 0x77A2508
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
