// Dll : Assembly-CSharp.dll
// Namespace: COW.FaceMask
[DisallowMultipleComponent]
public class FaceMaskApplier : MonoBehaviour // TypeDefIndex: 33718
{

	// Fields
	private const string BakedNodeName = "FaceMask_Baked";
	private const float MaxBakeDistance = 100000;
	[CompilerGenerated]
	private MeshRenderer <BakedRenderer>k__BackingField; // 0x20
	private Mesh m_BakedMesh; // 0x28
	private bool m_LoggedWrongParent; // 0x30

	// Properties
	public MeshRenderer BakedRenderer { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5A3871C Offset: 0x5A3871C VA: 0x5A3871C
	public MeshRenderer get_BakedRenderer() { }

	[CompilerGenerated]
	// RVA: 0x5A38724 Offset: 0x5A38724 VA: 0x5A38724
	private void set_BakedRenderer(MeshRenderer value) { }

	// RVA: 0x5A3872C Offset: 0x5A3872C VA: 0x5A3872C
	private void LateUpdate() { }

	// RVA: 0x5A3927C Offset: 0x5A3927C VA: 0x5A3927C
	private void OnDestroy() { }

	// RVA: 0x5A38C8C Offset: 0x5A38C8C VA: 0x5A38C8C
	private void Apply(SkinnedMeshRenderer smr, UMAData umaData, Transform headBone) { }

	// RVA: 0x5A39B4C Offset: 0x5A39B4C VA: 0x5A39B4C
	public static void CollectBakedRenderers(GameObject root, List<MeshRenderer> results) { }

	// RVA: 0x5A39D78 Offset: 0x5A39D78 VA: 0x5A39D78
	public static void HideExceptFaceMask(GameObject root, List<GameObject> hidden) { }

	// RVA: 0x5A39FF0 Offset: 0x5A39FF0 VA: 0x5A39FF0
	private static bool ContainsFaceMask(Transform tr, FaceMaskApplier[] appliers) { }

	// RVA: 0x5A3A0B8 Offset: 0x5A3A0B8 VA: 0x5A3A0B8
	public static void RestoreHidden(List<GameObject> hidden) { }

	// RVA: 0x5A3A250 Offset: 0x5A3A250 VA: 0x5A3A250
	public void .ctor() { }
}
