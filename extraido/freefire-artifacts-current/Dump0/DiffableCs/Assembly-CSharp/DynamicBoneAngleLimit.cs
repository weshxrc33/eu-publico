// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DynamicBoneAngleLimit // TypeDefIndex: 562
{

	// Fields
	public Transform m_BaseAxis1; // 0x10
	public Transform m_BaseAxis2; // 0x18
	[Range(0, 1)]
	public float m_BaseAxisTwoSettingsRate; // 0x20
	[Range(0, 1)]
	public float m_BoneBlendRate; // 0x24
	public bool m_PivotLimitUseFlag; // 0x28
	public float m_PivotLimitRotOffset; // 0x2C
	public bool m_DebugPivotLimit; // 0x30
	[Range(-89, 0)]
	public float m_YAngleMin; // 0x34
	[Range(0, 89)]
	public float m_YAngleMax; // 0x38
	[Range(-89, 0)]
	public float m_ZAngleMin; // 0x3C
	[Range(0, 89)]
	public float m_ZAngleMax; // 0x40

	// Methods

	// RVA: 0x4B1CBC0 Offset: 0x4B1CBC0 VA: 0x4B1CBC0
	public void .ctor() { }
}
