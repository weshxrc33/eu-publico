// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDDisplayInputHandler : MonoBehaviour // TypeDefIndex: 16854
{

	// Fields
	public float PanMovementSensitivity; // 0x20
	public float RotateSensitivity; // 0x24
	public float CurrentPanAngle; // 0x28
	private Vector2 lastTouchPos; // 0x2C
	private UIHDStandLobbyManager.HDLobbyState m_LobbyState; // 0x34
	private bool m_AutoRotateSwitchOn; // 0x38
	private float m_AutoRotateSpeed; // 0x3C
	private UIHDDisplayInputHandler.ERotateAxis m_RotateAxis; // 0x40
	private bool m_AutoRotateOn; // 0x44
	private bool m_IsFingerDown; // 0x45

	// Methods

	// RVA: 0x1F6BD5C Offset: 0x1F6BD5C VA: 0x1F6BD5C
	public void SetData(UIHDStandLobbyManager.HDLobbyState lobbyState, bool autoRotateSwitchOn, bool autoRotateOn, float autoRotateSpeed, UIHDDisplayInputHandler.ERotateAxis axis) { }

	// RVA: 0x1F6C064 Offset: 0x1F6C064 VA: 0x1F6C064
	private void OnDisplayObjectAutoRotateChanged(int value, bool flag1) { }

	// RVA: 0x1F6C0EC Offset: 0x1F6C0EC VA: 0x1F6C0EC
	private void Start() { }

	// RVA: 0x1F6C448 Offset: 0x1F6C448 VA: 0x1F6C448
	private void OnDestroy() { }

	// RVA: 0x1F6C830 Offset: 0x1F6C830 VA: 0x1F6C830
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x1F6CE78 Offset: 0x1F6CE78 VA: 0x1F6CE78
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x1F6CF7C Offset: 0x1F6CF7C VA: 0x1F6CF7C
	private void FingerUp(LeanFinger finger) { }

	// RVA: 0x1F6D068 Offset: 0x1F6D068 VA: 0x1F6D068
	private void Update() { }

	// RVA: 0x1F6D134 Offset: 0x1F6D134 VA: 0x1F6D134
	private void AutoRotateOneFrame() { }

	// RVA: 0x1F6D23C Offset: 0x1F6D23C VA: 0x1F6D23C
	public void SaveCurrentPanAngle(float angle) { }

	// RVA: 0x1F6CD00 Offset: 0x1F6CD00 VA: 0x1F6CD00
	private void RotateItem() { }

	// RVA: 0x1F6CBA0 Offset: 0x1F6CBA0 VA: 0x1F6CBA0
	public bool CheckOnUIClick() { }

	// RVA: 0x1F6CA9C Offset: 0x1F6CA9C VA: 0x1F6CA9C
	private bool IsAdminAbuseEntryDragging() { }

	// RVA: 0x1F6D2BC Offset: 0x1F6D2BC VA: 0x1F6D2BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 16852
{

	// Fields
	public int value__; // 0x0
	public const UIHDDisplayInputHandler.MouseButton Left = 0;
	public const UIHDDisplayInputHandler.MouseButton Right = 1;
	public const UIHDDisplayInputHandler.MouseButton Middle = 2;
	public const UIHDDisplayInputHandler.MouseButton None = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERotateAxis // TypeDefIndex: 16853
{

	// Fields
	public int value__; // 0x0
	public const UIHDDisplayInputHandler.ERotateAxis X = 0;
	public const UIHDDisplayInputHandler.ERotateAxis Y = 1;
	public const UIHDDisplayInputHandler.ERotateAxis Z = 2;
}
