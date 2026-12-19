// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[UsedByNativeCode]
[NativeType(, DoesNotContributeToSize = true, )]
[Serializable]
public struct ConstraintSource // TypeDefIndex: 43848
{

	// Fields
	[NativeName("sourceTransform")]
	private Transform m_SourceTransform; // 0x0
	[NativeName("weight")]
	private float m_Weight; // 0x8

	// Properties
	public Transform sourceTransform { get; set; }
	public float weight { set; }

	// Methods

	// RVA: 0x8D2DB24 Offset: 0x8D2DB24 VA: 0x8D2DB24
	public Transform get_sourceTransform() { }

	// RVA: 0x8D2DB34 Offset: 0x8D2DB34 VA: 0x8D2DB34
	public void set_sourceTransform(Transform value) { }

	// RVA: 0x8D2DB44 Offset: 0x8D2DB44 VA: 0x8D2DB44
	public void set_weight(float value) { }
}
