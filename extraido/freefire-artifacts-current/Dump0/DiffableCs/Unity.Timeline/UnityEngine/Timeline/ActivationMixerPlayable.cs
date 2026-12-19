// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class ActivationMixerPlayable : PlayableBehaviour // TypeDefIndex: 43575
{

	// Fields
	private ActivationTrack.PostPlaybackState m_PostPlaybackState; // 0x10
	private bool m_BoundGameObjectInitialStateIsActive; // 0x14
	private GameObject m_BoundGameObject; // 0x18

	// Properties
	public ActivationTrack.PostPlaybackState postPlaybackState { get; set; }

	// Methods

	// RVA: 0x8CDA4F4 Offset: 0x8CDA4F4 VA: 0x8CDA4F4
	public static ScriptPlayable<ActivationMixerPlayable> Create(PlayableGraph graph, int inputCount) { }

	// RVA: 0x8CDA584 Offset: 0x8CDA584 VA: 0x8CDA584
	public ActivationTrack.PostPlaybackState get_postPlaybackState() { }

	// RVA: 0x8CDA58C Offset: 0x8CDA58C VA: 0x8CDA58C
	public void set_postPlaybackState(ActivationTrack.PostPlaybackState value) { }

	// RVA: 0x8CDA594 Offset: 0x8CDA594 VA: 0x8CDA594 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x8CDA6AC Offset: 0x8CDA6AC VA: 0x8CDA6AC Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x8CDA958 Offset: 0x8CDA958 VA: 0x8CDA958
	public void .ctor() { }
}
