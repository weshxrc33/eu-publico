// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal sealed class UITurntableRingMotion // TypeDefIndex: 39422
{

	// Fields
	private readonly List<float> m_Positions; // 0x10
	private readonly List<float> m_Distances; // 0x18
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x20
	[CompilerGenerated]
	private float <BlankSlotCount>k__BackingField; // 0x24
	[CompilerGenerated]
	private float <CenterPosition>k__BackingField; // 0x28

	// Properties
	public int Count { get; set; }
	public float BlankSlotCount { get; set; }
	public float CenterPosition { get; set; }
	public float Period { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x730477C Offset: 0x730477C VA: 0x730477C
	public int get_Count() { }

	[CompilerGenerated]
	// RVA: 0x7304784 Offset: 0x7304784 VA: 0x7304784
	private void set_Count(int value) { }

	[CompilerGenerated]
	// RVA: 0x730478C Offset: 0x730478C VA: 0x730478C
	public float get_BlankSlotCount() { }

	[CompilerGenerated]
	// RVA: 0x7304794 Offset: 0x7304794 VA: 0x7304794
	private void set_BlankSlotCount(float value) { }

	[CompilerGenerated]
	// RVA: 0x730479C Offset: 0x730479C VA: 0x730479C
	public float get_CenterPosition() { }

	[CompilerGenerated]
	// RVA: 0x73047A4 Offset: 0x73047A4 VA: 0x73047A4
	public void set_CenterPosition(float value) { }

	// RVA: 0x73047AC Offset: 0x73047AC VA: 0x73047AC
	public float get_Period() { }

	// RVA: 0x73047D0 Offset: 0x73047D0 VA: 0x73047D0
	public float Rebuild(int count, float blankSlotCount, float strength, float range, float position) { }

	// RVA: 0x7304BE8 Offset: 0x7304BE8 VA: 0x7304BE8
	private void AddTail(float start, float length, float strength, bool entering) { }

	// RVA: 0x7304A58 Offset: 0x7304A58 VA: 0x7304A58
	private void AddKnot(float position, float distance) { }

	// RVA: 0x7304D90 Offset: 0x7304D90 VA: 0x7304D90
	public float ToWeighted(float position) { }

	// RVA: 0x7304F7C Offset: 0x7304F7C VA: 0x7304F7C
	public float FromWeighted(float distance) { }

	// RVA: 0x7304DA4 Offset: 0x7304DA4 VA: 0x7304DA4
	private static float Map(float value, List<float> source, List<float> target) { }

	// RVA: 0x7304FAC Offset: 0x7304FAC VA: 0x7304FAC
	public int NearestOrdinal(float position) { }

	// RVA: 0x73051A0 Offset: 0x73051A0 VA: 0x73051A0
	public int SnapOrdinal(float position, int direction, float commitRatio) { }

	// RVA: 0x7305378 Offset: 0x7305378 VA: 0x7305378
	public float DetentGain(float position, float strength, float width) { }

	// RVA: 0x73054EC Offset: 0x73054EC VA: 0x73054EC
	public int IndexOf(int ordinal) { }

	// RVA: 0x7305318 Offset: 0x7305318 VA: 0x7305318
	public float PositionOf(int ordinal) { }

	// RVA: 0x7305518 Offset: 0x7305518 VA: 0x7305518
	public float ShortestTarget(float position, int index, float anchor) { }

	// RVA: 0x7305600 Offset: 0x7305600 VA: 0x7305600
	public void .ctor() { }
}
