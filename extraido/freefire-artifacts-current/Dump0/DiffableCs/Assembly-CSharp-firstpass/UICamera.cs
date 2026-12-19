// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Event System (UICamera)")]
[RequireComponent]
public class UICamera : MonoBehaviour // TypeDefIndex: 41763
{

	// Fields
	public static BetterList<UICamera> list; // 0x0
	public static UICamera.GetKeyStateFunc GetKeyDown; // 0x8
	public static UICamera.GetKeyStateFunc GetKeyUp; // 0x10
	public static UICamera.GetKeyStateFunc GetKey; // 0x18
	public static UICamera.GetAxisFunc GetAxis; // 0x20
	public static UICamera.GetAnyKeyFunc GetAnyKeyDown; // 0x28
	public static UICamera.GetMouseDelegate GetMouse; // 0x30
	public static UICamera.GetTouchDelegate GetTouch; // 0x38
	public static UICamera.RemoveTouchDelegate RemoveTouch; // 0x40
	public static UICamera.OnScreenResize onScreenResize; // 0x48
	public static List<UIAnchor> screenResizeAnchors; // 0x50
	public static List<UIStretch> screenResizeStretches; // 0x58
	public UICamera.EventType eventType; // 0x20
	public bool eventsGoToColliders; // 0x24
	public LayerMask eventReceiverMask; // 0x28
	public UICamera.ProcessEventsIn processEventsIn; // 0x2C
	public bool debug; // 0x30
	public bool useMouse; // 0x31
	public bool useTouch; // 0x32
	public bool allowMultiTouch; // 0x33
	public bool useKeyboard; // 0x34
	public bool useController; // 0x35
	public bool stickyTooltip; // 0x36
	public float tooltipDelay; // 0x38
	public bool longPressTooltip; // 0x3C
	public float mouseDragThreshold; // 0x40
	public float mouseClickThreshold; // 0x44
	public float touchDragThreshold; // 0x48
	public float touchClickThreshold; // 0x4C
	public float rangeDistance; // 0x50
	public string horizontalAxisName; // 0x58
	public string verticalAxisName; // 0x60
	public string horizontalPanAxisName; // 0x68
	public string verticalPanAxisName; // 0x70
	public string scrollAxisName; // 0x78
	public bool commandClick; // 0x80
	public KeyCode submitKey0; // 0x84
	public KeyCode submitKey1; // 0x88
	public KeyCode cancelKey0; // 0x8C
	public KeyCode cancelKey1; // 0x90
	public bool autoHideCursor; // 0x94
	public static UICamera.OnCustomInput onCustomInput; // 0x60
	public static bool showTooltips; // 0x68
	public static bool ignoreControllerInput; // 0x69
	private static bool mDisableController; // 0x6A
	private static Vector2 mLastPos; // 0x6C
	public static Vector3 lastWorldPosition; // 0x74
	public static RaycastHit lastHit; // 0x80
	public static UICamera current; // 0xB0
	public static Camera currentCamera; // 0xB8
	public static UICamera.OnSchemeChange onSchemeChange; // 0xC0
	private static UICamera.ControlScheme mLastScheme; // 0xC8
	public static int currentTouchID; // 0xCC
	private static KeyCode mCurrentKey; // 0xD0
	public static UICamera.MouseOrTouch currentTouch; // 0xD8
	private static bool mInputFocus; // 0xE0
	private static GameObject mGenericHandler; // 0xE8
	public static GameObject fallThrough; // 0xF0
	public static UICamera.VoidDelegate onClick; // 0xF8
	public static UICamera.VoidDelegate onDoubleClick; // 0x100
	public static UICamera.BoolDelegate onHover; // 0x108
	public static UICamera.BoolDelegate onPress; // 0x110
	public static UICamera.BoolDelegate onSelect; // 0x118
	public static UICamera.FloatDelegate onScroll; // 0x120
	public static UICamera.VectorDelegate onDrag; // 0x128
	public static UICamera.VoidDelegate onDragStart; // 0x130
	public static UICamera.ObjectDelegate onDragOver; // 0x138
	public static UICamera.ObjectDelegate onDragOut; // 0x140
	public static UICamera.VoidDelegate onDragEnd; // 0x148
	public static UICamera.ObjectDelegate onDrop; // 0x150
	public static UICamera.KeyCodeDelegate onKey; // 0x158
	public static UICamera.KeyCodeDelegate onNavigate; // 0x160
	public static UICamera.VectorDelegate onPan; // 0x168
	public static UICamera.BoolDelegate onTooltip; // 0x170
	public static UICamera.MoveDelegate onMouseMove; // 0x178
	private static UICamera.MouseOrTouch[] mMouse; // 0x180
	public static UICamera.MouseOrTouch controller; // 0x188
	public static List<UICamera.MouseOrTouch> activeTouches; // 0x190
	public static List<UICamera.MouseOrTouch> recycleTouches; // 0x198
	private static List<int> mTouchIDs; // 0x1A0
	private static int mWidth; // 0x1A8
	private static int mHeight; // 0x1AC
	private static GameObject mTooltip; // 0x1B0
	private Camera mCam; // 0x98
	private static float mTooltipTime; // 0x1B8
	private float mNextRaycast; // 0xA0
	public static bool isDragging; // 0x1BC
	private static GameObject mRayHitObject; // 0x1C0
	private static GameObject mHover; // 0x1C8
	private static GameObject mSelected; // 0x1D0
	public bool isMainCamera; // 0xA4
	private static UICamera.DepthEntry mHit; // 0x1D8
	private static BetterList<UICamera.DepthEntry> mHits; // 0x220
	private static int s_hitCacheSize; // 0x228
	private static RaycastHit[] m_HitResults; // 0x230
	private static bool s_raycastHitOverflowReported; // 0x238
	private static Plane m2DPlane; // 0x23C
	private static float mNextEvent; // 0x24C
	private static int mNotifying; // 0x250
	public static int LastNotifyFrame; // 0x254
	private static int mUpdateFrame; // 0x258
	private static bool mUsingTouchEvents; // 0x25C
	public static UICamera.GetTouchCountCallback GetInputTouchCount; // 0x260
	public static UICamera.GetTouchCallback GetInputTouch; // 0x268
	private RenderUIToMainCam m_RenderUIToMainCam; // 0xA8

	// Properties
	[Obsolete("Use new OnDragStart / OnDragOver / OnDragOut / OnDragEnd events instead")]
	public bool stickyPress { get; }
	public static bool disableController { get; set; }
	[Obsolete("Use lastEventPosition instead. It handles controller input properly.")]
	public static Vector2 lastTouchPosition { get; set; }
	public static Vector2 lastEventPosition { get; set; }
	public static UICamera first { get; }
	public static UICamera.ControlScheme currentScheme { get; set; }
	public static KeyCode currentKey { get; set; }
	public static Ray currentRay { get; }
	public static bool inputHasFocus { get; }
	[Obsolete("Use delegates instead such as UICamera.onClick, UICamera.onHover, etc.")]
	public static GameObject genericEventHandler { get; set; }
	private bool handlesEvents { get; }
	public Camera cachedCamera { get; }
	public static GameObject tooltipObject { get; }
	public static bool isOverUI { get; }
	public static GameObject hoveredObject { get; set; }
	public static GameObject controllerNavigationObject { get; set; }
	public static GameObject selectedObject { get; set; }
	[Obsolete("Use either 'CountInputSources()' or 'activeTouches.Count'")]
	public static int touchCount { get; }
	public static int dragCount { get; }
	public static Camera mainCamera { get; }
	public static UICamera eventHandler { get; }

	// Methods

	// RVA: 0x15026D4 Offset: 0x15026D4 VA: 0x15026D4
	public bool get_stickyPress() { }

	// RVA: 0x15026DC Offset: 0x15026DC VA: 0x15026DC
	public static bool get_disableController() { }

	// RVA: 0x1502758 Offset: 0x1502758 VA: 0x1502758
	public static void set_disableController(bool value) { }

	// RVA: 0x15027E4 Offset: 0x15027E4 VA: 0x15027E4
	public static Vector2 get_lastTouchPosition() { }

	// RVA: 0x1502860 Offset: 0x1502860 VA: 0x1502860
	public static void set_lastTouchPosition(Vector2 value) { }

	// RVA: 0x15028F0 Offset: 0x15028F0 VA: 0x15028F0
	public static Vector2 get_lastEventPosition() { }

	// RVA: 0x1502E8C Offset: 0x1502E8C VA: 0x1502E8C
	public static void set_lastEventPosition(Vector2 value) { }

	// RVA: 0x1502F1C Offset: 0x1502F1C VA: 0x1502F1C
	public static UICamera get_first() { }

	// RVA: 0x1502AA4 Offset: 0x1502AA4 VA: 0x1502AA4
	public static UICamera.ControlScheme get_currentScheme() { }

	// RVA: 0x150300C Offset: 0x150300C VA: 0x150300C
	public static void set_currentScheme(UICamera.ControlScheme value) { }

	// RVA: 0x1503384 Offset: 0x1503384 VA: 0x1503384
	public static KeyCode get_currentKey() { }

	// RVA: 0x15030E0 Offset: 0x15030E0 VA: 0x15030E0
	public static void set_currentKey(KeyCode value) { }

	// RVA: 0x1503470 Offset: 0x1503470 VA: 0x1503470
	public static Ray get_currentRay() { }

	// RVA: 0x150361C Offset: 0x150361C VA: 0x150361C
	public static bool get_inputHasFocus() { }

	// RVA: 0x1503760 Offset: 0x1503760 VA: 0x1503760
	public static GameObject get_genericEventHandler() { }

	// RVA: 0x15037DC Offset: 0x15037DC VA: 0x15037DC
	public static void set_genericEventHandler(GameObject value) { }

	// RVA: 0x1503848 Offset: 0x1503848 VA: 0x1503848
	private bool get_handlesEvents() { }

	// RVA: 0x1503AC8 Offset: 0x1503AC8 VA: 0x1503AC8
	public Camera get_cachedCamera() { }

	// RVA: 0x1503BB0 Offset: 0x1503BB0 VA: 0x1503BB0
	public static GameObject get_tooltipObject() { }

	// RVA: 0x1503C2C Offset: 0x1503C2C VA: 0x1503C2C
	public static bool get_isOverUI() { }

	// RVA: 0x1502C9C Offset: 0x1502C9C VA: 0x1502C9C
	public static GameObject get_hoveredObject() { }

	// RVA: 0x15041E4 Offset: 0x15041E4 VA: 0x15041E4
	public static void set_hoveredObject(GameObject value) { }

	// RVA: 0x1505158 Offset: 0x1505158 VA: 0x1505158
	public static GameObject get_controllerNavigationObject() { }

	// RVA: 0x150563C Offset: 0x150563C VA: 0x150563C
	public static void set_controllerNavigationObject(GameObject value) { }

	// RVA: 0x1505884 Offset: 0x1505884 VA: 0x1505884
	public static GameObject get_selectedObject() { }

	// RVA: 0x15059E0 Offset: 0x15059E0 VA: 0x15059E0
	public static void set_selectedObject(GameObject value) { }

	// RVA: 0x1506200 Offset: 0x1506200 VA: 0x1506200
	public static bool IsPressed(GameObject go) { }

	// RVA: 0x1506504 Offset: 0x1506504 VA: 0x1506504
	public static int get_touchCount() { }

	// RVA: 0x150656C Offset: 0x150656C VA: 0x150656C
	public static int CountInputSources() { }

	// RVA: 0x15067A8 Offset: 0x15067A8 VA: 0x15067A8
	public static int get_dragCount() { }

	// RVA: 0x15069E4 Offset: 0x15069E4 VA: 0x15069E4
	public static Camera get_mainCamera() { }

	// RVA: 0x150391C Offset: 0x150391C VA: 0x150391C
	public static UICamera get_eventHandler() { }

	// RVA: 0x1506ACC Offset: 0x1506ACC VA: 0x1506ACC
	private static int CompareFunc(UICamera a, UICamera b) { }

	// RVA: 0x1506B90 Offset: 0x1506B90 VA: 0x1506B90
	private static Rigidbody FindRootRigidbody(Transform trans) { }

	// RVA: 0x1506CF4 Offset: 0x1506CF4 VA: 0x1506CF4
	private static Rigidbody2D FindRootRigidbody2D(Transform trans) { }

	// RVA: 0x1506E58 Offset: 0x1506E58 VA: 0x1506E58
	public static void Raycast(UICamera.MouseOrTouch touch) { }

	// RVA: 0x1509460 Offset: 0x1509460 VA: 0x1509460
	public static bool Raycast(Vector3 inPos, out GameObject hitObject) { }

	// RVA: 0x1509548 Offset: 0x1509548 VA: 0x1509548
	public static bool RayCastWithMultiHitObjects(Vector3 inPos, out List<GameObject> hitObjects) { }

	// RVA: 0x1509A38 Offset: 0x1509A38 VA: 0x1509A38
	private static int DepthEntryCompare(UICamera.DepthEntry r1, UICamera.DepthEntry r2) { }

	// RVA: 0x1507020 Offset: 0x1507020 VA: 0x1507020
	public static bool Raycast(Vector3 inPos) { }

	// RVA: 0x150996C Offset: 0x150996C VA: 0x150996C
	public static bool RayCastByUI3DWithAllHits(Vector3 inPos, out List<RaycastHit> allHits) { }

	// RVA: 0x1509D18 Offset: 0x1509D18 VA: 0x1509D18
	public static bool RayCastByUI3DWithAllHits(Vector3 inPos, UICamera sourceCamera, out List<RaycastHit> allHits) { }

	// RVA: 0x1509BA4 Offset: 0x1509BA4 VA: 0x1509BA4
	private static bool IsVisible(Vector3 worldPoint, GameObject go) { }

	// RVA: 0x1509A4C Offset: 0x1509A4C VA: 0x1509A4C
	private static bool IsVisible(ref UICamera.DepthEntry de) { }

	// RVA: 0x150AB2C Offset: 0x150AB2C VA: 0x150AB2C
	private static bool IsSuspendedHierarchy(GameObject go) { }

	// RVA: 0x150AC60 Offset: 0x150AC60 VA: 0x150AC60
	public static bool IsHighlighted(GameObject go) { }

	// RVA: 0x1504FEC Offset: 0x1504FEC VA: 0x1504FEC
	public static UICamera FindCameraForLayer(int layer) { }

	// RVA: 0x150AD34 Offset: 0x150AD34 VA: 0x150AD34
	private static int GetDirection(KeyCode up, KeyCode down) { }

	// RVA: 0x150AE60 Offset: 0x150AE60 VA: 0x150AE60
	private static int GetDirection(KeyCode up0, KeyCode up1, KeyCode down0, KeyCode down1) { }

	// RVA: 0x150B038 Offset: 0x150B038 VA: 0x150B038
	private static int GetDirection(string axis) { }

	// RVA: 0x1504D7C Offset: 0x1504D7C VA: 0x1504D7C
	public static void Notify(GameObject go, string funcName, object obj) { }

	// RVA: 0x150B1B8 Offset: 0x150B1B8 VA: 0x150B1B8
	public static void SetSkipCulling(bool skip) { }

	// RVA: 0x150B2F8 Offset: 0x150B2F8 VA: 0x150B2F8
	private void Awake() { }

	// RVA: 0x150B544 Offset: 0x150B544 VA: 0x150B544
	private void OnEnable() { }

	// RVA: 0x150B664 Offset: 0x150B664 VA: 0x150B664
	private void OnDisable() { }

	// RVA: 0x150B708 Offset: 0x150B708 VA: 0x150B708
	private void Start() { }

	// RVA: 0x150BA10 Offset: 0x150BA10 VA: 0x150BA10
	private void Update() { }

	// RVA: 0x150C17C Offset: 0x150C17C VA: 0x150C17C
	private void LateUpdate() { }

	// RVA: 0x150C6AC Offset: 0x150C6AC VA: 0x150C6AC
	private void OnPreCull() { }

	// RVA: 0x150C85C Offset: 0x150C85C VA: 0x150C85C
	public static int GetAllCullingMask() { }

	// RVA: 0x150BB04 Offset: 0x150BB04 VA: 0x150BB04
	private void ProcessEvents() { }

	// RVA: 0x150CFD0 Offset: 0x150CFD0 VA: 0x150CFD0
	public void ProcessMouse() { }

	// RVA: 0x150C99C Offset: 0x150C99C VA: 0x150C99C
	public void ProcessTouches() { }

	// RVA: 0x150EDBC Offset: 0x150EDBC VA: 0x150EDBC
	private void ProcessFakeTouches() { }

	// RVA: 0x150DB14 Offset: 0x150DB14 VA: 0x150DB14
	public void ProcessOthers() { }

	// RVA: 0x150F184 Offset: 0x150F184 VA: 0x150F184
	private bool CanSkipDrageNotify(GameObject go) { }

	// RVA: 0x150F250 Offset: 0x150F250 VA: 0x150F250
	private void ProcessPress(bool pressed, float click, float drag) { }

	// RVA: 0x1510408 Offset: 0x1510408 VA: 0x1510408
	private void ProcessRelease(bool isMouse, float drag) { }

	// RVA: 0x1510CDC Offset: 0x1510CDC VA: 0x1510CDC
	private bool HasCollider(GameObject go) { }

	// RVA: 0x150EA54 Offset: 0x150EA54 VA: 0x150EA54
	public void ProcessTouch(bool pressed, bool released) { }

	// RVA: 0x1510E6C Offset: 0x1510E6C VA: 0x1510E6C
	public static void CancelNextTooltip() { }

	// RVA: 0x1504A04 Offset: 0x1504A04 VA: 0x1504A04
	public static bool ShowTooltip(GameObject go) { }

	// RVA: 0x1503400 Offset: 0x1503400 VA: 0x1503400
	public static bool HideTooltip() { }

	// RVA: 0x1510EE8 Offset: 0x1510EE8 VA: 0x1510EE8
	public void EnableCachedCamera(bool enable) { }

	// RVA: 0x151100C Offset: 0x151100C VA: 0x151100C
	public bool IsCameraEnabled() { }

	// RVA: 0x1511134 Offset: 0x1511134 VA: 0x1511134
	public void ResetWidthAndHeight() { }

	// RVA: 0x15111B0 Offset: 0x15111B0 VA: 0x15111B0
	public void .ctor() { }

	// RVA: 0x15112BC Offset: 0x15112BC VA: 0x15112BC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum ControlScheme // TypeDefIndex: 41737
{

	// Fields
	public int value__; // 0x0
	public const UICamera.ControlScheme Mouse = 0;
	public const UICamera.ControlScheme Touch = 1;
	public const UICamera.ControlScheme Controller = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum ClickNotification // TypeDefIndex: 41738
{

	// Fields
	public int value__; // 0x0
	public const UICamera.ClickNotification None = 0;
	public const UICamera.ClickNotification Always = 1;
	public const UICamera.ClickNotification BasedOnDelta = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class MouseOrTouch // TypeDefIndex: 41739
{

	// Fields
	public KeyCode key; // 0x10
	public Vector2 pos; // 0x14
	public Vector2 lastPos; // 0x1C
	public Vector2 delta; // 0x24
	public Vector2 totalDelta; // 0x2C
	public Camera pressedCam; // 0x38
	public GameObject last; // 0x40
	public GameObject current; // 0x48
	public GameObject pressed; // 0x50
	public GameObject dragged; // 0x58
	public float pressTime; // 0x60
	public float clickTime; // 0x64
	public UICamera.ClickNotification clickNotification; // 0x68
	public bool touchBegan; // 0x6C
	public bool pressStarted; // 0x6D
	public bool dragStarted; // 0x6E
	public int ignoreDelta; // 0x70

	// Properties
	public float deltaTime { get; }
	public bool isOverUI { get; }

	// Methods

	// RVA: 0x1511BE8 Offset: 0x1511BE8 VA: 0x1511BE8
	public void Reset() { }

	// RVA: 0x1511CC8 Offset: 0x1511CC8 VA: 0x1511CC8
	public float get_deltaTime() { }

	// RVA: 0x1511CF4 Offset: 0x1511CF4 VA: 0x1511CF4
	public bool get_isOverUI() { }

	// RVA: 0x1511EA8 Offset: 0x1511EA8 VA: 0x1511EA8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum EventType // TypeDefIndex: 41740
{

	// Fields
	public int value__; // 0x0
	public const UICamera.EventType World_3D = 0;
	public const UICamera.EventType UI_3D = 1;
	public const UICamera.EventType World_2D = 2;
	public const UICamera.EventType UI_2D = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetKeyStateFunc : MulticastDelegate // TypeDefIndex: 41741
{

	// Methods

	// RVA: 0x1511F58 Offset: 0x1511F58 VA: 0x1511F58
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1511FFC Offset: 0x1511FFC VA: 0x1511FFC Slot: 13
	public virtual bool Invoke(KeyCode key);

	// RVA: 0x1512010 Offset: 0x1512010 VA: 0x1512010 Slot: 14
	public virtual IAsyncResult BeginInvoke(KeyCode key, AsyncCallback callback, object object);

	// RVA: 0x15120CC Offset: 0x15120CC VA: 0x15120CC Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetAxisFunc : MulticastDelegate // TypeDefIndex: 41742
{

	// Methods

	// RVA: 0x15121D4 Offset: 0x15121D4 VA: 0x15121D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1512288 Offset: 0x1512288 VA: 0x1512288 Slot: 13
	public virtual float Invoke(string name);

	// RVA: 0x151229C Offset: 0x151229C VA: 0x151229C Slot: 14
	public virtual IAsyncResult BeginInvoke(string name, AsyncCallback callback, object object);

	// RVA: 0x15122EC Offset: 0x15122EC VA: 0x15122EC Slot: 15
	public virtual float EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetAnyKeyFunc : MulticastDelegate // TypeDefIndex: 41743
{

	// Methods

	// RVA: 0x1512398 Offset: 0x1512398 VA: 0x1512398
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1512438 Offset: 0x1512438 VA: 0x1512438 Slot: 13
	public virtual bool Invoke();

	// RVA: 0x151244C Offset: 0x151244C VA: 0x151244C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x15124A4 Offset: 0x15124A4 VA: 0x15124A4 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetMouseDelegate : MulticastDelegate // TypeDefIndex: 41744
{

	// Methods

	// RVA: 0x1512548 Offset: 0x1512548 VA: 0x1512548
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x15125EC Offset: 0x15125EC VA: 0x15125EC Slot: 13
	public virtual UICamera.MouseOrTouch Invoke(int button);

	// RVA: 0x1512600 Offset: 0x1512600 VA: 0x1512600 Slot: 14
	public virtual IAsyncResult BeginInvoke(int button, AsyncCallback callback, object object);

	// RVA: 0x15126BC Offset: 0x15126BC VA: 0x15126BC Slot: 15
	public virtual UICamera.MouseOrTouch EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetTouchDelegate : MulticastDelegate // TypeDefIndex: 41745
{

	// Methods

	// RVA: 0x151274C Offset: 0x151274C VA: 0x151274C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x15127F0 Offset: 0x15127F0 VA: 0x15127F0 Slot: 13
	public virtual UICamera.MouseOrTouch Invoke(int id, bool createIfMissing);

	// RVA: 0x1512804 Offset: 0x1512804 VA: 0x1512804 Slot: 14
	public virtual IAsyncResult BeginInvoke(int id, bool createIfMissing, AsyncCallback callback, object object);

	// RVA: 0x15128E8 Offset: 0x15128E8 VA: 0x15128E8 Slot: 15
	public virtual UICamera.MouseOrTouch EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class RemoveTouchDelegate : MulticastDelegate // TypeDefIndex: 41746
{

	// Methods

	// RVA: 0x1512964 Offset: 0x1512964 VA: 0x1512964
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1512A08 Offset: 0x1512A08 VA: 0x1512A08 Slot: 13
	public virtual void Invoke(int id);

	// RVA: 0x1512A1C Offset: 0x1512A1C VA: 0x1512A1C Slot: 14
	public virtual IAsyncResult BeginInvoke(int id, AsyncCallback callback, object object);

	// RVA: 0x1512AD8 Offset: 0x1512AD8 VA: 0x1512AD8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnScreenResize : MulticastDelegate // TypeDefIndex: 41747
{

	// Methods

	// RVA: 0x1512B3C Offset: 0x1512B3C VA: 0x1512B3C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1512BDC Offset: 0x1512BDC VA: 0x1512BDC Slot: 13
	public virtual void Invoke();

	// RVA: 0x1512BF0 Offset: 0x1512BF0 VA: 0x1512BF0 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1512C48 Offset: 0x1512C48 VA: 0x1512C48 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum ProcessEventsIn // TypeDefIndex: 41748
{

	// Fields
	public int value__; // 0x0
	public const UICamera.ProcessEventsIn Update = 0;
	public const UICamera.ProcessEventsIn LateUpdate = 1;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnCustomInput : MulticastDelegate // TypeDefIndex: 41749
{

	// Methods

	// RVA: 0x1512CAC Offset: 0x1512CAC VA: 0x1512CAC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1512D4C Offset: 0x1512D4C VA: 0x1512D4C Slot: 13
	public virtual void Invoke();

	// RVA: 0x1512D60 Offset: 0x1512D60 VA: 0x1512D60 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1512DB8 Offset: 0x1512DB8 VA: 0x1512DB8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnSchemeChange : MulticastDelegate // TypeDefIndex: 41750
{

	// Methods

	// RVA: 0x1512E1C Offset: 0x1512E1C VA: 0x1512E1C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1512EBC Offset: 0x1512EBC VA: 0x1512EBC Slot: 13
	public virtual void Invoke();

	// RVA: 0x1512ED0 Offset: 0x1512ED0 VA: 0x1512ED0 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1512F28 Offset: 0x1512F28 VA: 0x1512F28 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class MoveDelegate : MulticastDelegate // TypeDefIndex: 41751
{

	// Methods

	// RVA: 0x1512FA4 Offset: 0x1512FA4 VA: 0x1512FA4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1513048 Offset: 0x1513048 VA: 0x1513048 Slot: 13
	public virtual void Invoke(Vector2 delta);

	// RVA: 0x151305C Offset: 0x151305C VA: 0x151305C Slot: 14
	public virtual IAsyncResult BeginInvoke(Vector2 delta, AsyncCallback callback, object object);

	// RVA: 0x1513118 Offset: 0x1513118 VA: 0x1513118 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class VoidDelegate : MulticastDelegate // TypeDefIndex: 41752
{

	// Methods

	// RVA: 0x15131A8 Offset: 0x15131A8 VA: 0x15131A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x151325C Offset: 0x151325C VA: 0x151325C Slot: 13
	public virtual void Invoke(GameObject go);

	// RVA: 0x1513270 Offset: 0x1513270 VA: 0x1513270 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, AsyncCallback callback, object object);

	// RVA: 0x15132C0 Offset: 0x15132C0 VA: 0x15132C0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class BoolDelegate : MulticastDelegate // TypeDefIndex: 41753
{

	// Methods

	// RVA: 0x1513360 Offset: 0x1513360 VA: 0x1513360
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x151341C Offset: 0x151341C VA: 0x151341C Slot: 13
	public virtual void Invoke(GameObject go, bool state);

	// RVA: 0x1513430 Offset: 0x1513430 VA: 0x1513430 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, bool state, AsyncCallback callback, object object);

	// RVA: 0x15134F4 Offset: 0x15134F4 VA: 0x15134F4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class FloatDelegate : MulticastDelegate // TypeDefIndex: 41754
{

	// Methods

	// RVA: 0x1513594 Offset: 0x1513594 VA: 0x1513594
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1513650 Offset: 0x1513650 VA: 0x1513650 Slot: 13
	public virtual void Invoke(GameObject go, float delta);

	// RVA: 0x1513664 Offset: 0x1513664 VA: 0x1513664 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, float delta, AsyncCallback callback, object object);

	// RVA: 0x1513728 Offset: 0x1513728 VA: 0x1513728 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class VectorDelegate : MulticastDelegate // TypeDefIndex: 41755
{

	// Methods

	// RVA: 0x15137D0 Offset: 0x15137D0 VA: 0x15137D0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x151388C Offset: 0x151388C VA: 0x151388C Slot: 13
	public virtual void Invoke(GameObject go, Vector2 delta);

	// RVA: 0x15138A0 Offset: 0x15138A0 VA: 0x15138A0 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, Vector2 delta, AsyncCallback callback, object object);

	// RVA: 0x1513964 Offset: 0x1513964 VA: 0x1513964 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class ObjectDelegate : MulticastDelegate // TypeDefIndex: 41756
{

	// Methods

	// RVA: 0x1513A04 Offset: 0x1513A04 VA: 0x1513A04
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1513AC0 Offset: 0x1513AC0 VA: 0x1513AC0 Slot: 13
	public virtual void Invoke(GameObject go, GameObject obj);

	// RVA: 0x1513AD4 Offset: 0x1513AD4 VA: 0x1513AD4 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, GameObject obj, AsyncCallback callback, object object);

	// RVA: 0x1513B30 Offset: 0x1513B30 VA: 0x1513B30 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class KeyCodeDelegate : MulticastDelegate // TypeDefIndex: 41757
{

	// Methods

	// RVA: 0x1513BD0 Offset: 0x1513BD0 VA: 0x1513BD0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1513C8C Offset: 0x1513C8C VA: 0x1513C8C Slot: 13
	public virtual void Invoke(GameObject go, KeyCode key);

	// RVA: 0x1513CA0 Offset: 0x1513CA0 VA: 0x1513CA0 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, KeyCode key, AsyncCallback callback, object object);

	// RVA: 0x1513D64 Offset: 0x1513D64 VA: 0x1513D64 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private struct DepthEntry // TypeDefIndex: 41758
{

	// Fields
	public int depth; // 0x0
	public RaycastHit hit; // 0x4
	public Vector3 point; // 0x30
	public GameObject go; // 0x40
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class Touch // TypeDefIndex: 41759
{

	// Fields
	public int fingerId; // 0x10
	public TouchPhase phase; // 0x14
	public Vector2 position; // 0x18
	public int tapCount; // 0x20

	// Methods

	// RVA: 0x1513DAC Offset: 0x1513DAC VA: 0x1513DAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetTouchCountCallback : MulticastDelegate // TypeDefIndex: 41760
{

	// Methods

	// RVA: 0x1513E1C Offset: 0x1513E1C VA: 0x1513E1C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1513EBC Offset: 0x1513EBC VA: 0x1513EBC Slot: 13
	public virtual int Invoke();

	// RVA: 0x1513ED0 Offset: 0x1513ED0 VA: 0x1513ED0 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1513F28 Offset: 0x1513F28 VA: 0x1513F28 Slot: 15
	public virtual int EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class GetTouchCallback : MulticastDelegate // TypeDefIndex: 41761
{

	// Methods

	// RVA: 0x1513FCC Offset: 0x1513FCC VA: 0x1513FCC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1514070 Offset: 0x1514070 VA: 0x1514070 Slot: 13
	public virtual UICamera.Touch Invoke(int index);

	// RVA: 0x1514084 Offset: 0x1514084 VA: 0x1514084 Slot: 14
	public virtual IAsyncResult BeginInvoke(int index, AsyncCallback callback, object object);

	// RVA: 0x1514140 Offset: 0x1514140 VA: 0x1514140 Slot: 15
	public virtual UICamera.Touch EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 41762
{

	// Fields
	public static readonly UICamera.<>c <>9; // 0x0
	public static BetterList.CompareFunc<UICamera.DepthEntry> <>9__178_0; // 0x8
	public static BetterList.CompareFunc<UICamera.DepthEntry> <>9__178_1; // 0x10

	// Methods

	// RVA: 0x151414C Offset: 0x151414C VA: 0x151414C
	private static void .cctor() { }

	// RVA: 0x15141B0 Offset: 0x15141B0 VA: 0x15141B0
	public void .ctor() { }

	// RVA: 0x15141B8 Offset: 0x15141B8 VA: 0x15141B8
	internal int <Raycast>b__178_0(UICamera.DepthEntry r1, UICamera.DepthEntry r2) { }

	// RVA: 0x15141C8 Offset: 0x15141C8 VA: 0x15141C8
	internal int <Raycast>b__178_1(UICamera.DepthEntry r1, UICamera.DepthEntry r2) { }

	// RVA: 0x15141D8 Offset: 0x15141D8 VA: 0x15141D8
	internal bool <.cctor>b__228_0(KeyCode key) { }

	// RVA: 0x1514268 Offset: 0x1514268 VA: 0x1514268
	internal bool <.cctor>b__228_1(KeyCode key) { }

	// RVA: 0x15142F8 Offset: 0x15142F8 VA: 0x15142F8
	internal bool <.cctor>b__228_2(KeyCode key) { }

	// RVA: 0x1514388 Offset: 0x1514388 VA: 0x1514388
	internal float <.cctor>b__228_3(string axis) { }

	// RVA: 0x1514428 Offset: 0x1514428 VA: 0x1514428
	internal UICamera.MouseOrTouch <.cctor>b__228_4(int button) { }

	// RVA: 0x15144C8 Offset: 0x15144C8 VA: 0x15144C8
	internal UICamera.MouseOrTouch <.cctor>b__228_5(int id, bool createIfMissing) { }

	// RVA: 0x15148C8 Offset: 0x15148C8 VA: 0x15148C8
	internal void <.cctor>b__228_6(int id) { }
}
