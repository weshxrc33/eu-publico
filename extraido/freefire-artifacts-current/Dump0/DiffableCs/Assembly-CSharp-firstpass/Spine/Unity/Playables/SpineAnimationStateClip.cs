// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity.Playables
[Serializable]
public class SpineAnimationStateClip : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 42030
{

	// Fields
	public SpineAnimationStateBehaviour template; // 0x18

	// Properties
	public ClipCaps clipCaps { get; }
	public override double duration { get; }

	// Methods

	// RVA: 0x145DD10 Offset: 0x145DD10 VA: 0x145DD10 Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x145DD30 Offset: 0x145DD30 VA: 0x145DD30 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	// RVA: 0x145DE20 Offset: 0x145DE20 VA: 0x145DE20 Slot: 7
	public override double get_duration() { }

	// RVA: 0x145DF14 Offset: 0x145DF14 VA: 0x145DF14
	public void .ctor() { }
}
