// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[ExcludeFromPreset]
[TrackBindingType]
[TrackClipType(m_AnimatedVelocity = )]
[Serializable]
public class ActivationTrack : TrackAsset // TypeDefIndex: 43578
{

	// Fields
	[SerializeField]
	private ActivationTrack.PostPlaybackState m_PostPlaybackState; // 0xA0
	private ActivationMixerPlayable m_ActivationMixer; // 0xA8

	// Properties
	public ActivationTrack.PostPlaybackState postPlaybackState { get; set; }

	// Methods

	// RVA: 0x8CDA9E0 Offset: 0x8CDA9E0 VA: 0x8CDA9E0 Slot: 33
	internal override bool CanCompileClips() { }

	// RVA: 0x8CDAB9C Offset: 0x8CDAB9C VA: 0x8CDAB9C
	public ActivationTrack.PostPlaybackState get_postPlaybackState() { }

	// RVA: 0x8CDABA4 Offset: 0x8CDABA4 VA: 0x8CDABA4
	public void set_postPlaybackState(ActivationTrack.PostPlaybackState value) { }

	// RVA: 0x8CDABCC Offset: 0x8CDABCC VA: 0x8CDABCC Slot: 24
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x8CDABB8 Offset: 0x8CDABB8 VA: 0x8CDABB8
	internal void UpdateTrackMode() { }

	// RVA: 0x8CDAD38 Offset: 0x8CDAD38 VA: 0x8CDAD38 Slot: 29
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x8CDB090 Offset: 0x8CDB090 VA: 0x8CDB090 Slot: 30
	protected override void OnCreateClip(TimelineClip clip) { }

	// RVA: 0x8CDB0EC Offset: 0x8CDB0EC VA: 0x8CDB0EC
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum PostPlaybackState // TypeDefIndex: 43577
{

	// Fields
	public int value__; // 0x0
	public const ActivationTrack.PostPlaybackState Active = 0;
	public const ActivationTrack.PostPlaybackState Inactive = 1;
	public const ActivationTrack.PostPlaybackState Revert = 2;
	public const ActivationTrack.PostPlaybackState LeaveAsIs = 3;
}
