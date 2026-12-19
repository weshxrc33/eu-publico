// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[MovedFrom(true, "UnityEditor.Animations", "UnityEditor", null)]
[NativeHeader("Modules/Animation/AvatarMask.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[UsedByNativeCode]
public sealed class AvatarMask : Object // TypeDefIndex: 43823
{

	// Properties
	public int transformCount { get; }

	// Methods

	// RVA: 0x8D270A0 Offset: 0x8D270A0 VA: 0x8D270A0
	public void .ctor() { }

	[FreeFunction("AnimationBindings::CreateAvatarMask")]
	// RVA: 0x8D27164 Offset: 0x8D27164 VA: 0x8D27164
	private static void Internal_Create(AvatarMask self) { }

	[NativeMethod("GetBodyPart")]
	// RVA: 0x8D271B4 Offset: 0x8D271B4 VA: 0x8D271B4
	public bool GetHumanoidBodyPartActive(AvatarMaskBodyPart index) { }

	// RVA: 0x8D27218 Offset: 0x8D27218 VA: 0x8D27218
	public int get_transformCount() { }

	// RVA: 0x8D27268 Offset: 0x8D27268 VA: 0x8D27268
	public void AddTransformPath(Transform transform, bool recursive) { }

	// RVA: 0x8D272D4 Offset: 0x8D272D4 VA: 0x8D272D4
	public string GetTransformPath(int index) { }

	// RVA: 0x8D27338 Offset: 0x8D27338 VA: 0x8D27338
	public void SetTransformPath(int index, string path) { }

	// RVA: 0x8D273A4 Offset: 0x8D273A4 VA: 0x8D273A4
	private float GetTransformWeight(int index) { }

	// RVA: 0x8D27408 Offset: 0x8D27408 VA: 0x8D27408
	private void SetTransformWeight(int index, float weight) { }

	// RVA: 0x8D27480 Offset: 0x8D27480 VA: 0x8D27480
	public bool GetTransformActive(int index) { }

	// RVA: 0x8D274E4 Offset: 0x8D274E4 VA: 0x8D274E4
	public void SetTransformActive(int index, bool value) { }
}
