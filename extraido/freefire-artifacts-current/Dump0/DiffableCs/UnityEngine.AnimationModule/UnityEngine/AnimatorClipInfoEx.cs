// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[UsedByNativeCode]
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
public struct AnimatorClipInfoEx // TypeDefIndex: 43806
{

	// Fields
	private int m_ClipInstanceID; // 0x0
	private int m_OriginalClipInstanceID; // 0x4
	private float m_Weight; // 0x8

	// Properties
	public AnimationClip clip { get; }
	public AnimationClip originalClip { get; }
	public float weight { get; }

	// Methods

	// RVA: 0x8D1C2B8 Offset: 0x8D1C2B8 VA: 0x8D1C2B8
	public AnimationClip get_clip() { }

	// RVA: 0x8D1C3D0 Offset: 0x8D1C3D0 VA: 0x8D1C3D0
	public AnimationClip get_originalClip() { }

	// RVA: 0x8D1C498 Offset: 0x8D1C498 VA: 0x8D1C498
	public float get_weight() { }

	[FreeFunction("AnimationBindings::InstanceIDToAnimationClipPPtr")]
	// RVA: 0x8D1C31C Offset: 0x8D1C31C VA: 0x8D1C31C
	private static AnimationClip InstanceIDToAnimationClipPPtr(int instanceID) { }
}
