// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[HelpURL("")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Spline")]
public class RotationLimitSpline : RotationLimit // TypeDefIndex: 42085
{

	// Fields
	[Range(0, 180)]
	public float twistLimit; // 0x40
	[HideInInspector]
	public AnimationCurve spline; // 0x48

	// Methods

	// RVA: 0x1470508 Offset: 0x1470508 VA: 0x1470508
	public void SetSpline(Keyframe[] keyframes) { }

	// RVA: 0x1470524 Offset: 0x1470524 VA: 0x1470524 Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x1470564 Offset: 0x1470564 VA: 0x1470564
	public Quaternion LimitSwing(Quaternion rotation) { }

	// RVA: 0x1470910 Offset: 0x1470910 VA: 0x1470910
	public void .ctor() { }
}
