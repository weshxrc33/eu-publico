// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class TranslateTimeline : CurveTimeline, IBoneTimeline // TypeDefIndex: 41847
{

	// Fields
	public const int ENTRIES = 3;
	protected const int PREV_TIME = -3;
	protected const int PREV_X = -2;
	protected const int PREV_Y = -1;
	protected const int X = 1;
	protected const int Y = 2;
	internal int boneIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int BoneIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x1407908 Offset: 0x1407908 VA: 0x1407908
	public void .ctor(int frameCount) { }

	// RVA: 0x140797C Offset: 0x140797C VA: 0x140797C Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x140798C Offset: 0x140798C VA: 0x140798C
	public void set_BoneIndex(int value) { }

	// RVA: 0x14079EC Offset: 0x14079EC VA: 0x14079EC Slot: 8
	public int get_BoneIndex() { }

	// RVA: 0x14079F4 Offset: 0x14079F4 VA: 0x14079F4
	public float[] get_Frames() { }

	// RVA: 0x14079FC Offset: 0x14079FC VA: 0x14079FC
	public void set_Frames(float[] value) { }

	// RVA: 0x1407A04 Offset: 0x1407A04 VA: 0x1407A04
	public void SetFrame(int frameIndex, float time, float x, float y) { }

	// RVA: 0x1407A5C Offset: 0x1407A5C VA: 0x1407A5C Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
