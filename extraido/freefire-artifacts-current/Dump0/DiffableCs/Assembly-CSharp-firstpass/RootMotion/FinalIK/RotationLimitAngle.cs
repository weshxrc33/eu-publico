// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[HelpURL("")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Angle")]
public class RotationLimitAngle : RotationLimit // TypeDefIndex: 42080
{

	// Fields
	[Range(0, 180)]
	public float limit; // 0x40
	[Range(0, 180)]
	public float twistLimit; // 0x44

	// Methods

	// RVA: 0x146DD1C Offset: 0x146DD1C VA: 0x146DD1C Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x146DD5C Offset: 0x146DD5C VA: 0x146DD5C
	private Quaternion LimitSwing(Quaternion rotation) { }

	// RVA: 0x146E098 Offset: 0x146E098 VA: 0x146E098
	public void .ctor() { }
}
