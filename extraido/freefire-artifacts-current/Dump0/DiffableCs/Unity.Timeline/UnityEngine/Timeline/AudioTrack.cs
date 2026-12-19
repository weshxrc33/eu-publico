// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[TrackBindingType]
[ExcludeFromPreset(, false)]
[Serializable]
public class AudioTrack : TrackAsset // TypeDefIndex: 43620
{

	// Fields
	[SerializeField]
	private AudioMixerProperties m_TrackProperties; // 0xA0

	// Properties
	public override IEnumerable<PlayableBinding> outputs { get; }

	// Methods

	// RVA: 0x8CF235C Offset: 0x8CF235C VA: 0x8CF235C
	public TimelineClip CreateClip(AudioClip clip) { }

	// RVA: 0x8CF2504 Offset: 0x8CF2504 VA: 0x8CF2504 Slot: 25
	internal override Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	[IteratorStateMachine]
	// RVA: 0x8CF2DEC Offset: 0x8CF2DEC VA: 0x8CF2DEC Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CF2EAC Offset: 0x8CF2EAC VA: 0x8CF2EAC
	private void OnValidate() { }

	// RVA: 0x8CF2F08 Offset: 0x8CF2F08 VA: 0x8CF2F08
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_outputs>d__4 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable // TypeDefIndex: 43619
{

	// Fields
	private int <>1__state; // 0x10
	private PlayableBinding <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x38
	public AudioTrack <>4__this; // 0x40

	// Properties
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CF2E74 Offset: 0x8CF2E74 VA: 0x8CF2E74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CF2FBC Offset: 0x8CF2FBC VA: 0x8CF2FBC Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CF2FC0 Offset: 0x8CF2FC0 VA: 0x8CF2FC0 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8CF3060 Offset: 0x8CF3060 VA: 0x8CF3060 Slot: 6
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF3070 Offset: 0x8CF3070 VA: 0x8CF3070 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CF30B0 Offset: 0x8CF30B0 VA: 0x8CF30B0 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF311C Offset: 0x8CF311C VA: 0x8CF311C Slot: 4
	private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CF31D0 Offset: 0x8CF31D0 VA: 0x8CF31D0 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
