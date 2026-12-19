// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class TwoColorTimeline : CurveTimeline, ISlotTimeline // TypeDefIndex: 41851
{

	// Fields
	public const int ENTRIES = 8;
	protected const int PREV_TIME = -8;
	protected const int PREV_R = -7;
	protected const int PREV_G = -6;
	protected const int PREV_B = -5;
	protected const int PREV_A = -4;
	protected const int PREV_R2 = -3;
	protected const int PREV_G2 = -2;
	protected const int PREV_B2 = -1;
	protected const int R = 1;
	protected const int G = 2;
	protected const int B = 3;
	protected const int A = 4;
	protected const int R2 = 5;
	protected const int G2 = 6;
	protected const int B2 = 7;
	internal int slotIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int SlotIndex { get; set; }
	public float[] Frames { get; }

	// Methods

	// RVA: 0x1408C74 Offset: 0x1408C74 VA: 0x1408C74
	public void .ctor(int frameCount) { }

	// RVA: 0x1408CE8 Offset: 0x1408CE8 VA: 0x1408CE8 Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x1408CF8 Offset: 0x1408CF8 VA: 0x1408CF8
	public void set_SlotIndex(int value) { }

	// RVA: 0x1408D58 Offset: 0x1408D58 VA: 0x1408D58 Slot: 8
	public int get_SlotIndex() { }

	// RVA: 0x1408D60 Offset: 0x1408D60 VA: 0x1408D60
	public float[] get_Frames() { }

	// RVA: 0x1408D68 Offset: 0x1408D68 VA: 0x1408D68
	public void SetFrame(int frameIndex, float time, float r, float g, float b, float a, float r2, float g2, float b2) { }

	// RVA: 0x1408E18 Offset: 0x1408E18 VA: 0x1408E18 Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
