// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class EventTimeline : Timeline // TypeDefIndex: 41854
{

	// Fields
	internal float[] frames; // 0x10
	private Event[] events; // 0x18

	// Properties
	public int PropertyId { get; }
	public int FrameCount { get; }
	public float[] Frames { get; set; }
	public Event[] Events { get; set; }

	// Methods

	// RVA: 0x140A56C Offset: 0x140A56C VA: 0x140A56C
	public void .ctor(int frameCount) { }

	// RVA: 0x140A618 Offset: 0x140A618 VA: 0x140A618 Slot: 5
	public int get_PropertyId() { }

	// RVA: 0x140A620 Offset: 0x140A620 VA: 0x140A620
	public int get_FrameCount() { }

	// RVA: 0x140A63C Offset: 0x140A63C VA: 0x140A63C
	public float[] get_Frames() { }

	// RVA: 0x140A644 Offset: 0x140A644 VA: 0x140A644
	public void set_Frames(float[] value) { }

	// RVA: 0x140A64C Offset: 0x140A64C VA: 0x140A64C
	public Event[] get_Events() { }

	// RVA: 0x140A654 Offset: 0x140A654 VA: 0x140A654
	public void set_Events(Event[] value) { }

	// RVA: 0x140A65C Offset: 0x140A65C VA: 0x140A65C
	public void SetFrame(int frameIndex, Event e) { }

	// RVA: 0x140A6F4 Offset: 0x140A6F4 VA: 0x140A6F4 Slot: 4
	public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
