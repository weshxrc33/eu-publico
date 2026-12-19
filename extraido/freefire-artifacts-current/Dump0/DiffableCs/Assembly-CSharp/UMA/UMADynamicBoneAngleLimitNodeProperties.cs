// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMADynamicBoneAngleLimitNodeProperties // TypeDefIndex: 1129
{

	// Fields
	public float m_YMin; // 0x10
	public float m_YMax; // 0x14
	public float m_ZMin; // 0x18
	public float m_ZMax; // 0x1C
	public string m_BaseAxisName; // 0x20
	public string m_BaseAxisParentBone; // 0x28
	public Quaternion m_BaseAxisLocalRot; // 0x30
	public string m_BaseAxis2Name; // 0x40
	public string m_BaseAxis2ParentBone; // 0x48
	public Quaternion m_BaseAxis2LocalRot; // 0x50
	[Range(0, 1)]
	public float m_BaseAxisTwoSettingsRate; // 0x60
	[Range(0, 1)]
	public float m_BoneBlendRate; // 0x64
	public bool m_PivotLimitUseFlag; // 0x68
	public float m_PivotLimitRotOffset; // 0x6C
	public bool m_DebugPivotLimit; // 0x70

	// Methods

	// RVA: 0x1AB8B00 Offset: 0x1AB8B00 VA: 0x1AB8B00
	public void .ctor() { }
}
