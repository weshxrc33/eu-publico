// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class TransformConstraintTimeline : CurveTimeline // TypeDefIndex: 41857
{

	// Fields
	public const int ENTRIES = 5;
	private const int PREV_TIME = -5;
	private const int PREV_ROTATE = -4;
	private const int PREV_TRANSLATE = -3;
	private const int PREV_SCALE = -2;
	private const int PREV_SHEAR = -1;
	private const int ROTATE = 1;
	private const int TRANSLATE = 2;
	private const int SCALE = 3;
	private const int SHEAR = 4;
	internal int transformConstraintIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int TransformConstraintIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x140B2C0 Offset: 0x140B2C0 VA: 0x140B2C0
	public void .ctor(int frameCount) { }

	// RVA: 0x140B334 Offset: 0x140B334 VA: 0x140B334 Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x140B344 Offset: 0x140B344 VA: 0x140B344
	public void set_TransformConstraintIndex(int value) { }

	// RVA: 0x140B3A4 Offset: 0x140B3A4 VA: 0x140B3A4
	public int get_TransformConstraintIndex() { }

	// RVA: 0x140B3AC Offset: 0x140B3AC VA: 0x140B3AC
	public float[] get_Frames() { }

	// RVA: 0x140B3B4 Offset: 0x140B3B4 VA: 0x140B3B4
	public void set_Frames(float[] value) { }

	// RVA: 0x140B3BC Offset: 0x140B3BC VA: 0x140B3BC
	public void SetFrame(int frameIndex, float time, float rotateMix, float translateMix, float scaleMix, float shearMix) { }

	// RVA: 0x140B434 Offset: 0x140B434 VA: 0x140B434 Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
