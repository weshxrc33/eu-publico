// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[Serializable]
public class TimelineEmoteAudioPlayClip : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 32698
{

	// Fields
	public string soundID; // 0x18
	[Tooltip("When timeline loops, emote clip time follows playhead (same pattern as standard Timeline audio clip)")]
	public bool seekOnLoop; // 0x20
	private TimelineEmoteAudioPlayBehaviour m_Behaviour; // 0x28

	// Properties
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x56DBAA0 Offset: 0x56DBAA0 VA: 0x56DBAA0 Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x56DBAFC Offset: 0x56DBAFC VA: 0x56DBAFC
	private void OnDestroy() { }

	// RVA: 0x56DBB6C Offset: 0x56DBB6C VA: 0x56DBB6C Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x56DBCEC Offset: 0x56DBCEC VA: 0x56DBCEC
	public void .ctor() { }
}
