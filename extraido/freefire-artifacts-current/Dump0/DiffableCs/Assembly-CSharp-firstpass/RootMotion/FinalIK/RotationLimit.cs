// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public abstract class RotationLimit : MonoBehaviour // TypeDefIndex: 42079
{

	// Fields
	public Vector3 axis; // 0x20
	[HideInInspector]
	public Quaternion defaultLocalRotation; // 0x2C
	[CompilerGenerated]
	private bool <defaultLocalRotationOverride>k__BackingField; // 0x3C
	private bool initiated; // 0x3D
	private bool applicationQuit; // 0x3E
	private bool defaultLocalRotationSet; // 0x3F

	// Properties
	public Vector3 secondaryAxis { get; }
	public Vector3 crossAxis { get; }
	public bool defaultLocalRotationOverride { get; set; }

	// Methods

	// RVA: 0x146D2C0 Offset: 0x146D2C0 VA: 0x146D2C0
	public void SetDefaultLocalRotation() { }

	// RVA: 0x146D308 Offset: 0x146D308 VA: 0x146D308
	public void SetDefaultLocalRotation(Quaternion localRotation) { }

	// RVA: 0x146D320 Offset: 0x146D320 VA: 0x146D320
	public Quaternion GetLimitedLocalRotation(Quaternion localRotation, out bool changed) { }

	// RVA: 0x146D6F4 Offset: 0x146D6F4 VA: 0x146D6F4
	public bool Apply() { }

	// RVA: 0x146D764 Offset: 0x146D764 VA: 0x146D764
	public void Disable() { }

	// RVA: 0x146D798 Offset: 0x146D798 VA: 0x146D798
	public Vector3 get_secondaryAxis() { }

	// RVA: 0x146D7A4 Offset: 0x146D7A4 VA: 0x146D7A4
	public Vector3 get_crossAxis() { }

	[CompilerGenerated]
	// RVA: 0x146D7D4 Offset: 0x146D7D4 VA: 0x146D7D4
	public bool get_defaultLocalRotationOverride() { }

	[CompilerGenerated]
	// RVA: 0x146D7DC Offset: 0x146D7DC VA: 0x146D7DC
	private void set_defaultLocalRotationOverride(bool value) { }

	//  Slot: 4
	protected abstract Quaternion LimitRotation(Quaternion rotation);

	// RVA: 0x146D5C4 Offset: 0x146D5C4 VA: 0x146D5C4
	private void Awake() { }

	// RVA: 0x146D7E4 Offset: 0x146D7E4 VA: 0x146D7E4
	private void LateUpdate() { }

	// RVA: 0x146D7E8 Offset: 0x146D7E8 VA: 0x146D7E8
	public void LogWarning(string message) { }

	// RVA: 0x146D81C Offset: 0x146D81C VA: 0x146D81C
	protected static Quaternion Limit1DOF(Quaternion rotation, Vector3 axis) { }

	// RVA: 0x146D900 Offset: 0x146D900 VA: 0x146D900
	protected static Quaternion LimitTwist(Quaternion rotation, Vector3 axis, Vector3 orthoAxis, float twistLimit) { }

	// RVA: 0x146DB40 Offset: 0x146DB40 VA: 0x146DB40
	protected static float GetOrthogonalAngle(Vector3 v1, Vector3 v2, Vector3 normal) { }

	// RVA: 0x146DCAC Offset: 0x146DCAC VA: 0x146DCAC
	protected void .ctor() { }
}
