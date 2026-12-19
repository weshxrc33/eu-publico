// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[StaticAccessor("AnimationClipPlayableBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , bytes = )]
[NativeHeader(m_LabelStyle = , preWillRenderCanvases = , overflowDelegate = , m_PropertyHashID = , overflowDelegate = , CheckPortal = , , Model = , <SlideNumber>k__BackingField = , outOfMemoryDelegate = , ioDelegate = , , ioDelegate = , DoubleColon = , , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , nullReferenceDelegate = , , Model = , TotemPositions = , overflowDelegate = , outOfMemoryDelegate = , <isMask>k__BackingField = , nullReferenceDelegate = , ItemMaterialNode1_NoAlpha = , m_LerpBeginAnimColor = , nullReferenceDelegate = , , Model = , <SlideNumber>k__BackingField = , outOfMemoryDelegate = , ioDelegate = , , ioDelegate = , DoubleColon = , ItemMaterialNode1_NoAlpha = , ItemMaterialNode1_NoAlpha = , AnimType_LigthThenToFade = , <Header>k__BackingField = , <Header>k__BackingField = )]
public struct AnimationClipPlayable : IPlayable, IEquatable<AnimationClipPlayable> // TypeDefIndex: 43833
{

	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x8D28DA0 Offset: 0x8D28DA0 VA: 0x8D28DA0
	public static AnimationClipPlayable Create(PlayableGraph graph, AnimationClip clip) { }

	// RVA: 0x8D28DDC Offset: 0x8D28DDC VA: 0x8D28DDC
	private static PlayableHandle CreateHandle(PlayableGraph graph, AnimationClip clip) { }

	// RVA: 0x8D28EDC Offset: 0x8D28EDC VA: 0x8D28EDC
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D29064 Offset: 0x8D29064 VA: 0x8D29064 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D2907C Offset: 0x8D2907C VA: 0x8D2907C
	public static Playable op_Implicit(AnimationClipPlayable playable) { }

	// RVA: 0x8D290B0 Offset: 0x8D290B0 VA: 0x8D290B0 Slot: 5
	public bool Equals(AnimationClipPlayable other) { }

	// RVA: 0x8D291B8 Offset: 0x8D291B8 VA: 0x8D291B8
	public void SetApplyFootIK(bool value) { }

	// RVA: 0x8D292E4 Offset: 0x8D292E4 VA: 0x8D292E4
	public void SetApplyPlayableIK(bool value) { }

	// RVA: 0x8D29410 Offset: 0x8D29410 VA: 0x8D29410
	internal void SetRemoveStartOffset(bool value) { }

	// RVA: 0x8D2953C Offset: 0x8D2953C VA: 0x8D2953C
	internal void SetOverrideLoopTime(bool value) { }

	// RVA: 0x8D29668 Offset: 0x8D29668 VA: 0x8D29668
	internal void SetLoopTime(bool value) { }

	[NativeThrows]
	// RVA: 0x8D28FF8 Offset: 0x8D28FF8 VA: 0x8D28FF8
	private static bool CreateHandleInternal(PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }

	[NativeThrows]
	// RVA: 0x8D2921C Offset: 0x8D2921C VA: 0x8D2921C
	private static void SetApplyFootIKInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrows]
	// RVA: 0x8D29348 Offset: 0x8D29348 VA: 0x8D29348
	private static void SetApplyPlayableIKInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrows]
	// RVA: 0x8D29474 Offset: 0x8D29474 VA: 0x8D29474
	private static void SetRemoveStartOffsetInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrows]
	// RVA: 0x8D295A0 Offset: 0x8D295A0 VA: 0x8D295A0
	private static void SetOverrideLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	[NativeThrows]
	// RVA: 0x8D296CC Offset: 0x8D296CC VA: 0x8D296CC
	private static void SetLoopTimeInternal(ref PlayableHandle handle, bool value) { }

	// RVA: 0x8D29794 Offset: 0x8D29794 VA: 0x8D29794
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, AnimationClip clip, ref PlayableHandle handle) { }
}
