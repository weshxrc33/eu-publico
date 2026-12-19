// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/ScriptBindings/AnimationClip.bindings.h")]
[NativeType("Modules/Animation/AnimationClip.h")]
public sealed class AnimationClip : Motion // TypeDefIndex: 43796
{

	// Properties
	[NativeProperty("Length", false)]
	public float length { get; }
	[NativeProperty("StartTime", false)]
	internal float startTime { get; }
	[NativeProperty("StopTime", false)]
	internal float stopTime { get; }
	[NativeProperty("SampleRate", false)]
	public float frameRate { get; set; }
	[NativeProperty("WrapMode", false)]
	public WrapMode wrapMode { get; set; }
	[NativeProperty("Bounds", false)]
	public Bounds localBounds { get; set; }
	public bool legacy { get; set; }
	public bool humanMotion { get; }
	public bool empty { get; }
	public bool hasGenericRootTransform { get; }
	public bool hasMotionFloatCurves { get; }
	public bool hasMotionCurves { get; }
	public bool hasRootCurves { get; }
	internal bool hasRootMotion { get; }
	public AnimationEvent[] events { get; set; }

	// Methods

	// RVA: 0x8D1B304 Offset: 0x8D1B304 VA: 0x8D1B304
	public void .ctor() { }

	[FreeFunction("AnimationClipBindings::Internal_CreateAnimationClip")]
	// RVA: 0x8D1B450 Offset: 0x8D1B450 VA: 0x8D1B450
	private static void Internal_CreateAnimationClip(AnimationClip self) { }

	// RVA: 0x8D1B4A0 Offset: 0x8D1B4A0 VA: 0x8D1B4A0
	public void SampleAnimation(GameObject go, float time) { }

	[FreeFunction]
	[NativeHeader("Modules/Animation/AnimationUtility.h")]
	// RVA: 0x8D1B59C Offset: 0x8D1B59C VA: 0x8D1B59C
	internal static void SampleAnimation(GameObject go, AnimationClip clip, float inTime, WrapMode wrapMode) { }

	// RVA: 0x8D1B61C Offset: 0x8D1B61C VA: 0x8D1B61C
	public float get_length() { }

	// RVA: 0x8D1B66C Offset: 0x8D1B66C VA: 0x8D1B66C
	internal float get_startTime() { }

	// RVA: 0x8D1B6BC Offset: 0x8D1B6BC VA: 0x8D1B6BC
	internal float get_stopTime() { }

	// RVA: 0x8D1B70C Offset: 0x8D1B70C VA: 0x8D1B70C
	public float get_frameRate() { }

	// RVA: 0x8D1B75C Offset: 0x8D1B75C VA: 0x8D1B75C
	public void set_frameRate(float value) { }

	[FreeFunction("AnimationClipBindings::Internal_SetCurve", HasExplicitThis = true)]
	// RVA: 0x8D1B7C0 Offset: 0x8D1B7C0 VA: 0x8D1B7C0
	public void SetCurve(string relativePath, Type type, string propertyName, AnimationCurve curve) { }

	// RVA: 0x8D1B848 Offset: 0x8D1B848 VA: 0x8D1B848
	public void EnsureQuaternionContinuity() { }

	// RVA: 0x8D1B898 Offset: 0x8D1B898 VA: 0x8D1B898
	public void ClearCurves() { }

	// RVA: 0x8D1B54C Offset: 0x8D1B54C VA: 0x8D1B54C
	public WrapMode get_wrapMode() { }

	// RVA: 0x8D1B8E8 Offset: 0x8D1B8E8 VA: 0x8D1B8E8
	public void set_wrapMode(WrapMode value) { }

	// RVA: 0x8D1B94C Offset: 0x8D1B94C VA: 0x8D1B94C
	public Bounds get_localBounds() { }

	// RVA: 0x8D1BA28 Offset: 0x8D1BA28 VA: 0x8D1BA28
	public void set_localBounds(Bounds value) { }

	[NativeMethod("IsLegacy")]
	// RVA: 0x8D1BAF0 Offset: 0x8D1BAF0 VA: 0x8D1BAF0
	public bool get_legacy() { }

	[NativeMethod("SetLegacy")]
	// RVA: 0x8D1BB40 Offset: 0x8D1BB40 VA: 0x8D1BB40
	public void set_legacy(bool value) { }

	[NativeMethod("IsHumanMotion")]
	// RVA: 0x8D1BBA4 Offset: 0x8D1BBA4 VA: 0x8D1BBA4
	public bool get_humanMotion() { }

	[NativeMethod("IsEmpty")]
	// RVA: 0x8D1BBF4 Offset: 0x8D1BBF4 VA: 0x8D1BBF4
	public bool get_empty() { }

	[NativeMethod("HasGenericRootTransform")]
	// RVA: 0x8D1BC44 Offset: 0x8D1BC44 VA: 0x8D1BC44
	public bool get_hasGenericRootTransform() { }

	[NativeMethod("HasMotionFloatCurves")]
	// RVA: 0x8D1BC94 Offset: 0x8D1BC94 VA: 0x8D1BC94
	public bool get_hasMotionFloatCurves() { }

	[NativeMethod("HasMotionCurves")]
	// RVA: 0x8D1BCE4 Offset: 0x8D1BCE4 VA: 0x8D1BCE4
	public bool get_hasMotionCurves() { }

	[NativeMethod("HasRootCurves")]
	// RVA: 0x8D1BD34 Offset: 0x8D1BD34 VA: 0x8D1BD34
	public bool get_hasRootCurves() { }

	[FreeFunction(Name = "AnimationClipBindings::Internal_GetHasRootMotion", HasExplicitThis = true)]
	// RVA: 0x8D1BD84 Offset: 0x8D1BD84 VA: 0x8D1BD84
	internal bool get_hasRootMotion() { }

	[FreeFunction("AnimationClipBindings::Internal_SetLegacyMode", HasExplicitThis = true)]
	// RVA: 0x8D1BDD4 Offset: 0x8D1BDD4 VA: 0x8D1BDD4
	public int SetLegacyMode(bool isLegacy) { }

	[FreeFunction("AnimationClipBindings::Internal_SetLoopTimeNonLagecy", HasExplicitThis = true)]
	// RVA: 0x8D1BE38 Offset: 0x8D1BE38 VA: 0x8D1BE38
	public int SetLoopNonLegacy(bool enableLoop, float startTime, float stopTime) { }

	// RVA: 0x8D1BEB8 Offset: 0x8D1BEB8 VA: 0x8D1BEB8
	public void AddEvent(AnimationEvent evt) { }

	[FreeFunction(Name = "AnimationClipBindings::AddEventInternal", HasExplicitThis = true)]
	// RVA: 0x8D1BF68 Offset: 0x8D1BF68 VA: 0x8D1BF68
	private void AddEventInternal(object evt) { }

	// RVA: 0x8D1BFCC Offset: 0x8D1BFCC VA: 0x8D1BFCC
	public AnimationEvent[] get_events() { }

	// RVA: 0x8D1C0C8 Offset: 0x8D1C0C8 VA: 0x8D1C0C8
	public void set_events(AnimationEvent[] value) { }

	[FreeFunction(Name = "AnimationClipBindings::SetEventsInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D1C12C Offset: 0x8D1C12C VA: 0x8D1C12C
	private void SetEventsInternal(Array value) { }

	[FreeFunction(Name = "AnimationClipBindings::GetEventsInternal", HasExplicitThis = true)]
	// RVA: 0x8D1C078 Offset: 0x8D1C078 VA: 0x8D1C078
	private Array GetEventsInternal() { }

	// RVA: 0x8D1B9C4 Offset: 0x8D1B9C4 VA: 0x8D1B9C4
	private void get_localBounds_Injected(out Bounds ret) { }

	// RVA: 0x8D1BA8C Offset: 0x8D1BA8C VA: 0x8D1BA8C
	private void set_localBounds_Injected(ref Bounds value) { }
}
