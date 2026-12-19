// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UITurntable : MonoBehaviour // TypeDefIndex: 39416
{

	// Fields
	public UIEventListener DragMask; // 0x20
	public GameObject Container; // 0x28
	[SerializeField]
	private UITurntableLayoutSettings m_Layout; // 0x30
	[Min(1)]
	[Header("Distribution")]
	[FormerlySerializedAs("SeamGapMultiplier")]
	[Tooltip("Extra period units between last and first card. Period = ItemCount - 1 + BlankSlotCount. Default 2 yields an 11-slot ring for 10 cards.")]
	public float BlankSlotCount; // 0x38
	[Tooltip("0 lets the blank slot pass freely. Higher values slow the seam.")]
	[Range(0, 0.95)]
	public float SeamDampingStrength; // 0x3C
	[Min(0)]
	public float SeamDampingRange; // 0x40
	[Header("Drag")]
	[Tooltip("NGUI virtual units required to move one card slot.")]
	[Min(0.01)]
	public float DragUnitsPerSlot; // 0x44
	[Range(0, 0.2)]
	[Tooltip("Seconds for the ring to catch up with the finger. 0 follows the finger exactly; higher values feel heavier.")]
	public float DragFollowSmoothing; // 0x48
	[Tooltip("Extra drag gain at high finger speed. 0 keeps the drag linear; 1 doubles travel at DragBoostSlotsPerSec.")]
	[Range(0, 3)]
	public float DragSpeedBoost; // 0x4C
	[Tooltip("Finger speed (slots/sec) at which DragSpeedBoost reaches its full value.")]
	[Min(0.1)]
	public float DragBoostSlotsPerSec; // 0x50
	[Tooltip("Resistance near each card slot while dragging, giving a notched feel. 0 disables it.")]
	[Range(0, 0.9)]
	public float DetentStrength; // 0x54
	[Tooltip("Half width of the resistance zone around each card slot, in slots.")]
	[Range(0.05, 0.5)]
	public float DetentWidth; // 0x58
	[Tooltip("Weight of the newest drag sample in the release velocity. Higher reacts faster to a final flick.")]
	[Range(0.05, 1)]
	[Header("Release Velocity")]
	public float VelocitySampleWeight; // 0x5C
	[Tooltip("A pause longer than this (seconds) before release discards the velocity, so a held finger never flings.")]
	[Min(0.01)]
	public float VelocityHoldTimeout; // 0x60
	[Header("Snap")]
	public float SnapTimeMin; // 0x64
	public float SnapTimeMax; // 0x68
	[Tooltip("Snap distance (slots) that uses SnapTimeMax. Distances of one slot or less use SnapTimeMin.")]
	[Min(1)]
	public float SnapTimeMaxSlots; // 0x6C
	[Tooltip("Curve of the release snap.")]
	public ETurntableEase SnapEase; // 0x70
	[Tooltip("Overshoot for EaseOutBack. 1.70158 is the classic value.")]
	[Range(0, 3)]
	public float SnapOvershoot; // 0x74
	[Range(0.1, 1)]
	[Tooltip("Damping ratio for Spring. Lower bounces more; 1 settles without overshoot.")]
	public float SnapSpringDamping; // 0x78
	[Tooltip("Normalized 0..1 curve used by the Custom ease of both snap and select.")]
	public AnimationCurve SnapCustomCurve; // 0x80
	[Tooltip("0 uses the distance-based snap time. 1 picks a time whose start speed matches the release speed.")]
	[Range(0, 1)]
	public float SnapVelocityMatch; // 0x88
	[Tooltip("Fraction of a slot a slow release must travel to advance to the next card. 0.5 snaps to the nearest card.")]
	[Range(0.05, 0.95)]
	public float SnapCommitRatio; // 0x8C
	[Header("Fling")]
	public ETurntableFlingMode FlingMode; // 0x90
	[Tooltip("Below this release speed (slots/sec) the release snaps to the nearest slot.")]
	public float MinFlingSlotsPerSec; // 0x94
	[Tooltip("Stepped mode only.")]
	public float TwoSlotFlingSlotsPerSec; // 0x98
	[Tooltip("Stepped mode only.")]
	public float ThreeSlotFlingSlotsPerSec; // 0x9C
	[Tooltip("Inertia mode only. Fling travel = speed^2 / (2 * deceleration), in slots.")]
	[Min(0.1)]
	public float FlingDeceleration; // 0xA0
	[Range(1, 10)]
	[Tooltip("Limits the fling distance. Stepped mode never exceeds 3.")]
	public int MaxFlingSlots; // 0xA4
	[Tooltip("Scales the duration of code-driven rotations such as tapping a card.")]
	[Header("Select")]
	[Min(0)]
	public float SelectDurationScale; // 0xA8
	[Tooltip("Curve of code-driven rotations. Kept separate so a bouncy snap does not bounce the detail transition.")]
	public ETurntableEase SelectEase; // 0xAC
	[Header("Depth")]
	[Tooltip("When >0 the item closest to the front gets the highest depth, so cards occlude each other.")]
	public int DepthStride; // 0xB0
	public int BaseDepth; // 0xB4
	private float m_RingPosition; // 0xB8
	private float m_DetailPosition; // 0xBC
	private readonly UITurntableRingMotion m_RingMotion; // 0xC0
	private int m_CurSelectedItemIndex; // 0xC8
	private Coroutine m_ScrollCoroutine; // 0xD0
	private bool m_IsStartingSelection; // 0xD8
	private List<UITurntableItemController> m_ItemCtrlList; // 0xE0
	private ITurntable m_TurntableCallback; // 0xE8
	private bool m_IsDraggable; // 0xF0
	private bool m_InputEnabled; // 0xF1
	private bool m_IsDragging; // 0xF2
	private bool m_SkipNextDragDelta; // 0xF3
	private bool m_SnapOnResume; // 0xF4
	private UIEventListener m_BoundDragMask; // 0xF8
	private int m_ItemsGeneration; // 0x100
	private int m_SettingsGeneration; // 0x104
	private bool m_HostVisible; // 0x108
	private bool m_Destroyed; // 0x109
	private float m_VelocitySlotsPerSec; // 0x10C
	private float m_FingerSlotsPerSec; // 0x110
	private float m_LastDragSampleTime; // 0x114
	private float m_DragTargetPosition; // 0x118
	private float m_DragStartPosition; // 0x11C
	private int m_SelectionGeneration; // 0x120
	private bool m_SelectionRequestsBlocked; // 0x124
	private Action<ETurntableSelectResult> m_SelectCallback; // 0x128
	private UIRoot m_UIRoot; // 0x130
	private readonly List<int> m_DepthOrder; // 0x138
	private readonly List<float> m_DepthDistances; // 0x140
	private readonly List<UIEventListener> m_ExtraDragSources; // 0x148
	private UITurntableItemController m_DragSourceItem; // 0x150
	private int m_DragTouchId; // 0x158
	public Action OnLayoutRefreshed; // 0x160
	public Action<bool> OnDragStateChanged; // 0x168
	private const float SpringDecay = 6.9;

	// Properties
	public UITurntableLayoutSettings Layout { get; }
	public float RingPeriod { get; }
	public float RingPosition { get; }
	public int CurSelectedItemIndex { get; }
	public int ItemCount { get; }
	public bool InputEnabled { get; set; }
	public bool IsSelecting { get; }
	public bool IsDragging { get; }

	// Methods

	// RVA: 0x72FA73C Offset: 0x72FA73C VA: 0x72FA73C
	public UITurntableLayoutSettings get_Layout() { }

	// RVA: 0x72FA9B4 Offset: 0x72FA9B4 VA: 0x72FA9B4
	public float get_RingPeriod() { }

	// RVA: 0x72FA9D0 Offset: 0x72FA9D0 VA: 0x72FA9D0
	public float get_RingPosition() { }

	// RVA: 0x72FA9D8 Offset: 0x72FA9D8 VA: 0x72FA9D8
	public int get_CurSelectedItemIndex() { }

	// RVA: 0x72FA9E0 Offset: 0x72FA9E0 VA: 0x72FA9E0
	public int get_ItemCount() { }

	// RVA: 0x72FAA2C Offset: 0x72FAA2C VA: 0x72FAA2C
	public bool get_InputEnabled() { }

	// RVA: 0x72FAA34 Offset: 0x72FAA34 VA: 0x72FAA34
	public void set_InputEnabled(bool value) { }

	// RVA: 0x72FABD8 Offset: 0x72FABD8 VA: 0x72FABD8
	public bool get_IsSelecting() { }

	// RVA: 0x72FABF8 Offset: 0x72FABF8 VA: 0x72FABF8
	public bool get_IsDragging() { }

	// RVA: 0x72FAC00 Offset: 0x72FAC00 VA: 0x72FAC00
	private void Awake() { }

	// RVA: 0x72FADEC Offset: 0x72FADEC VA: 0x72FADEC
	private void OnEnable() { }

	// RVA: 0x72FADF0 Offset: 0x72FADF0 VA: 0x72FADF0
	public void InitTurntable(ITurntable turntableCallBack) { }

	// RVA: 0x72FAC04 Offset: 0x72FAC04 VA: 0x72FAC04
	public void RefreshSettings() { }

	// RVA: 0x72FB07C Offset: 0x72FB07C VA: 0x72FB07C
	private void ValidateSettings() { }

	// RVA: -1 Offset: -1
	public void RefreshTurnTableView<DataType>(List<DataType> dataList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E851C Offset: 0x79E851C VA: 0x79E851C
	|-UITurntable.RefreshTurnTableView<object>
	|
	|-RVA: 0x79E8AE8 Offset: 0x79E8AE8 VA: 0x79E8AE8
	|-UITurntable.RefreshTurnTableView<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x72FBEB4 Offset: 0x72FBEB4 VA: 0x72FBEB4
	public void ClearTurntable() { }

	// RVA: 0x72FBFDC Offset: 0x72FBFDC VA: 0x72FBFDC
	public void ClearAllItem() { }

	// RVA: 0x72FC8D0 Offset: 0x72FC8D0 VA: 0x72FC8D0
	public void SetHostVisible(bool visible) { }

	// RVA: 0x72FCA38 Offset: 0x72FCA38 VA: 0x72FCA38
	public void InterruptDrag() { }

	// RVA: 0x72FC990 Offset: 0x72FC990 VA: 0x72FC990
	private void OnDisable() { }

	// RVA: 0x72FAAF4 Offset: 0x72FAAF4 VA: 0x72FAAF4
	private void ResumeInterruptedSnap() { }

	// RVA: 0x72FCEE4 Offset: 0x72FCEE4 VA: 0x72FCEE4
	private void OnDestroy() { }

	// RVA: 0x72FCF44 Offset: 0x72FCF44 VA: 0x72FCF44
	private void Update() { }

	// RVA: 0x72FAE38 Offset: 0x72FAE38 VA: 0x72FAE38
	private void BindDragListener() { }

	// RVA: 0x72FBEE8 Offset: 0x72FBEE8 VA: 0x72FBEE8
	private void UnbindDragListener() { }

	// RVA: 0x72FD26C Offset: 0x72FD26C VA: 0x72FD26C
	public void AddDragSource(UIEventListener listener) { }

	// RVA: 0x72FCFF8 Offset: 0x72FCFF8 VA: 0x72FCFF8
	private void Subscribe(UIEventListener listener) { }

	// RVA: 0x72FC5CC Offset: 0x72FC5CC VA: 0x72FC5CC
	private void Unsubscribe(UIEventListener listener) { }

	// RVA: 0x72FD3E8 Offset: 0x72FD3E8 VA: 0x72FD3E8
	private bool CanReceiveInput() { }

	// RVA: 0x72FB694 Offset: 0x72FB694 VA: 0x72FB694
	private void UpdateDraggable() { }

	// RVA: 0x72FD444 Offset: 0x72FD444 VA: 0x72FD444
	private void OnDragStart(GameObject go) { }

	// RVA: 0x72FD614 Offset: 0x72FD614 VA: 0x72FD614
	private bool IsOtherTouchDuringDrag() { }

	// RVA: 0x72FD73C Offset: 0x72FD73C VA: 0x72FD73C
	private UITurntableItemController FindItemContaining(GameObject go) { }

	// RVA: 0x72FD928 Offset: 0x72FD928 VA: 0x72FD928
	private void ReleaseDragSourceItem() { }

	// RVA: 0x72FDC88 Offset: 0x72FDC88 VA: 0x72FDC88
	private void OnDragging(GameObject go, Vector2 delta) { }

	// RVA: 0x72FE084 Offset: 0x72FE084 VA: 0x72FE084
	private float ApplyDragTravel(float position, float travel) { }

	// RVA: 0x72FDED0 Offset: 0x72FDED0 VA: 0x72FDED0
	private float GetDragDelta(Vector2 delta) { }

	// RVA: 0x72FE1E4 Offset: 0x72FE1E4 VA: 0x72FE1E4
	private void OnDragEnd(GameObject go) { }

	// RVA: 0x72FE36C Offset: 0x72FE36C VA: 0x72FE36C
	private float PredictReleasePosition(float position, float velocity) { }

	// RVA: 0x72FE654 Offset: 0x72FE654 VA: 0x72FE654
	private int ResolveCommitDirection(float position, float velocity) { }

	// RVA: 0x72FE6B8 Offset: 0x72FE6B8 VA: 0x72FE6B8
	public void SelectItemByIndex(int index, Action<ETurntableSelectResult> callback) { }

	// RVA: 0x72FE7D8 Offset: 0x72FE7D8 VA: 0x72FE7D8
	public void SelectItemToFirstPoint(int index, Action<ETurntableSelectResult> callback) { }

	// RVA: 0x72FE6D4 Offset: 0x72FE6D4 VA: 0x72FE6D4
	private void SelectItem(int index, float anchor, Action<ETurntableSelectResult> callback) { }

	// RVA: 0x72FCAA0 Offset: 0x72FCAA0 VA: 0x72FCAA0
	private bool PrepareSelection(Action<ETurntableSelectResult> callback, out int requestGeneration) { }

	// RVA: 0x72FCB9C Offset: 0x72FCB9C VA: 0x72FCB9C
	private void StartPreparedSelection(float target, Action<ETurntableSelectResult> callback, int requestGeneration, bool damped = false, float releaseVelocity = 0) { }

	// RVA: 0x72FE92C Offset: 0x72FE92C VA: 0x72FE92C
	private float MatchReleaseVelocity(float duration, float target, float velocity) { }

	// RVA: 0x72FE7F0 Offset: 0x72FE7F0 VA: 0x72FE7F0
	private void CompleteSelectionImmediate(float target, int requestGeneration) { }

	// RVA: 0x72FEDA4 Offset: 0x72FEDA4 VA: 0x72FEDA4
	public void SetItemIndexImmediate(int index) { }

	// RVA: 0x72FC834 Offset: 0x72FC834 VA: 0x72FC834
	public void CancelSelection() { }

	// RVA: 0x72FAF90 Offset: 0x72FAF90 VA: 0x72FAF90
	private void CancelSelectionCore() { }

	// RVA: 0x72FEE64 Offset: 0x72FEE64 VA: 0x72FEE64
	private void StopScrollCoroutine() { }

	// RVA: 0x72FED54 Offset: 0x72FED54 VA: 0x72FED54
	private void CompleteSelection(ETurntableSelectResult result) { }

	[IteratorStateMachine]
	// RVA: 0x72FEBAC Offset: 0x72FEBAC VA: 0x72FEBAC
	private IEnumerator PlayScrollAnim(float endScrollValue, float duration, int generation, bool damped, ETurntableEase ease) { }

	// RVA: 0x72FAA9C Offset: 0x72FAA9C VA: 0x72FAA9C
	private void ResetGesture() { }

	// RVA: 0x72FC56C Offset: 0x72FC56C VA: 0x72FC56C
	private void SetDragging(bool dragging) { }

	// RVA: 0x72FB3E8 Offset: 0x72FB3E8 VA: 0x72FB3E8
	private float RebuildRingMotion(float position) { }

	// RVA: 0x72FF1E8 Offset: 0x72FF1E8 VA: 0x72FF1E8
	public void RefreshItemVisuals(UITurntableItemController item) { }

	// RVA: 0x72FB6EC Offset: 0x72FB6EC VA: 0x72FB6EC
	private void RefreshLayout() { }

	// RVA: 0x72FF7F4 Offset: 0x72FF7F4 VA: 0x72FF7F4
	private void NotifyLayoutRefreshed() { }

	// RVA: 0x72FF810 Offset: 0x72FF810 VA: 0x72FF810
	private bool RefreshSelectedItem(int generation, int itemsGeneration) { }

	// RVA: 0x72FDB70 Offset: 0x72FDB70 VA: 0x72FDB70
	public float GetItemPhase(int index) { }

	// RVA: 0x72FDBE8 Offset: 0x72FDBE8 VA: 0x72FDBE8
	private bool IsVisibleAtPhase(float phase, float period) { }

	// RVA: 0x72FF42C Offset: 0x72FF42C VA: 0x72FF42C
	private void RefreshItemDepth() { }

	// RVA: 0x72FFF78 Offset: 0x72FFF78 VA: 0x72FFF78
	private int CompareByDistanceToFront(int lhs, int rhs) { }

	// RVA: 0x730003C Offset: 0x730003C VA: 0x730003C
	private bool IsCurrentView(int selectionGeneration, int itemsGeneration) { }

	// RVA: 0x72FF9C8 Offset: 0x72FF9C8 VA: 0x72FF9C8
	private bool IsCurrentItem(UITurntableItemController ctrl, int index, int selectionGeneration, int itemsGeneration) { }

	// RVA: 0x72FE5E0 Offset: 0x72FE5E0 VA: 0x72FE5E0
	public static int ResolveFlingSlotCount(float velocitySlotsPerSec, float oneSlotThreshold, float twoSlotThreshold, float threeSlotThreshold, int maxFlingSlots) { }

	// RVA: 0x730006C Offset: 0x730006C VA: 0x730006C
	public static float ResolveSnapDuration(float distanceSlots, float minDuration, float maxDuration) { }

	// RVA: 0x72FE8A4 Offset: 0x72FE8A4 VA: 0x72FE8A4
	public static float ResolveSnapDuration(float distanceSlots, float minDuration, float maxDuration, float maxDurationSlots) { }

	// RVA: 0x73000DC Offset: 0x73000DC VA: 0x73000DC
	public static float EvaluateEase(ETurntableEase ease, float t, float overshoot, float springDamping, AnimationCurve customCurve) { }

	// RVA: 0x72FEC54 Offset: 0x72FEC54 VA: 0x72FEC54
	public static float EvaluateEaseStartSlope(ETurntableEase ease, float overshoot, float springDamping, AnimationCurve customCurve) { }

	// RVA: 0x72FE7E0 Offset: 0x72FE7E0 VA: 0x72FE7E0
	public static bool IsValidItemIndex(int index, int itemCount) { }

	// RVA: 0x72FB3C8 Offset: 0x72FB3C8 VA: 0x72FB3C8
	public static float FiniteOrDefault(float value, float fallback) { }

	// RVA: 0x7300288 Offset: 0x7300288 VA: 0x7300288
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayScrollAnim>d__127 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39415
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool damped; // 0x20
	public UITurntable <>4__this; // 0x28
	public float endScrollValue; // 0x30
	public float duration; // 0x34
	public ETurntableEase ease; // 0x38
	public int generation; // 0x3C
	private float <startScrollValue>5__2; // 0x40
	private float <endValue>5__3; // 0x44
	private float <elapsed>5__4; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72FEEB0 Offset: 0x72FEEB0 VA: 0x72FEEB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7300604 Offset: 0x7300604 VA: 0x7300604 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7300608 Offset: 0x7300608 VA: 0x7300608 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x730083C Offset: 0x730083C VA: 0x730083C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7300844 Offset: 0x7300844 VA: 0x7300844 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7300884 Offset: 0x7300884 VA: 0x7300884 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
