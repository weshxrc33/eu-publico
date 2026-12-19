// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion
[Serializable]
public class BipedLimbOrientations // TypeDefIndex: 42039
{

	// Fields
	public BipedLimbOrientations.LimbOrientation leftArm; // 0x10
	public BipedLimbOrientations.LimbOrientation rightArm; // 0x18
	public BipedLimbOrientations.LimbOrientation leftLeg; // 0x20
	public BipedLimbOrientations.LimbOrientation rightLeg; // 0x28

	// Properties
	public static BipedLimbOrientations UMA { get; }
	public static BipedLimbOrientations MaxBiped { get; }

	// Methods

	// RVA: 0x1460180 Offset: 0x1460180 VA: 0x1460180
	public void .ctor(BipedLimbOrientations.LimbOrientation leftArm, BipedLimbOrientations.LimbOrientation rightArm, BipedLimbOrientations.LimbOrientation leftLeg, BipedLimbOrientations.LimbOrientation rightLeg) { }

	// RVA: 0x1460200 Offset: 0x1460200 VA: 0x1460200
	public static BipedLimbOrientations get_UMA() { }

	// RVA: 0x146059C Offset: 0x146059C VA: 0x146059C
	public static BipedLimbOrientations get_MaxBiped() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class LimbOrientation // TypeDefIndex: 42038
{

	// Fields
	public Vector3 upperBoneForwardAxis; // 0x10
	public Vector3 lowerBoneForwardAxis; // 0x1C
	public Vector3 lastBoneLeftAxis; // 0x28

	// Methods

	// RVA: 0x1460524 Offset: 0x1460524 VA: 0x1460524
	public void .ctor(Vector3 upperBoneForwardAxis, Vector3 lowerBoneForwardAxis, Vector3 lastBoneLeftAxis) { }
}
