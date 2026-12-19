// Dll : UnityEngine.VideoModule.dll
// Namespace: UnityEngine.Video
[RequiredByNativeCode]
[NativeHeader("Modules/Video/Public/VideoPlayer.h")]
[RequireComponent]
public sealed class VideoPlayer : Behaviour // TypeDefIndex: 44374
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private VideoPlayer.EventHandler prepareCompleted; // 0x18
	[CompilerGenerated]
	[DebuggerBrowsable]
	private VideoPlayer.EventHandler loopPointReached; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private VideoPlayer.EventHandler started; // 0x28
	[DebuggerBrowsable]
	[CompilerGenerated]
	private VideoPlayer.EventHandler frameDropped; // 0x30
	[CompilerGenerated]
	[DebuggerBrowsable]
	private VideoPlayer.ErrorEventHandler errorReceived; // 0x38
	[CompilerGenerated]
	[DebuggerBrowsable]
	private VideoPlayer.EventHandler seekCompleted; // 0x40
	[DebuggerBrowsable]
	[CompilerGenerated]
	private VideoPlayer.TimeEventHandler clockResyncOccurred; // 0x48
	[CompilerGenerated]
	[DebuggerBrowsable]
	private VideoPlayer.FrameReadyEventHandler frameReady; // 0x50

	// Properties
	public VideoSource source { get; set; }
	public VideoTimeUpdateMode timeUpdateMode { get; set; }
	[NativeName("VideoUrl")]
	public string url { get; set; }
	[NativeName("VideoClip")]
	public VideoClip clip { get; set; }
	public VideoRenderMode renderMode { get; set; }
	public bool canSetTimeUpdateMode { get; }
	[NativeHeader("Runtime/Camera/Camera.h")]
	public Camera targetCamera { get; set; }
	[NativeHeader("Runtime/Graphics/RenderTexture.h")]
	public RenderTexture targetTexture { get; set; }
	[NativeHeader("Runtime/Graphics/Renderer.h")]
	public Renderer targetMaterialRenderer { get; set; }
	public string targetMaterialProperty { get; set; }
	public VideoAspectRatio aspectRatio { get; set; }
	public float targetCameraAlpha { get; set; }
	public Video3DLayout targetCamera3DLayout { get; set; }
	[NativeHeader("Runtime/Graphics/Texture.h")]
	public Texture texture { get; }
	public bool isPrepared { get; }
	public bool waitForFirstFrame { get; set; }
	public bool playOnAwake { get; set; }
	public bool isPlaying { get; }
	public bool isPaused { get; }
	public bool canSetTime { get; }
	[NativeName("SecPosition")]
	public double time { get; set; }
	[NativeName("FramePosition")]
	public long frame { get; set; }
	public double clockTime { get; }
	public bool canStep { get; }
	public bool canSetPlaybackSpeed { get; }
	public float playbackSpeed { get; set; }
	[NativeName("Loop")]
	public bool isLooping { get; set; }
	[Obsolete("VideoPlayer.canSetTimeSource is deprecated. Use canSetTimeUpdateMode instead. (UnityUpgradable) -> canSetTimeUpdateMode")]
	public bool canSetTimeSource { get; }
	[Obsolete("VideoPlayer.timeSource is deprecated. Use timeUpdateMode instead. (UnityUpgradable) -> timeUpdateMode")]
	public VideoTimeSource timeSource { get; set; }
	public VideoTimeReference timeReference { get; set; }
	public double externalReferenceTime { get; set; }
	public bool canSetSkipOnDrop { get; }
	public bool skipOnDrop { get; set; }
	public ulong frameCount { get; }
	public float frameRate { get; }
	[NativeName("Duration")]
	public double length { get; }
	public uint width { get; }
	public uint height { get; }
	public uint pixelAspectRatioNumerator { get; }
	public uint pixelAspectRatioDenominator { get; }
	public ushort audioTrackCount { get; }
	public static ushort controlledAudioTrackMaxCount { get; }
	public ushort controlledAudioTrackCount { get; set; }
	public VideoAudioOutputMode audioOutputMode { get; set; }
	public bool canSetDirectAudioVolume { get; }
	public bool sendFrameReadyEvents { get; set; }

	// Methods

	// RVA: 0x8E3E6B0 Offset: 0x8E3E6B0 VA: 0x8E3E6B0
	public VideoSource get_source() { }

	// RVA: 0x8E3E700 Offset: 0x8E3E700 VA: 0x8E3E700
	public void set_source(VideoSource value) { }

	// RVA: 0x8E3E764 Offset: 0x8E3E764 VA: 0x8E3E764
	public VideoTimeUpdateMode get_timeUpdateMode() { }

	// RVA: 0x8E3E7B4 Offset: 0x8E3E7B4 VA: 0x8E3E7B4
	public void set_timeUpdateMode(VideoTimeUpdateMode value) { }

	// RVA: 0x8E3E818 Offset: 0x8E3E818 VA: 0x8E3E818
	public string get_url() { }

	// RVA: 0x8E3E868 Offset: 0x8E3E868 VA: 0x8E3E868
	public void set_url(string value) { }

	// RVA: 0x8E3E8CC Offset: 0x8E3E8CC VA: 0x8E3E8CC
	public VideoClip get_clip() { }

	// RVA: 0x8E3E91C Offset: 0x8E3E91C VA: 0x8E3E91C
	public void set_clip(VideoClip value) { }

	// RVA: 0x8E3E980 Offset: 0x8E3E980 VA: 0x8E3E980
	public VideoRenderMode get_renderMode() { }

	// RVA: 0x8E3E9D0 Offset: 0x8E3E9D0 VA: 0x8E3E9D0
	public void set_renderMode(VideoRenderMode value) { }

	[NativeName("CanSetTimeUpdateMode")]
	// RVA: 0x8E3EA34 Offset: 0x8E3EA34 VA: 0x8E3EA34
	public bool get_canSetTimeUpdateMode() { }

	// RVA: 0x8E3EA84 Offset: 0x8E3EA84 VA: 0x8E3EA84
	public Camera get_targetCamera() { }

	// RVA: 0x8E3EAD4 Offset: 0x8E3EAD4 VA: 0x8E3EAD4
	public void set_targetCamera(Camera value) { }

	// RVA: 0x8E3EB38 Offset: 0x8E3EB38 VA: 0x8E3EB38
	public RenderTexture get_targetTexture() { }

	// RVA: 0x8E3EB88 Offset: 0x8E3EB88 VA: 0x8E3EB88
	public void set_targetTexture(RenderTexture value) { }

	// RVA: 0x8E3EBEC Offset: 0x8E3EBEC VA: 0x8E3EBEC
	public Renderer get_targetMaterialRenderer() { }

	// RVA: 0x8E3EC3C Offset: 0x8E3EC3C VA: 0x8E3EC3C
	public void set_targetMaterialRenderer(Renderer value) { }

	// RVA: 0x8E3ECA0 Offset: 0x8E3ECA0 VA: 0x8E3ECA0
	public string get_targetMaterialProperty() { }

	// RVA: 0x8E3ECF0 Offset: 0x8E3ECF0 VA: 0x8E3ECF0
	public void set_targetMaterialProperty(string value) { }

	// RVA: 0x8E3ED54 Offset: 0x8E3ED54 VA: 0x8E3ED54
	public VideoAspectRatio get_aspectRatio() { }

	// RVA: 0x8E3EDA4 Offset: 0x8E3EDA4 VA: 0x8E3EDA4
	public void set_aspectRatio(VideoAspectRatio value) { }

	// RVA: 0x8E3EE08 Offset: 0x8E3EE08 VA: 0x8E3EE08
	public float get_targetCameraAlpha() { }

	// RVA: 0x8E3EE58 Offset: 0x8E3EE58 VA: 0x8E3EE58
	public void set_targetCameraAlpha(float value) { }

	// RVA: 0x8E3EEBC Offset: 0x8E3EEBC VA: 0x8E3EEBC
	public Video3DLayout get_targetCamera3DLayout() { }

	// RVA: 0x8E3EF0C Offset: 0x8E3EF0C VA: 0x8E3EF0C
	public void set_targetCamera3DLayout(Video3DLayout value) { }

	// RVA: 0x8E3EF70 Offset: 0x8E3EF70 VA: 0x8E3EF70
	public Texture get_texture() { }

	// RVA: 0x8E3EFC0 Offset: 0x8E3EFC0 VA: 0x8E3EFC0
	public void Prepare() { }

	[NativeName("IsPrepared")]
	// RVA: 0x8E3F010 Offset: 0x8E3F010 VA: 0x8E3F010
	public bool get_isPrepared() { }

	// RVA: 0x8E3F060 Offset: 0x8E3F060 VA: 0x8E3F060
	public bool get_waitForFirstFrame() { }

	// RVA: 0x8E3F0B0 Offset: 0x8E3F0B0 VA: 0x8E3F0B0
	public void set_waitForFirstFrame(bool value) { }

	// RVA: 0x8E3F114 Offset: 0x8E3F114 VA: 0x8E3F114
	public bool get_playOnAwake() { }

	// RVA: 0x8E3F164 Offset: 0x8E3F164 VA: 0x8E3F164
	public void set_playOnAwake(bool value) { }

	// RVA: 0x8E3F1C8 Offset: 0x8E3F1C8 VA: 0x8E3F1C8
	public void Play() { }

	// RVA: 0x8E3F218 Offset: 0x8E3F218 VA: 0x8E3F218
	public void Pause() { }

	// RVA: 0x8E3F268 Offset: 0x8E3F268 VA: 0x8E3F268
	public void Stop() { }

	[NativeName("IsPlaying")]
	// RVA: 0x8E3F2B8 Offset: 0x8E3F2B8 VA: 0x8E3F2B8
	public bool get_isPlaying() { }

	[NativeName("IsPaused")]
	// RVA: 0x8E3F308 Offset: 0x8E3F308 VA: 0x8E3F308
	public bool get_isPaused() { }

	[NativeName("CanSetTime")]
	// RVA: 0x8E3F358 Offset: 0x8E3F358 VA: 0x8E3F358
	public bool get_canSetTime() { }

	// RVA: 0x8E3F3A8 Offset: 0x8E3F3A8 VA: 0x8E3F3A8
	public double get_time() { }

	// RVA: 0x8E3F3F8 Offset: 0x8E3F3F8 VA: 0x8E3F3F8
	public void set_time(double value) { }

	// RVA: 0x8E3F45C Offset: 0x8E3F45C VA: 0x8E3F45C
	public long get_frame() { }

	// RVA: 0x8E3F4AC Offset: 0x8E3F4AC VA: 0x8E3F4AC
	public void set_frame(long value) { }

	// RVA: 0x8E3F510 Offset: 0x8E3F510 VA: 0x8E3F510
	public double get_clockTime() { }

	[NativeName("CanStep")]
	// RVA: 0x8E3F560 Offset: 0x8E3F560 VA: 0x8E3F560
	public bool get_canStep() { }

	// RVA: 0x8E3F5B0 Offset: 0x8E3F5B0 VA: 0x8E3F5B0
	public void StepForward() { }

	[NativeName("CanSetPlaybackSpeed")]
	// RVA: 0x8E3F600 Offset: 0x8E3F600 VA: 0x8E3F600
	public bool get_canSetPlaybackSpeed() { }

	// RVA: 0x8E3F650 Offset: 0x8E3F650 VA: 0x8E3F650
	public float get_playbackSpeed() { }

	// RVA: 0x8E3F6A0 Offset: 0x8E3F6A0 VA: 0x8E3F6A0
	public void set_playbackSpeed(float value) { }

	// RVA: 0x8E3F704 Offset: 0x8E3F704 VA: 0x8E3F704
	public bool get_isLooping() { }

	// RVA: 0x8E3F754 Offset: 0x8E3F754 VA: 0x8E3F754
	public void set_isLooping(bool value) { }

	[NativeName("CanSetTimeSource")]
	// RVA: 0x8E3F7B8 Offset: 0x8E3F7B8 VA: 0x8E3F7B8
	public bool get_canSetTimeSource() { }

	// RVA: 0x8E3F808 Offset: 0x8E3F808 VA: 0x8E3F808
	public VideoTimeSource get_timeSource() { }

	// RVA: 0x8E3F858 Offset: 0x8E3F858 VA: 0x8E3F858
	public void set_timeSource(VideoTimeSource value) { }

	// RVA: 0x8E3F8BC Offset: 0x8E3F8BC VA: 0x8E3F8BC
	public VideoTimeReference get_timeReference() { }

	// RVA: 0x8E3F90C Offset: 0x8E3F90C VA: 0x8E3F90C
	public void set_timeReference(VideoTimeReference value) { }

	// RVA: 0x8E3F970 Offset: 0x8E3F970 VA: 0x8E3F970
	public double get_externalReferenceTime() { }

	// RVA: 0x8E3F9C0 Offset: 0x8E3F9C0 VA: 0x8E3F9C0
	public void set_externalReferenceTime(double value) { }

	[NativeName("CanSetSkipOnDrop")]
	// RVA: 0x8E3FA24 Offset: 0x8E3FA24 VA: 0x8E3FA24
	public bool get_canSetSkipOnDrop() { }

	// RVA: 0x8E3FA74 Offset: 0x8E3FA74 VA: 0x8E3FA74
	public bool get_skipOnDrop() { }

	// RVA: 0x8E3FAC4 Offset: 0x8E3FAC4 VA: 0x8E3FAC4
	public void set_skipOnDrop(bool value) { }

	// RVA: 0x8E3FB28 Offset: 0x8E3FB28 VA: 0x8E3FB28
	public ulong get_frameCount() { }

	// RVA: 0x8E3FB78 Offset: 0x8E3FB78 VA: 0x8E3FB78
	public float get_frameRate() { }

	// RVA: 0x8E3FBC8 Offset: 0x8E3FBC8 VA: 0x8E3FBC8
	public double get_length() { }

	// RVA: 0x8E3FC18 Offset: 0x8E3FC18 VA: 0x8E3FC18
	public uint get_width() { }

	// RVA: 0x8E3FC68 Offset: 0x8E3FC68 VA: 0x8E3FC68
	public uint get_height() { }

	// RVA: 0x8E3FCB8 Offset: 0x8E3FCB8 VA: 0x8E3FCB8
	public uint get_pixelAspectRatioNumerator() { }

	// RVA: 0x8E3FD08 Offset: 0x8E3FD08 VA: 0x8E3FD08
	public uint get_pixelAspectRatioDenominator() { }

	// RVA: 0x8E3FD58 Offset: 0x8E3FD58 VA: 0x8E3FD58
	public ushort get_audioTrackCount() { }

	// RVA: 0x8E3FDA8 Offset: 0x8E3FDA8 VA: 0x8E3FDA8
	public string GetAudioLanguageCode(ushort trackIndex) { }

	// RVA: 0x8E3FE0C Offset: 0x8E3FE0C VA: 0x8E3FE0C
	public ushort GetAudioChannelCount(ushort trackIndex) { }

	// RVA: 0x8E3FE70 Offset: 0x8E3FE70 VA: 0x8E3FE70
	public uint GetAudioSampleRate(ushort trackIndex) { }

	// RVA: 0x8E3FED4 Offset: 0x8E3FED4 VA: 0x8E3FED4
	public static ushort get_controlledAudioTrackMaxCount() { }

	// RVA: 0x8E3FF14 Offset: 0x8E3FF14 VA: 0x8E3FF14
	public ushort get_controlledAudioTrackCount() { }

	// RVA: 0x8E3FFB4 Offset: 0x8E3FFB4 VA: 0x8E3FFB4
	public void set_controlledAudioTrackCount(ushort value) { }

	// RVA: 0x8E3FF64 Offset: 0x8E3FF64 VA: 0x8E3FF64
	private ushort GetControlledAudioTrackCount() { }

	// RVA: 0x8E400B8 Offset: 0x8E400B8 VA: 0x8E400B8
	private void SetControlledAudioTrackCount(ushort value) { }

	// RVA: 0x8E4011C Offset: 0x8E4011C VA: 0x8E4011C
	public void EnableAudioTrack(ushort trackIndex, bool enabled) { }

	// RVA: 0x8E40188 Offset: 0x8E40188 VA: 0x8E40188
	public bool IsAudioTrackEnabled(ushort trackIndex) { }

	// RVA: 0x8E401EC Offset: 0x8E401EC VA: 0x8E401EC
	public VideoAudioOutputMode get_audioOutputMode() { }

	// RVA: 0x8E4023C Offset: 0x8E4023C VA: 0x8E4023C
	public void set_audioOutputMode(VideoAudioOutputMode value) { }

	[NativeName("CanSetDirectAudioVolume")]
	// RVA: 0x8E402A0 Offset: 0x8E402A0 VA: 0x8E402A0
	public bool get_canSetDirectAudioVolume() { }

	// RVA: 0x8E402F0 Offset: 0x8E402F0 VA: 0x8E402F0
	public float GetDirectAudioVolume(ushort trackIndex) { }

	// RVA: 0x8E40354 Offset: 0x8E40354 VA: 0x8E40354
	public void SetDirectAudioVolume(ushort trackIndex, float volume) { }

	// RVA: 0x8E403CC Offset: 0x8E403CC VA: 0x8E403CC
	public bool GetDirectAudioMute(ushort trackIndex) { }

	// RVA: 0x8E40430 Offset: 0x8E40430 VA: 0x8E40430
	public void SetDirectAudioMute(ushort trackIndex, bool mute) { }

	[NativeHeader("Modules/Audio/Public/AudioSource.h")]
	// RVA: 0x8E4049C Offset: 0x8E4049C VA: 0x8E4049C
	public AudioSource GetTargetAudioSource(ushort trackIndex) { }

	// RVA: 0x8E40500 Offset: 0x8E40500 VA: 0x8E40500
	public void SetTargetAudioSource(ushort trackIndex, AudioSource source) { }

	[CompilerGenerated]
	// RVA: 0x8E4056C Offset: 0x8E4056C VA: 0x8E4056C
	public void add_prepareCompleted(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40610 Offset: 0x8E40610 VA: 0x8E40610
	public void remove_prepareCompleted(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E406B4 Offset: 0x8E406B4 VA: 0x8E406B4
	public void add_loopPointReached(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40758 Offset: 0x8E40758 VA: 0x8E40758
	public void remove_loopPointReached(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E407FC Offset: 0x8E407FC VA: 0x8E407FC
	public void add_started(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E408A0 Offset: 0x8E408A0 VA: 0x8E408A0
	public void remove_started(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40944 Offset: 0x8E40944 VA: 0x8E40944
	public void add_frameDropped(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E409E8 Offset: 0x8E409E8 VA: 0x8E409E8
	public void remove_frameDropped(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40A8C Offset: 0x8E40A8C VA: 0x8E40A8C
	public void add_errorReceived(VideoPlayer.ErrorEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40B30 Offset: 0x8E40B30 VA: 0x8E40B30
	public void remove_errorReceived(VideoPlayer.ErrorEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40BD4 Offset: 0x8E40BD4 VA: 0x8E40BD4
	public void add_seekCompleted(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40C78 Offset: 0x8E40C78 VA: 0x8E40C78
	public void remove_seekCompleted(VideoPlayer.EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40D1C Offset: 0x8E40D1C VA: 0x8E40D1C
	public void add_clockResyncOccurred(VideoPlayer.TimeEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40DC0 Offset: 0x8E40DC0 VA: 0x8E40DC0
	public void remove_clockResyncOccurred(VideoPlayer.TimeEventHandler value) { }

	[NativeName("AreFrameReadyEventsEnabled")]
	// RVA: 0x8E40E64 Offset: 0x8E40E64 VA: 0x8E40E64
	public bool get_sendFrameReadyEvents() { }

	[NativeName("EnableFrameReadyEvents")]
	// RVA: 0x8E40EB4 Offset: 0x8E40EB4 VA: 0x8E40EB4
	public void set_sendFrameReadyEvents(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8E40F18 Offset: 0x8E40F18 VA: 0x8E40F18
	public void add_frameReady(VideoPlayer.FrameReadyEventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8E40FBC Offset: 0x8E40FBC VA: 0x8E40FBC
	public void remove_frameReady(VideoPlayer.FrameReadyEventHandler value) { }

	[RequiredByNativeCode]
	// RVA: 0x8E41060 Offset: 0x8E41060 VA: 0x8E41060
	private static void InvokePrepareCompletedCallback_Internal(VideoPlayer source) { }

	[RequiredByNativeCode]
	// RVA: 0x8E41090 Offset: 0x8E41090 VA: 0x8E41090
	private static void InvokeFrameReadyCallback_Internal(VideoPlayer source, long frameIdx) { }

	[RequiredByNativeCode]
	// RVA: 0x8E410C4 Offset: 0x8E410C4 VA: 0x8E410C4
	private static void InvokeLoopPointReachedCallback_Internal(VideoPlayer source) { }

	[RequiredByNativeCode]
	// RVA: 0x8E410F4 Offset: 0x8E410F4 VA: 0x8E410F4
	private static void InvokeStartedCallback_Internal(VideoPlayer source) { }

	[RequiredByNativeCode]
	// RVA: 0x8E41124 Offset: 0x8E41124 VA: 0x8E41124
	private static void InvokeFrameDroppedCallback_Internal(VideoPlayer source) { }

	[RequiredByNativeCode]
	// RVA: 0x8E41154 Offset: 0x8E41154 VA: 0x8E41154
	private static void InvokeErrorReceivedCallback_Internal(VideoPlayer source, string errorStr) { }

	[RequiredByNativeCode]
	// RVA: 0x8E41188 Offset: 0x8E41188 VA: 0x8E41188
	private static void InvokeSeekCompletedCallback_Internal(VideoPlayer source) { }

	[RequiredByNativeCode]
	// RVA: 0x8E411B8 Offset: 0x8E411B8 VA: 0x8E411B8
	private static void InvokeClockResyncOccurredCallback_Internal(VideoPlayer source, double seconds) { }

	// RVA: 0x8E411E8 Offset: 0x8E411E8 VA: 0x8E411E8
	public void .ctor() { }
}

// Dll : UnityEngine.VideoModule.dll
// Namespace: 
public sealed class EventHandler : MulticastDelegate // TypeDefIndex: 44370
{

	// Methods

	// RVA: 0x8E41274 Offset: 0x8E41274 VA: 0x8E41274
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E41328 Offset: 0x8E41328 VA: 0x8E41328 Slot: 13
	public virtual void Invoke(VideoPlayer source);
}

// Dll : UnityEngine.VideoModule.dll
// Namespace: 
public sealed class ErrorEventHandler : MulticastDelegate // TypeDefIndex: 44371
{

	// Methods

	// RVA: 0x8E413D0 Offset: 0x8E413D0 VA: 0x8E413D0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E4148C Offset: 0x8E4148C VA: 0x8E4148C Slot: 13
	public virtual void Invoke(VideoPlayer source, string message);
}

// Dll : UnityEngine.VideoModule.dll
// Namespace: 
public sealed class FrameReadyEventHandler : MulticastDelegate // TypeDefIndex: 44372
{

	// Methods

	// RVA: 0x8E41534 Offset: 0x8E41534 VA: 0x8E41534
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E415F0 Offset: 0x8E415F0 VA: 0x8E415F0 Slot: 13
	public virtual void Invoke(VideoPlayer source, long frameIdx);
}

// Dll : UnityEngine.VideoModule.dll
// Namespace: 
public sealed class TimeEventHandler : MulticastDelegate // TypeDefIndex: 44373
{

	// Methods

	// RVA: 0x8E41698 Offset: 0x8E41698 VA: 0x8E41698
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E41754 Offset: 0x8E41754 VA: 0x8E41754 Slot: 13
	public virtual void Invoke(VideoPlayer source, double seconds);
}
