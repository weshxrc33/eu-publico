// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class DrawOrderTimeline : Timeline // TypeDefIndex: 41855
{

	// Fields
	internal float[] frames; // 0x10
	private int[][] drawOrders; // 0x18

	// Properties
	public int PropertyId { get; }
	public int FrameCount { get; }
	public float[] Frames { get; set; }
	public int[][] DrawOrders { get; set; }

	// Methods

	// RVA: 0x140A93C Offset: 0x140A93C VA: 0x140A93C
	public void .ctor(int frameCount) { }

	// RVA: 0x140A9E8 Offset: 0x140A9E8 VA: 0x140A9E8 Slot: 5
	public int get_PropertyId() { }

	// RVA: 0x140A9F0 Offset: 0x140A9F0 VA: 0x140A9F0
	public int get_FrameCount() { }

	// RVA: 0x140AA0C Offset: 0x140AA0C VA: 0x140AA0C
	public float[] get_Frames() { }

	// RVA: 0x140AA14 Offset: 0x140AA14 VA: 0x140AA14
	public void set_Frames(float[] value) { }

	// RVA: 0x140AA1C Offset: 0x140AA1C VA: 0x140AA1C
	public int[][] get_DrawOrders() { }

	// RVA: 0x140AA24 Offset: 0x140AA24 VA: 0x140AA24
	public void set_DrawOrders(int[][] value) { }

	// RVA: 0x140AA2C Offset: 0x140AA2C VA: 0x140AA2C
	public void SetFrame(int frameIndex, float time, int[] drawOrder) { }

	// RVA: 0x140AA84 Offset: 0x140AA84 VA: 0x140AA84 Slot: 4
	public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
