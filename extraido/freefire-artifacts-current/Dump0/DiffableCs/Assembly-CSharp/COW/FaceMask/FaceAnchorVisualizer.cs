// Dll : Assembly-CSharp.dll
// Namespace: COW.FaceMask
[ExecuteAlways]
public class FaceAnchorVisualizer : MonoBehaviour // TypeDefIndex: 33717
{

	// Fields
	public FaceAnchorConfig config; // 0x20
	[Tooltip("角色 bone_Head Transform. 留空则按 config.headBoneName 自动查找子节点.")]
	public Transform headBone; // 0x28
	[Header("Display")]
	public float pointRadius; // 0x30
	public bool drawLabel; // 0x34
	public Color colorLeft; // 0x38
	public Color colorRight; // 0x48
	public Color colorMid; // 0x58
	public Color colorOther; // 0x68

	// Methods

	// RVA: 0x5A38130 Offset: 0x5A38130 VA: 0x5A38130
	private void OnDrawGizmos() { }

	// RVA: 0x5A38570 Offset: 0x5A38570 VA: 0x5A38570
	private Color PickColor(string name) { }

	// RVA: 0x5A383DC Offset: 0x5A383DC VA: 0x5A383DC
	private static Transform FindChildRecursively(Transform root, string targetName) { }

	// RVA: 0x5A386D0 Offset: 0x5A386D0 VA: 0x5A386D0
	public void .ctor() { }
}
