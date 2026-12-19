// Dll : Assembly-CSharp-firstpass.dll
// Namespace: XftWeapon
[DefaultMember("Item")]
public class Spline // TypeDefIndex: 41828
{

	// Fields
	private List<SplineControlPoint> mControlPoints; // 0x10
	private List<SplineControlPoint> mSegments; // 0x18
	public int Granularity; // 0x20

	// Properties
	public SplineControlPoint Item { get; }
	public List<SplineControlPoint> Segments { get; }
	public List<SplineControlPoint> ControlPoints { get; }

	// Methods

	// RVA: 0x1400860 Offset: 0x1400860 VA: 0x1400860
	public SplineControlPoint get_Item(int index) { }

	// RVA: 0x14008F4 Offset: 0x14008F4 VA: 0x14008F4
	public List<SplineControlPoint> get_Segments() { }

	// RVA: 0x14008FC Offset: 0x14008FC VA: 0x14008FC
	public List<SplineControlPoint> get_ControlPoints() { }

	// RVA: 0x1400904 Offset: 0x1400904 VA: 0x1400904
	public SplineControlPoint NextControlPoint(SplineControlPoint controlpoint) { }

	// RVA: 0x14009A0 Offset: 0x14009A0 VA: 0x14009A0
	public SplineControlPoint PreviousControlPoint(SplineControlPoint controlpoint) { }

	// RVA: 0x1400A38 Offset: 0x1400A38 VA: 0x1400A38
	public Vector3 NextPosition(SplineControlPoint controlpoint) { }

	// RVA: 0x1400AEC Offset: 0x1400AEC VA: 0x1400AEC
	public Vector3 PreviousPosition(SplineControlPoint controlpoint) { }

	// RVA: 0x1400B9C Offset: 0x1400B9C VA: 0x1400B9C
	public Vector3 PreviousNormal(SplineControlPoint controlpoint) { }

	// RVA: 0x1400C4C Offset: 0x1400C4C VA: 0x1400C4C
	public Vector3 NextNormal(SplineControlPoint controlpoint) { }

	// RVA: 0x1400D00 Offset: 0x1400D00 VA: 0x1400D00
	public SplineControlPoint LenToSegment(float t, out float localF) { }

	// RVA: 0x1400E6C Offset: 0x1400E6C VA: 0x1400E6C
	public static Vector3 CatmulRom(Vector3 T0, Vector3 P0, Vector3 P1, Vector3 T1, float f) { }

	// RVA: 0x1400FAC Offset: 0x1400FAC VA: 0x1400FAC
	public Vector3 InterpolateByLen(float tl) { }

	// RVA: 0x1400FE0 Offset: 0x1400FE0 VA: 0x1400FE0
	public Vector3 InterpolateNormalByLen(float tl) { }

	// RVA: 0x1401014 Offset: 0x1401014 VA: 0x1401014
	public SplineControlPoint AddControlPoint(Vector3 pos, Vector3 up) { }

	// RVA: 0x1401174 Offset: 0x1401174 VA: 0x1401174
	public void Clear() { }

	// RVA: 0x14011E8 Offset: 0x14011E8 VA: 0x14011E8
	private void RefreshDistance() { }

	// RVA: 0x14013B0 Offset: 0x14013B0 VA: 0x14013B0
	public void RefreshSpline() { }

	// RVA: 0x1401560 Offset: 0x1401560 VA: 0x1401560
	public void .ctor() { }
}
