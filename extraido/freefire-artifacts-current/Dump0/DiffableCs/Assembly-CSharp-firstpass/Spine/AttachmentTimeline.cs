// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class AttachmentTimeline : Timeline, ISlotTimeline // TypeDefIndex: 41852
{

	// Fields
	internal int slotIndex; // 0x10
	internal float[] frames; // 0x18
	internal string[] attachmentNames; // 0x20

	// Properties
	public int PropertyId { get; }
	public int FrameCount { get; }
	public int SlotIndex { get; set; }
	public float[] Frames { get; set; }
	public string[] AttachmentNames { get; set; }

	// Methods

	// RVA: 0x1409364 Offset: 0x1409364 VA: 0x1409364
	public void .ctor(int frameCount) { }

	// RVA: 0x1409410 Offset: 0x1409410 VA: 0x1409410 Slot: 5
	public int get_PropertyId() { }

	// RVA: 0x1409420 Offset: 0x1409420 VA: 0x1409420
	public int get_FrameCount() { }

	// RVA: 0x140943C Offset: 0x140943C VA: 0x140943C
	public void set_SlotIndex(int value) { }

	// RVA: 0x140949C Offset: 0x140949C VA: 0x140949C Slot: 6
	public int get_SlotIndex() { }

	// RVA: 0x14094A4 Offset: 0x14094A4 VA: 0x14094A4
	public float[] get_Frames() { }

	// RVA: 0x14094AC Offset: 0x14094AC VA: 0x14094AC
	public void set_Frames(float[] value) { }

	// RVA: 0x14094B4 Offset: 0x14094B4 VA: 0x14094B4
	public string[] get_AttachmentNames() { }

	// RVA: 0x14094BC Offset: 0x14094BC VA: 0x14094BC
	public void set_AttachmentNames(string[] value) { }

	// RVA: 0x14094C4 Offset: 0x14094C4 VA: 0x14094C4
	public void SetFrame(int frameIndex, float time, string attachmentName) { }

	// RVA: 0x140951C Offset: 0x140951C VA: 0x140951C Slot: 4
	public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }

	// RVA: 0x1409684 Offset: 0x1409684 VA: 0x1409684
	private void SetAttachment(Skeleton skeleton, Slot slot, string attachmentName) { }
}
