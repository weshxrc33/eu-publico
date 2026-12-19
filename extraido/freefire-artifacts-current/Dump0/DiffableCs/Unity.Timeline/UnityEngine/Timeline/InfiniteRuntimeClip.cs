// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class InfiniteRuntimeClip : RuntimeElement // TypeDefIndex: 43627
{

	// Fields
	private Playable m_Playable; // 0x18
	private static readonly long kIntervalEnd; // 0x0

	// Properties
	public override long intervalStart { get; }
	public override long intervalEnd { get; }
	public override bool enable { set; }

	// Methods

	// RVA: 0x8CE0D44 Offset: 0x8CE0D44 VA: 0x8CE0D44
	public void .ctor(Playable playable) { }

	// RVA: 0x8CF890C Offset: 0x8CF890C VA: 0x8CF890C Slot: 6
	public override long get_intervalStart() { }

	// RVA: 0x8CF8914 Offset: 0x8CF8914 VA: 0x8CF8914 Slot: 7
	public override long get_intervalEnd() { }

	// RVA: 0x8CF8990 Offset: 0x8CF8990 VA: 0x8CF8990 Slot: 8
	public override void set_enable(bool value) { }

	// RVA: 0x8CF8A14 Offset: 0x8CF8A14 VA: 0x8CF8A14 Slot: 9
	public override void EvaluateAt(double localTime, FrameData frameData) { }

	// RVA: 0x8CF8A78 Offset: 0x8CF8A78 VA: 0x8CF8A78 Slot: 10
	public override void DisableAt(double localTime, double rootDuration, FrameData frameData) { }

	// RVA: 0x8CF8AF8 Offset: 0x8CF8AF8 VA: 0x8CF8AF8
	private static void .cctor() { }
}
