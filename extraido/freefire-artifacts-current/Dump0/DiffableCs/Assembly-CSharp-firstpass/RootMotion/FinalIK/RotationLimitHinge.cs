// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[HelpURL("")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Hinge")]
public class RotationLimitHinge : RotationLimit // TypeDefIndex: 42081
{

	// Fields
	public bool useLimits; // 0x40
	public float min; // 0x44
	public float max; // 0x48
	[HideInInspector]
	public float zeroAxisDisplayOffset; // 0x4C
	private float lastAngle; // 0x50

	// Methods

	// RVA: 0x146E114 Offset: 0x146E114 VA: 0x146E114 Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x146E118 Offset: 0x146E118 VA: 0x146E118
	private Quaternion LimitHinge(Quaternion rotation) { }

	// RVA: 0x146E438 Offset: 0x146E438 VA: 0x146E438
	public void .ctor() { }
}
