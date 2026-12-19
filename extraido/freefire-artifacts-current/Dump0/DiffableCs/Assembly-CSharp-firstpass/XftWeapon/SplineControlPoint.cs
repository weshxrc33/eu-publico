// Dll : Assembly-CSharp-firstpass.dll
// Namespace: XftWeapon
public class SplineControlPoint // TypeDefIndex: 41829
{

	// Fields
	public Vector3 Position; // 0x10
	public Vector3 Normal; // 0x1C
	public int ControlPointIndex; // 0x28
	public int SegmentIndex; // 0x2C
	public float Dist; // 0x30
	protected Spline mSpline; // 0x38

	// Properties
	public SplineControlPoint NextControlPoint { get; }
	public SplineControlPoint PreviousControlPoint { get; }
	public Vector3 NextPosition { get; }
	public Vector3 PreviousPosition { get; }
	public Vector3 NextNormal { get; }
	public Vector3 PreviousNormal { get; }
	public bool IsValid { get; }

	// Methods

	// RVA: 0x1401618 Offset: 0x1401618 VA: 0x1401618
	public SplineControlPoint get_NextControlPoint() { }

	// RVA: 0x1401638 Offset: 0x1401638 VA: 0x1401638
	public SplineControlPoint get_PreviousControlPoint() { }

	// RVA: 0x1401658 Offset: 0x1401658 VA: 0x1401658
	public Vector3 get_NextPosition() { }

	// RVA: 0x1401678 Offset: 0x1401678 VA: 0x1401678
	public Vector3 get_PreviousPosition() { }

	// RVA: 0x1401698 Offset: 0x1401698 VA: 0x1401698
	public Vector3 get_NextNormal() { }

	// RVA: 0x14016B8 Offset: 0x14016B8 VA: 0x14016B8
	public Vector3 get_PreviousNormal() { }

	// RVA: 0x14016D8 Offset: 0x14016D8 VA: 0x14016D8
	public bool get_IsValid() { }

	// RVA: 0x1401708 Offset: 0x1401708 VA: 0x1401708
	private Vector3 GetNext2Position() { }

	// RVA: 0x140176C Offset: 0x140176C VA: 0x140176C
	private Vector3 GetNext2Normal() { }

	// RVA: 0x14017CC Offset: 0x14017CC VA: 0x14017CC
	public Vector3 Interpolate(float localF) { }

	// RVA: 0x14018DC Offset: 0x14018DC VA: 0x14018DC
	public Vector3 InterpolateNormal(float localF) { }

	// RVA: 0x14019E8 Offset: 0x14019E8 VA: 0x14019E8
	public void Init(Spline owner) { }

	// RVA: 0x1401A18 Offset: 0x1401A18 VA: 0x1401A18
	public void .ctor() { }
}
