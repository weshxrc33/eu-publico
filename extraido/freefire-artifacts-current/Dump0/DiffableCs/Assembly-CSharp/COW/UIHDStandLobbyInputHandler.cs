// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDStandLobbyInputHandler : MonoBehaviour // TypeDefIndex: 16876
{

	// Fields
	private readonly string MouseHorizontalAxisName; // 0x20
	private readonly string MouseVerticalAxisName; // 0x28
	private readonly string MouseScrollAxisName; // 0x30
	public float PanMovementSensitivity; // 0x38
	private Vector2 m_LastTouchPos; // 0x3C
	private Vector2 m_DownTouchPos; // 0x44
	private float m_LastRotationAngle; // 0x4C
	private Vector3 m_MouseTouchStartPoint; // 0x50
	private bool m_InputEnable; // 0x5C
	private float m_DownTime; // 0x60
	private float m_LastGotoYardTime; // 0x64
	private Vector3 _position; // 0x68
	private Quaternion _rotation; // 0x74
	public Transform _avatarTransform; // 0x88
	private UIMaleAvatar m_avatar; // 0x90
	public Transform m_petTransform; // 0x98
	private int m_fingerIndex; // 0xA0
	private UIHDStandLobbyInputHandler.RotateType m_CurrentRotateType; // 0xA4
	private float m_DpiFactor; // 0xA8
	private const float IPHONE_DPI = 326;
	private Coroutine m_CameraReducer; // 0xB0

	// Properties
	private bool InputEnable { get; set; }

	// Methods

	// RVA: 0x1F7A3EC Offset: 0x1F7A3EC VA: 0x1F7A3EC
	private void set_InputEnable(bool value) { }

	// RVA: 0x1F7A454 Offset: 0x1F7A454 VA: 0x1F7A454
	private bool get_InputEnable() { }

	// RVA: 0x1F7A508 Offset: 0x1F7A508 VA: 0x1F7A508
	private void Awake() { }

	// RVA: 0x1F7A5A4 Offset: 0x1F7A5A4 VA: 0x1F7A5A4
	private void Start() { }

	// RVA: 0x1F7A8F0 Offset: 0x1F7A8F0 VA: 0x1F7A8F0
	private void OnDestroy() { }

	// RVA: 0x1F7AC64 Offset: 0x1F7AC64 VA: 0x1F7AC64
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x1F7B6EC Offset: 0x1F7B6EC VA: 0x1F7B6EC
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x1F7BC44 Offset: 0x1F7BC44 VA: 0x1F7BC44
	private void FingerUp(LeanFinger finger) { }

	// RVA: 0x1F7BDE8 Offset: 0x1F7BDE8 VA: 0x1F7BDE8
	private void LateUpdate() { }

	// RVA: 0x1F7B1BC Offset: 0x1F7B1BC VA: 0x1F7B1BC
	public static bool IsOverGUIElements(Vector2 screenPosition) { }

	// RVA: 0x1F7B538 Offset: 0x1F7B538 VA: 0x1F7B538
	private void RotateLobbyScene(float angledelta = 0) { }

	// RVA: 0x1F7C190 Offset: 0x1F7C190 VA: 0x1F7C190
	public void SetEnableState(bool flag) { }

	// RVA: 0x1F7B838 Offset: 0x1F7B838 VA: 0x1F7B838
	private bool CheckIsTouchAvatar(Vector2 touchPos) { }

	// RVA: 0x1F7B0B8 Offset: 0x1F7B0B8 VA: 0x1F7B0B8
	private bool IsAdminAbuseEntryDragging() { }

	[IteratorStateMachine]
	// RVA: 0x1F7BD20 Offset: 0x1F7BD20 VA: 0x1F7BD20
	private IEnumerator MoveReducer(float speed) { }

	// RVA: 0x1F7C5AC Offset: 0x1F7C5AC VA: 0x1F7C5AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RotateType // TypeDefIndex: 16873
{

	// Fields
	public int value__; // 0x0
	public const UIHDStandLobbyInputHandler.RotateType None = 0;
	public const UIHDStandLobbyInputHandler.RotateType Scene = 1;
	public const UIHDStandLobbyInputHandler.RotateType Avatar = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 16874
{

	// Fields
	public int value__; // 0x0
	public const UIHDStandLobbyInputHandler.MouseButton Left = 0;
	public const UIHDStandLobbyInputHandler.MouseButton Right = 1;
	public const UIHDStandLobbyInputHandler.MouseButton Middle = 2;
	public const UIHDStandLobbyInputHandler.MouseButton None = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveReducer>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16875
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float speed; // 0x20
	public UIHDStandLobbyInputHandler <>4__this; // 0x28
	private int <direction>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F7C580 Offset: 0x1F7C580 VA: 0x1F7C580
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F7C700 Offset: 0x1F7C700 VA: 0x1F7C700 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F7C704 Offset: 0x1F7C704 VA: 0x1F7C704 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F7C914 Offset: 0x1F7C914 VA: 0x1F7C914 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F7C91C Offset: 0x1F7C91C VA: 0x1F7C91C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F7C95C Offset: 0x1F7C95C VA: 0x1F7C95C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
