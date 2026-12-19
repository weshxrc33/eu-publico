// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class AnimationOutputWeightProcessor : ITimelineEvaluateCallback // TypeDefIndex: 43580
{

	// Fields
	private AnimationPlayableOutput m_Output; // 0x10
	private AnimationMotionXToDeltaPlayable m_MotionXPlayable; // 0x20
	private readonly List<AnimationOutputWeightProcessor.WeightInfo> m_Mixers; // 0x30

	// Methods

	// RVA: 0x8CDB278 Offset: 0x8CDB278 VA: 0x8CDB278
	public void .ctor(AnimationPlayableOutput output) { }

	// RVA: 0x8CDB350 Offset: 0x8CDB350 VA: 0x8CDB350
	private void FindMixers() { }

	// RVA: 0x8CDB438 Offset: 0x8CDB438 VA: 0x8CDB438
	private void FindMixers(Playable parent, int port, Playable node) { }

	// RVA: 0x8CDB750 Offset: 0x8CDB750 VA: 0x8CDB750 Slot: 4
	public void Evaluate() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
private struct WeightInfo // TypeDefIndex: 43579
{

	// Fields
	public Playable mixer; // 0x0
	public Playable parentMixer; // 0x10
	public int port; // 0x20
}
