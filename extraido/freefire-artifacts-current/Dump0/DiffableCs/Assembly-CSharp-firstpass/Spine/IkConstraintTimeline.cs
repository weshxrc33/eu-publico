// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class IkConstraintTimeline : CurveTimeline // TypeDefIndex: 41856
{

	// Fields
	public const int ENTRIES = 6;
	private const int PREV_TIME = -6;
	private const int PREV_MIX = -5;
	private const int PREV_SOFTNESS = -4;
	private const int PREV_BEND_DIRECTION = -3;
	private const int PREV_COMPRESS = -2;
	private const int PREV_STRETCH = -1;
	private const int MIX = 1;
	private const int SOFTNESS = 2;
	private const int BEND_DIRECTION = 3;
	private const int COMPRESS = 4;
	private const int STRETCH = 5;
	internal int ikConstraintIndex; // 0x18
	internal float[] frames; // 0x20

	// Properties
	public override int PropertyId { get; }
	public int IkConstraintIndex { get; set; }
	public float[] Frames { get; set; }

	// Methods

	// RVA: 0x140AC84 Offset: 0x140AC84 VA: 0x140AC84
	public void .ctor(int frameCount) { }

	// RVA: 0x140ACFC Offset: 0x140ACFC VA: 0x140ACFC Slot: 7
	public override int get_PropertyId() { }

	// RVA: 0x140AD0C Offset: 0x140AD0C VA: 0x140AD0C
	public void set_IkConstraintIndex(int value) { }

	// RVA: 0x140AD6C Offset: 0x140AD6C VA: 0x140AD6C
	public int get_IkConstraintIndex() { }

	// RVA: 0x140AD74 Offset: 0x140AD74 VA: 0x140AD74
	public float[] get_Frames() { }

	// RVA: 0x140AD7C Offset: 0x140AD7C VA: 0x140AD7C
	public void set_Frames(float[] value) { }

	// RVA: 0x140AD84 Offset: 0x140AD84 VA: 0x140AD84
	public void SetFrame(int frameIndex, float time, float mix, float softness, int bendDirection, bool compress, bool stretch) { }

	// RVA: 0x140AE30 Offset: 0x140AE30 VA: 0x140AE30 Slot: 6
	public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { }
}
