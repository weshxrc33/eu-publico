// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[Serializable]
public class AudioPlayableAsset : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 43618
{

	// Fields
	[SerializeField]
	private AudioClip m_Clip; // 0x18
	[SerializeField]
	private bool m_Loop; // 0x20
	[SerializeField]
	[HideInInspector]
	private float m_bufferingTime; // 0x24
	[SerializeField]
	private AudioClipProperties m_ClipProperties; // 0x28

	// Properties
	internal float bufferingTime { get; set; }
	public AudioClip clip { get; set; }
	public bool loop { get; set; }
	public override double duration { get; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x8CF1D50 Offset: 0x8CF1D50 VA: 0x8CF1D50
	internal float get_bufferingTime() { }

	// RVA: 0x8CF1D58 Offset: 0x8CF1D58 VA: 0x8CF1D58
	internal void set_bufferingTime(float value) { }

	// RVA: 0x8CF1D60 Offset: 0x8CF1D60 VA: 0x8CF1D60
	public AudioClip get_clip() { }

	// RVA: 0x8CF1D68 Offset: 0x8CF1D68 VA: 0x8CF1D68
	public void set_clip(AudioClip value) { }

	// RVA: 0x8CF1D70 Offset: 0x8CF1D70 VA: 0x8CF1D70
	public bool get_loop() { }

	// RVA: 0x8CF1D78 Offset: 0x8CF1D78 VA: 0x8CF1D78
	public void set_loop(bool value) { }

	// RVA: 0x8CF1D80 Offset: 0x8CF1D80 VA: 0x8CF1D80 Slot: 7
	public override double get_duration() { }

	[IteratorStateMachine]
	// RVA: 0x8CF1E64 Offset: 0x8CF1E64 VA: 0x8CF1E64 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CF1F24 Offset: 0x8CF1F24 VA: 0x8CF1F24 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x8CF20AC Offset: 0x8CF20AC VA: 0x8CF20AC Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x8CF20B8 Offset: 0x8CF20B8 VA: 0x8CF20B8
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_outputs>d__16 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable // TypeDefIndex: 43617
{

	// Fields
	private int <>1__state; // 0x10
	private PlayableBinding <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x38
	public AudioPlayableAsset <>4__this; // 0x40

	// Properties
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CF1EEC Offset: 0x8CF1EEC VA: 0x8CF1EEC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CF2144 Offset: 0x8CF2144 VA: 0x8CF2144 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CF2148 Offset: 0x8CF2148 VA: 0x8CF2148 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8CF21E8 Offset: 0x8CF21E8 VA: 0x8CF21E8 Slot: 6
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF21F8 Offset: 0x8CF21F8 VA: 0x8CF21F8 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CF2238 Offset: 0x8CF2238 VA: 0x8CF2238 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF22A4 Offset: 0x8CF22A4 VA: 0x8CF22A4 Slot: 4
	private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CF2358 Offset: 0x8CF2358 VA: 0x8CF2358 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
