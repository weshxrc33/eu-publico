// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine.Audio
[RequiredByNativeCode]
[StaticAccessor("AudioMixerPlayableBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , )]
[NativeHeader(ToRatio = , CheckHelicopter = , m_AnimChangeDuration = , <Token>k__BackingField = , , arithmeticDelegate = , m_CurFinishCallBack = , , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , TeamIndex = , m_AnimStableTimePass = , , circles = , preWillRenderCanvases = , overflowDelegate = , m_PropertyHashID = , overflowDelegate = , ItemMaterialNode1_NoAlpha = , Model = , collisions = , overflowDelegate = , ioDelegate = , , ioDelegate = , DoubleColon = , , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , TeamIndex = , m_AnimStableTimePass = , , circles = , CurPhaseStartTime = , , <isMask>k__BackingField = , nullReferenceDelegate = , ItemMaterialNode1_NoAlpha = , m_LerpBeginAnimColor = , TeamIndex = , m_TrainResID = , argumentNullDelegate = , overflowDelegate = , ioDelegate = , , ioDelegate = , DoubleColon = , ItemMaterialNode1_NoAlpha = , ItemMaterialNode1_NoAlpha = , AnimType_LigthThenToFade = , )]
public struct AudioMixerPlayable : IPlayable, IEquatable<AudioMixerPlayable> // TypeDefIndex: 44250
{

	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x8D3AB5C Offset: 0x8D3AB5C VA: 0x8D3AB5C
	public static AudioMixerPlayable Create(PlayableGraph graph, int inputCount = 0, bool normalizeInputVolumes = false) { }

	// RVA: 0x8D3AB98 Offset: 0x8D3AB98 VA: 0x8D3AB98
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount, bool normalizeInputVolumes) { }

	// RVA: 0x8D3ACB8 Offset: 0x8D3ACB8 VA: 0x8D3ACB8
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D3AE48 Offset: 0x8D3AE48 VA: 0x8D3AE48 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D3AE60 Offset: 0x8D3AE60 VA: 0x8D3AE60
	public static Playable op_Implicit(AudioMixerPlayable playable) { }

	// RVA: 0x8D3AE94 Offset: 0x8D3AE94 VA: 0x8D3AE94 Slot: 5
	public bool Equals(AudioMixerPlayable other) { }

	[NativeThrows]
	// RVA: 0x8D3ADD4 Offset: 0x8D3ADD4 VA: 0x8D3ADD4
	private static bool CreateAudioMixerPlayableInternal(ref PlayableGraph graph, bool normalizeInputVolumes, ref PlayableHandle handle) { }
}
