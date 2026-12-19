// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class PathConstraintMixTimeline : CurveTimeline // TypeDefIndex: 41860
{

	// Fields
	public const int ENTRIES = 3;
	private const int PREV_TIME = -3;
	private const int PREV_ROTATE = -2;
	private const int PREV_TRANSLATE = -1;
	private const int ROTATE = 1;
	private const int TRANSLATE = 2;
	internal int pathConstraintIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int PathConstraintIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x140BDA8 Offset: 0x140BDA8 VA: 0x140BDA8
	public void .ctor(int frameCount) { }

	// RVA: 0x140BE1C Offset: 0x140BE1C VA: 0x140BE1C Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x140BE2C Offset: 0x140BE2C VA: 0x140BE2C
	public void set_PathConstraintIndex(int value) { }

	// RVA: 0x140BE8C Offset: 0x140BE8C VA: 0x140BE8C
	public int get_PathConstraintIndex() { }

	// RVA: 0x140BE94 Offset: 0x140BE94 VA: 0x140BE94
	public float[] get_Frames() { }

	// RVA: 0x140BE9C Offset: 0x140BE9C VA: 0x140BE9C
	public void set_Frames(float[] value) { }

	// RVA: 0x140BEA4 Offset: 0x140BEA4 VA: 0x140BEA4
	public void SetFrame(int frameIndex, float time, float rotateMix, float translateMix) { }

	// RVA: 0x140BEFC Offset: 0x140BEFC VA: 0x140BEFC Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
