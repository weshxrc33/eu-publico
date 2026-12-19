// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
public abstract class CinemachinePathBase : MonoBehaviour // TypeDefIndex: 1481
{

	// Fields
	[Range(1, 100)]
	[Tooltip("Path samples per waypoint.  This is used for calculating path distances.")]
	public int m_Resolution; // 0x20
	[Tooltip("The settings that control how the path will appear in the editor scene view.")]
	public CinemachinePathBase.Appearance m_Appearance; // 0x28
	private float[] m_DistanceToPos; // 0x30
	private float[] m_PosToDistance; // 0x38
	private int m_CachedSampleSteps; // 0x40
	private float m_PathLength; // 0x44
	private float m_cachedPosStepSize; // 0x48
	private float m_cachedDistanceStepSize; // 0x4C

	// Properties
	public abstract float MinPos { get; }
	public abstract float MaxPos { get; }
	public abstract bool Looped { get; }
	public abstract int DistanceCacheSampleStepsPerSegment { get; }
	public float PathLength { get; }

	// Methods

	//  Slot: 4
	public abstract float get_MinPos();

	//  Slot: 5
	public abstract float get_MaxPos();

	//  Slot: 6
	public abstract bool get_Looped();

	// RVA: 0x20F8C50 Offset: 0x20F8C50 VA: 0x20F8C50 Slot: 7
	public virtual float StandardizePos(float pos) { }

	//  Slot: 8
	public abstract Vector3 EvaluatePosition(float pos);

	//  Slot: 9
	public abstract Vector3 EvaluateTangent(float pos);

	//  Slot: 10
	public abstract Quaternion EvaluateOrientation(float pos);

	// RVA: 0x20F8D78 Offset: 0x20F8D78 VA: 0x20F8D78 Slot: 11
	public virtual float FindClosestPoint(Vector3 p, int startSegment, int searchRadius, int stepsPerSegment) { }

	// RVA: 0x20F950C Offset: 0x20F950C VA: 0x20F950C
	public float MaxUnit(CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x20F9664 Offset: 0x20F9664 VA: 0x20F9664 Slot: 12
	public virtual float StandardizeUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x20F9880 Offset: 0x20F9880 VA: 0x20F9880
	public Vector3 EvaluatePositionAtUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x20F9B24 Offset: 0x20F9B24 VA: 0x20F9B24
	public Quaternion EvaluateOrientationAtUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	//  Slot: 13
	public abstract int get_DistanceCacheSampleStepsPerSegment();

	// RVA: 0x20F9B68 Offset: 0x20F9B68 VA: 0x20F9B68 Slot: 14
	public virtual void InvalidateDistanceCache() { }

	// RVA: 0x20F9BA4 Offset: 0x20F9BA4 VA: 0x20F9BA4
	public bool DistanceCacheIsValid() { }

	// RVA: 0x20F955C Offset: 0x20F955C VA: 0x20F955C
	public float get_PathLength() { }

	// RVA: 0x20F97EC Offset: 0x20F97EC VA: 0x20F97EC
	public float StandardizePathDistance(float distance) { }

	// RVA: 0x20F98C4 Offset: 0x20F98C4 VA: 0x20F98C4
	public float ToNativePathUnits(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x20FA050 Offset: 0x20FA050 VA: 0x20FA050
	public float FromPathNativeUnits(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x20F9C70 Offset: 0x20F9C70 VA: 0x20F9C70
	private void ResamplePath(int stepsPerSegment) { }

	// RVA: 0x20FA1D4 Offset: 0x20FA1D4 VA: 0x20FA1D4
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public class Appearance // TypeDefIndex: 1479
{

	// Fields
	[Tooltip("The color of the path itself when it is active in the editor")]
	public Color pathColor; // 0x10
	[Tooltip("The color of the path itself when it is inactive in the editor")]
	public Color inactivePathColor; // 0x20
	[Tooltip("The width of the railroad-tracks that are drawn to represent the path")]
	[Range(0, 10)]
	public float width; // 0x30

	// Methods

	// RVA: 0x20FA274 Offset: 0x20FA274 VA: 0x20FA274
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PositionUnits // TypeDefIndex: 1480
{

	// Fields
	public int value__; // 0x0
	public const CinemachinePathBase.PositionUnits PathUnits = 0;
	public const CinemachinePathBase.PositionUnits Distance = 1;
	public const CinemachinePathBase.PositionUnits Normalized = 2;
}
