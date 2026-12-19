// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LobbyAvatarLookAtComponent : MonoBehaviour // TypeDefIndex: 15920
{

	// Fields
	public float angleMin; // 0x20
	public float angleMax; // 0x24
	public float angleInMin; // 0x28
	public float angleInMax; // 0x2C
	public float turnSpeed; // 0x30
	public float inLerpSpeed; // 0x34
	public float NewFrameAngleWeight; // 0x38
	private float m_DefaultAngleMin; // 0x3C
	private float m_DefaultAngleMax; // 0x40
	private float m_DefaultAngleInMin; // 0x44
	private float m_DefaultAngleInMax; // 0x48
	private float m_DefaultTurnSpeed; // 0x4C
	private float m_DefaultInLerpSpeed; // 0x50
	private float m_DefaultNewFrameAngleWeight; // 0x54
	private Animator m_Animator; // 0x58
	private Transform m_character; // 0x60
	private static HashSet<int> m_Idle; // 0x0
	[Header("Head")]
	public bool RotHead; // 0x68
	public LobbyAvatarLookAtComponent.HeadParam HeadParams; // 0x70
	private LobbyAvatarLookAtComponent.HeadState HeadStates; // 0x78
	private Transform m_boneNeck; // 0x80
	private Transform m_boneSpine1; // 0x88
	[Header("Eye")]
	public bool RotEyes; // 0x90
	public LobbyAvatarLookAtComponent.BaseParam LeftEyeParams; // 0x98
	public LobbyAvatarLookAtComponent.BaseParam RightEyeParams; // 0xA0
	private LobbyAvatarLookAtComponent.EyesState LeftEyeStates; // 0xA8
	private LobbyAvatarLookAtComponent.EyesState RightEyeStates; // 0xB0
	private Transform m_boneEyeL; // 0xB8
	private Transform m_boneEyeR; // 0xC0
	private Transform m_3DCamera; // 0xC8
	private int m_UIType; // 0xD0

	// Methods

	// RVA: 0x1B46A74 Offset: 0x1B46A74 VA: 0x1B46A74
	private void Start() { }

	[IDTag(1)]
	// RVA: 0x1B46E34 Offset: 0x1B46E34 VA: 0x1B46E34
	public void Init(CSSharedAvatarData aData, AvatarLookAtData ldata, int uiType = -1, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x1B47448 Offset: 0x1B47448 VA: 0x1B47448
	private static bool Contains(uint[] array, uint val) { }

	[IDTag(0)]
	// RVA: 0x1B474E0 Offset: 0x1B474E0 VA: 0x1B474E0
	public void Init(bool enable) { }

	// RVA: 0x1B4787C Offset: 0x1B4787C VA: 0x1B4787C
	private void InitHeadParams() { }

	// RVA: 0x1B47B14 Offset: 0x1B47B14 VA: 0x1B47B14
	private void InitHeadCurve(ref AnimationCurve AngleToSpeed) { }

	// RVA: 0x1B47DD8 Offset: 0x1B47DD8 VA: 0x1B47DD8
	private void LateUpdate() { }

	// RVA: 0x1B47EFC Offset: 0x1B47EFC VA: 0x1B47EFC
	private bool CheckAnimState() { }

	// RVA: 0x1B48000 Offset: 0x1B48000 VA: 0x1B48000
	private void UpdateHeadState(LobbyAvatarLookAtComponent.HeadParam p, LobbyAvatarLookAtComponent.HeadState s, bool animStateOk, float characterY) { }

	// RVA: 0x1B479AC Offset: 0x1B479AC VA: 0x1B479AC
	private void UpdateHeadStateInstant() { }

	// RVA: 0x1B484DC Offset: 0x1B484DC VA: 0x1B484DC
	private float UpdateBaseState(LobbyAvatarLookAtComponent.BaseParam p, LobbyAvatarLookAtComponent.BaseState s, bool animStateOk, float localEulerAngle, bool isHead) { }

	// RVA: 0x1B48848 Offset: 0x1B48848 VA: 0x1B48848
	private static void LerpToTargetByCurve(ref float cur, ref float tar, float scale, AnimationCurve angleToSpeed) { }

	// RVA: 0x1B489D8 Offset: 0x1B489D8 VA: 0x1B489D8
	private static void LerpToTarget(ref float cur, ref float tar, float step) { }

	// RVA: 0x1B482D8 Offset: 0x1B482D8 VA: 0x1B482D8
	private static void RotateTransform(Transform tr, float angle) { }

	// RVA: 0x1B48A98 Offset: 0x1B48A98 VA: 0x1B48A98
	public void .ctor() { }

	// RVA: 0x1B48AD4 Offset: 0x1B48AD4 VA: 0x1B48AD4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class BaseParam // TypeDefIndex: 15915
{

	// Fields
	[Range(-90, 0)]
	public float angleMin; // 0x10
	[Range(0, 90)]
	public float angleMax; // 0x14
	[Range(-90, 90)]
	public float angleInMin; // 0x18
	[Range(-90, 90)]
	public float angleInMax; // 0x1C
	public float turnSpeed; // 0x20
	public float inLerpSpeed; // 0x24
	public float NewFrameAngleWeight; // 0x28
	public bool UseSpeedCurve; // 0x2C
	public AnimationCurve AngleToSpeed; // 0x30

	// Methods

	// RVA: 0x1B48B68 Offset: 0x1B48B68 VA: 0x1B48B68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class HeadParam : LobbyAvatarLookAtComponent.BaseParam // TypeDefIndex: 15916
{

	// Fields
	[Range(0, 1)]
	public float neckRatio; // 0x38

	// Methods

	// RVA: 0x1B47AD4 Offset: 0x1B47AD4 VA: 0x1B47AD4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BaseState // TypeDefIndex: 15917
{

	// Fields
	public int m_LastFrame; // 0x10
	public float m_LastFrameAngles; // 0x14
	public float m_lastAngle; // 0x18
	public float m_curAngle; // 0x1C

	// Methods

	// RVA: 0x1B48B9C Offset: 0x1B48B9C VA: 0x1B48B9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HeadState : LobbyAvatarLookAtComponent.BaseState // TypeDefIndex: 15918
{

	// Fields
	public float m_curNeck; // 0x20
	public float m_tarNeck; // 0x24
	public float m_curSpine1; // 0x28
	public float m_tarSpine1; // 0x2C

	// Methods

	// RVA: 0x1B47DD0 Offset: 0x1B47DD0 VA: 0x1B47DD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EyesState : LobbyAvatarLookAtComponent.BaseState // TypeDefIndex: 15919
{

	// Fields
	public float m_curEye; // 0x20
	public float m_tarEye; // 0x24

	// Methods

	// RVA: 0x1B48BA4 Offset: 0x1B48BA4 VA: 0x1B48BA4
	public void .ctor() { }
}
