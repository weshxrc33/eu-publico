// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteAlways]
public class VFXBillboard : MonoBehaviour // TypeDefIndex: 38735
{

	// Fields
	private const float RotationComponentToleranceSquared = 0.000000000001;
	private static readonly Quaternion m_ParticleReverseRotation; // 0x0
	private static Camera m_CachedTransformCamera; // 0x10
	private static Transform m_CachedCameraTransform; // 0x18
	private static Camera m_CachedMainCamera; // 0x20
	private static Camera m_CachedMainRenderCamera; // 0x28
	private static int m_CachedMainCameraFrame; // 0x30
	[SerializeField]
	private bool m_LookAtMainCamera; // 0x20
	[SerializeField]
	private Transform m_LookAtTarget; // 0x28
	[SerializeField]
	private VFXBillboard.FacingType m_FacingType; // 0x30
	[SerializeField]
	private bool m_FlipZ; // 0x34
	[SerializeField]
	private bool m_VerticalBillboard; // 0x35
	[SerializeField]
	private Vector3 m_CustomRotation; // 0x38
	private Transform m_CachedTransform; // 0x48
	private bool m_HasCachedCustomRotation; // 0x50
	private Vector3 m_CachedCustomRotation; // 0x54
	private Quaternion m_CachedCustomQuaternion; // 0x60
	private bool m_HasCachedBillboardRotation; // 0x70
	private VFXBillboard.FacingType m_CachedFacingType; // 0x74
	private bool m_CachedVerticalBillboard; // 0x78
	private Vector3 m_CachedDirection; // 0x7C
	private Quaternion m_CachedTargetRotation; // 0x88
	private bool m_CachedFlipZ; // 0x98
	private Quaternion m_CachedBasisRotation; // 0x9C
	private Quaternion m_CachedBillboardRotation; // 0xAC

	// Properties
	private Transform CachedTransform { get; }
	public bool UsesVerticalBillboard { get; }

	// Methods

	// RVA: 0x71357F4 Offset: 0x71357F4 VA: 0x71357F4
	private Transform get_CachedTransform() { }

	// RVA: 0x71358C8 Offset: 0x71358C8 VA: 0x71358C8
	public bool get_UsesVerticalBillboard() { }

	// RVA: 0x71358D0 Offset: 0x71358D0 VA: 0x71358D0
	private void LateUpdate() { }

	// RVA: 0x7135B04 Offset: 0x7135B04 VA: 0x7135B04
	private void OnWillRenderObject() { }

	// RVA: 0x71358D8 Offset: 0x71358D8 VA: 0x71358D8
	private void UpdateBillboard(Camera renderCamera) { }

	// RVA: 0x713630C Offset: 0x713630C VA: 0x713630C
	private static bool IsSameRotation(Quaternion current, Quaternion desired) { }

	// RVA: 0x7135B40 Offset: 0x7135B40 VA: 0x7135B40
	private bool TryGetBillboardRotation(Camera renderCamera, out Quaternion rotation) { }

	// RVA: 0x7136A68 Offset: 0x7136A68 VA: 0x7136A68
	private bool TryGetVerticalBillboardRotation(Vector3 direction, Quaternion customBasisRotation, out Quaternion rotation) { }

	// RVA: 0x71366E8 Offset: 0x71366E8 VA: 0x71366E8
	private Quaternion GetCustomBasisRotation() { }

	// RVA: 0x71369B4 Offset: 0x71369B4 VA: 0x71369B4
	private Quaternion GetCustomRotation() { }

	// RVA: 0x7136390 Offset: 0x7136390 VA: 0x7136390
	private Transform GetCameraTransform(Camera renderCamera) { }

	[RuntimeInitializeOnLoadMethod]
	// RVA: 0x7136E24 Offset: 0x7136E24 VA: 0x7136E24
	private static void ResetCameraTransformCache() { }

	// RVA: 0x7136E20 Offset: 0x7136E20 VA: 0x7136E20
	private Camera GetAutoCamera(Camera renderCamera) { }

	// RVA: 0x7136ED4 Offset: 0x7136ED4 VA: 0x7136ED4
	private Camera GetCachedMainCamera(Camera renderCamera) { }

	// RVA: 0x7137170 Offset: 0x7137170 VA: 0x7137170
	private bool IsSelectableCamera(Camera camera) { }

	// RVA: 0x7137220 Offset: 0x7137220 VA: 0x7137220
	public Transform GetCurrentTarget() { }

	// RVA: 0x7137238 Offset: 0x7137238 VA: 0x7137238
	public Vector3 GetVerticalBillboardAxis() { }

	// RVA: 0x713658C Offset: 0x713658C VA: 0x713658C
	private Vector3 GetFacingDirection(Transform target) { }

	// RVA: 0x713730C Offset: 0x713730C VA: 0x713730C
	public void .ctor() { }

	// RVA: 0x7137380 Offset: 0x7137380 VA: 0x7137380
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FacingType // TypeDefIndex: 38734
{

	// Fields
	public int value__; // 0x0
	public const VFXBillboard.FacingType Direction = 0;
	public const VFXBillboard.FacingType ParticleBillboard = 1;
}
