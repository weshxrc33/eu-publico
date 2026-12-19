// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public class AimPoser : MonoBehaviour // TypeDefIndex: 42087
{

	// Fields
	public float angleBuffer; // 0x20
	public AimPoser.Pose[] poses; // 0x28

	// Methods

	// RVA: 0x1470988 Offset: 0x1470988 VA: 0x1470988
	public AimPoser.Pose GetPose(Vector3 localDirection) { }

	// RVA: 0x1470F7C Offset: 0x1470F7C VA: 0x1470F7C
	public void SetPoseActive(AimPoser.Pose pose) { }

	// RVA: 0x1470FD0 Offset: 0x1470FD0 VA: 0x1470FD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Pose // TypeDefIndex: 42086
{

	// Fields
	public bool visualize; // 0x10
	public string name; // 0x18
	public Vector3 direction; // 0x20
	public float yaw; // 0x2C
	public float pitch; // 0x30
	private float angleBuffer; // 0x34

	// Methods

	// RVA: 0x1470A60 Offset: 0x1470A60 VA: 0x1470A60
	public bool IsInDirection(Vector3 d) { }

	// RVA: 0x1471048 Offset: 0x1471048 VA: 0x1471048
	public void SetAngleBuffer(float value) { }

	// RVA: 0x1471050 Offset: 0x1471050 VA: 0x1471050
	public void .ctor() { }
}
