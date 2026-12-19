// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("AudioClipBindings")]
public sealed class AudioClip : Object // TypeDefIndex: 44234
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private AudioClip.PCMReaderCallback m_PCMReaderCallback; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private AudioClip.PCMSetPositionCallback m_PCMSetPositionCallback; // 0x20

	// Properties
	[NativeProperty("LengthSec")]
	public float length { get; }
	[NativeProperty("SampleCount")]
	public int samples { get; }
	[NativeProperty("ChannelCount")]
	public int channels { get; }
	public int frequency { get; }
	[Obsolete("Use AudioClip.loadState instead to get more detailed information about the loading process.")]
	public bool isReadyToPlay { get; }
	public AudioClipLoadType loadType { get; }
	public bool preloadAudioData { get; }
	public bool ambisonic { get; }
	public bool loadInBackground { get; }
	public AudioDataLoadState loadState { get; }

	// Methods

	// RVA: 0x8D34470 Offset: 0x8D34470 VA: 0x8D34470
	private void .ctor() { }

	// RVA: 0x8D3450C Offset: 0x8D3450C VA: 0x8D3450C
	private static bool GetData(AudioClip clip, [Out] float[] data, int numSamples, int samplesOffset) { }

	// RVA: 0x8D3458C Offset: 0x8D3458C VA: 0x8D3458C
	private static bool SetData(AudioClip clip, float[] data, int numsamples, int samplesOffset) { }

	// RVA: 0x8D3460C Offset: 0x8D3460C VA: 0x8D3460C
	private static AudioClip Construct_Internal() { }

	// RVA: 0x8D3464C Offset: 0x8D3464C VA: 0x8D3464C
	private string GetName() { }

	// RVA: 0x8D3469C Offset: 0x8D3469C VA: 0x8D3469C
	private void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	// RVA: 0x8D34738 Offset: 0x8D34738 VA: 0x8D34738
	public float get_length() { }

	// RVA: 0x8D34788 Offset: 0x8D34788 VA: 0x8D34788
	public int get_samples() { }

	// RVA: 0x8D347D8 Offset: 0x8D347D8 VA: 0x8D347D8
	public int get_channels() { }

	// RVA: 0x8D34828 Offset: 0x8D34828 VA: 0x8D34828
	public int get_frequency() { }

	[NativeName("ReadyToPlay")]
	// RVA: 0x8D34878 Offset: 0x8D34878 VA: 0x8D34878
	public bool get_isReadyToPlay() { }

	// RVA: 0x8D348C8 Offset: 0x8D348C8 VA: 0x8D348C8
	public AudioClipLoadType get_loadType() { }

	// RVA: 0x8D34918 Offset: 0x8D34918 VA: 0x8D34918
	public bool LoadAudioData() { }

	// RVA: 0x8D34968 Offset: 0x8D34968 VA: 0x8D34968
	public bool UnloadAudioData() { }

	// RVA: 0x8D349B8 Offset: 0x8D349B8 VA: 0x8D349B8
	public bool get_preloadAudioData() { }

	// RVA: 0x8D34A08 Offset: 0x8D34A08 VA: 0x8D34A08
	public bool get_ambisonic() { }

	// RVA: 0x8D34A58 Offset: 0x8D34A58 VA: 0x8D34A58
	public bool get_loadInBackground() { }

	[NativeMethod(Name = "AudioClipBindings::GetLoadState", HasExplicitThis = true)]
	// RVA: 0x8D34AA8 Offset: 0x8D34AA8 VA: 0x8D34AA8
	public AudioDataLoadState get_loadState() { }

	// RVA: 0x8D34AF8 Offset: 0x8D34AF8 VA: 0x8D34AF8
	public bool GetData(float[] data, int offsetSamples) { }

	// RVA: 0x8D34CB4 Offset: 0x8D34CB4 VA: 0x8D34CB4
	public bool SetData(float[] data, int offsetSamples) { }

	[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
	// RVA: 0x8D34F04 Offset: 0x8D34F04 VA: 0x8D34F04
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream) { }

	[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
	// RVA: 0x8D34F20 Offset: 0x8D34F20 VA: 0x8D34F20
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, AudioClip.PCMReaderCallback pcmreadercallback) { }

	[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
	// RVA: 0x8D351EC Offset: 0x8D351EC VA: 0x8D351EC
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, AudioClip.PCMReaderCallback pcmreadercallback, AudioClip.PCMSetPositionCallback pcmsetpositioncallback) { }

	// RVA: 0x8D34F14 Offset: 0x8D34F14 VA: 0x8D34F14
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	// RVA: 0x8D351FC Offset: 0x8D351FC VA: 0x8D351FC
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, AudioClip.PCMReaderCallback pcmreadercallback) { }

	// RVA: 0x8D34F30 Offset: 0x8D34F30 VA: 0x8D34F30
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, AudioClip.PCMReaderCallback pcmreadercallback, AudioClip.PCMSetPositionCallback pcmsetpositioncallback) { }

	[CompilerGenerated]
	// RVA: 0x8D35204 Offset: 0x8D35204 VA: 0x8D35204
	private void add_m_PCMReaderCallback(AudioClip.PCMReaderCallback value) { }

	[CompilerGenerated]
	// RVA: 0x8D3534C Offset: 0x8D3534C VA: 0x8D3534C
	private void remove_m_PCMReaderCallback(AudioClip.PCMReaderCallback value) { }

	[CompilerGenerated]
	// RVA: 0x8D352A8 Offset: 0x8D352A8 VA: 0x8D352A8
	private void add_m_PCMSetPositionCallback(AudioClip.PCMSetPositionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x8D353F0 Offset: 0x8D353F0 VA: 0x8D353F0
	private void remove_m_PCMSetPositionCallback(AudioClip.PCMSetPositionCallback value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D35494 Offset: 0x8D35494 VA: 0x8D35494
	private void InvokePCMReaderCallback_Internal(float[] data) { }

	[RequiredByNativeCode]
	// RVA: 0x8D354B0 Offset: 0x8D354B0 VA: 0x8D354B0
	private void InvokePCMSetPositionCallback_Internal(int position) { }
}

// Dll : UnityEngine.AudioModule.dll
// Namespace: 
public sealed class PCMReaderCallback : MulticastDelegate // TypeDefIndex: 44232
{

	// Methods

	// RVA: 0x8D35564 Offset: 0x8D35564 VA: 0x8D35564
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D35618 Offset: 0x8D35618 VA: 0x8D35618 Slot: 13
	public virtual void Invoke(float[] data);
}

// Dll : UnityEngine.AudioModule.dll
// Namespace: 
public sealed class PCMSetPositionCallback : MulticastDelegate // TypeDefIndex: 44233
{

	// Methods

	// RVA: 0x8D3569C Offset: 0x8D3569C VA: 0x8D3569C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D35740 Offset: 0x8D35740 VA: 0x8D35740 Slot: 13
	public virtual void Invoke(int position);
}
