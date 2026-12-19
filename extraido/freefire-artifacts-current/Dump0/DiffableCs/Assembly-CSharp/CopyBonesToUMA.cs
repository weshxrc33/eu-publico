// Dll : Assembly-CSharp.dll
// Namespace: 
public class CopyBonesToUMA : MonoBehaviour // TypeDefIndex: 769
{

	// Fields
	private const string COPY_BONE_PREFIX = "Copy_";
	private Renderer m_umaRenderer; // 0x20
	[SerializeField]
	public GameObject targetGameObject; // 0x28
	private SkinnedMeshRenderer[] skinnedRenderers; // 0x30
	private UMAData m_umaData; // 0x38

	// Methods

	// RVA: 0x6FB1754 Offset: 0x6FB1754 VA: 0x6FB1754
	private void Start() { }

	// RVA: 0x6FB18B0 Offset: 0x6FB18B0 VA: 0x6FB18B0
	private void FindRender() { }

	// RVA: 0x6FB1B6C Offset: 0x6FB1B6C VA: 0x6FB1B6C
	private UMAData FindUMAData(GameObject go) { }

	// RVA: 0x6FB2068 Offset: 0x6FB2068 VA: 0x6FB2068
	private void OnUMARendererFound() { }

	// RVA: 0x6FB206C Offset: 0x6FB206C VA: 0x6FB206C
	private void InitializeSkinnedRenderers() { }

	// RVA: 0x6FB19D8 Offset: 0x6FB19D8 VA: 0x6FB19D8
	private bool RebindAllSkinnedRenderers() { }

	// RVA: 0x6FB239C Offset: 0x6FB239C VA: 0x6FB239C
	private bool RebindSingleSkinnedRenderer(SkinnedMeshRenderer renderer, Transform boneRoot) { }

	// RVA: 0x6FB2158 Offset: 0x6FB2158 VA: 0x6FB2158
	private Transform FindBoneRoot() { }

	// RVA: 0x6FB25FC Offset: 0x6FB25FC VA: 0x6FB25FC
	private Transform FindBoneInHierarchy(Transform root, string boneName) { }

	// RVA: 0x6FB2724 Offset: 0x6FB2724 VA: 0x6FB2724
	private bool RebindBones(SkinnedMeshRenderer renderer) { }

	// RVA: 0x6FB2A60 Offset: 0x6FB2A60 VA: 0x6FB2A60
	public void .ctor() { }
}
