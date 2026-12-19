// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class RotateTimeline : CurveTimeline, IBoneTimeline // TypeDefIndex: 41846
{

	// Fields
	public const int ENTRIES = 2;
	internal const int PREV_TIME = -2;
	internal const int PREV_ROTATION = -1;
	internal const int ROTATION = 1;
	internal int boneIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int BoneIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x14073D8 Offset: 0x14073D8 VA: 0x14073D8
	public void .ctor(int frameCount) { }

	// RVA: 0x140744C Offset: 0x140744C VA: 0x140744C Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x1407454 Offset: 0x1407454 VA: 0x1407454
	public void set_BoneIndex(int value) { }

	// RVA: 0x14074B4 Offset: 0x14074B4 VA: 0x14074B4 Slot: 8
	public int get_BoneIndex() { }

	// RVA: 0x14074BC Offset: 0x14074BC VA: 0x14074BC
	public float[] get_Frames() { }

	// RVA: 0x14074C4 Offset: 0x14074C4 VA: 0x14074C4
	public void set_Frames(float[] value) { }

	// RVA: 0x14074CC Offset: 0x14074CC VA: 0x14074CC
	public void SetFrame(int frameIndex, float time, float degrees) { }

	// RVA: 0x1407518 Offset: 0x1407518 VA: 0x1407518 Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
