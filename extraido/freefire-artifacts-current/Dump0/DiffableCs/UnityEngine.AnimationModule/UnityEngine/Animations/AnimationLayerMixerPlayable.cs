// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[RequiredByNativeCode]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationLayerMixerPlayable.bindings.h")]
[StaticAccessor("AnimationLayerMixerPlayableBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , bytes = )]
public struct AnimationLayerMixerPlayable : IPlayable, IEquatable<AnimationLayerMixerPlayable> // TypeDefIndex: 43835
{

	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationLayerMixerPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x8D29800 Offset: 0x8D29800 VA: 0x8D29800
	public static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount = 0) { }

	// RVA: 0x8D29904 Offset: 0x8D29904 VA: 0x8D29904
	public static AnimationLayerMixerPlayable Create(PlayableGraph graph, int inputCount, bool singleLayerOptimization) { }

	// RVA: 0x8D299B0 Offset: 0x8D299B0 VA: 0x8D299B0
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0) { }

	// RVA: 0x8D29B60 Offset: 0x8D29B60 VA: 0x8D29B60
	internal void .ctor(PlayableHandle handle, bool singleLayerOptimization = true) { }

	// RVA: 0x8D29DFC Offset: 0x8D29DFC VA: 0x8D29DFC Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D29E14 Offset: 0x8D29E14 VA: 0x8D29E14
	public static Playable op_Implicit(AnimationLayerMixerPlayable playable) { }

	// RVA: 0x8D29E98 Offset: 0x8D29E98 VA: 0x8D29E98 Slot: 5
	public bool Equals(AnimationLayerMixerPlayable other) { }

	// RVA: 0x8D2A038 Offset: 0x8D2A038 VA: 0x8D2A038
	public void SetLayerAdditive(uint layerIndex, bool value) { }

	// RVA: 0x8D2A280 Offset: 0x8D2A280 VA: 0x8D2A280
	public void SetLayerMaskFromAvatarMask(uint layerIndex, AvatarMask mask) { }

	[NativeThrows]
	// RVA: 0x8D29CE0 Offset: 0x8D29CE0 VA: 0x8D29CE0
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[NativeThrows]
	// RVA: 0x8D2A20C Offset: 0x8D2A20C VA: 0x8D2A20C
	private static void SetLayerAdditiveInternal(ref PlayableHandle handle, uint layerIndex, bool value) { }

	[NativeThrows]
	// RVA: 0x8D29D90 Offset: 0x8D29D90 VA: 0x8D29D90
	private static void SetSingleLayerOptimizationInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrows]
	// RVA: 0x8D2A4D4 Offset: 0x8D2A4D4 VA: 0x8D2A4D4
	private static void SetLayerMaskFromAvatarMaskInternal(ref PlayableHandle handle, uint layerIndex, AvatarMask mask) { }

	// RVA: 0x8D2A5AC Offset: 0x8D2A5AC VA: 0x8D2A5AC
	private static void .cctor() { }

	// RVA: 0x8D2A548 Offset: 0x8D2A548 VA: 0x8D2A548
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle) { }
}
