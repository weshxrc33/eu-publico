// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class MyCinemachinePath // TypeDefIndex: 32725
{

	// Fields
	private MyCinemachinePath.EPathType m_PathType; // 0x10
	public MyCinemachinePath.Waypoint[] m_Waypoints; // 0x18
	private int m_Resolution; // 0x20
	public bool m_Looped; // 0x24
	private Transform m_RootTrans; // 0x28
	private MyCinemachinePath.Waypoint[] m_ControlPoints1; // 0x30
	private MyCinemachinePath.Waypoint[] m_ControlPoints2; // 0x38
	private bool m_IsLoopedCache; // 0x40
	private float[] m_DistanceToPos; // 0x48
	private float[] m_PosToDistance; // 0x50
	private int m_CachedSampleSteps; // 0x58
	private float m_PathLength; // 0x5C
	private float m_cachedPosStepSize; // 0x60
	private float m_cachedDistanceStepSize; // 0x64
	private Matrix4x4 m_CachedLocalToWorldMatrix; // 0x68

	// Properties
	public MyCinemachinePath.EPathType PathType { get; set; }
	public int Resolution { get; set; }
	public float MinPos { get; }
	public float MaxPos { get; }
	public bool Looped { get; set; }
	public Transform RootTrans { get; set; }
	public int DistanceCacheSampleStepsPerSegment { get; }
	public float PathLength { get; }

	// Methods

	// RVA: 0x56E80E8 Offset: 0x56E80E8 VA: 0x56E80E8
	public MyCinemachinePath.EPathType get_PathType() { }

	// RVA: 0x56E8140 Offset: 0x56E8140 VA: 0x56E8140
	public void set_PathType(MyCinemachinePath.EPathType value) { }

	// RVA: 0x56E81A8 Offset: 0x56E81A8 VA: 0x56E81A8
	public int get_Resolution() { }

	// RVA: 0x56E8248 Offset: 0x56E8248 VA: 0x56E8248
	public void set_Resolution(int value) { }

	// RVA: 0x56E82B0 Offset: 0x56E82B0 VA: 0x56E82B0
	public float get_MinPos() { }

	// RVA: 0x56E8308 Offset: 0x56E8308 VA: 0x56E8308
	public float get_MaxPos() { }

	// RVA: 0x56E8394 Offset: 0x56E8394 VA: 0x56E8394
	public bool get_Looped() { }

	// RVA: 0x56E83EC Offset: 0x56E83EC VA: 0x56E83EC
	public void set_Looped(bool value) { }

	// RVA: 0x56E8454 Offset: 0x56E8454 VA: 0x56E8454
	public Transform get_RootTrans() { }

	// RVA: 0x56E84AC Offset: 0x56E84AC VA: 0x56E84AC
	public void set_RootTrans(Transform value) { }

	// RVA: 0x56E851C Offset: 0x56E851C VA: 0x56E851C
	private void UpdateControlPoints() { }

	// RVA: 0x56E8A98 Offset: 0x56E8A98 VA: 0x56E8A98
	public float StandardizePos(float pos) { }

	// RVA: 0x56E8DF8 Offset: 0x56E8DF8 VA: 0x56E8DF8
	public Vector3 EvaluatePosition(float pos) { }

	// RVA: 0x56E97D4 Offset: 0x56E97D4 VA: 0x56E97D4
	public Vector3 EvaluateTangent(float pos) { }

	// RVA: 0x56E9EBC Offset: 0x56E9EBC VA: 0x56E9EBC
	public Quaternion EvaluateOrientation(float pos) { }

	// RVA: 0x56E9364 Offset: 0x56E9364 VA: 0x56E9364
	private float GetBoundingIndices(float pos, out int indexA, out int indexB) { }

	// RVA: 0x56EA500 Offset: 0x56EA500 VA: 0x56EA500
	public float MaxUnit(MyCinemachinePath.PositionUnits units) { }

	// RVA: 0x56EA6F0 Offset: 0x56EA6F0 VA: 0x56EA6F0 Slot: 4
	public virtual float StandardizeUnit(float pos, MyCinemachinePath.PositionUnits units) { }

	// RVA: 0x56EA8D8 Offset: 0x56EA8D8 VA: 0x56EA8D8
	public Vector3 EvaluatePositionAtUnit(float pos, MyCinemachinePath.PositionUnits units) { }

	// RVA: 0x56EAC2C Offset: 0x56EAC2C VA: 0x56EAC2C
	public Quaternion EvaluateOrientationAtUnit(float pos, MyCinemachinePath.PositionUnits units) { }

	// RVA: 0x56EACB0 Offset: 0x56EACB0 VA: 0x56EACB0
	public int get_DistanceCacheSampleStepsPerSegment() { }

	// RVA: 0x56EAD08 Offset: 0x56EAD08 VA: 0x56EAD08 Slot: 5
	public virtual void InvalidateDistanceCache() { }

	// RVA: 0x56EAD9C Offset: 0x56EAD9C VA: 0x56EAD9C
	public bool DistanceCacheIsValid() { }

	// RVA: 0x56EAF54 Offset: 0x56EAF54 VA: 0x56EAF54
	private bool DistanceCacheTransformIsValid() { }

	// RVA: 0x56EA5F4 Offset: 0x56EA5F4 VA: 0x56EA5F4
	public float get_PathLength() { }

	// RVA: 0x56EA7E0 Offset: 0x56EA7E0 VA: 0x56EA7E0
	public float StandardizePathDistance(float distance) { }

	// RVA: 0x56EA95C Offset: 0x56EA95C VA: 0x56EA95C
	public float ToNativePathUnits(float pos, MyCinemachinePath.PositionUnits units) { }

	// RVA: 0x56EB844 Offset: 0x56EB844 VA: 0x56EB844
	public float FromPathNativeUnits(float pos, MyCinemachinePath.PositionUnits units) { }

	// RVA: 0x56EB284 Offset: 0x56EB284 VA: 0x56EB284
	private void ResamplePath(int stepsPerSegment) { }

	// RVA: 0x56EBA68 Offset: 0x56EBA68 VA: 0x56EBA68
	public Vector3[] ComputeTangentsFromSmoothControlPoints() { }

	// RVA: 0x56EBD4C Offset: 0x56EBD4C VA: 0x56EBD4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECoordinate // TypeDefIndex: 32721
{

	// Fields
	public int value__; // 0x0
	public const MyCinemachinePath.ECoordinate Local = 0;
	public const MyCinemachinePath.ECoordinate World = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPathType // TypeDefIndex: 32722
{

	// Fields
	public int value__; // 0x0
	public const MyCinemachinePath.EPathType Linear = 0;
	public const MyCinemachinePath.EPathType Smooth = 1;
	public const MyCinemachinePath.EPathType Custom = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Waypoint // TypeDefIndex: 32723
{

	// Fields
	public Vector3 position; // 0x10
	public Vector3 tangent; // 0x1C
	public float roll; // 0x28

	// Properties
	internal Vector4 AsVector4 { get; }

	// Methods

	// RVA: 0x56E8960 Offset: 0x56E8960 VA: 0x56E8960
	internal Vector4 get_AsVector4() { }

	// RVA: 0x56E89C4 Offset: 0x56E89C4 VA: 0x56E89C4
	internal static MyCinemachinePath.Waypoint FromVector4(Vector4 v) { }

	// RVA: 0x56EBDC4 Offset: 0x56EBDC4 VA: 0x56EBDC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PositionUnits // TypeDefIndex: 32724
{

	// Fields
	public int value__; // 0x0
	public const MyCinemachinePath.PositionUnits PathUnits = 0;
	public const MyCinemachinePath.PositionUnits Distance = 1;
	public const MyCinemachinePath.PositionUnits Normalized = 2;
}
