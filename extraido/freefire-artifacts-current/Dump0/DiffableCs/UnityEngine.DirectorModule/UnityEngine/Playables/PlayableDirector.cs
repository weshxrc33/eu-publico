// Dll : UnityEngine.DirectorModule.dll
// Namespace: UnityEngine.Playables
[RequiredByNativeCode]
[NativeHeader("Modules/Director/PlayableDirector.h")]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
public class PlayableDirector : Behaviour, IExposedPropertyTable // TypeDefIndex: 44529
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private Action<PlayableDirector> played; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private Action<PlayableDirector> paused; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private Action<PlayableDirector> stopped; // 0x28

	// Properties
	public PlayState state { get; }
	public DirectorWrapMode extrapolationMode { get; set; }
	public PlayableAsset playableAsset { get; set; }
	public PlayableGraph playableGraph { get; }
	public bool playOnAwake { get; set; }
	public DirectorUpdateMode timeUpdateMode { get; set; }
	public double time { get; set; }
	public double initialTime { get; set; }
	public double duration { get; }

	// Methods

	// RVA: 0x8DCF1C4 Offset: 0x8DCF1C4 VA: 0x8DCF1C4
	public PlayState get_state() { }

	// RVA: 0x8DCF264 Offset: 0x8DCF264 VA: 0x8DCF264
	public void set_extrapolationMode(DirectorWrapMode value) { }

	// RVA: 0x8DCF32C Offset: 0x8DCF32C VA: 0x8DCF32C
	public DirectorWrapMode get_extrapolationMode() { }

	// RVA: 0x8DCF3CC Offset: 0x8DCF3CC VA: 0x8DCF3CC
	public PlayableAsset get_playableAsset() { }

	// RVA: 0x8DCF4EC Offset: 0x8DCF4EC VA: 0x8DCF4EC
	public void set_playableAsset(PlayableAsset value) { }

	// RVA: 0x8DCF5B4 Offset: 0x8DCF5B4 VA: 0x8DCF5B4
	public PlayableGraph get_playableGraph() { }

	// RVA: 0x8DCF66C Offset: 0x8DCF66C VA: 0x8DCF66C
	public bool get_playOnAwake() { }

	// RVA: 0x8DCF70C Offset: 0x8DCF70C VA: 0x8DCF70C
	public void set_playOnAwake(bool value) { }

	// RVA: 0x8DCF7D4 Offset: 0x8DCF7D4 VA: 0x8DCF7D4
	public void DeferredEvaluate() { }

	// RVA: 0x8DCF874 Offset: 0x8DCF874 VA: 0x8DCF874
	internal void Play(FrameRate frameRate) { }

	// RVA: 0x8DCF954 Offset: 0x8DCF954 VA: 0x8DCF954
	public void Play(PlayableAsset asset) { }

	// RVA: 0x8DCFA64 Offset: 0x8DCFA64 VA: 0x8DCFA64
	public void Play(PlayableAsset asset, DirectorWrapMode mode) { }

	// RVA: 0x8DCFC60 Offset: 0x8DCFC60 VA: 0x8DCFC60
	public void SetGenericBinding(Object key, Object value) { }

	// RVA: 0x8DCFD38 Offset: 0x8DCFD38 VA: 0x8DCFD38
	public void set_timeUpdateMode(DirectorUpdateMode value) { }

	// RVA: 0x8DCFD9C Offset: 0x8DCFD9C VA: 0x8DCFD9C
	public DirectorUpdateMode get_timeUpdateMode() { }

	// RVA: 0x8DCFDEC Offset: 0x8DCFDEC VA: 0x8DCFDEC
	public void set_time(double value) { }

	// RVA: 0x8DCFE50 Offset: 0x8DCFE50 VA: 0x8DCFE50
	public double get_time() { }

	// RVA: 0x8DCFEA0 Offset: 0x8DCFEA0 VA: 0x8DCFEA0
	public void set_initialTime(double value) { }

	// RVA: 0x8DCFF04 Offset: 0x8DCFF04 VA: 0x8DCFF04
	public double get_initialTime() { }

	// RVA: 0x8DCFF54 Offset: 0x8DCFF54 VA: 0x8DCFF54
	public double get_duration() { }

	[NativeThrows]
	// RVA: 0x8DCFFA4 Offset: 0x8DCFFA4 VA: 0x8DCFFA4
	public void Evaluate() { }

	[NativeThrows]
	// RVA: 0x8DCF8E4 Offset: 0x8DCF8E4 VA: 0x8DCF8E4
	private void PlayOnFrame(FrameRate frameRate) { }

	[NativeThrows]
	// RVA: 0x8DCFC10 Offset: 0x8DCFC10 VA: 0x8DCFC10
	public void Play() { }

	// RVA: 0x8DD0058 Offset: 0x8DD0058 VA: 0x8DD0058
	public void Stop() { }

	// RVA: 0x8DD00A8 Offset: 0x8DD00A8 VA: 0x8DD00A8
	public void Pause() { }

	// RVA: 0x8DD00F8 Offset: 0x8DD00F8 VA: 0x8DD00F8
	public void Resume() { }

	[NativeThrows]
	// RVA: 0x8DD0148 Offset: 0x8DD0148 VA: 0x8DD0148
	public void RebuildGraph() { }

	// RVA: 0x8DD0198 Offset: 0x8DD0198 VA: 0x8DD0198 Slot: 5
	public void ClearReferenceValue(PropertyName id) { }

	// RVA: 0x8DD026C Offset: 0x8DD026C VA: 0x8DD026C Slot: 6
	public void SetReferenceValue(PropertyName id, Object value) { }

	// RVA: 0x8DD0340 Offset: 0x8DD0340 VA: 0x8DD0340 Slot: 4
	public Object GetReferenceValue(PropertyName id, out bool idValid) { }

	[NativeMethod("GetBindingFor")]
	// RVA: 0x8DD0414 Offset: 0x8DD0414 VA: 0x8DD0414
	public Object GetGenericBinding(Object key) { }

	[NativeMethod("ClearBindingFor")]
	// RVA: 0x8DD0478 Offset: 0x8DD0478 VA: 0x8DD0478
	public void ClearGenericBinding(Object key) { }

	[NativeThrows]
	// RVA: 0x8DD04DC Offset: 0x8DD04DC VA: 0x8DD04DC
	public void RebindPlayableGraphOutputs() { }

	// RVA: 0x8DD052C Offset: 0x8DD052C VA: 0x8DD052C
	internal void ProcessPendingGraphChanges() { }

	[NativeMethod("HasBinding")]
	// RVA: 0x8DD057C Offset: 0x8DD057C VA: 0x8DD057C
	internal bool HasGenericBinding(Object key) { }

	// RVA: 0x8DCF214 Offset: 0x8DCF214 VA: 0x8DCF214
	private PlayState GetPlayState() { }

	// RVA: 0x8DCF2C8 Offset: 0x8DCF2C8 VA: 0x8DCF2C8
	private void SetWrapMode(DirectorWrapMode mode) { }

	// RVA: 0x8DCF37C Offset: 0x8DCF37C VA: 0x8DCF37C
	private DirectorWrapMode GetWrapMode() { }

	[NativeThrows]
	// RVA: 0x8DCF824 Offset: 0x8DCF824 VA: 0x8DCF824
	private void EvaluateNextFrame() { }

	// RVA: 0x8DCF610 Offset: 0x8DCF610 VA: 0x8DCF610
	private PlayableGraph GetGraphHandle() { }

	// RVA: 0x8DCF770 Offset: 0x8DCF770 VA: 0x8DCF770
	private void SetPlayOnAwake(bool on) { }

	// RVA: 0x8DCF6BC Offset: 0x8DCF6BC VA: 0x8DCF6BC
	private bool GetPlayOnAwake() { }

	[NativeThrows]
	// RVA: 0x8DCFCCC Offset: 0x8DCFCCC VA: 0x8DCFCCC
	private void Internal_SetGenericBinding(Object key, Object value) { }

	// RVA: 0x8DCF550 Offset: 0x8DCF550 VA: 0x8DCF550
	private void SetPlayableAsset(ScriptableObject asset) { }

	// RVA: 0x8DCF49C Offset: 0x8DCF49C VA: 0x8DCF49C
	private ScriptableObject Internal_GetPlayableAsset() { }

	[CompilerGenerated]
	// RVA: 0x8DD0644 Offset: 0x8DD0644 VA: 0x8DD0644
	public void add_played(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	// RVA: 0x8DD06F8 Offset: 0x8DD06F8 VA: 0x8DD06F8
	public void remove_played(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	// RVA: 0x8DD07AC Offset: 0x8DD07AC VA: 0x8DD07AC
	public void add_paused(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	// RVA: 0x8DD0860 Offset: 0x8DD0860 VA: 0x8DD0860
	public void remove_paused(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	// RVA: 0x8DD0914 Offset: 0x8DD0914 VA: 0x8DD0914
	public void add_stopped(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	// RVA: 0x8DD09C8 Offset: 0x8DD09C8 VA: 0x8DD09C8
	public void remove_stopped(Action<PlayableDirector> value) { }

	[StaticAccessor("GetDirectorManager()")]
	[NativeHeader(HasExplicitThis = )]
	// RVA: 0x8DD0A7C Offset: 0x8DD0A7C VA: 0x8DD0A7C
	internal static void ResetFrameTiming() { }

	[RequiredByNativeCode]
	// RVA: 0x8DD0ABC Offset: 0x8DD0ABC VA: 0x8DD0ABC
	private void SendOnPlayableDirectorPlay() { }

	[RequiredByNativeCode]
	// RVA: 0x8DD0ADC Offset: 0x8DD0ADC VA: 0x8DD0ADC
	private void SendOnPlayableDirectorPause() { }

	[RequiredByNativeCode]
	// RVA: 0x8DD0AFC Offset: 0x8DD0AFC VA: 0x8DD0AFC
	private void SendOnPlayableDirectorStop() { }

	// RVA: 0x8DD0B1C Offset: 0x8DD0B1C VA: 0x8DD0B1C
	public void .ctor() { }

	// RVA: 0x8DCFFF4 Offset: 0x8DCFFF4 VA: 0x8DCFFF4
	private void PlayOnFrame_Injected(ref FrameRate frameRate) { }

	// RVA: 0x8DD0208 Offset: 0x8DD0208 VA: 0x8DD0208 Slot: 7
	private void ClearReferenceValue_Injected(ref PropertyName id) { }

	// RVA: 0x8DD02D4 Offset: 0x8DD02D4 VA: 0x8DD02D4 Slot: 8
	private void SetReferenceValue_Injected(ref PropertyName id, Object value) { }

	// RVA: 0x8DD03A8 Offset: 0x8DD03A8 VA: 0x8DD03A8 Slot: 9
	private Object GetReferenceValue_Injected(ref PropertyName id, out bool idValid) { }

	// RVA: 0x8DD05E0 Offset: 0x8DD05E0 VA: 0x8DD05E0
	private void GetGraphHandle_Injected(out PlayableGraph ret) { }
}
