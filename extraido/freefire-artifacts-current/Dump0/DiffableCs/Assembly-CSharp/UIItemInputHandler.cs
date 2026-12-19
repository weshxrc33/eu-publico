// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIItemInputHandler : MonoBehaviour // TypeDefIndex: 473
{

	// Fields
	public float PanMovementSensitivity; // 0x20
	public float RotateSensitivity; // 0x24
	private float CurrentPanAngle; // 0x28
	private Vector2 lastTouchPos; // 0x2C
	private Vector2 tempLastTouchPos; // 0x34
	public bool InputEnable; // 0x3C
	private const string TargetAreaName = "ItemRotateTouchArea";
	private const string PetIgnoreName = "PetIgnoreArea";
	private UIItemRotateType m_CurrentRotateType; // 0x40
	private Vector3 m_RefencePoint; // 0x44
	protected bool m_IsRotating; // 0x50

	// Methods

	// RVA: 0x35407E4 Offset: 0x35407E4 VA: 0x35407E4 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x3540970 Offset: 0x3540970 VA: 0x3540970 Slot: 5
	protected virtual void OnEnable() { }

	// RVA: 0x3540C14 Offset: 0x3540C14 VA: 0x3540C14 Slot: 6
	protected virtual void OnDisable() { }

	// RVA: 0x3540E94 Offset: 0x3540E94 VA: 0x3540E94 Slot: 7
	protected virtual void OnDestroy() { }

	// RVA: 0x3541080 Offset: 0x3541080 VA: 0x3541080
	public void SetRotateType(UIItemRotateType type) { }

	// RVA: 0x3541088 Offset: 0x3541088 VA: 0x3541088
	public void SetRefencePoint(Vector3 point) { }

	// RVA: 0x3541094 Offset: 0x3541094 VA: 0x3541094
	public void SetLastTouchPos() { }

	// RVA: 0x35410AC Offset: 0x35410AC VA: 0x35410AC
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x3541618 Offset: 0x3541618 VA: 0x3541618
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x3541680 Offset: 0x3541680 VA: 0x3541680
	private void FingerUp(LeanFinger finger) { }

	// RVA: 0x35416C8 Offset: 0x35416C8 VA: 0x35416C8
	private void Update() { }

	// RVA: 0x35414EC Offset: 0x35414EC VA: 0x35414EC
	private void RotateItemByOffset(float offsetpos) { }

	// RVA: 0x35416CC Offset: 0x35416CC VA: 0x35416CC Slot: 8
	protected virtual void OnRotateEnd() { }

	// RVA: 0x35416D0 Offset: 0x35416D0 VA: 0x35416D0 Slot: 9
	public virtual bool IsTargetArea(Vector2 screenPosition) { }

	// RVA: 0x354156C Offset: 0x354156C VA: 0x354156C
	private void RotatePointItem(Vector3 point, float angle) { }

	// RVA: 0x3541804 Offset: 0x3541804 VA: 0x3541804
	public void EnableInput(bool v) { }

	// RVA: 0x354180C Offset: 0x354180C VA: 0x354180C
	public void ResetPetInput() { }

	// RVA: 0x3541864 Offset: 0x3541864 VA: 0x3541864
	public bool CheckOnUIClick() { }

	// RVA: 0x35419D0 Offset: 0x35419D0 VA: 0x35419D0
	public static bool CheckOnPetUIClick() { }

	// RVA: 0x35413C0 Offset: 0x35413C0 VA: 0x35413C0
	private bool IsMatchMakingOrRoomHangUpDragging() { }

	// RVA: 0x35412F4 Offset: 0x35412F4 VA: 0x35412F4
	private bool IsAdminAbuseEntryDragging() { }

	// RVA: 0x3541B74 Offset: 0x3541B74 VA: 0x3541B74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 472
{

	// Fields
	public int value__; // 0x0
	public const UIItemInputHandler.MouseButton Left = 0;
	public const UIItemInputHandler.MouseButton Right = 1;
	public const UIItemInputHandler.MouseButton Middle = 2;
	public const UIItemInputHandler.MouseButton None = 3;
}
