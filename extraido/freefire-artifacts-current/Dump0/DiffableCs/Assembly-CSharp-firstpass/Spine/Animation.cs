// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Animation // TypeDefIndex: 41838
{

	// Fields
	internal string name; // 0x10
	internal ExposedList<Timeline> timelines; // 0x18
	internal HashSet<int> timelineIds; // 0x20
	internal float duration; // 0x28

	// Properties
	public ExposedList<Timeline> Timelines { get; set; }
	public float Duration { get; set; }
	public string Name { get; }

	// Methods

	// RVA: 0x1406878 Offset: 0x1406878 VA: 0x1406878
	public void .ctor(string name, ExposedList<Timeline> timelines, float duration) { }

	// RVA: 0x1406B98 Offset: 0x1406B98 VA: 0x1406B98
	public ExposedList<Timeline> get_Timelines() { }

	// RVA: 0x1406BA0 Offset: 0x1406BA0 VA: 0x1406BA0
	public void set_Timelines(ExposedList<Timeline> value) { }

	// RVA: 0x1406BA8 Offset: 0x1406BA8 VA: 0x1406BA8
	public float get_Duration() { }

	// RVA: 0x1406BB0 Offset: 0x1406BB0 VA: 0x1406BB0
	public void set_Duration(float value) { }

	// RVA: 0x1406BB8 Offset: 0x1406BB8 VA: 0x1406BB8
	public string get_Name() { }

	// RVA: 0x1406BC0 Offset: 0x1406BC0 VA: 0x1406BC0
	public bool HasTimeline(int id) { }

	// RVA: 0x1406C24 Offset: 0x1406C24 VA: 0x1406C24
	public void Apply(Skeleton skeleton, float lastTime, float time, bool loop, ExposedList<Event> events, float alpha, MixBlend blend, MixDirection direction) { }

	// RVA: 0x1406E24 Offset: 0x1406E24 VA: 0x1406E24 Slot: 3
	public override string ToString() { }

	// RVA: 0x1406E2C Offset: 0x1406E2C VA: 0x1406E2C
	internal static int BinarySearch(float[] values, float target, int step) { }

	// RVA: 0x1406EAC Offset: 0x1406EAC VA: 0x1406EAC
	internal static int BinarySearch(float[] values, float target) { }
}
