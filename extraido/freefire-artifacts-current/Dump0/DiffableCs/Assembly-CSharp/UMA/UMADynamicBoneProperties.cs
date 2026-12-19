// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMADynamicBoneProperties : ScriptableObject // TypeDefIndex: 1132
{

	// Fields
	public float m_UpdateRate; // 0x18
	[Range(0, 1)]
	public float m_Damping; // 0x1C
	[Range(0, 1)]
	public float m_Elasticity; // 0x20
	[Range(0, 1)]
	public float m_Stiffness; // 0x24
	[Range(0, 1)]
	public float m_Inert; // 0x28
	public float m_Radius; // 0x2C
	public float m_EndLength; // 0x30
	public Vector3 m_EndOffset; // 0x34
	public Vector3 m_Gravity; // 0x40
	public Vector3 m_Force; // 0x4C
	public bool m_AnimationControlled; // 0x58
	public bool m_useNet; // 0x59
	public Vector3 m_RandomAcceleration; // 0x5C
	public int m_RandomAccelerationInterval; // 0x68

	// Methods

	// RVA: 0x1AB93BC Offset: 0x1AB93BC VA: 0x1AB93BC
	public void ApplyValues(DynamicBone dynamicBone, Transform root) { }

	// RVA: 0x1AB9470 Offset: 0x1AB9470 VA: 0x1AB9470
	public void ApplyValues(DynamicBoneNet dynamicBoneNet, Transform root) { }

	// RVA: 0x1AB9524 Offset: 0x1AB9524 VA: 0x1AB9524
	public void ReadValues(DynamicBone dynamicBone) { }

	// RVA: 0x1AB95AC Offset: 0x1AB95AC VA: 0x1AB95AC
	public void .ctor() { }
}
