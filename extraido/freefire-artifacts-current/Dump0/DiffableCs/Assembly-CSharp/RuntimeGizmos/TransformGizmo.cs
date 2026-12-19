// Dll : Assembly-CSharp.dll
// Namespace: RuntimeGizmos
public class TransformGizmo : MonoBehaviour // TypeDefIndex: 1264
{

	// Fields
	public TransformSpace Space; // 0x20
	public TransformType TransformType; // 0x24
	public Color ColorX; // 0x28
	public Color ColorY; // 0x38
	public Color ColorZ; // 0x48
	public Color ColorAll; // 0x58
	public Color ColorSelected; // 0x68
	public float HandleLength; // 0x78
	public float HandleWidth; // 0x7C
	public float TriangleSize; // 0x80
	public float BoxSize; // 0x84
	public float AxisDelta; // 0x88
	public int CircleDetail; // 0x8C
	public float MinSelectedDistanceCheck; // 0x90
	public float MoveSpeedMultiplier; // 0x94
	public float ScaleSpeedMultiplier; // 0x98
	public float RotateSpeedMultiplier; // 0x9C
	public bool CircularRotationMethod; // 0xA0
	[CompilerGenerated]
	private Camera <MyCamera>k__BackingField; // 0xA8
	public bool DisableAxisX; // 0xB0
	public bool DisableAxisY; // 0xB1
	public bool DisableAxisZ; // 0xB2
	private bool m_LockXY; // 0xB3
	private bool m_LockXZ; // 0xB4
	private bool m_LockYZ; // 0xB5
	public Vector3 AxisPosX; // 0xB8
	public Vector3 AxisPosY; // 0xC4
	public Vector3 AxisPosZ; // 0xD0
	[CompilerGenerated]
	private bool <IsTransforming>k__BackingField; // 0xDC
	[CompilerGenerated]
	private Vector3 <Pivot>k__BackingField; // 0xE0
	public SceneEditObjectBase TargetObj; // 0xF0
	private AxisInfo m_AxisInfo; // 0xF8
	private Axis m_NearAxis; // 0x128
	private AxisVectors m_HandleLines; // 0x130
	private AxisVectors m_HandleTriangles; // 0x138
	private AxisVectors m_HandleSquares; // 0x140
	private AxisVectors m_CirclesLines; // 0x148
	private LockVectors m_LockLines; // 0x150
	private static Material m_LineMaterial; // 0x0
	private Vector3 m_OriginalMousePosition; // 0x158
	private Vector3 m_OriginalPivot; // 0x164
	private Vector3 m_Axis; // 0x170
	private Vector3 m_ProjectedAxis; // 0x17C
	private Vector3 m_PlaneNormal; // 0x188
	private float m_TotalAngle; // 0x194
	private Vector3 m_LastDirection; // 0x198
	private Nullable<Axis> m_RotatingAxis; // 0x1A4
	public Color ClickColorX; // 0x1AC
	public Color ClickColorY; // 0x1BC
	public Color ClickColorZ; // 0x1CC
	public Color SegmentColorX; // 0x1DC
	public Color SegmentColorY; // 0x1EC
	public Color SegmentColorZ; // 0x1FC
	public int RotateStep; // 0x20C
	private List<Vector3> m_AllRotationPoints; // 0x210
	public int m_StartRotationIndex; // 0x218

	// Properties
	public Camera MyCamera { get; set; }
	public bool IsTransforming { get; set; }
	public Vector3 Pivot { get; set; }
	public Axis NearAxis { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1DC704C Offset: 0x1DC704C VA: 0x1DC704C
	public Camera get_MyCamera() { }

	[CompilerGenerated]
	// RVA: 0x1DC7054 Offset: 0x1DC7054 VA: 0x1DC7054
	private void set_MyCamera(Camera value) { }

	[CompilerGenerated]
	// RVA: 0x1DC705C Offset: 0x1DC705C VA: 0x1DC705C
	public bool get_IsTransforming() { }

	[CompilerGenerated]
	// RVA: 0x1DC7064 Offset: 0x1DC7064 VA: 0x1DC7064
	private void set_IsTransforming(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1DC706C Offset: 0x1DC706C VA: 0x1DC706C
	public Vector3 get_Pivot() { }

	[CompilerGenerated]
	// RVA: 0x1DC7078 Offset: 0x1DC7078 VA: 0x1DC7078
	private void set_Pivot(Vector3 value) { }

	// RVA: 0x1DC7084 Offset: 0x1DC7084 VA: 0x1DC7084
	public Axis get_NearAxis() { }

	// RVA: 0x1DC708C Offset: 0x1DC708C VA: 0x1DC708C
	public void Awake() { }

	// RVA: 0x1DC7254 Offset: 0x1DC7254 VA: 0x1DC7254
	public void LateUpdate() { }

	// RVA: 0x1DC751C Offset: 0x1DC751C VA: 0x1DC751C
	public void OnPostRender() { }

	// RVA: 0x1DC7BA0 Offset: 0x1DC7BA0 VA: 0x1DC7BA0
	private void DrawLockLines() { }

	// RVA: 0x1DC7ECC Offset: 0x1DC7ECC VA: 0x1DC7ECC
	public TransformSpace GetProperTransformSpace() { }

	// RVA: 0x1DC7EE0 Offset: 0x1DC7EE0 VA: 0x1DC7EE0
	public float GetDeltaMove() { }

	// RVA: 0x1DC80F0 Offset: 0x1DC80F0 VA: 0x1DC80F0
	public float GetDeltaScale() { }

	// RVA: 0x1DC8300 Offset: 0x1DC8300 VA: 0x1DC8300
	public float GetDeltaRotate() { }

	// RVA: 0x1DC8B38 Offset: 0x1DC8B38 VA: 0x1DC8B38
	public float GetDeltaTangent() { }

	// RVA: 0x1DC8D48 Offset: 0x1DC8D48 VA: 0x1DC8D48
	public void EndAxisTransform() { }

	// RVA: 0x1DC8D5C Offset: 0x1DC8D5C VA: 0x1DC8D5C
	public void StartAxisTransform() { }

	// RVA: 0x1DC9200 Offset: 0x1DC9200 VA: 0x1DC9200
	public Vector3 GetNearAxisDirection(out Vector3 otherAxis1, out Vector3 otherAxis2) { }

	// RVA: 0x1DC9364 Offset: 0x1DC9364 VA: 0x1DC9364
	public void InitScaleLock(SceneEditObjectBase.CBMCMGKIPCJ type) { }

	// RVA: 0x1DC93CC Offset: 0x1DC93CC VA: 0x1DC93CC
	public void SetTarget(SceneEditObjectBase editObj) { }

	// RVA: 0x1DC964C Offset: 0x1DC964C VA: 0x1DC964C
	public void SetTransformType(TransformType type) { }

	// RVA: 0x1DC9664 Offset: 0x1DC9664 VA: 0x1DC9664
	public void ClearTarget() { }

	// RVA: 0x1DC9484 Offset: 0x1DC9484 VA: 0x1DC9484
	private void UpdateGizmo() { }

	// RVA: 0x1DC9670 Offset: 0x1DC9670 VA: 0x1DC9670
	public AxisInfo GetAxisInfo() { }

	// RVA: 0x1DC969C Offset: 0x1DC969C VA: 0x1DC969C
	public void SetNearAxis() { }

	// RVA: 0x1DC9930 Offset: 0x1DC9930 VA: 0x1DC9930
	public void HandleNearestLines(TransformType type, AxisVectors axisVectors, float minSelectedDistanceCheck) { }

	// RVA: 0x1DC9824 Offset: 0x1DC9824 VA: 0x1DC9824
	public void HandleNearestPlanes(TransformType type, AxisVectors axisVectors, float minSelectedDistanceCheck) { }

	// RVA: 0x1DCA1E0 Offset: 0x1DCA1E0 VA: 0x1DCA1E0
	public void HandleNearest(TransformType type, float xClosestDistance, float yClosestDistance, float zClosestDistance, float minSelectedDistanceCheck) { }

	// RVA: 0x1DC9F7C Offset: 0x1DC9F7C VA: 0x1DC9F7C
	private float ClosestDistanceFromMouseToLines(List<Vector3> lines) { }

	// RVA: 0x1DCA288 Offset: 0x1DCA288 VA: 0x1DCA288
	private float ClosestDistanceFromMouseToPlanes(List<Vector3> planePoints) { }

	// RVA: 0x1DC7308 Offset: 0x1DC7308 VA: 0x1DC7308
	public void SetAxisInfo() { }

	// RVA: 0x1DC8900 Offset: 0x1DC8900 VA: 0x1DC8900
	public float GetDistanceMultiplier() { }

	// RVA: 0x1DC7458 Offset: 0x1DC7458 VA: 0x1DC7458
	public void SetLines() { }

	// RVA: 0x1DCA6F0 Offset: 0x1DCA6F0 VA: 0x1DCA6F0
	public void SetHandleLines() { }

	// RVA: 0x1DCB0F0 Offset: 0x1DCB0F0 VA: 0x1DCB0F0
	public void SetLockLines() { }

	// RVA: 0x1DCB710 Offset: 0x1DCB710 VA: 0x1DCB710
	public void AddLockQuads(Vector3 startPoint, Vector3 endPoint, Vector3 startDirection, Vector3 endDirection, Vector3 otherDirection, float width, List<Vector3> startBuffer, List<Vector3> endBuffer) { }

	// RVA: 0x1DCAABC Offset: 0x1DCAABC VA: 0x1DCAABC
	public void SetHandleTriangles() { }

	// RVA: 0x1DCC4B4 Offset: 0x1DCC4B4 VA: 0x1DCC4B4
	public void AddTriangles(Vector3 axisEnd, Vector3 direction, Vector3 otherDirection1, Vector3 otherDirection2, float size, List<Vector3> resultsBuffer) { }

	// RVA: 0x1DCCB9C Offset: 0x1DCCB9C VA: 0x1DCCB9C
	public void AddSquares(Vector3 axisStart, Vector3 axisDirection, Vector3 axisOtherDirection1, Vector3 axisOtherDirection2, float size, List<Vector3> resultsBuffer) { }

	// RVA: 0x1DCB5E8 Offset: 0x1DCB5E8 VA: 0x1DCB5E8
	public void AddQuads(Vector3 axisStart, Vector3 axisDirection, Vector3 otherDirection1, Vector3 otherDirection2, float length, float width, List<Vector3> resultsBuffer) { }

	// RVA: 0x1DCCCCC Offset: 0x1DCCCCC VA: 0x1DCCCCC
	public void AddQuads(Vector3 axisStart, Vector3 axisEnd, Vector3 otherDirection1, Vector3 otherDirection2, float width, List<Vector3> resultsBuffer) { }

	// RVA: 0x1DCBB78 Offset: 0x1DCBB78 VA: 0x1DCBB78
	public void AddQuads(Square square1, Square square2, List<Vector3> resultsBuffer) { }

	// RVA: 0x1DCBADC Offset: 0x1DCBADC VA: 0x1DCBADC
	private Square GetBaseSquare(Vector3 point, Vector3 direction1, Vector3 direction2, float distance) { }

	// RVA: 0x1DC7A70 Offset: 0x1DC7A70 VA: 0x1DC7A70
	public void DrawTriangles(List<Vector3> lines, Color color) { }

	// RVA: 0x1DC7928 Offset: 0x1DC7928 VA: 0x1DC7928
	public void DrawQuads(List<Vector3> lines, Color color) { }

	// RVA: 0x1DCAC40 Offset: 0x1DCAC40 VA: 0x1DCAC40
	private void SetHandleSquares() { }

	// RVA: 0x1DC70F4 Offset: 0x1DC70F4 VA: 0x1DC70F4
	public void SetMaterial() { }

	// RVA: 0x1DCB3C4 Offset: 0x1DCB3C4 VA: 0x1DCB3C4
	private void SetCircles(AxisInfo axisInfo, AxisVectors axisVectors) { }

	// RVA: 0x1DCCDDC Offset: 0x1DCCDDC VA: 0x1DCCDDC
	private void AddCircle(Vector3 origin, Vector3 axisDirection, float size, List<Vector3> resultsBuffer, bool depthTest = true, bool segRocord = false) { }

	// RVA: 0x1DC7C7C Offset: 0x1DC7C7C VA: 0x1DC7C7C
	private void DrawRotationGizmo() { }

	// RVA: 0x1DCD6D8 Offset: 0x1DCD6D8 VA: 0x1DCD6D8
	public void DrawRotationSegments() { }

	// RVA: 0x1DC9A3C Offset: 0x1DC9A3C VA: 0x1DC9A3C
	private void ProcessRotationClicked() { }

	// RVA: 0x1DCD92C Offset: 0x1DCD92C VA: 0x1DCD92C
	private int ClosestPointFromMouseToLines(List<Vector3> lines) { }

	// RVA: 0x1DCDBA0 Offset: 0x1DCDBA0 VA: 0x1DCDBA0
	public void .ctor() { }
}
