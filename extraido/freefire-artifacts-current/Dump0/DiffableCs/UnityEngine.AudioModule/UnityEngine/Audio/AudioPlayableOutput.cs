// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine.Audio
[NativeHeader("Modules/Audio/Public/Director/AudioPlayableOutput.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioPlayableOutput.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AudioPlayableOutputBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , Collider = )]
public struct AudioPlayableOutput : IPlayableOutput // TypeDefIndex: 44254
{

	// Fields
	private PlayableOutputHandle m_Handle; // 0x0

	// Properties
	public static AudioPlayableOutput Null { get; }

	// Methods

	// RVA: 0x8D3B200 Offset: 0x8D3B200 VA: 0x8D3B200
	public static AudioPlayableOutput Create(PlayableGraph graph, string name, AudioSource target) { }

	// RVA: 0x8D3B454 Offset: 0x8D3B454 VA: 0x8D3B454
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x8D3B3D4 Offset: 0x8D3B3D4 VA: 0x8D3B3D4
	public static AudioPlayableOutput get_Null() { }

	// RVA: 0x8D3B5DC Offset: 0x8D3B5DC VA: 0x8D3B5DC Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: 0x8D3B334 Offset: 0x8D3B334 VA: 0x8D3B334
	public static PlayableOutput op_Implicit(AudioPlayableOutput output) { }

	// RVA: 0x8D3B5F4 Offset: 0x8D3B5F4 VA: 0x8D3B5F4
	public static AudioPlayableOutput op_Explicit(PlayableOutput output) { }

	// RVA: 0x8D3B570 Offset: 0x8D3B570 VA: 0x8D3B570
	public void SetTarget(AudioSource value) { }

	// RVA: 0x8D3B744 Offset: 0x8D3B744 VA: 0x8D3B744
	public void SetEvaluateOnSeek(bool value) { }

	[NativeThrows]
	// RVA: 0x8D3B67C Offset: 0x8D3B67C VA: 0x8D3B67C
	private static void InternalSetTarget(ref PlayableOutputHandle output, AudioSource target) { }

	[NativeThrows]
	// RVA: 0x8D3B7A8 Offset: 0x8D3B7A8 VA: 0x8D3B7A8
	private static void InternalSetEvaluateOnSeek(ref PlayableOutputHandle output, bool value) { }
}
