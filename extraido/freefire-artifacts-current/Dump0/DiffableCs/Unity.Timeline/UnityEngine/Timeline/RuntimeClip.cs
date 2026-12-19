// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class RuntimeClip : RuntimeClipBase // TypeDefIndex: 43632
{

	// Fields
	private TimelineClip m_Clip; // 0x18
	private Playable m_Playable; // 0x20
	private Playable m_ParentMixer; // 0x30

	// Properties
	public override double start { get; }
	public override double duration { get; }
	public TimelineClip clip { get; }
	public Playable mixer { get; }
	public Playable playable { get; }
	public override bool enable { set; }

	// Methods

	// RVA: 0x8CF8BA8 Offset: 0x8CF8BA8 VA: 0x8CF8BA8 Slot: 11
	public override double get_start() { }

	// RVA: 0x8CF8BD4 Offset: 0x8CF8BD4 VA: 0x8CF8BD4 Slot: 12
	public override double get_duration() { }

	// RVA: 0x8CDE9B8 Offset: 0x8CDE9B8 VA: 0x8CDE9B8
	public void .ctor(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	// RVA: 0x8CF8BF4 Offset: 0x8CF8BF4 VA: 0x8CF8BF4
	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer) { }

	// RVA: 0x8CF8C88 Offset: 0x8CF8C88 VA: 0x8CF8C88
	public TimelineClip get_clip() { }

	// RVA: 0x8CF8C90 Offset: 0x8CF8C90 VA: 0x8CF8C90
	public Playable get_mixer() { }

	// RVA: 0x8CF8C9C Offset: 0x8CF8C9C VA: 0x8CF8C9C
	public Playable get_playable() { }

	// RVA: 0x8CF8CA8 Offset: 0x8CF8CA8 VA: 0x8CF8CA8 Slot: 8
	public override void set_enable(bool value) { }

	// RVA: 0x8CF8E20 Offset: 0x8CF8E20 VA: 0x8CF8E20
	public void SetTime(double time) { }

	// RVA: 0x8CF8E84 Offset: 0x8CF8E84 VA: 0x8CF8E84
	public void SetDuration(double duration) { }

	// RVA: 0x8CF8EE8 Offset: 0x8CF8EE8 VA: 0x8CF8EE8 Slot: 9
	public override void EvaluateAt(double localTime, FrameData frameData) { }

	// RVA: 0x8CF9224 Offset: 0x8CF9224 VA: 0x8CF9224 Slot: 10
	public override void DisableAt(double localTime, double rootDuration, FrameData frameData) { }
}
