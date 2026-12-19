// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class TimelinePlayable : PlayableBehaviour // TypeDefIndex: 43679
{

	// Fields
	private IntervalTree<RuntimeElement> m_IntervalTree; // 0x10
	private List<RuntimeElement> m_ActiveClips; // 0x18
	private List<RuntimeElement> m_CurrentListOfActiveClips; // 0x20
	private int m_ActiveBit; // 0x28
	private List<ITimelineEvaluateCallback> m_EvaluateCallbacks; // 0x30
	private Dictionary<TrackAsset, Playable> m_PlayableCache; // 0x38
	internal static bool muteAudioScrubbing; // 0x0

	// Methods

	// RVA: 0x8D000F8 Offset: 0x8D000F8 VA: 0x8D000F8
	public static ScriptPlayable<TimelinePlayable> Create(PlayableGraph graph, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	// RVA: 0x8D00310 Offset: 0x8D00310 VA: 0x8D00310
	public void Compile(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	// RVA: 0x8D005B8 Offset: 0x8D005B8 VA: 0x8D005B8
	private void CompileTrackList(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool createOutputs) { }

	// RVA: 0x8D00DB8 Offset: 0x8D00DB8 VA: 0x8D00DB8
	private void CreateTrackOutput(PlayableGraph graph, TrackAsset track, GameObject go, Playable playable, int port) { }

	// RVA: 0x8D01474 Offset: 0x8D01474 VA: 0x8D01474
	private void EvaluateWeightsForAnimationPlayableOutput(TrackAsset track, AnimationPlayableOutput animOutput) { }

	// RVA: 0x8D01580 Offset: 0x8D01580 VA: 0x8D01580
	private void EvaluateAnimationPreviewUpdateCallback(TrackAsset track, AnimationPlayableOutput animOutput) { }

	// RVA: 0x8D00950 Offset: 0x8D00950 VA: 0x8D00950
	private Playable CreateTrackPlayable(PlayableGraph graph, Playable timelinePlayable, TrackAsset track, GameObject go, bool createOutputs) { }

	// RVA: 0x8D01708 Offset: 0x8D01708 VA: 0x8D01708 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8D01738 Offset: 0x8D01738 VA: 0x8D01738
	private void Evaluate(Playable playable, FrameData frameData) { }

	// RVA: 0x8D0168C Offset: 0x8D0168C VA: 0x8D0168C
	private void CacheTrack(TrackAsset track, Playable playable, int port, Playable parent) { }

	// RVA: 0x8D01DAC Offset: 0x8D01DAC VA: 0x8D01DAC
	private static void ForAOTCompilationOnly() { }

	// RVA: 0x8D01E14 Offset: 0x8D01E14 VA: 0x8D01E14
	public void .ctor() { }

	// RVA: 0x8D01F9C Offset: 0x8D01F9C VA: 0x8D01F9C
	private static void .cctor() { }
}
