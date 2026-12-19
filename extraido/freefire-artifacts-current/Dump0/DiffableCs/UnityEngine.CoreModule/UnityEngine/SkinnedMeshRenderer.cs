// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
[NativeHeader("Runtime/Graphics/Mesh/SkinnedMeshRenderer.h")]
public class SkinnedMeshRenderer : Renderer // TypeDefIndex: 42328
{

	// Properties
	public SkinQuality quality { get; set; }
	public bool updateWhenOffscreen { get; set; }
	public bool forceMatrixRecalculationPerRender { get; set; }
	public Transform rootBone { get; set; }
	public Transform[] bones { get; set; }
	[NativeProperty("Mesh")]
	public Mesh sharedMesh { get; set; }
	[NativeProperty("SkinnedMeshMotionVectors")]
	public bool skinnedMotionVectors { get; set; }
	public GraphicsBuffer.Target vertexBufferTarget { get; set; }

	// Methods

	// RVA: 0x8D6924C Offset: 0x8D6924C VA: 0x8D6924C
	public SkinQuality get_quality() { }

	// RVA: 0x8D6929C Offset: 0x8D6929C VA: 0x8D6929C
	public void set_quality(SkinQuality value) { }

	// RVA: 0x8D69300 Offset: 0x8D69300 VA: 0x8D69300
	public bool get_updateWhenOffscreen() { }

	// RVA: 0x8D69350 Offset: 0x8D69350 VA: 0x8D69350
	public void set_updateWhenOffscreen(bool value) { }

	// RVA: 0x8D693B4 Offset: 0x8D693B4 VA: 0x8D693B4
	public bool get_forceMatrixRecalculationPerRender() { }

	// RVA: 0x8D69404 Offset: 0x8D69404 VA: 0x8D69404
	public void set_forceMatrixRecalculationPerRender(bool value) { }

	// RVA: 0x8D69468 Offset: 0x8D69468 VA: 0x8D69468
	public Transform get_rootBone() { }

	// RVA: 0x8D694B8 Offset: 0x8D694B8 VA: 0x8D694B8
	public void set_rootBone(Transform value) { }

	// RVA: 0x8D6951C Offset: 0x8D6951C VA: 0x8D6951C
	public Transform[] get_bones() { }

	// RVA: 0x8D6956C Offset: 0x8D6956C VA: 0x8D6956C
	public void set_bones(Transform[] value) { }

	// RVA: 0x8D695D0 Offset: 0x8D695D0 VA: 0x8D695D0
	public Mesh get_sharedMesh() { }

	// RVA: 0x8D69620 Offset: 0x8D69620 VA: 0x8D69620
	public void set_sharedMesh(Mesh value) { }

	// RVA: 0x8D69684 Offset: 0x8D69684 VA: 0x8D69684
	public bool get_skinnedMotionVectors() { }

	// RVA: 0x8D696D4 Offset: 0x8D696D4 VA: 0x8D696D4
	public void set_skinnedMotionVectors(bool value) { }

	// RVA: 0x8D69738 Offset: 0x8D69738 VA: 0x8D69738
	public float GetBlendShapeWeight(int index) { }

	// RVA: 0x8D6979C Offset: 0x8D6979C VA: 0x8D6979C
	public void SetBlendShapeWeight(int index, float value) { }

	// RVA: 0x8D69814 Offset: 0x8D69814 VA: 0x8D69814
	public void BakeMesh(Mesh mesh) { }

	// RVA: 0x8D69880 Offset: 0x8D69880 VA: 0x8D69880
	public void BakeMesh(Mesh mesh, bool useScale) { }

	// RVA: 0x8D698EC Offset: 0x8D698EC VA: 0x8D698EC
	public void UnloadFromGfxDevice() { }

	// RVA: 0x8D6993C Offset: 0x8D6993C VA: 0x8D6993C
	public GraphicsBuffer GetVertexBuffer() { }

	// RVA: 0x8D69A88 Offset: 0x8D69A88 VA: 0x8D69A88
	public GraphicsBuffer GetPreviousVertexBuffer() { }

	[FreeFunction(Name = "SkinnedMeshRendererScripting::GetVertexBufferPtr", HasExplicitThis = true)]
	// RVA: 0x8D69A38 Offset: 0x8D69A38 VA: 0x8D69A38
	private GraphicsBuffer GetVertexBufferImpl() { }

	[FreeFunction(Name = "SkinnedMeshRendererScripting::GetPreviousVertexBufferPtr", HasExplicitThis = true)]
	// RVA: 0x8D69B84 Offset: 0x8D69B84 VA: 0x8D69B84
	private GraphicsBuffer GetPreviousVertexBufferImpl() { }

	// RVA: 0x8D69BD4 Offset: 0x8D69BD4 VA: 0x8D69BD4
	public GraphicsBuffer.Target get_vertexBufferTarget() { }

	// RVA: 0x8D69C24 Offset: 0x8D69C24 VA: 0x8D69C24
	public void set_vertexBufferTarget(GraphicsBuffer.Target value) { }

	// RVA: 0x8D69C88 Offset: 0x8D69C88 VA: 0x8D69C88
	public void .ctor() { }
}
