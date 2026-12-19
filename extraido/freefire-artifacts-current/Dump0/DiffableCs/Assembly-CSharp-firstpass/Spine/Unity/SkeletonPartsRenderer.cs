// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[RequireComponent]
[HelpURL(<>9__2_0 = , )]
public class SkeletonPartsRenderer : MonoBehaviour // TypeDefIndex: 41973
{

	// Fields
	private MeshGenerator meshGenerator; // 0x20
	private MeshRenderer meshRenderer; // 0x28
	private MeshFilter meshFilter; // 0x30
	[CompilerGenerated]
	private SkeletonPartsRenderer.SkeletonPartsRendererDelegate OnMeshAndMaterialsUpdated; // 0x38
	private MeshRendererBuffers buffers; // 0x40
	private SkeletonRendererInstruction currentInstructions; // 0x48

	// Properties
	public MeshGenerator MeshGenerator { get; }
	public MeshRenderer MeshRenderer { get; }
	public MeshFilter MeshFilter { get; }

	// Methods

	// RVA: 0x144D0E0 Offset: 0x144D0E0 VA: 0x144D0E0
	public MeshGenerator get_MeshGenerator() { }

	// RVA: 0x144D254 Offset: 0x144D254 VA: 0x144D254
	public MeshRenderer get_MeshRenderer() { }

	// RVA: 0x144D278 Offset: 0x144D278 VA: 0x144D278
	public MeshFilter get_MeshFilter() { }

	[CompilerGenerated]
	// RVA: 0x144D29C Offset: 0x144D29C VA: 0x144D29C
	public void add_OnMeshAndMaterialsUpdated(SkeletonPartsRenderer.SkeletonPartsRendererDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144D340 Offset: 0x144D340 VA: 0x144D340
	public void remove_OnMeshAndMaterialsUpdated(SkeletonPartsRenderer.SkeletonPartsRendererDelegate value) { }

	// RVA: 0x144D104 Offset: 0x144D104 VA: 0x144D104
	private void LazyIntialize() { }

	// RVA: 0x144D3E4 Offset: 0x144D3E4 VA: 0x144D3E4
	public void ClearMesh() { }

	// RVA: 0x144D418 Offset: 0x144D418 VA: 0x144D418
	public void RenderParts(ExposedList<SubmeshInstruction> instructions, int startSubmesh, int endSubmesh) { }

	// RVA: 0x144D694 Offset: 0x144D694 VA: 0x144D694
	public void SetPropertyBlock(MaterialPropertyBlock block) { }

	// RVA: 0x144D6CC Offset: 0x144D6CC VA: 0x144D6CC
	public static SkeletonPartsRenderer NewPartsRendererGameObject(Transform parent, string name, int sortingOrder = 0) { }

	// RVA: 0x144D8C4 Offset: 0x144D8C4 VA: 0x144D8C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class SkeletonPartsRendererDelegate : MulticastDelegate // TypeDefIndex: 41972
{

	// Methods

	// RVA: 0x144DBB4 Offset: 0x144DBB4 VA: 0x144DBB4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x144DCD8 Offset: 0x144DCD8 VA: 0x144DCD8 Slot: 13
	public virtual void Invoke(SkeletonPartsRenderer skeletonPartsRenderer);

	// RVA: 0x144DCEC Offset: 0x144DCEC VA: 0x144DCEC Slot: 14
	public virtual IAsyncResult BeginInvoke(SkeletonPartsRenderer skeletonPartsRenderer, AsyncCallback callback, object object);

	// RVA: 0x144DD3C Offset: 0x144DD3C VA: 0x144DD3C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
