// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class TimeControlPlayable : PlayableBehaviour // TypeDefIndex: 43659
{

	// Fields
	private ITimeControl m_timeControl; // 0x10
	private bool m_started; // 0x18

	// Methods

	// RVA: 0x8CFE898 Offset: 0x8CFE898 VA: 0x8CFE898
	public static ScriptPlayable<TimeControlPlayable> Create(PlayableGraph graph, ITimeControl timeControl) { }

	// RVA: 0x8CFE9B0 Offset: 0x8CFE9B0 VA: 0x8CFE9B0
	public void Initialize(ITimeControl timeControl) { }

	// RVA: 0x8CFE9B8 Offset: 0x8CFE9B8 VA: 0x8CFE9B8 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8CFEABC Offset: 0x8CFEABC VA: 0x8CFEABC Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8CFEB88 Offset: 0x8CFEB88 VA: 0x8CFEB88 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFEC54 Offset: 0x8CFEC54 VA: 0x8CFEC54
	public void .ctor() { }
}
