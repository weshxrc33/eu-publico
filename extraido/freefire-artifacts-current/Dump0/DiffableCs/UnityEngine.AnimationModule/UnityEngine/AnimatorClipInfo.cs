// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[UsedByNativeCode]
[NativeHeader("Modules/Animation/AnimatorInfo.h")]
public struct AnimatorClipInfo // TypeDefIndex: 43805
{

	// Fields
	private int m_ClipInstanceID; // 0x0
	private float m_Weight; // 0x4

	// Properties
	public AnimationClip clip { get; }
	public float weight { get; }

	// Methods

	// RVA: 0x8D1C190 Offset: 0x8D1C190 VA: 0x8D1C190
	public AnimationClip get_clip() { }

	// RVA: 0x8D1C2A8 Offset: 0x8D1C2A8 VA: 0x8D1C2A8
	public float get_weight() { }

	[FreeFunction("AnimationBindings::InstanceIDToAnimationClipPPtr")]
	// RVA: 0x8D1C1F4 Offset: 0x8D1C1F4 VA: 0x8D1C1F4
	private static AnimationClip InstanceIDToAnimationClipPPtr(int instanceID) { }
}
