// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class ColorTimeline : CurveTimeline, ISlotTimeline // TypeDefIndex: 41850
{

	// Fields
	public const int ENTRIES = 5;
	protected const int PREV_TIME = -5;
	protected const int PREV_R = -4;
	protected const int PREV_G = -3;
	protected const int PREV_B = -2;
	protected const int PREV_A = -1;
	protected const int R = 1;
	protected const int G = 2;
	protected const int B = 3;
	protected const int A = 4;
	internal int slotIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int SlotIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x1408740 Offset: 0x1408740 VA: 0x1408740
	public void .ctor(int frameCount) { }

	// RVA: 0x14087B4 Offset: 0x14087B4 VA: 0x14087B4 Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x14087C4 Offset: 0x14087C4 VA: 0x14087C4
	public void set_SlotIndex(int value) { }

	// RVA: 0x1408824 Offset: 0x1408824 VA: 0x1408824 Slot: 8
	public int get_SlotIndex() { }

	// RVA: 0x140882C Offset: 0x140882C VA: 0x140882C
	public float[] get_Frames() { }

	// RVA: 0x1408834 Offset: 0x1408834 VA: 0x1408834
	public void set_Frames(float[] value) { }

	// RVA: 0x140883C Offset: 0x140883C VA: 0x140883C
	public void SetFrame(int frameIndex, float time, float r, float g, float b, float a) { }

	// RVA: 0x14088B4 Offset: 0x14088B4 VA: 0x14088B4 Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
