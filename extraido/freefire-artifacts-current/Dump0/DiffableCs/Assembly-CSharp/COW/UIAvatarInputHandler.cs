// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarInputHandler : MonoBehaviour // TypeDefIndex: 15940
{

	// Fields
	public float PanMovementSensitivity; // 0x20
	public float RotateSensitivity; // 0x24
	public bool UseReference; // 0x28
	public Vector3 ReferencePoint; // 0x2C
	private float CurrentPanAngle; // 0x38
	private Vector2 lastTouchPos; // 0x3C
	private Vector2 tempLastTouchPos; // 0x44
	public bool InputEnable; // 0x4C
	public bool IngoreUICheck; // 0x4D
	private const string TargetAreaName = "AvatarRotateTouchArea";
	private UIMaleAvatar m_avatar; // 0x50
	private Camera m_InputDetectCamera; // 0x58
	private bool EnableInHDStandLobby; // 0x60

	// Properties
	private Camera InputDetectCamera { get; set; }

	// Methods

	// RVA: 0x1B52F38 Offset: 0x1B52F38 VA: 0x1B52F38
	private Camera get_InputDetectCamera() { }

	// RVA: 0x1B53098 Offset: 0x1B53098 VA: 0x1B53098
	public void set_InputDetectCamera(Camera value) { }

	// RVA: 0x1B53100 Offset: 0x1B53100 VA: 0x1B53100
	public void SetAvatar(UIMaleAvatar ava) { }

	// RVA: 0x1B53168 Offset: 0x1B53168 VA: 0x1B53168
	private bool CheckCanMove() { }

	// RVA: 0x1B53244 Offset: 0x1B53244 VA: 0x1B53244
	private void Start() { }

	// RVA: 0x1B53530 Offset: 0x1B53530 VA: 0x1B53530
	private void OnDestroy() { }

	// RVA: 0x1B538A8 Offset: 0x1B538A8 VA: 0x1B538A8
	public void SetLastTouchPos() { }

	// RVA: 0x1B53910 Offset: 0x1B53910 VA: 0x1B53910
	public void SetUseReference(bool reference, Vector3 point) { }

	// RVA: 0x1B539A8 Offset: 0x1B539A8 VA: 0x1B539A8
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x1B542C8 Offset: 0x1B542C8 VA: 0x1B542C8
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x1B549A8 Offset: 0x1B549A8 VA: 0x1B549A8
	private void Update() { }

	// RVA: 0x1B53D94 Offset: 0x1B53D94 VA: 0x1B53D94
	public static bool IsOverGUIElements(Vector2 screenPosition) { }

	// RVA: 0x1B53F00 Offset: 0x1B53F00 VA: 0x1B53F00
	private bool IsMatchMakingOrRoomHangUpDragging() { }

	// RVA: 0x1B53C98 Offset: 0x1B53C98 VA: 0x1B53C98
	private bool IsAdminAbuseEntryDragging() { }

	// RVA: 0x1B54058 Offset: 0x1B54058 VA: 0x1B54058
	private void RotateAvatar(float angle, float angledelta = 0) { }

	// RVA: 0x1B54CAC Offset: 0x1B54CAC VA: 0x1B54CAC
	public void ResetPreviewAvatar() { }

	// RVA: 0x1B54D20 Offset: 0x1B54D20 VA: 0x1B54D20
	public void SetAvatarRotation(float rotateY, bool offsetParentY = false) { }

	// RVA: 0x1B54E08 Offset: 0x1B54E08 VA: 0x1B54E08
	public void ResetAvatarRatation(float angle) { }

	// RVA: 0x1B54F04 Offset: 0x1B54F04 VA: 0x1B54F04
	public void ResetAvatarRotation() { }

	// RVA: 0x1B54F98 Offset: 0x1B54F98 VA: 0x1B54F98
	public void ResetAvatarInput() { }

	// RVA: 0x1B5509C Offset: 0x1B5509C VA: 0x1B5509C
	public float GetCurrentPanAngle() { }

	// RVA: 0x1B54444 Offset: 0x1B54444 VA: 0x1B54444
	private bool CheckIsTouchAvatar(Vector2 touchPos) { }

	// RVA: 0x1B546BC Offset: 0x1B546BC VA: 0x1B546BC
	private void OnTouchAvatar() { }

	// RVA: 0x1B549FC Offset: 0x1B549FC VA: 0x1B549FC
	public void FluxWindSet() { }

	// RVA: 0x1B54774 Offset: 0x1B54774 VA: 0x1B54774
	private void LogNotSelfProfileAvatarClick() { }

	// RVA: 0x1B550F4 Offset: 0x1B550F4 VA: 0x1B550F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 15939
{

	// Fields
	public int value__; // 0x0
	public const UIAvatarInputHandler.MouseButton Left = 0;
	public const UIAvatarInputHandler.MouseButton Right = 1;
	public const UIAvatarInputHandler.MouseButton Middle = 2;
	public const UIAvatarInputHandler.MouseButton None = 3;
}
