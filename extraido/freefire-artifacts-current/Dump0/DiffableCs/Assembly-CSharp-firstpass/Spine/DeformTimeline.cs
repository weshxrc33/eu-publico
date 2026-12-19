// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class DeformTimeline : CurveTimeline, ISlotTimeline // TypeDefIndex: 41853
{

	// Fields
	internal int slotIndex; // 0x18
	internal VertexAttachment attachment; // 0x20
	internal float[] frames; // 0x28
	internal float[][] frameVertices; // 0x30

	// Properties
	public override int PropertyId { get; }
	public int SlotIndex { get; set; }
	public VertexAttachment Attachment { get; set; }
	public float[] Frames { get; set; }
	public float[][] Vertices { get; set; }

	// Methods

	// RVA: 0x14096DC Offset: 0x14096DC VA: 0x14096DC
	public void .ctor(int frameCount) { }

	// RVA: 0x1409788 Offset: 0x1409788 VA: 0x1409788 Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x14097B4 Offset: 0x14097B4 VA: 0x14097B4
	public void set_SlotIndex(int value) { }

	// RVA: 0x1409814 Offset: 0x1409814 VA: 0x1409814 Slot: 8
	public int get_SlotIndex() { }

	// RVA: 0x140981C Offset: 0x140981C VA: 0x140981C
	public VertexAttachment get_Attachment() { }

	// RVA: 0x1409824 Offset: 0x1409824 VA: 0x1409824
	public void set_Attachment(VertexAttachment value) { }

	// RVA: 0x140982C Offset: 0x140982C VA: 0x140982C
	public float[] get_Frames() { }

	// RVA: 0x1409834 Offset: 0x1409834 VA: 0x1409834
	public void set_Frames(float[] value) { }

	// RVA: 0x140983C Offset: 0x140983C VA: 0x140983C
	public float[][] get_Vertices() { }

	// RVA: 0x1409844 Offset: 0x1409844 VA: 0x1409844
	public void set_Vertices(float[][] value) { }

	// RVA: 0x140984C Offset: 0x140984C VA: 0x140984C
	public void SetFrame(int frameIndex, float time, float[] vertices) { }

	// RVA: 0x14098A4 Offset: 0x14098A4 VA: 0x14098A4 Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
