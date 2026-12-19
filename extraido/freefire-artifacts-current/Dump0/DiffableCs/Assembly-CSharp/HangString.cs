// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("HangLib/HangString")]
public class HangString : MonoBehaviour // TypeDefIndex: 591
{

	// Fields
	[Range(0, 4)]
	public int CalcPriorityId; // 0x20
	public Transform StringFirstBonTrans; // 0x28
	[Range(0, 1000)]
	public float Hardness; // 0x30
	public AnimationCurve HardnessCurve; // 0x38
	[Range(0, 1)]
	public float AirResistance; // 0x40
	public AnimationCurve AirResistanceCurve; // 0x48
	public float StringRad; // 0x50
	public AnimationCurve StringRadCurve; // 0x58
	public float StringGravity; // 0x60
	public List<float> NodeGravity; // 0x68
	public List<Transform> ExcludeTrans; // 0x70
	[Range(0, 1)]
	public List<float> NodeWindForcePercentage; // 0x78
	public HangString.StringType StringSetting; // 0x80
	public bool RemoveWhenUMARebuild; // 0x84
	public HangString.FREEZE_AXIS FreezeAxis; // 0x88
	public float FarClipCalcDist; // 0x8C
	[Tooltip("コリジョンの設定...コリジョンを設定したゲームオブジェクトのドラッグ&ドロップしてください
Collision settings ... Drag and drop the collision-set game object")]
	public List<HangCollider_Sphere> HangCollider_SphereList; // 0x90
	public List<HangCollider_Capsule> HangCollider_CapsuleList; // 0x98
	public List<HangCollider_Plane> HangCollider_PlaneList; // 0xA0
	public bool DBG_AngleLimitDisp; // 0xA8
	public ANGLE_LIMIT[] AngleLimit; // 0xB0
	public float FirstBoneRotZOffset; // 0xB8
	private float[] InitSpringLength; // 0xC0
	private float s_StringTotalLength; // 0xC8
	private float s_ObjectScale; // 0xCC
	private bool s_DistantDisabled; // 0xD0
	private bool s_TeleportFlag; // 0xD1
	private float s_ConstraintAbsorb; // 0xD4
	private int s_Start_SetupFrameCount; // 0xD8
	private bool s_Start_SetupOnceFlag; // 0xDC
	private int s_Start_ResetKeepFrameCount; // 0xE0
	private List<HangString.STRING> String; // 0xE8
	private HangManager script_HangManager; // 0xF0
	private bool IsNeedUpdate; // 0xF8
	private bool m_UseFixedSnapshotMode; // 0xF9
	private Matrix4x4 m_RenderFromSimulationMatrix; // 0xFC
	private Matrix4x4 m_SimulationFromRenderMatrix; // 0x13C
	private Matrix4x4 m_RenderFirstBoneMatrix; // 0x17C
	private bool m_HasRenderFirstBoneMatrix; // 0x1BC
	private Vector3 m_LastSimulationFirstBonePosition; // 0x1C0
	private Vector3 m_RenderOffsetFromSimulation; // 0x1CC
	private float m_RenderInterpolationRate; // 0x1D8
	private bool m_HasRenderPosition; // 0x1DC
	private bool m_EnableRenderOnlyCompensation; // 0x1DD
	public HangString.GravityType GTpye; // 0x1E0

	// Methods

	// RVA: 0x4B27160 Offset: 0x4B27160 VA: 0x4B27160
	public void SetHangManager(HangManager Manager) { }

	// RVA: 0x4B27BD8 Offset: 0x4B27BD8 VA: 0x4B27BD8
	public void LateUpdateCalc(bool isNeedUpdate, float deltaTime, bool useFixedSnapshotMode, int fixedUpdateCount) { }

	// RVA: 0x4B29FAC Offset: 0x4B29FAC VA: 0x4B29FAC
	private void FarClipCalc() { }

	// RVA: 0x4B2A3E0 Offset: 0x4B2A3E0 VA: 0x4B2A3E0
	private void StringPos2ModelPos() { }

	// RVA: 0x4B281B4 Offset: 0x4B281B4 VA: 0x4B281B4
	public void LocalTransInit() { }

	// RVA: 0x4B2A718 Offset: 0x4B2A718 VA: 0x4B2A718
	private void OnDisable() { }

	// RVA: 0x4B2A73C Offset: 0x4B2A73C VA: 0x4B2A73C
	private void OnEnable() { }

	// RVA: 0x4B2A740 Offset: 0x4B2A740 VA: 0x4B2A740
	private Matrix4x4 GetFirstBoneMatrix() { }

	// RVA: 0x4B2A93C Offset: 0x4B2A93C VA: 0x4B2A93C
	private Quaternion TransformRotation(Matrix4x4 matrix, Quaternion rotation) { }

	// RVA: 0x4B2AAD0 Offset: 0x4B2AAD0 VA: 0x4B2AAD0
	private void SetFirstBoneMatrix(Matrix4x4 matrix) { }

	// RVA: 0x4B2A4F8 Offset: 0x4B2A4F8 VA: 0x4B2A4F8
	private void ResetFixedSnapshotState() { }

	// RVA: 0x4B2AC9C Offset: 0x4B2AC9C VA: 0x4B2AC9C
	private void UpdateFixedSnapshotMatrices(bool useFixedSnapshotMode, Matrix4x4 renderFirstBoneMatrix, int pendingFixedUpdateCount) { }

	// RVA: 0x4B2AFB8 Offset: 0x4B2AFB8 VA: 0x4B2AFB8
	private bool HasRenderFromSimulationMatrix() { }

	// RVA: 0x4B2AFC0 Offset: 0x4B2AFC0 VA: 0x4B2AFC0
	private bool HasRenderOutputMatrix() { }

	// RVA: 0x4B2AFF4 Offset: 0x4B2AFF4 VA: 0x4B2AFF4
	private void PrepareFixedSnapshotSimulationPose(int fixedUpdateCount) { }

	// RVA: 0x4B2B174 Offset: 0x4B2B174 VA: 0x4B2B174
	private void UpdateRenderOnlyCompensation(Matrix4x4 renderFirstBoneMatrix) { }

	// RVA: 0x4B2B42C Offset: 0x4B2B42C VA: 0x4B2B42C
	private Vector3 GetRenderPosition(int nodeIndex) { }

	// RVA: 0x4B2A0E0 Offset: 0x4B2A0E0 VA: 0x4B2A0E0
	private void StringCalc(float Dt, bool useFixedSnapshotMode, int fixedUpdateCount) { }

	// RVA: 0x4B282DC Offset: 0x4B282DC VA: 0x4B282DC
	public void StringSetup() { }

	// RVA: 0x4B2D334 Offset: 0x4B2D334 VA: 0x4B2D334
	private void AddStringNode(Transform Trans, int ParentId, float Length) { }

	// RVA: 0x4B2D8A8 Offset: 0x4B2D8A8 VA: 0x4B2D8A8
	private void UpdateParam() { }

	// RVA: 0x4B2B4DC Offset: 0x4B2B4DC VA: 0x4B2B4DC
	private void StringCalcSub_1_FirstBone() { }

	// RVA: 0x4B2B588 Offset: 0x4B2B588 VA: 0x4B2B588
	private void StringCalcSub_2_WindAndMove(float Dt) { }

	// RVA: 0x4B2C2F0 Offset: 0x4B2C2F0 VA: 0x4B2C2F0
	private void StringCalcSub_3_LimitAndTransform() { }

	// RVA: 0x4B2C680 Offset: 0x4B2C680 VA: 0x4B2C680
	private void StringCalcSub_4_ColiHit() { }

	// RVA: 0x4B2CFEC Offset: 0x4B2CFEC VA: 0x4B2CFEC
	private void StringCalcSub_5_Trans() { }

	// RVA: 0x4B2DAB4 Offset: 0x4B2DAB4 VA: 0x4B2DAB4
	private void AngleLimit_YZ(int NodeId) { }

	// RVA: 0x4B280A4 Offset: 0x4B280A4 VA: 0x4B280A4
	public void Teleport() { }

	// RVA: 0x4B2E4A4 Offset: 0x4B2E4A4 VA: 0x4B2E4A4
	public void DeserializeCollider(UMASkeleton skeleton, HangStringProperty property) { }

	// RVA: 0x4B2F4E0 Offset: 0x4B2F4E0 VA: 0x4B2F4E0
	public void Deserialize(UMASkeleton skeleton, HangStringProperty se) { }

	// RVA: 0x4B2F8BC Offset: 0x4B2F8BC VA: 0x4B2F8BC
	public void DeserializeAngleLimit(UMASkeleton skeleton, List<ANGLELIMIT_PROPERTY> properties) { }

	// RVA: 0x4B2FC40 Offset: 0x4B2FC40 VA: 0x4B2FC40
	private Transform GetPivotTransform(UMASkeleton skeleton, string BaseAxis, string BaseAxisParent, Quaternion BaseAxis_quaternion) { }

	// RVA: 0x4B2FF94 Offset: 0x4B2FF94 VA: 0x4B2FF94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum StringType // TypeDefIndex: 587
{

	// Fields
	public int value__; // 0x0
	public const HangString.StringType Lobby = 0;
	public const HangString.StringType InGame = 1;
	public const HangString.StringType All = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FREEZE_AXIS // TypeDefIndex: 588
{

	// Fields
	public int value__; // 0x0
	public const HangString.FREEZE_AXIS None = 0;
	public const HangString.FREEZE_AXIS X = 1;
	public const HangString.FREEZE_AXIS Y = 2;
	public const HangString.FREEZE_AXIS Z = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class STRING // TypeDefIndex: 589
{

	// Fields
	public Transform Trans; // 0x10
	public int ParentId; // 0x18
	public float Hardness; // 0x1C
	public float AirResistance; // 0x20
	public float Radius; // 0x24
	public float Length; // 0x28
	public Vector3 PosNow; // 0x2C
	public Vector3 PosPrev; // 0x38
	public Vector3 InitLocalPos; // 0x44
	public Quaternion InitLocalRot; // 0x50

	// Methods

	// RVA: 0x54E4FFC Offset: 0x54E4FFC VA: 0x54E4FFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GravityType // TypeDefIndex: 590
{

	// Fields
	public int value__; // 0x0
	public const HangString.GravityType NegY = 0;
	public const HangString.GravityType X = 1;
}
