// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[Serializable]
public class TimelineAudioPlayClip : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 32693
{

	// Fields
	public string soundID; // 0x18
	public string audioSourceID; // 0x20
	public int audioMixerGroup; // 0x28
	[Tooltip("Play 2D in front end and 3D in game")]
	public bool isAuto3D; // 0x2C
	[Tooltip("When timeline loops, audio will sync with play position")]
	public bool seekOnLoop; // 0x2D

	// Properties
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x56DA2CC Offset: 0x56DA2CC VA: 0x56DA2CC Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x56DA328 Offset: 0x56DA328 VA: 0x56DA328 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x56DA4A8 Offset: 0x56DA4A8 VA: 0x56DA4A8
	public void .ctor() { }
}
