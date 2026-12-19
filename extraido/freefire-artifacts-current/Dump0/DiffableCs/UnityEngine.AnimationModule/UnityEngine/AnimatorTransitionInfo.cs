// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
public struct AnimatorTransitionInfo // TypeDefIndex: 43808
{

	// Fields
	[NativeName("fullPathHash")]
	private int m_FullPath; // 0x0
	[NativeName("userNameHash")]
	private int m_UserName; // 0x4
	[NativeName("nameHash")]
	private int m_Name; // 0x8
	[NativeName("hasFixedDuration")]
	private bool m_HasFixedDuration; // 0xC
	[NativeName("duration")]
	private float m_Duration; // 0x10
	[NativeName("normalizedTime")]
	private float m_NormalizedTime; // 0x14
	[NativeName("anyState")]
	private bool m_AnyState; // 0x18
	[NativeName("transitionType")]
	private int m_TransitionType; // 0x1C

	// Properties
	public float normalizedTime { get; }
	public bool anyState { get; }

	// Methods

	// RVA: 0x8D1C744 Offset: 0x8D1C744 VA: 0x8D1C744
	public float get_normalizedTime() { }

	// RVA: 0x8D1C754 Offset: 0x8D1C754 VA: 0x8D1C754
	public bool get_anyState() { }
}
