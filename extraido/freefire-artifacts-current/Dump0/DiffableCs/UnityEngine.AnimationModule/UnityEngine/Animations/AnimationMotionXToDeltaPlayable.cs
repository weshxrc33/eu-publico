// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[RequiredByNativeCode]
[StaticAccessor("AnimationMotionXToDeltaPlayableBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , bytes = )]
internal struct AnimationMotionXToDeltaPlayable : IPlayable, IEquatable<AnimationMotionXToDeltaPlayable> // TypeDefIndex: 43837
{

	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationMotionXToDeltaPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x8D2AEB4 Offset: 0x8D2AEB4 VA: 0x8D2AEB4
	public static AnimationMotionXToDeltaPlayable Create(PlayableGraph graph) { }

	// RVA: 0x8D2AF48 Offset: 0x8D2AF48 VA: 0x8D2AF48
	private static PlayableHandle CreateHandle(PlayableGraph graph) { }

	// RVA: 0x8D2B0E8 Offset: 0x8D2B0E8 VA: 0x8D2B0E8
	private void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D2B2BC Offset: 0x8D2B2BC VA: 0x8D2B2BC Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D2B2D4 Offset: 0x8D2B2D4 VA: 0x8D2B2D4
	public static Playable op_Implicit(AnimationMotionXToDeltaPlayable playable) { }

	// RVA: 0x8D2B358 Offset: 0x8D2B358 VA: 0x8D2B358 Slot: 5
	public bool Equals(AnimationMotionXToDeltaPlayable other) { }

	// RVA: 0x8D2B4F8 Offset: 0x8D2B4F8 VA: 0x8D2B4F8
	public void SetAbsoluteMotion(bool value) { }

	[NativeThrows]
	// RVA: 0x8D2B204 Offset: 0x8D2B204 VA: 0x8D2B204
	private static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle) { }

	[NativeThrows]
	// RVA: 0x8D2B5B0 Offset: 0x8D2B5B0 VA: 0x8D2B5B0
	private static void SetAbsoluteMotionInternal(ref PlayableHandle handle, bool value) { }

	// RVA: 0x8D2B730 Offset: 0x8D2B730 VA: 0x8D2B730
	private static void .cctor() { }

	// RVA: 0x8D2B6CC Offset: 0x8D2B6CC VA: 0x8D2B6CC
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle) { }
}
