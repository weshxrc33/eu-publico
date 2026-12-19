// Dll : UnityEngine.Physics2DModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeClass("ContactFilter", "struct ContactFilter;")]
[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[Serializable]
public struct ContactFilter2D // TypeDefIndex: 44393
{

	// Fields
	[NativeName("m_UseTriggers")]
	public bool useTriggers; // 0x0
	[NativeName("m_UseLayerMask")]
	public bool useLayerMask; // 0x1
	[NativeName("m_UseDepth")]
	public bool useDepth; // 0x2
	[NativeName("m_UseOutsideDepth")]
	public bool useOutsideDepth; // 0x3
	[NativeName("m_UseNormalAngle")]
	public bool useNormalAngle; // 0x4
	[NativeName("m_UseOutsideNormalAngle")]
	public bool useOutsideNormalAngle; // 0x5
	[NativeName("m_LayerMask")]
	public LayerMask layerMask; // 0x8
	[NativeName("m_MinDepth")]
	public float minDepth; // 0xC
	[NativeName("m_MaxDepth")]
	public float maxDepth; // 0x10
	[NativeName("m_MinNormalAngle")]
	public float minNormalAngle; // 0x14
	[NativeName("m_MaxNormalAngle")]
	public float maxNormalAngle; // 0x18

	// Methods

	// RVA: 0x8E10420 Offset: 0x8E10420 VA: 0x8E10420
	private void CheckConsistency() { }

	// RVA: 0x8E10510 Offset: 0x8E10510 VA: 0x8E10510
	public void SetLayerMask(LayerMask layerMask) { }

	// RVA: 0x8E10530 Offset: 0x8E10530 VA: 0x8E10530
	public void SetDepth(float minDepth, float maxDepth) { }

	// RVA: 0x8E0E048 Offset: 0x8E0E048 VA: 0x8E0E048
	internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth) { }

	// RVA: 0x8E10470 Offset: 0x8E10470 VA: 0x8E10470
	private static void CheckConsistency_Injected(ref ContactFilter2D _unity_self) { }
}
