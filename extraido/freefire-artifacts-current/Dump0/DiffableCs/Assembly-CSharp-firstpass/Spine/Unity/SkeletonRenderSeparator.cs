// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[ExecuteAlways]
[HelpURL("")]
public class SkeletonRenderSeparator : MonoBehaviour // TypeDefIndex: 41974
{

	// Fields
	public const int DefaultSortingOrderIncrement = 5;
	[SerializeField]
	protected SkeletonRenderer skeletonRenderer; // 0x20
	private MeshRenderer mainMeshRenderer; // 0x28
	public bool copyPropertyBlock; // 0x30
	[Tooltip("Copies MeshRenderer flags into each parts renderer")]
	public bool copyMeshRendererFlags; // 0x31
	public List<SkeletonPartsRenderer> partsRenderers; // 0x38
	[CompilerGenerated]
	private SkeletonRenderer.SkeletonRendererDelegate OnMeshAndMaterialsUpdated; // 0x40
	private MaterialPropertyBlock copiedBlock; // 0x48

	// Properties
	public SkeletonRenderer SkeletonRenderer { get; set; }

	// Methods

	// RVA: 0x144DD48 Offset: 0x144DD48 VA: 0x144DD48
	public SkeletonRenderer get_SkeletonRenderer() { }

	// RVA: 0x144DD50 Offset: 0x144DD50 VA: 0x144DD50
	public void set_SkeletonRenderer(SkeletonRenderer value) { }

	[CompilerGenerated]
	// RVA: 0x144DECC Offset: 0x144DECC VA: 0x144DECC
	public void add_OnMeshAndMaterialsUpdated(SkeletonRenderer.SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144DF70 Offset: 0x144DF70 VA: 0x144DF70
	public void remove_OnMeshAndMaterialsUpdated(SkeletonRenderer.SkeletonRendererDelegate value) { }

	// RVA: 0x144E014 Offset: 0x144E014 VA: 0x144E014
	public void OnEnable() { }

	// RVA: 0x144E368 Offset: 0x144E368 VA: 0x144E368
	public void OnDisable() { }

	// RVA: 0x144E62C Offset: 0x144E62C VA: 0x144E62C
	private void HandleRender(SkeletonRendererInstruction instruction) { }

	// RVA: 0x144E9E8 Offset: 0x144E9E8 VA: 0x144E9E8
	public void .ctor() { }
}
