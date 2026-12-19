// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class BezierSegment // TypeDefIndex: 38223
{

	// Fields
	protected Vector2 p0; // 0x10
	protected Vector2 c1; // 0x18
	protected Vector2 c2; // 0x20
	protected Vector2 p3; // 0x28
	protected int sampleCount; // 0x30

	// Properties
	public Vector2 StartPoint { get; }
	public Vector2 EndPoint { get; }

	// Methods

	// RVA: 0x6EDEE94 Offset: 0x6EDEE94 VA: 0x6EDEE94
	public void .ctor() { }

	// RVA: 0x6EDE17C Offset: 0x6EDE17C VA: 0x6EDE17C
	public Vector2 get_StartPoint() { }

	// RVA: 0x6EDE1E0 Offset: 0x6EDE1E0 VA: 0x6EDE1E0
	public Vector2 get_EndPoint() { }

	// RVA: 0x6EDEC70 Offset: 0x6EDEC70 VA: 0x6EDEC70
	public void .ctor(Vector2 p0, Vector2 c1, Vector2 c2, Vector2 p3) { }

	// RVA: 0x6EDE244 Offset: 0x6EDE244 VA: 0x6EDE244
	public bool CheckInSegment(float time) { }

	// RVA: 0x6EDEE9C Offset: 0x6EDEE9C VA: 0x6EDEE9C Slot: 4
	public virtual void PreSample(float totalDistance, List<Vector2> vertices) { }

	[IDTag(1)]
	// RVA: 0x6EDF1A0 Offset: 0x6EDF1A0 VA: 0x6EDF1A0 Slot: 5
	public virtual float CalculateBezierPoint(float x) { }

	[IDTag(0)]
	// RVA: 0x6EDF074 Offset: 0x6EDF074 VA: 0x6EDF074
	private Vector2 CalculateBezierPoint(float t, Vector2 P0, Vector2 C1, Vector2 C2, Vector2 P3) { }
}
