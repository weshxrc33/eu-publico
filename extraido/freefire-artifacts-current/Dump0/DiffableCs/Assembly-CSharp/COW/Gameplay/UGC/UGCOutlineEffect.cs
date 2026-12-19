// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCOutlineEffect : MonoBehaviour // TypeDefIndex: 33001
{

	// Fields
	private List<Renderer> m_MeshRenders; // 0x20
	private Material m_OutlineMat; // 0x28
	private bool m_HasInited; // 0x30
	private static readonly int _OutlineWidthID; // 0x0
	private static readonly int _OutlineColorID; // 0x4
	private static readonly int _OutlineAlphaID; // 0x8
	private static readonly int _ZWriteID; // 0xC
	private static readonly int _ZTestID; // 0x10
	private static string _staticShaderName; // 0x18
	private const CameraEvent SKINNED_OUTLINE_CAMERA_EVENT = 16;
	private UMAData m_UMAData; // 0x38
	private List<SkinnedMeshRenderer> m_SkinnedRenders; // 0x40
	private List<int> m_SkinnedStates; // 0x48
	private CommandBuffer m_SkinnedCommandBuffer; // 0x50
	private Camera m_SkinnedCamera; // 0x58
	private bool m_SkinnedOutlineOn; // 0x60
	private bool m_SkinnedCommandAdded; // 0x61
	private bool m_UMAReady; // 0x62
	private bool m_SkinnedDirty; // 0x63
	private static Plane[] s_FrustumPlanes; // 0x20
	private static int s_FrustumFrame; // 0x28
	private static Camera s_FrustumCamera; // 0x30

	// Methods

	// RVA: 0x57EB528 Offset: 0x57EB528 VA: 0x57EB528
	public void SetOutlineEffect(float width, int colorValue, float alpha, bool noBlock) { }

	// RVA: 0x57ECA44 Offset: 0x57ECA44 VA: 0x57ECA44
	private void SetOutlineEffectInternal(float width, Color color, float alpha, bool noBlock) { }

	// RVA: 0x57EB998 Offset: 0x57EB998 VA: 0x57EB998
	private Shader GetOutlineShader() { }

	// RVA: 0x57EC2FC Offset: 0x57EC2FC VA: 0x57EC2FC
	private void InitOutlineMat() { }

	// RVA: 0x57EBC44 Offset: 0x57EBC44 VA: 0x57EBC44
	private void InitMeshInfo() { }

	// RVA: 0x57EC418 Offset: 0x57EC418 VA: 0x57EC418
	private void EnsureOutlineIsLast(Renderer renderer) { }

	// RVA: 0x57ECF40 Offset: 0x57ECF40 VA: 0x57ECF40
	private void RemoveOutline(Renderer renderer) { }

	// RVA: 0x57ECC48 Offset: 0x57ECC48 VA: 0x57ECC48
	private void EnableSkinnedOutline() { }

	// RVA: 0x57ED3D0 Offset: 0x57ED3D0 VA: 0x57ED3D0
	private void DisableSkinnedOutline() { }

	// RVA: 0x57EDBB0 Offset: 0x57EDBB0 VA: 0x57EDBB0
	private void OnUMABeginCreation(UMAData data) { }

	// RVA: 0x57EDC28 Offset: 0x57EDC28 VA: 0x57EDC28
	private void OnUMAUpdated(UMAData data) { }

	// RVA: 0x57EDC94 Offset: 0x57EDC94 VA: 0x57EDC94
	private void LateUpdate() { }

	// RVA: 0x57EDD0C Offset: 0x57EDD0C VA: 0x57EDD0C
	private void OnDisable() { }

	// RVA: 0x57ED634 Offset: 0x57ED634 VA: 0x57ED634
	private void UpdateSkinnedOutline() { }

	// RVA: 0x57EDD84 Offset: 0x57EDD84 VA: 0x57EDD84
	private int GetSkinnedState(SkinnedMeshRenderer renderer) { }

	// RVA: 0x57EE160 Offset: 0x57EE160 VA: 0x57EE160
	private bool IsInCameraFOV(Renderer renderer) { }

	// RVA: 0x57EDEF8 Offset: 0x57EDEF8 VA: 0x57EDEF8
	private void AddSkinnedCommandBuffer() { }

	// RVA: 0x57EDAA8 Offset: 0x57EDAA8 VA: 0x57EDAA8
	private void RemoveSkinnedCommandBuffer() { }

	// RVA: 0x57EE374 Offset: 0x57EE374 VA: 0x57EE374
	public void OnDestroy() { }

	// RVA: 0x57EE4A8 Offset: 0x57EE4A8 VA: 0x57EE4A8
	public void .ctor() { }

	// RVA: 0x57EE5E4 Offset: 0x57EE5E4 VA: 0x57EE5E4
	private static void .cctor() { }
}
