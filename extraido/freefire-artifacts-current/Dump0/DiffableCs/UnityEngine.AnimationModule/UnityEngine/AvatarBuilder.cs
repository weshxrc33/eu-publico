// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/ScriptBindings/AvatarBuilder.bindings.h")]
public class AvatarBuilder // TypeDefIndex: 43821
{

	// Methods

	// RVA: 0x8D26E68 Offset: 0x8D26E68 VA: 0x8D26E68
	public static Avatar BuildHumanAvatar(GameObject go, HumanDescription humanDescription) { }

	[FreeFunction("AvatarBuilderBindings::BuildHumanAvatar")]
	// RVA: 0x8D26F74 Offset: 0x8D26F74 VA: 0x8D26F74
	private static Avatar BuildHumanAvatarInternal(GameObject go, HumanDescription humanDescription) { }

	[FreeFunction("AvatarBuilderBindings::BuildGenericAvatar")]
	// RVA: 0x8D2703C Offset: 0x8D2703C VA: 0x8D2703C
	public static Avatar BuildGenericAvatar(GameObject go, string rootMotionTransformName) { }

	// RVA: 0x8D26FD8 Offset: 0x8D26FD8 VA: 0x8D26FD8
	private static Avatar BuildHumanAvatarInternal_Injected(GameObject go, ref HumanDescription humanDescription) { }
}
