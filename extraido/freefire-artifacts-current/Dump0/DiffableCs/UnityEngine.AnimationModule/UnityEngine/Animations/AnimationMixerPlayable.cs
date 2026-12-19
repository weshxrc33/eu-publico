// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationMixerPlayable.bindings.h")]
[StaticAccessor("AnimationMixerPlayableBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , bytes = )]
[RequiredByNativeCode(m_LabelStyle = , exceptionsLock = , m_ForwardSlip = , m_PropertyHashID = , m_ForwardSlip = , CheckPortal = , , Model = , m_ResID = , m_Materials = , m_ForwardDir = , , m_ForwardDir = , invalidOperationDelegate = , <Name>k__BackingField = , <Name>k__BackingField = )]
public struct AnimationMixerPlayable : IPlayable, IEquatable<AnimationMixerPlayable> // TypeDefIndex: 43836
{

	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationMixerPlayable m_NullPlayable; // 0x0

	// Methods

	[Obsolete("normalizeWeights is obsolete. It has no effect and will be removed.")]
	// RVA: 0x8D2A650 Offset: 0x8D2A650 VA: 0x8D2A650
	public static AnimationMixerPlayable Create(PlayableGraph graph, int inputCount, bool normalizeWeights) { }

	// RVA: 0x8D2A74C Offset: 0x8D2A74C VA: 0x8D2A74C
	public static AnimationMixerPlayable Create(PlayableGraph graph, int inputCount = 0) { }

	// RVA: 0x8D2A7F0 Offset: 0x8D2A7F0 VA: 0x8D2A7F0
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount = 0) { }

	// RVA: 0x8D2A9A0 Offset: 0x8D2A9A0 VA: 0x8D2A9A0
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D2AB74 Offset: 0x8D2AB74 VA: 0x8D2AB74 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D2AB8C Offset: 0x8D2AB8C VA: 0x8D2AB8C
	public static Playable op_Implicit(AnimationMixerPlayable playable) { }

	// RVA: 0x8D2AC10 Offset: 0x8D2AC10 VA: 0x8D2AC10 Slot: 5
	public bool Equals(AnimationMixerPlayable other) { }

	[NativeThrows]
	// RVA: 0x8D2AABC Offset: 0x8D2AABC VA: 0x8D2AABC
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	// RVA: 0x8D2AE14 Offset: 0x8D2AE14 VA: 0x8D2AE14
	private static void .cctor() { }

	// RVA: 0x8D2ADB0 Offset: 0x8D2ADB0 VA: 0x8D2ADB0
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle) { }
}
