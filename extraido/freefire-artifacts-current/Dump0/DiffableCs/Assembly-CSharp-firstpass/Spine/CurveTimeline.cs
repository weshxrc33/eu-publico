// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public abstract class CurveTimeline : Timeline // TypeDefIndex: 41845
{

	// Fields
	protected const float LINEAR = 0;
	protected const float STEPPED = 1;
	protected const float BEZIER = 2;
	protected const int BEZIER_SIZE = 19;
	internal float[] curves; // 0x10

	// Properties
	public int FrameCount { get; }
	public abstract int PropertyId { get; }

	// Methods

	// RVA: 0x1406F28 Offset: 0x1406F28 VA: 0x1406F28
	public int get_FrameCount() { }

	// RVA: 0x1406F60 Offset: 0x1406F60 VA: 0x1406F60
	public void .ctor(int frameCount) { }

	//  Slot: 6
	public abstract void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction);

	//  Slot: 7
	public abstract int get_PropertyId();

	// RVA: 0x140702C Offset: 0x140702C VA: 0x140702C
	public void SetStepped(int frameIndex) { }

	// RVA: 0x140706C Offset: 0x140706C VA: 0x140706C
	public float GetCurveType(int frameIndex) { }

	// RVA: 0x14070C8 Offset: 0x14070C8 VA: 0x14070C8
	public void SetCurve(int frameIndex, float cx1, float cy1, float cx2, float cy2) { }

	// RVA: 0x14071E8 Offset: 0x14071E8 VA: 0x14071E8
	public float GetCurvePercent(int frameIndex, float percent) { }
}
