// Dll : Assembly-CSharp.dll
// Namespace: UMA
[ExecuteInEditMode]
public class SeamRemoval : MonoBehaviour // TypeDefIndex: 1094
{

	// Fields
	public bool runScript; // 0x20
	public float threshold; // 0x24
	public Transform separatedMesh; // 0x28
	public Transform unifiedMesh; // 0x30

	// Methods

	// RVA: 0x18BA59C Offset: 0x18BA59C VA: 0x18BA59C
	private void Update() { }

	// RVA: 0x18BA728 Offset: 0x18BA728 VA: 0x18BA728
	public static Mesh PerformSeamRemoval(SkinnedMeshRenderer originalMesh, SkinnedMeshRenderer referenceMesh, float threshold) { }

	// RVA: 0x18BAB28 Offset: 0x18BAB28 VA: 0x18BAB28
	public static void calculateMeshTangents(Mesh mesh) { }

	// RVA: 0x18BB0B0 Offset: 0x18BB0B0 VA: 0x18BB0B0
	public void .ctor() { }
}
