// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[StaticAccessor("GetAudioManager()")]
[NativeHeader(HasExplicitThis = )]
public sealed class AudioSettings // TypeDefIndex: 44231
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static AudioSettings.AudioConfigurationChangeHandler OnAudioConfigurationChanged; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action OnAudioSystemShuttingDown; // 0x8
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action OnAudioSystemStartedUp; // 0x10

	// Properties
	public static AudioSpeakerMode speakerMode { get; }
	public static double dspTime { get; }
	public static int outputSampleRate { get; }

	// Methods

	// RVA: 0x8D33A1C Offset: 0x8D33A1C VA: 0x8D33A1C
	private static AudioSpeakerMode GetSpeakerMode() { }

	[NativeMethod(Name = "AudioSettings::GetSampleRate", IsFreeFunction = true)]
	// RVA: 0x8D33A5C Offset: 0x8D33A5C VA: 0x8D33A5C
	private static int GetSampleRate() { }

	// RVA: 0x8D33A9C Offset: 0x8D33A9C VA: 0x8D33A9C
	public static AudioSpeakerMode get_speakerMode() { }

	[NativeMethod(Name = "GetDSPTime", IsThreadSafe = true)]
	// RVA: 0x8D33ADC Offset: 0x8D33ADC VA: 0x8D33ADC
	public static double get_dspTime() { }

	// RVA: 0x8D33B1C Offset: 0x8D33B1C VA: 0x8D33B1C
	public static int get_outputSampleRate() { }

	[NativeMethod(Name = "AudioSettings::GetDSPBufferSize", IsFreeFunction = true)]
	// RVA: 0x8D33B5C Offset: 0x8D33B5C VA: 0x8D33B5C
	public static void GetDSPBufferSize(out int bufferLength, out int numBuffers) { }

	// RVA: 0x8D33BC0 Offset: 0x8D33BC0 VA: 0x8D33BC0
	public static AudioConfiguration GetConfiguration() { }

	[CompilerGenerated]
	// RVA: 0x8D33C74 Offset: 0x8D33C74 VA: 0x8D33C74
	public static void add_OnAudioConfigurationChanged(AudioSettings.AudioConfigurationChangeHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8D33D34 Offset: 0x8D33D34 VA: 0x8D33D34
	public static void remove_OnAudioConfigurationChanged(AudioSettings.AudioConfigurationChangeHandler value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D33DF4 Offset: 0x8D33DF4 VA: 0x8D33DF4
	internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged) { }

	[RequiredByNativeCode]
	// RVA: 0x8D33E70 Offset: 0x8D33E70 VA: 0x8D33E70
	internal static void InvokeOnAudioSystemShuttingDown() { }

	[RequiredByNativeCode]
	// RVA: 0x8D33ED8 Offset: 0x8D33ED8 VA: 0x8D33ED8
	internal static void InvokeOnAudioSystemStartedUp() { }

	// RVA: 0x8D33F40 Offset: 0x8D33F40 VA: 0x8D33F40
	internal static bool StartAudioOutput() { }

	// RVA: 0x8D33F80 Offset: 0x8D33F80 VA: 0x8D33F80
	internal static bool StopAudioOutput() { }

	// RVA: 0x8D33C24 Offset: 0x8D33C24 VA: 0x8D33C24
	private static void GetConfiguration_Injected(out AudioConfiguration ret) { }
}

// Dll : UnityEngine.AudioModule.dll
// Namespace: 
public sealed class AudioConfigurationChangeHandler : MulticastDelegate // TypeDefIndex: 44229
{

	// Methods

	// RVA: 0x8D34030 Offset: 0x8D34030 VA: 0x8D34030
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D340D4 Offset: 0x8D340D4 VA: 0x8D340D4 Slot: 13
	public virtual void Invoke(bool deviceWasChanged);
}

// Dll : UnityEngine.AudioModule.dll
// Namespace: 
public static class Mobile // TypeDefIndex: 44230
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static bool <muteState>k__BackingField; // 0x0
	private static bool _stopAudioOutputOnMute; // 0x1
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<bool> OnMuteStateChanged; // 0x8

	// Properties
	public static bool muteState { get; set; }
	public static bool stopAudioOutputOnMute { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8D340E8 Offset: 0x8D340E8 VA: 0x8D340E8
	public static bool get_muteState() { }

	[CompilerGenerated]
	// RVA: 0x8D34134 Offset: 0x8D34134 VA: 0x8D34134
	private static void set_muteState(bool value) { }

	// RVA: 0x8D3418C Offset: 0x8D3418C VA: 0x8D3418C
	public static bool get_stopAudioOutputOnMute() { }

	[RequiredByNativeCode]
	// RVA: 0x8D341D8 Offset: 0x8D341D8 VA: 0x8D341D8
	internal static void InvokeOnMuteStateChanged(bool mute) { }

	[RequiredByNativeCode]
	// RVA: 0x8D34424 Offset: 0x8D34424 VA: 0x8D34424
	internal static bool InvokeIsStopAudioOutputOnMuteEnabled() { }

	// RVA: 0x8D343E4 Offset: 0x8D343E4 VA: 0x8D343E4
	public static void StartAudioOutput() { }

	// RVA: 0x8D343A4 Offset: 0x8D343A4 VA: 0x8D343A4
	public static void StopAudioOutput() { }
}
