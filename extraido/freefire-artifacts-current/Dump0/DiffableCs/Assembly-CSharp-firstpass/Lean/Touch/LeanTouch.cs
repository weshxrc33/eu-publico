// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Lean.Touch
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class LeanTouch : MonoBehaviour // TypeDefIndex: 42101
{

	// Fields
	public static List<LeanTouch> Instances; // 0x0
	public static List<LeanFinger> Fingers; // 0x8
	public static List<LeanFinger> InactiveFingers; // 0x10
	public static Action<LeanFinger> OnFingerDown; // 0x18
	public static Action<LeanFinger> OnFingerSet; // 0x20
	public static Action<LeanFinger> OnFingerUp; // 0x28
	public static Action<LeanFinger> OnFingerTap; // 0x30
	public static Action<LeanFinger> OnFingerSwipe; // 0x38
	public static Action<List<LeanFinger>> OnGesture; // 0x40
	[Tooltip("This allows you to set how many seconds are required between a finger down/up for a tap to be registered")]
	public float TapThreshold; // 0x20
	public static float SM_TapThreshold; // 0x48
	[Tooltip("This allows you to set how many pixels of movement (relative to the ReferenceDpi) are required within the TapThreshold for a swipe to be triggered")]
	public float SwipeThreshold; // 0x24
	[Tooltip("This allows you to set the default DPI you want the input scaling to be based on")]
	public int ReferenceDpi; // 0x28
	[Tooltip("This allows you to set which layers your GUI is on, so it can be ignored by each finger")]
	public LayerMask GuiLayers; // 0x2C
	[Tooltip("This allows you to enable recording of finger movements")]
	public bool RecordFingers; // 0x30
	[Tooltip("This allows you to set the amount of pixels a finger must move for another snapshot to be stored")]
	public float RecordThreshold; // 0x34
	[Tooltip("This allows you to set the maximum amount of seconds that can be recorded, 0 = unlimited")]
	public float RecordLimit; // 0x38
	[Tooltip("This allows you to simulate multi touch inputs on devices that don't support them (e.g. desktop)")]
	public bool SimulateMultiFingers; // 0x3C
	[Tooltip("This allows you to set which key is required to simulate multi key twisting")]
	public KeyCode PinchTwistKey; // 0x40
	[Tooltip("This allows you to set which key is required to simulate multi key dragging")]
	public KeyCode MultiDragKey; // 0x44
	[Tooltip("This allows you to set which texture will be used to show the simulated fingers")]
	public Texture2D FingerTexture; // 0x48
	private static int highestMouseButton; // 0x4C
	private static List<LeanFinger> filteredFingers; // 0x50
	private static Dictionary<int, Vector2> m_dicFingerStartPosition; // 0x58
	private static GameObject OverlappedGo; // 0x60
	private static string OverlappedGuiName; // 0x68

	// Properties
	public static float CurrentTapThreshold { get; }
	public static LeanTouch Instance { get; }
	public static float ScalingFactor { get; }
	public static bool AnyMouseButtonSet { get; }
	public static bool GuiInUse { get; }

	// Methods

	// RVA: 0x1477B10 Offset: 0x1477B10 VA: 0x1477B10
	public static float get_CurrentTapThreshold() { }

	// RVA: 0x1477C00 Offset: 0x1477C00 VA: 0x1477C00
	public static LeanTouch get_Instance() { }

	// RVA: 0x1473F04 Offset: 0x1473F04 VA: 0x1473F04
	public static float get_ScalingFactor() { }

	// RVA: 0x1477CE4 Offset: 0x1477CE4 VA: 0x1477CE4
	public static bool get_AnyMouseButtonSet() { }

	// RVA: 0x1477D74 Offset: 0x1477D74 VA: 0x1477D74
	public static bool get_GuiInUse() { }

	// RVA: 0x1474298 Offset: 0x1474298 VA: 0x1474298
	public static bool GetCamera(ref Camera camera) { }

	// RVA: 0x1473CE8 Offset: 0x1473CE8 VA: 0x1473CE8
	public static bool PointOverGui(Vector2 screenPosition) { }

	// RVA: 0x147805C Offset: 0x147805C VA: 0x147805C
	public static List<LeanFinger> GetFingers(bool ignoreGuiFingers, int requiredFingerCount = 0, LeanSelectable requiredSelectable) { }

	// RVA: 0x14784C0 Offset: 0x14784C0 VA: 0x14784C0 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x14784C4 Offset: 0x14784C4 VA: 0x14784C4 Slot: 5
	protected virtual void OnEnable() { }

	// RVA: 0x14785D4 Offset: 0x14785D4 VA: 0x14785D4 Slot: 6
	protected virtual void OnDisable() { }

	// RVA: 0x1478678 Offset: 0x1478678 VA: 0x1478678 Slot: 7
	protected virtual void Update() { }

	// RVA: 0x1478794 Offset: 0x1478794 VA: 0x1478794
	private void UpdateFingers() { }

	// RVA: 0x1478BE4 Offset: 0x1478BE4 VA: 0x1478BE4
	private void BeginFingers() { }

	// RVA: 0x14790E4 Offset: 0x14790E4 VA: 0x14790E4
	private void EndFingers() { }

	// RVA: 0x1477EC8 Offset: 0x1477EC8 VA: 0x1477EC8
	public static bool IsOverGUIElements(Vector2 screenPosition) { }

	// RVA: 0x1478E84 Offset: 0x1478E84 VA: 0x1478E84
	private void PollFingers() { }

	// RVA: 0x14787C0 Offset: 0x14787C0 VA: 0x14787C0
	private void UpdateEvents() { }

	// RVA: 0x14792F4 Offset: 0x14792F4 VA: 0x14792F4
	private void AddFinger(int index, Vector2 screenPosition) { }

	// RVA: 0x14798F8 Offset: 0x14798F8 VA: 0x14798F8
	private LeanFinger FindFinger(int index) { }

	// RVA: 0x1479A04 Offset: 0x1479A04 VA: 0x1479A04
	private int FindInactiveFingerIndex(int index) { }

	// RVA: 0x1479B14 Offset: 0x1479B14 VA: 0x1479B14
	private static void RecordStartPosition(int fingerIndex, Vector2 startPosition) { }

	// RVA: 0x1479BD0 Offset: 0x1479BD0 VA: 0x1479BD0
	public static Vector2 GetFingerStartPositionByFingerIndex(int fingerIndex) { }

	// RVA: 0x1479CA8 Offset: 0x1479CA8 VA: 0x1479CA8
	public void .ctor() { }

	// RVA: 0x1479D14 Offset: 0x1479D14 VA: 0x1479D14
	private static void .cctor() { }
}
