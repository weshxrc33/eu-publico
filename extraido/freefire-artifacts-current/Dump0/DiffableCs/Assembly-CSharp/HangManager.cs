// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("HangLib/HangManager")]
public class HangManager : MonoBehaviour // TypeDefIndex: 583
{

	// Fields
	public HangManager.LANGUAGE_TYPE LanguageType; // 0x20
	public Transform FarClippingObjRef; // 0x28
	public float UpdateRate; // 0x30
	public int StartResetWaitFrame; // 0x34
	public bool CalcFlag; // 0x38
	public bool CalcHangTransCopyOnlyFlag; // 0x39
	public bool DBG_DispFlag; // 0x3A
	[Range(0, 3)]
	public int SetupFrameCount; // 0x3C
	[Range(1, 5)]
	public int ResetKeepFrameCount; // 0x40
	private int ResetCount; // 0x44
	private GameObject HangObj; // 0x48
	private HangString[] children; // 0x50
	private float TimePass; // 0x58
	private int m_PendingFixedUpdateCount; // 0x5C
	private Vector3 m_CacheWorldPosition; // 0x60
	private IAvatarProvider m_AvatarProvider; // 0x70
	private Player m_OwnerPlayer; // 0x78

	// Methods

	// RVA: 0x4B27000 Offset: 0x4B27000 VA: 0x4B27000
	private void Start() { }

	// RVA: 0x4B27304 Offset: 0x4B27304 VA: 0x4B27304
	private void OnEnable() { }

	// RVA: 0x4B27368 Offset: 0x4B27368 VA: 0x4B27368
	private void OnTransformParentChanged() { }

	// RVA: 0x4B273CC Offset: 0x4B273CC VA: 0x4B273CC
	private void FixedUpdate() { }

	// RVA: 0x4B273DC Offset: 0x4B273DC VA: 0x4B273DC
	private void LateUpdate() { }

	// RVA: 0x4B27DD4 Offset: 0x4B27DD4 VA: 0x4B27DD4
	public void SetAvatarProvider() { }

	// RVA: 0x4B27E38 Offset: 0x4B27E38 VA: 0x4B27E38
	public bool IsWindEnabled() { }

	// RVA: 0x4B272A0 Offset: 0x4B272A0 VA: 0x4B272A0
	private void CacheOwnerPlayer() { }

	// RVA: 0x4B27AA4 Offset: 0x4B27AA4 VA: 0x4B27AA4
	private bool ExcuteAsUpdateCheck() { }

	// RVA: 0x4B27FB4 Offset: 0x4B27FB4 VA: 0x4B27FB4
	public void Teleport() { }

	// RVA: 0x4B280CC Offset: 0x4B280CC VA: 0x4B280CC
	public void StringSetup() { }

	// RVA: 0x4B28528 Offset: 0x4B28528 VA: 0x4B28528
	public void ResetChildren() { }

	// RVA: 0x4B28660 Offset: 0x4B28660 VA: 0x4B28660
	public static float CalcInter(float v1, float v2, float t) { }

	// RVA: 0x4B28678 Offset: 0x4B28678 VA: 0x4B28678
	private static float CalcSpherePlateDist(Vector3 pos, Vector3 nml, float coef_d) { }

	// RVA: 0x4B26D18 Offset: 0x4B26D18 VA: 0x4B26D18
	public static void CalcPlateNodePerpendicular(Vector3 c_pos, out Vector3 dst, Vector3 p0, Vector3 nml) { }

	// RVA: 0x4B26CD4 Offset: 0x4B26CD4 VA: 0x4B26CD4
	public static int CalcTriangle3DWrongSideOutNormal(Vector3 node, Vector3 l_node, Vector3 nml) { }

	// RVA: 0x4B26418 Offset: 0x4B26418 VA: 0x4B26418
	public static void CalcSphereHit(ref Vector3 StringPos, float StringRad, Vector3 SpherePos, float SphereRad) { }

	// RVA: 0x4B26574 Offset: 0x4B26574 VA: 0x4B26574
	public static void CalcCapsuleHit(ref Vector3 StringPos, float StringRad, Vector3 CapsulePos_0, Vector3 CapsulePos_1, float CapsuleRad) { }

	// RVA: 0x4B28694 Offset: 0x4B28694 VA: 0x4B28694
	public static Vector3 VectorRot(Vector3 VecSide, Vector3 VecForward, float Deg) { }

	// RVA: 0x4B2870C Offset: 0x4B2870C VA: 0x4B2870C
	public static float CalcSinTblGet(float x1, float x2, float rot) { }

	// RVA: 0x4B2874C Offset: 0x4B2874C VA: 0x4B2874C
	public static void Anglelimit(Vector3 SideVec, Vector3 UpVec, Vector3 ForwardVec, float AngleMin, float AngleMax, ref Vector3 NodePos) { }

	// RVA: 0x4B2899C Offset: 0x4B2899C VA: 0x4B2899C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LANGUAGE_TYPE // TypeDefIndex: 582
{

	// Fields
	public int value__; // 0x0
	public const HangManager.LANGUAGE_TYPE JAPAN = 0;
	public const HangManager.LANGUAGE_TYPE ENGLISH = 1;
	public const HangManager.LANGUAGE_TYPE CHINESE = 2;
}
