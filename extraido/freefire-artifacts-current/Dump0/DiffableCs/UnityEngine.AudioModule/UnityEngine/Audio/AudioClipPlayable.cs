// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine.Audio
[RequiredByNativeCode]
[StaticAccessor("AudioClipPlayableBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , Collider = )]
[NativeHeader(arithmeticDelegate = , circles = , CurPhaseStartTime = , , <isMask>k__BackingField = , nullReferenceDelegate = , ItemMaterialNode1_NoAlpha = , m_LerpBeginAnimColor = , TeamIndex = , CanRushGO = , , ioDelegate = , , ioDelegate = , DoubleColon = , ItemMaterialNode1_NoAlpha = , ItemMaterialNode1_NoAlpha = , AnimType_LigthThenToFade = , , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , TeamIndex = , m_AnimStableTimePass = , , circles = , preWillRenderCanvases = , overflowDelegate = , m_PropertyHashID = , overflowDelegate = , ItemMaterialNode1_NoAlpha = , Model = , ioDelegate = , outOfMemoryDelegate = , ioDelegate = , , ioDelegate = , DoubleColon = , , <HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , <>2__current = , overflowDelegate = , m_PropertyHashID = , overflowDelegate = , CheckHelicopter = , m_AnimChangeDuration = , <Token>k__BackingField = , , arithmeticDelegate = , m_CurFinishCallBack = , )]
public struct AudioClipPlayable : IPlayable, IEquatable<AudioClipPlayable> // TypeDefIndex: 44247
{

	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x8D398B0 Offset: 0x8D398B0 VA: 0x8D398B0
	public static AudioClipPlayable Create(PlayableGraph graph, AudioClip clip, bool looping) { }

	// RVA: 0x8D399F0 Offset: 0x8D399F0 VA: 0x8D399F0
	private static PlayableHandle CreateHandle(PlayableGraph graph, AudioClip clip, bool looping) { }

	// RVA: 0x8D39B0C Offset: 0x8D39B0C VA: 0x8D39B0C
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D39CB0 Offset: 0x8D39CB0 VA: 0x8D39CB0 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D39CC8 Offset: 0x8D39CC8 VA: 0x8D39CC8
	public static Playable op_Implicit(AudioClipPlayable playable) { }

	// RVA: 0x8D39CFC Offset: 0x8D39CFC VA: 0x8D39CFC
	public static AudioClipPlayable op_Explicit(Playable playable) { }

	// RVA: 0x8D39D84 Offset: 0x8D39D84 VA: 0x8D39D84 Slot: 5
	public bool Equals(AudioClipPlayable other) { }

	// RVA: 0x8D39E8C Offset: 0x8D39E8C VA: 0x8D39E8C
	internal void SetVolume(float value) { }

	// RVA: 0x8D39FE0 Offset: 0x8D39FE0 VA: 0x8D39FE0
	internal void SetStereoPan(float value) { }

	// RVA: 0x8D3A134 Offset: 0x8D3A134 VA: 0x8D3A134
	internal void SetSpatialBlend(float value) { }

	// RVA: 0x8D3A288 Offset: 0x8D3A288 VA: 0x8D3A288
	public void Seek(double startTime, double startDelay, double duration) { }

	[NativeThrows]
	// RVA: 0x8D39F74 Offset: 0x8D39F74 VA: 0x8D39F74
	private static void SetVolumeInternal(ref PlayableHandle hdl, float volume) { }

	[NativeThrows]
	// RVA: 0x8D3A0C8 Offset: 0x8D3A0C8 VA: 0x8D3A0C8
	private static void SetStereoPanInternal(ref PlayableHandle hdl, float stereoPan) { }

	[NativeThrows]
	// RVA: 0x8D3A21C Offset: 0x8D3A21C VA: 0x8D3A21C
	private static void SetSpatialBlendInternal(ref PlayableHandle hdl, float spatialBlend) { }

	[NativeThrows]
	// RVA: 0x8D3A474 Offset: 0x8D3A474 VA: 0x8D3A474
	private static void SetStartDelayInternal(ref PlayableHandle hdl, double delay) { }

	[NativeThrows]
	// RVA: 0x8D3A4D8 Offset: 0x8D3A4D8 VA: 0x8D3A4D8
	private static void SetPauseDelayInternal(ref PlayableHandle hdl, double delay) { }

	[NativeThrows]
	// RVA: 0x8D39C28 Offset: 0x8D39C28 VA: 0x8D39C28
	private static bool InternalCreateAudioClipPlayable(ref PlayableGraph graph, AudioClip clip, bool looping, ref PlayableHandle handle) { }
}
