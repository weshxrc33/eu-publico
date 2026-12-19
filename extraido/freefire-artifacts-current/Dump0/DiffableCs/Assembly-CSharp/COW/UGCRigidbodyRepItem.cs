// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRigidbodyRepItem // TypeDefIndex: 14101
{

	// Fields
	public const int PROP_ID_TYPE = -257000;
	public const int PROP_ID_USEGRAVITY = -257001;
	public const int PROP_ID_MASS = -257002;
	public const int PROP_ID_CENTEROFMASS = -257003;
	public const int PROP_ID_VELOCITY = -257004;
	public const int PROP_ID_ANGULARVELOCITY = -257005;
	public const int PROP_ID_DRAG = -257006;
	public const int PROP_ID_ANGULARDRAG = -257007;
	public const int PROP_ID_CONSTRAIN = -257008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnTypeChangeEvent; // 0x18
	public Action<bool> OnUseGravityChangeEvent; // 0x20
	public Action<float> OnMassChangeEvent; // 0x28
	public Action<Vector3> OnCenterOfMassChangeEvent; // 0x30
	public Action<Vector3> OnVelocityChangeEvent; // 0x38
	public Action<Vector3> OnAngularVelocityChangeEvent; // 0x40
	public Action<float> OnDragChangeEvent; // 0x48
	public Action<float> OnAngularDragChangeEvent; // 0x50
	public Action<int> OnConstrainChangeEvent; // 0x58
	[CompilerGenerated]
	private int <Type>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <UseGravity>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <Mass>k__BackingField; // 0x68
	[CompilerGenerated]
	private Vector3 <CenterOfMass>k__BackingField; // 0x6C
	[CompilerGenerated]
	private Vector3 <Velocity>k__BackingField; // 0x78
	[CompilerGenerated]
	private Vector3 <AngularVelocity>k__BackingField; // 0x84
	[CompilerGenerated]
	private float <Drag>k__BackingField; // 0x90
	[CompilerGenerated]
	private float <AngularDrag>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <Constrain>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA0

	// Properties
	public int Type { get; set; }
	public bool UseGravity { get; set; }
	public float Mass { get; set; }
	public Vector3 CenterOfMass { get; set; }
	public Vector3 Velocity { get; set; }
	public Vector3 AngularVelocity { get; set; }
	public float Drag { get; set; }
	public float AngularDrag { get; set; }
	public int Constrain { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7799030 Offset: 0x7799030 VA: 0x7799030
	public int get_Type() { }

	[CompilerGenerated]
	// RVA: 0x7799038 Offset: 0x7799038 VA: 0x7799038
	private void set_Type(int value) { }

	[CompilerGenerated]
	// RVA: 0x7799040 Offset: 0x7799040 VA: 0x7799040
	public bool get_UseGravity() { }

	[CompilerGenerated]
	// RVA: 0x7799048 Offset: 0x7799048 VA: 0x7799048
	private void set_UseGravity(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7799050 Offset: 0x7799050 VA: 0x7799050
	public float get_Mass() { }

	[CompilerGenerated]
	// RVA: 0x7799058 Offset: 0x7799058 VA: 0x7799058
	private void set_Mass(float value) { }

	[CompilerGenerated]
	// RVA: 0x7799060 Offset: 0x7799060 VA: 0x7799060
	public Vector3 get_CenterOfMass() { }

	[CompilerGenerated]
	// RVA: 0x779906C Offset: 0x779906C VA: 0x779906C
	private void set_CenterOfMass(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7799078 Offset: 0x7799078 VA: 0x7799078
	public Vector3 get_Velocity() { }

	[CompilerGenerated]
	// RVA: 0x7799084 Offset: 0x7799084 VA: 0x7799084
	private void set_Velocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7799090 Offset: 0x7799090 VA: 0x7799090
	public Vector3 get_AngularVelocity() { }

	[CompilerGenerated]
	// RVA: 0x779909C Offset: 0x779909C VA: 0x779909C
	private void set_AngularVelocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77990A8 Offset: 0x77990A8 VA: 0x77990A8
	public float get_Drag() { }

	[CompilerGenerated]
	// RVA: 0x77990B0 Offset: 0x77990B0 VA: 0x77990B0
	private void set_Drag(float value) { }

	[CompilerGenerated]
	// RVA: 0x77990B8 Offset: 0x77990B8 VA: 0x77990B8
	public float get_AngularDrag() { }

	[CompilerGenerated]
	// RVA: 0x77990C0 Offset: 0x77990C0 VA: 0x77990C0
	private void set_AngularDrag(float value) { }

	[CompilerGenerated]
	// RVA: 0x77990C8 Offset: 0x77990C8 VA: 0x77990C8
	public int get_Constrain() { }

	[CompilerGenerated]
	// RVA: 0x77990D0 Offset: 0x77990D0 VA: 0x77990D0
	private void set_Constrain(int value) { }

	[CompilerGenerated]
	// RVA: 0x77990D8 Offset: 0x77990D8 VA: 0x77990D8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77990E0 Offset: 0x77990E0 VA: 0x77990E0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77990E8 Offset: 0x77990E8 VA: 0x77990E8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7799380 Offset: 0x7799380 VA: 0x7799380
	public void OnDestroy() { }

	// RVA: 0x77994F8 Offset: 0x77994F8 VA: 0x77994F8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
