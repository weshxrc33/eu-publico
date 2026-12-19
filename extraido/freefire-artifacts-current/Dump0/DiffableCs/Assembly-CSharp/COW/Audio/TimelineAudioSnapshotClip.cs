// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[Serializable]
public class TimelineAudioSnapshotClip : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 32695
{

	// Fields
	public EAudioMixerSnapshotType snapshotType; // 0x18
	[Tooltip("If not using stacked snapshot, a priority is needed")]
	public EAudioSnapshotPriorityLayer priorityLayer; // 0x1C
	public float transitionTime; // 0x20

	// Properties
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x56DA910 Offset: 0x56DA910 VA: 0x56DA910 Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x56DA96C Offset: 0x56DA96C VA: 0x56DA96C Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x56DAAFC Offset: 0x56DAAFC VA: 0x56DAAFC
	public void .ctor() { }
}
