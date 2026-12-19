// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
[HelpURL("")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Polygonal")]
public class RotationLimitPolygonal : RotationLimit // TypeDefIndex: 42084
{

	// Fields
	[Range(0, 180)]
	public float twistLimit; // 0x40
	[Range(0, 3)]
	public int smoothIterations; // 0x44
	[HideInInspector]
	public RotationLimitPolygonal.LimitPoint[] points; // 0x48
	[HideInInspector]
	public Vector3[] P; // 0x50
	[HideInInspector]
	public RotationLimitPolygonal.ReachCone[] reachCones; // 0x58

	// Methods

	// RVA: 0x146E4B8 Offset: 0x146E4B8 VA: 0x146E4B8
	public void SetLimitPoints(RotationLimitPolygonal.LimitPoint[] points) { }

	// RVA: 0x146EB78 Offset: 0x146EB78 VA: 0x146EB78 Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x146EC08 Offset: 0x146EC08 VA: 0x146EC08
	private void Start() { }

	// RVA: 0x146F1C0 Offset: 0x146F1C0 VA: 0x146F1C0
	public void ResetToDefault() { }

	// RVA: 0x146E560 Offset: 0x146E560 VA: 0x146E560
	public void BuildReachCones() { }

	// RVA: 0x146F7AC Offset: 0x146F7AC VA: 0x146F7AC
	private Vector3[] SmoothPoints() { }

	// RVA: 0x14701B0 Offset: 0x14701B0 VA: 0x14701B0
	private float GetScalar(int k) { }

	// RVA: 0x14701EC Offset: 0x14701EC VA: 0x14701EC
	private Vector3 PointToTangentPlane(Vector3 p, float r) { }

	// RVA: 0x147024C Offset: 0x147024C VA: 0x147024C
	private Vector3 TangentPointToSphere(Vector3 q, float r) { }

	// RVA: 0x146EF0C Offset: 0x146EF0C VA: 0x146EF0C
	private Quaternion LimitSwing(Quaternion rotation) { }

	// RVA: 0x14702B8 Offset: 0x14702B8 VA: 0x14702B8
	private int GetReachCone(Vector3 L) { }

	// RVA: 0x1470384 Offset: 0x1470384 VA: 0x1470384
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class ReachCone // TypeDefIndex: 42082
{

	// Fields
	public Vector3[] tetrahedron; // 0x10
	public float volume; // 0x18
	public Vector3 S; // 0x1C
	public Vector3 B; // 0x28

	// Properties
	public Vector3 o { get; }
	public Vector3 a { get; }
	public Vector3 b { get; }
	public Vector3 c { get; }
	public bool isValid { get; }

	// Methods

	// RVA: 0x147043C Offset: 0x147043C VA: 0x147043C
	public Vector3 get_o() { }

	// RVA: 0x147046C Offset: 0x147046C VA: 0x147046C
	public Vector3 get_a() { }

	// RVA: 0x14704A0 Offset: 0x14704A0 VA: 0x14704A0
	public Vector3 get_b() { }

	// RVA: 0x14704D4 Offset: 0x14704D4 VA: 0x14704D4
	public Vector3 get_c() { }

	// RVA: 0x146FD98 Offset: 0x146FD98 VA: 0x146FD98
	public void .ctor(Vector3 _o, Vector3 _a, Vector3 _b, Vector3 _c) { }

	// RVA: 0x146F728 Offset: 0x146F728 VA: 0x146F728
	public bool get_isValid() { }

	// RVA: 0x146FF10 Offset: 0x146FF10 VA: 0x146FF10
	public void Calculate() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class LimitPoint // TypeDefIndex: 42083
{

	// Fields
	public Vector3 point; // 0x10
	public float tangentWeight; // 0x1C

	// Methods

	// RVA: 0x146F738 Offset: 0x146F738 VA: 0x146F738
	public void .ctor() { }
}
