// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class DirectorControlPlayable : PlayableBehaviour // TypeDefIndex: 43654
{

	// Fields
	public PlayableDirector director; // 0x10
	private bool m_SyncTime; // 0x18
	private double m_AssetDuration; // 0x20

	// Methods

	// RVA: 0x8CF5BA4 Offset: 0x8CF5BA4 VA: 0x8CF5BA4
	public static ScriptPlayable<DirectorControlPlayable> Create(PlayableGraph graph, PlayableDirector director) { }

	// RVA: 0x8CFC710 Offset: 0x8CFC710 VA: 0x8CFC710 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x8CFC818 Offset: 0x8CFC818 VA: 0x8CFC818 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8CFCD4C Offset: 0x8CFCD4C VA: 0x8CFCD4C Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8CFCE90 Offset: 0x8CFCE90 VA: 0x8CFCE90 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFCFCC Offset: 0x8CFCFCC VA: 0x8CFCFCC Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x8CFCB34 Offset: 0x8CFCB34 VA: 0x8CFCB34
	private void SyncSpeed(double speed) { }

	// RVA: 0x8CFCC70 Offset: 0x8CFCC70 VA: 0x8CFCC70
	private void SyncStart(PlayableGraph graph, double time) { }

	// RVA: 0x8CFD540 Offset: 0x8CFD540 VA: 0x8CFD540
	private void SyncStop(PlayableGraph graph, double time) { }

	// RVA: 0x8CFCA04 Offset: 0x8CFCA04 VA: 0x8CFCA04
	private bool DetectDiscontinuity(Playable playable, FrameData info) { }

	// RVA: 0x8CFD220 Offset: 0x8CFD220 VA: 0x8CFD220
	private bool DetectOutOfSync(Playable playable) { }

	// RVA: 0x8CFD384 Offset: 0x8CFD384 VA: 0x8CFD384
	private void UpdateTime(Playable playable) { }

	// RVA: 0x8CFD618 Offset: 0x8CFD618 VA: 0x8CFD618
	public void .ctor() { }
}
