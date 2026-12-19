// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/AnimationClip.h")]
[Extension]
[NativeHeader("Modules/Animation/Director/AnimationPlayableExtensions.h")]
public static class AnimationPlayableExtensions // TypeDefIndex: 43839
{

	// Methods

	[Extension]
	// RVA: -1 Offset: -1
	public static void SetAnimatedProperties<U>(U playable, AnimationClip clip) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7879B4C Offset: 0x7879B4C VA: 0x7879B4C
	|-AnimationPlayableExtensions.SetAnimatedProperties<Playable>
	|
	|-RVA: 0x7879C0C Offset: 0x7879C0C VA: 0x7879C0C
	|-AnimationPlayableExtensions.SetAnimatedProperties<__Il2CppFullySharedGenericStructType>
	*/

	[NativeThrows]
	// RVA: 0x8D2BFD0 Offset: 0x8D2BFD0 VA: 0x8D2BFD0
	internal static void SetAnimatedPropertiesInternal(ref PlayableHandle playable, AnimationClip animatedProperties) { }
}
