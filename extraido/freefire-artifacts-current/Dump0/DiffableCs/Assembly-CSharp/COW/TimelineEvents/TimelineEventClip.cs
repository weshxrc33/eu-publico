// Dll : Assembly-CSharp.dll
// Namespace: COW.TimelineEvents
[Serializable]
public class TimelineEventClip : PlayableAsset, ITimelineClipAsset // TypeDefIndex: 32502
{

	// Fields
	public TimelineEventBehaviour template; // 0x18
	[CompilerGenerated]
	private GameObject <TrackTargetObject>k__BackingField; // 0x20
	public string DirectorName; // 0x28
	public bool EvaluateInvokeFunc; // 0x30

	// Properties
	public GameObject TrackTargetObject { get; set; }
	public ClipCaps clipCaps { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x56297BC Offset: 0x56297BC VA: 0x56297BC
	public GameObject get_TrackTargetObject() { }

	[CompilerGenerated]
	// RVA: 0x56297C4 Offset: 0x56297C4 VA: 0x56297C4
	public void set_TrackTargetObject(GameObject value) { }

	// RVA: 0x56297CC Offset: 0x56297CC VA: 0x56297CC Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x5629828 Offset: 0x5629828 VA: 0x5629828 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	// RVA: 0x5629BC8 Offset: 0x5629BC8 VA: 0x5629BC8
	public void .ctor() { }
}
