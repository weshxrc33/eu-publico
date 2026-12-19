// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[DefaultMember("Item")]
[NativeHeader("Modules/Animation/AnimatorOverrideController.h")]
[UsedByNativeCode]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
public class AnimatorOverrideController : RuntimeAnimatorController // TypeDefIndex: 43814
{

	// Fields
	internal AnimatorOverrideController.OnOverrideControllerDirtyCallback OnOverrideControllerDirty; // 0x18

	// Properties
	public RuntimeAnimatorController runtimeAnimatorController { get; set; }
	public AnimationClip Item { get; set; }
	public AnimationClip Item { get; set; }
	public int overridesCount { get; }
	[Obsolete("AnimatorOverrideController.clips property is deprecated. Use AnimatorOverrideController.GetOverrides and AnimatorOverrideController.ApplyOverrides instead.")]
	public AnimationClipPair[] clips { get; set; }

	// Methods

	// RVA: 0x8D243E8 Offset: 0x8D243E8 VA: 0x8D243E8
	public void .ctor() { }

	// RVA: 0x8D2459C Offset: 0x8D2459C VA: 0x8D2459C
	public void .ctor(RuntimeAnimatorController controller) { }

	[FreeFunction("AnimationBindings::CreateAnimatorOverrideController")]
	// RVA: 0x8D24538 Offset: 0x8D24538 VA: 0x8D24538
	private static void Internal_Create(AnimatorOverrideController self, RuntimeAnimatorController controller) { }

	[NativeMethod("GetAnimatorController")]
	// RVA: 0x8D24668 Offset: 0x8D24668 VA: 0x8D24668
	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	[NativeMethod("SetAnimatorController")]
	// RVA: 0x8D246B8 Offset: 0x8D246B8 VA: 0x8D246B8
	public void set_runtimeAnimatorController(RuntimeAnimatorController value) { }

	// RVA: 0x8D2471C Offset: 0x8D2471C VA: 0x8D2471C
	public AnimationClip get_Item(string name) { }

	// RVA: 0x8D247F4 Offset: 0x8D247F4 VA: 0x8D247F4
	public void set_Item(string name, AnimationClip value) { }

	[NativeMethod("GetClip")]
	// RVA: 0x8D24788 Offset: 0x8D24788 VA: 0x8D24788
	private AnimationClip Internal_GetClipByName(string name, bool returnEffectiveClip) { }

	[NativeMethod("SetClip")]
	// RVA: 0x8D24868 Offset: 0x8D24868 VA: 0x8D24868
	private void Internal_SetClipByName(string name, AnimationClip clip, bool notify) { }

	// RVA: 0x8D248E8 Offset: 0x8D248E8 VA: 0x8D248E8
	public AnimationClip get_Item(AnimationClip clip) { }

	// RVA: 0x8D249C0 Offset: 0x8D249C0 VA: 0x8D249C0
	public void set_Item(AnimationClip clip, AnimationClip value) { }

	// RVA: 0x8D24954 Offset: 0x8D24954 VA: 0x8D24954
	private AnimationClip GetClip(AnimationClip originalClip, bool returnEffectiveClip) { }

	// RVA: 0x8D24A34 Offset: 0x8D24A34 VA: 0x8D24A34
	private void SetClip(AnimationClip originalClip, AnimationClip overrideClip, bool notify) { }

	// RVA: 0x8D24AB4 Offset: 0x8D24AB4 VA: 0x8D24AB4
	private void SendNotification() { }

	// RVA: 0x8D24B04 Offset: 0x8D24B04 VA: 0x8D24B04
	private AnimationClip GetOriginalClip(int index) { }

	// RVA: 0x8D24B68 Offset: 0x8D24B68 VA: 0x8D24B68
	private AnimationClip GetOverrideClip(AnimationClip originalClip) { }

	[NativeMethod("GetOriginalClipsCount")]
	// RVA: 0x8D24BCC Offset: 0x8D24BCC VA: 0x8D24BCC
	public int get_overridesCount() { }

	// RVA: 0x8D24C1C Offset: 0x8D24C1C VA: 0x8D24C1C
	public void GetOverrides(List<KeyValuePair<AnimationClip, AnimationClip>> overrides) { }

	// RVA: 0x8D24ED0 Offset: 0x8D24ED0 VA: 0x8D24ED0
	public void ApplyOverrides(IList<KeyValuePair<AnimationClip, AnimationClip>> overrides) { }

	// RVA: 0x8D25174 Offset: 0x8D25174 VA: 0x8D25174
	public void ApplyOverridesByName(IList<KeyValuePair<AnimationClip, AnimationClip>> overrides) { }

	// RVA: 0x8D2543C Offset: 0x8D2543C VA: 0x8D2543C
	public void ApplyOverridesByName(IList<KeyValuePair<string, AnimationClip>> overrides) { }

	// RVA: 0x8D256E0 Offset: 0x8D256E0 VA: 0x8D256E0
	public AnimationClipPair[] get_clips() { }

	// RVA: 0x8D258DC Offset: 0x8D258DC VA: 0x8D258DC
	public void set_clips(AnimationClipPair[] value) { }

	[NativeConditional("UNITY_EDITOR")]
	// RVA: 0x8D259B0 Offset: 0x8D259B0 VA: 0x8D259B0
	internal void PerformOverrideClipListCleanup() { }

	[NativeConditional("UNITY_EDITOR")]
	[RequiredByNativeCode]
	// RVA: 0x8D25A00 Offset: 0x8D25A00 VA: 0x8D25A00
	internal static void OnInvalidateOverrideController(AnimatorOverrideController controller) { }
}

// Dll : UnityEngine.AnimationModule.dll
// Namespace: 
internal sealed class OnOverrideControllerDirtyCallback : MulticastDelegate // TypeDefIndex: 43813
{

	// Methods

	// RVA: 0x8D25A84 Offset: 0x8D25A84 VA: 0x8D25A84
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D25B24 Offset: 0x8D25B24 VA: 0x8D25B24 Slot: 13
	public virtual void Invoke();
}
