// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewCameraMove : PreviewBaseComponent // TypeDefIndex: 13794
{

	// Fields
	public static Vector3 DEFAULTSTRARPOS; // 0x0
	public static Vector3 DEFAULTENDPOS; // 0xC
	protected float m_Movetime; // 0x28
	protected bool movedir; // 0x2C
	protected bool cameramove; // 0x2D
	public Vector3 startPos; // 0x30
	public Vector3 middelePos; // 0x3C
	public Vector3 endPos; // 0x48
	public float bgStart; // 0x54
	public float bgEnd; // 0x58
	public float movetime; // 0x5C
	public Vector3 startAngle; // 0x60
	private Vector3 m_CurrentPos; // 0x6C
	private Vector3 lerpstart; // 0x78
	private Vector3 lerpend; // 0x84
	public float lerpbgstart; // 0x90
	public float lerpbgend; // 0x94
	public float lerpbgcurrent; // 0x98
	private bool m_IsNeedStopAvatarAnim; // 0x9C
	private GameObject BgObj; // 0xA0
	private float currentmovetime; // 0xA8
	private float m_OriginFov; // 0xAC
	private float m_OriginNear; // 0xB0
	private float m_OriginFar; // 0xB4
	private Camera m_Camera; // 0xB8

	// Properties
	public Vector3 Lerpend { get; set; }
	public bool IsNeedStopAvatarAnim { get; set; }

	// Methods

	// RVA: 0x6A274E8 Offset: 0x6A274E8 VA: 0x6A274E8
	public Vector3 get_Lerpend() { }

	// RVA: 0x6A27530 Offset: 0x6A27530 VA: 0x6A27530
	public void set_Lerpend(Vector3 value) { }

	// RVA: 0x6A275BC Offset: 0x6A275BC VA: 0x6A275BC
	public bool get_IsNeedStopAvatarAnim() { }

	// RVA: 0x6A27614 Offset: 0x6A27614 VA: 0x6A27614
	public void set_IsNeedStopAvatarAnim(bool value) { }

	// RVA: 0x6A27674 Offset: 0x6A27674 VA: 0x6A27674
	public void SetLerpBgObj(GameObject obj) { }

	// RVA: 0x6A276DC Offset: 0x6A276DC VA: 0x6A276DC
	private void Awake() { }

	// RVA: 0x6A27798 Offset: 0x6A27798 VA: 0x6A27798
	public void SavePos() { }

	// RVA: 0x6A2780C Offset: 0x6A2780C VA: 0x6A2780C
	public void ResumePos() { }

	// RVA: 0x6A2787C Offset: 0x6A2787C VA: 0x6A2787C
	public void SetCameraStartPos() { }

	// RVA: 0x6A278EC Offset: 0x6A278EC VA: 0x6A278EC
	public bool CheckCanClick() { }

	// RVA: 0x6A27A94 Offset: 0x6A27A94 VA: 0x6A27A94
	public void InitCameraOriginParams(float fov, float near, float far) { }

	// RVA: 0x6A27B20 Offset: 0x6A27B20 VA: 0x6A27B20
	public void SetEnable(bool dir) { }

	// RVA: 0x6A27CD4 Offset: 0x6A27CD4 VA: 0x6A27CD4
	public void SetMiddlePos(Vector3 pos) { }

	// RVA: 0x6A27D60 Offset: 0x6A27D60 VA: 0x6A27D60
	public void SetEndPos(Vector3 pos) { }

	// RVA: 0x6A27DEC Offset: 0x6A27DEC VA: 0x6A27DEC
	public void SetStartPos(Vector3 pos) { }

	// RVA: 0x6A27E78 Offset: 0x6A27E78 VA: 0x6A27E78
	public void SetStartAngle(Vector3 angle) { }

	// RVA: 0x6A27F04 Offset: 0x6A27F04 VA: 0x6A27F04
	public void SetMoveTime(float time) { }

	// RVA: 0x6A27F74 Offset: 0x6A27F74 VA: 0x6A27F74
	public void InitLerpEndPos(Vector3 pos) { }

	// RVA: 0x6A28000 Offset: 0x6A28000 VA: 0x6A28000
	public void ResetCameraTrans() { }

	// RVA: 0x6A28250 Offset: 0x6A28250 VA: 0x6A28250
	private void OnDestroy() { }

	// RVA: 0x6A28370 Offset: 0x6A28370 VA: 0x6A28370
	public void FocusBg() { }

	// RVA: 0x6A28438 Offset: 0x6A28438 VA: 0x6A28438
	private void Update() { }

	// RVA: 0x6A21FC8 Offset: 0x6A21FC8 VA: 0x6A21FC8
	public void .ctor() { }

	// RVA: 0x6A28840 Offset: 0x6A28840 VA: 0x6A28840
	private static void .cctor() { }
}
