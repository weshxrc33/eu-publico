// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class ScheduleRuntimeClip : RuntimeClipBase // TypeDefIndex: 43635
{

	// Fields
	private TimelineClip m_Clip; // 0x18
	private Playable m_Playable; // 0x20
	private Playable m_ParentMixer; // 0x30
	private double m_StartDelay; // 0x40
	private double m_FinishTail; // 0x48
	private bool m_Started; // 0x50

	// Properties
	public override double start { get; }
	public override double duration { get; }
	public TimelineClip clip { get; }
	public Playable mixer { get; }
	public Playable playable { get; }
	public override bool enable { set; }

	// Methods

	// RVA: 0x8CF958C Offset: 0x8CF958C VA: 0x8CF958C Slot: 11
	public override double get_start() { }

	// RVA: 0x8CF9608 Offset: 0x8CF9608 VA: 0x8CF9608 Slot: 12
	public override double get_duration() { }

	// RVA: 0x8CF9674 Offset: 0x8CF9674 VA: 0x8CF9674
	public void SetTime(double time) { }

	// RVA: 0x8CF96D8 Offset: 0x8CF96D8 VA: 0x8CF96D8
	public TimelineClip get_clip() { }

	// RVA: 0x8CF96E0 Offset: 0x8CF96E0 VA: 0x8CF96E0
	public Playable get_mixer() { }

	// RVA: 0x8CF96EC Offset: 0x8CF96EC VA: 0x8CF96EC
	public Playable get_playable() { }

	// RVA: 0x8CF2D3C Offset: 0x8CF2D3C VA: 0x8CF2D3C
	public void .ctor(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay = 0.2, double finishTail = 0.1) { }

	// RVA: 0x8CF96F8 Offset: 0x8CF96F8 VA: 0x8CF96F8
	private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer, double startDelay, double finishTail) { }

	// RVA: 0x8CF97A0 Offset: 0x8CF97A0 VA: 0x8CF97A0 Slot: 8
	public override void set_enable(bool value) { }

	// RVA: 0x8CF98A8 Offset: 0x8CF98A8 VA: 0x8CF98A8 Slot: 9
	public override void EvaluateAt(double localTime, FrameData frameData) { }

	// RVA: 0x8CF9B74 Offset: 0x8CF9B74 VA: 0x8CF9B74 Slot: 10
	public override void DisableAt(double localTime, double rootDuration, FrameData frameData) { }
}
