// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[CreateAssetMenu(fileName = "Editor IK Pose", menuName = "Final IK/Editor IK Pose", order = 1)]
public class EditorIKPose : ScriptableObject // TypeDefIndex: 42089
{

	// Fields
	public Vector3[] localPositions; // 0x18
	public Quaternion[] localRotations; // 0x20

	// Properties
	public bool poseStored { get; }

	// Methods

	// RVA: 0x1471404 Offset: 0x1471404 VA: 0x1471404
	public bool get_poseStored() { }

	// RVA: 0x14717F8 Offset: 0x14717F8 VA: 0x14717F8
	public void Store(Transform[] T) { }

	// RVA: 0x1471428 Offset: 0x1471428 VA: 0x1471428
	public bool Restore(Transform[] T) { }

	// RVA: 0x1471FCC Offset: 0x1471FCC VA: 0x1471FCC
	public void .ctor() { }
}
