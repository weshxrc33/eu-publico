// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class PathConstraintPositionTimeline : CurveTimeline // TypeDefIndex: 41858
{

	// Fields
	public const int ENTRIES = 2;
	protected const int PREV_TIME = -2;
	protected const int PREV_VALUE = -1;
	protected const int VALUE = 1;
	internal int pathConstraintIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int PathConstraintIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x140B794 Offset: 0x140B794 VA: 0x140B794
	public void .ctor(int frameCount) { }

	// RVA: 0x140B808 Offset: 0x140B808 VA: 0x140B808 Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x140B818 Offset: 0x140B818 VA: 0x140B818
	public void set_PathConstraintIndex(int value) { }

	// RVA: 0x140B878 Offset: 0x140B878 VA: 0x140B878
	public int get_PathConstraintIndex() { }

	// RVA: 0x140B880 Offset: 0x140B880 VA: 0x140B880
	public float[] get_Frames() { }

	// RVA: 0x140B888 Offset: 0x140B888 VA: 0x140B888
	public void set_Frames(float[] value) { }

	// RVA: 0x140B890 Offset: 0x140B890 VA: 0x140B890
	public void SetFrame(int frameIndex, float time, float position) { }

	// RVA: 0x140B8DC Offset: 0x140B8DC VA: 0x140B8DC Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
