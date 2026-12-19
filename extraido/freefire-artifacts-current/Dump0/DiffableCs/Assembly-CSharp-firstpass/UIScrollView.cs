// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Scroll View")]
[ExecuteInEditMode]
[RequireComponent]
public class UIScrollView : MonoBehaviour // TypeDefIndex: 41574
{

	// Fields
	public static BetterList<UIScrollView> list; // 0x0
	public UIScrollView.Movement movement; // 0x20
	public UIScrollView.DragEffect dragEffect; // 0x24
	public bool restrictWithinPanel; // 0x28
	public bool useClampedDrag; // 0x29
	[Tooltip("Whether the scroll view will execute its constrain within bounds logic on every drag operation")]
	public bool constrainOnDrag; // 0x2A
	public bool disableDragIfFits; // 0x2B
	public bool smoothDragStart; // 0x2C
	public bool iOSDragEmulation; // 0x2D
	public bool snapToTop; // 0x2E
	public float scrollWheelFactor; // 0x30
	public float momentumAmount; // 0x34
	public float dampenStrength; // 0x38
	public UIProgressBar horizontalScrollBar; // 0x40
	public UIProgressBar verticalScrollBar; // 0x48
	public UIScrollView.ShowCondition showScrollBars; // 0x50
	public UIScrollView.ScrollBarType scrollBarType; // 0x54
	public Vector2 customMovement; // 0x58
	public UIWidget.Pivot contentPivot; // 0x60
	public UIScrollView.OnDragNotification onDragStarted; // 0x68
	public UIScrollView.OnDragNotification onDragFinished; // 0x70
	public UIScrollView.OnDragNotification onMomentumMove; // 0x78
	public UIScrollView.OnDragNotification onStoppedMoving; // 0x80
	public UIScrollView.OnDragNotification onDragExcessBounds; // 0x88
	public UIScrollView.OnDragNotification onDragMoving; // 0x90
	public UIScrollView.OnRestrictWithinBoundsNotify onRestrictWithinBounds; // 0x98
	[HideInInspector]
	[SerializeField]
	private Vector3 scale; // 0xA0
	[HideInInspector]
	[SerializeField]
	private Vector2 relativePositionOnReset; // 0xAC
	protected Transform mTrans; // 0xB8
	protected UIPanel mPanel; // 0xC0
	protected Plane mPlane; // 0xC8
	protected Vector3 mLastPos; // 0xD8
	protected bool mPressed; // 0xE4
	protected Vector3 mMomentum; // 0xE8
	protected float mScroll; // 0xF4
	protected Bounds mBounds; // 0xF8
	protected bool mCalculatedBounds; // 0x110
	protected bool mShouldMove; // 0x111
	protected bool mIgnoreCallbacks; // 0x112
	protected int mDragID; // 0x114
	protected Vector2 mDragStartOffset; // 0x118
	public bool mDragStarted; // 0x120
	protected Vector2 mStartOffset; // 0x124
	private int mEasyListItemHeight; // 0x12C
	private int mEasyListItemWidth; // 0x130
	private int mEasyListItemColumn; // 0x134
	private int mEasyListItemCount; // 0x138
	private Vector2 mEasyListPadding; // 0x13C
	public GameObject mHeadArrowObject; // 0x148
	public GameObject mTailArrowObject; // 0x150
	public bool boundsConsiderInactive; // 0x158
	public bool IsScrollViewPressCenterChildUsingFinish; // 0x159
	[CompilerGenerated]
	private bool <UGCForceUseFakeBoundsForRestrict>k__BackingField; // 0x15A
	private Vector2 m_PanelClipOffset; // 0x15C
	private bool mStarted; // 0x164
	[HideInInspector]
	public UICenterOnChild centerOnChild; // 0x168

	// Properties
	public UIPanel panel { get; }
	public Vector2 StartOffset { get; }
	public bool isDragging { get; }
	public virtual Bounds bounds { get; }
	public bool canMoveHorizontally { get; }
	public bool canMoveVertically { get; }
	public virtual bool shouldMoveHorizontally { get; }
	public virtual bool shouldMoveVertically { get; }
	protected virtual bool shouldMove { get; }
	public Vector3 currentMomentum { get; set; }
	public int EasyListItemHeight { set; }
	public int EasyListItemWidth { set; }
	public int EasyListItemColumn { set; }
	public int EasyListItemCount { set; }
	public bool UGCForceUseFakeBoundsForRestrict { get; set; }
	public Bounds fakeBounds { get; }

	// Methods

	// RVA: 0x14815A0 Offset: 0x14815A0 VA: 0x14815A0
	public UIPanel get_panel() { }

	// RVA: 0x14815A8 Offset: 0x14815A8 VA: 0x14815A8
	public Vector2 get_StartOffset() { }

	// RVA: 0x14815B4 Offset: 0x14815B4 VA: 0x14815B4
	public bool get_isDragging() { }

	// RVA: 0x14815D4 Offset: 0x14815D4 VA: 0x14815D4 Slot: 4
	public virtual Bounds get_bounds() { }

	// RVA: 0x1481670 Offset: 0x1481670 VA: 0x1481670
	public bool get_canMoveHorizontally() { }

	// RVA: 0x14816A8 Offset: 0x14816A8 VA: 0x14816A8
	public bool get_canMoveVertically() { }

	// RVA: 0x14816E0 Offset: 0x14816E0 VA: 0x14816E0 Slot: 5
	public virtual bool get_shouldMoveHorizontally() { }

	// RVA: 0x148184C Offset: 0x148184C VA: 0x148184C Slot: 6
	public virtual bool get_shouldMoveVertically() { }

	// RVA: 0x14819B8 Offset: 0x14819B8 VA: 0x14819B8 Slot: 7
	protected virtual bool get_shouldMove() { }

	// RVA: 0x1481C24 Offset: 0x1481C24 VA: 0x1481C24
	public Vector3 get_currentMomentum() { }

	// RVA: 0x1481C30 Offset: 0x1481C30 VA: 0x1481C30
	public void set_currentMomentum(Vector3 value) { }

	// RVA: 0x1481C44 Offset: 0x1481C44 VA: 0x1481C44
	public void set_EasyListItemHeight(int value) { }

	// RVA: 0x1481C4C Offset: 0x1481C4C VA: 0x1481C4C
	public void set_EasyListItemWidth(int value) { }

	// RVA: 0x1481C54 Offset: 0x1481C54 VA: 0x1481C54
	public void set_EasyListItemColumn(int value) { }

	// RVA: 0x1481C5C Offset: 0x1481C5C VA: 0x1481C5C
	public void set_EasyListItemCount(int value) { }

	// RVA: 0x1481C64 Offset: 0x1481C64 VA: 0x1481C64
	public void ConfigureEasyListBounds(float horizontalPadding, float verticalPadding) { }

	[CompilerGenerated]
	// RVA: 0x1481C70 Offset: 0x1481C70 VA: 0x1481C70
	public bool get_UGCForceUseFakeBoundsForRestrict() { }

	[CompilerGenerated]
	// RVA: 0x1481C78 Offset: 0x1481C78 VA: 0x1481C78
	public void set_UGCForceUseFakeBoundsForRestrict(bool value) { }

	// RVA: 0x1481C80 Offset: 0x1481C80 VA: 0x1481C80
	public Bounds get_fakeBounds() { }

	// RVA: 0x1481E6C Offset: 0x1481E6C VA: 0x1481E6C
	public void ResetPanelClipOffset() { }

	// RVA: 0x1481F2C Offset: 0x1481F2C VA: 0x1481F2C
	private void Awake() { }

	// RVA: 0x14824C4 Offset: 0x14824C4 VA: 0x14824C4 Slot: 8
	public virtual void Init() { }

	// RVA: 0x14824C8 Offset: 0x14824C8 VA: 0x14824C8
	private void OnEnable() { }

	// RVA: 0x1482DEC Offset: 0x1482DEC VA: 0x1482DEC
	private void Start() { }

	// RVA: 0x1482668 Offset: 0x1482668 VA: 0x1482668
	private void CheckScrollbars() { }

	// RVA: 0x1482F2C Offset: 0x1482F2C VA: 0x1482F2C
	private void OnDisable() { }

	// RVA: 0x1482FD8 Offset: 0x1482FD8 VA: 0x1482FD8
	public bool RestrictWithinBounds(bool instant) { }

	// RVA: 0x148301C Offset: 0x148301C VA: 0x148301C
	public void InstantSpringBounds() { }

	// RVA: 0x14830AC Offset: 0x14830AC VA: 0x14830AC Slot: 9
	public virtual bool RestrictWithinBounds(bool instant, bool horizontal, bool vertical, bool tryFakeBounds = false) { }

	// RVA: 0x1483490 Offset: 0x1483490 VA: 0x1483490
	public bool ConstrainTargetWithinBounds(Transform target, bool immediate, bool considerInactive = false, bool considerChildren = true) { }

	// RVA: 0x14837E0 Offset: 0x14837E0 VA: 0x14837E0
	public bool ConstrainAllTargetsWithinBounds(Transform[] targets, bool immediate, bool considerInactive = false, bool considerChildren = true) { }

	// RVA: 0x148358C Offset: 0x148358C VA: 0x148358C
	private bool ConstrainTargetWithinBoundsInternal(Bounds targetBounds, bool immediate) { }

	// RVA: 0x14839B0 Offset: 0x14839B0 VA: 0x14839B0
	public void DisableSpring() { }

	// RVA: 0x1483A98 Offset: 0x1483A98 VA: 0x1483A98
	public void EnableSpring() { }

	// RVA: 0x1483B80 Offset: 0x1483B80 VA: 0x1483B80
	public void UpdateScrollbars() { }

	// RVA: 0x1483BB4 Offset: 0x1483BB4 VA: 0x1483BB4 Slot: 10
	public virtual void UpdateScrollbars(bool recalculateBounds) { }

	// RVA: 0x14841A0 Offset: 0x14841A0 VA: 0x14841A0
	protected void UpdateScrollbars(UIProgressBar slider, float contentMin, float contentMax, float contentSize, float viewSize, bool inverted) { }

	// RVA: 0x148446C Offset: 0x148446C VA: 0x148446C Slot: 11
	public virtual void SetDragAmount(float x, float y, bool updateScrollbars) { }

	// RVA: 0x148487C Offset: 0x148487C VA: 0x148487C Slot: 12
	public virtual void CenterOnTarget(Transform trans, bool updateScrollbars = false) { }

	// RVA: 0x1484B18 Offset: 0x1484B18 VA: 0x1484B18 Slot: 13
	public virtual bool IsItemInRange(Transform trans) { }

	// RVA: 0x1484E60 Offset: 0x1484E60 VA: 0x1484E60
	public void InvalidateBounds() { }

	[ContextMenu("Reset Clipping Position")]
	// RVA: 0x1484E68 Offset: 0x1484E68 VA: 0x1484E68
	public void ResetPosition() { }

	// RVA: 0x1484FE0 Offset: 0x1484FE0 VA: 0x1484FE0
	public void ResetToLastPostion() { }

	// RVA: 0x14850E0 Offset: 0x14850E0 VA: 0x14850E0
	public void UpdatePosition() { }

	// RVA: 0x1485404 Offset: 0x1485404 VA: 0x1485404
	public void OnScrollBar() { }

	// RVA: 0x148567C Offset: 0x148567C VA: 0x148567C
	public void MoveCustom(Vector3 relative) { }

	// RVA: 0x1485750 Offset: 0x1485750 VA: 0x1485750 Slot: 14
	public virtual void MoveRelative(Vector3 relative) { }

	// RVA: 0x148581C Offset: 0x148581C VA: 0x148581C
	public void MoveAbsolute(Vector3 absolute) { }

	// RVA: 0x14858EC Offset: 0x14858EC VA: 0x14858EC
	public void Press(bool pressed) { }

	// RVA: 0x1485DB4 Offset: 0x1485DB4 VA: 0x1485DB4
	public void Drag() { }

	// RVA: 0x1486480 Offset: 0x1486480 VA: 0x1486480
	public void Scroll(float delta) { }

	// RVA: 0x14865A0 Offset: 0x14865A0 VA: 0x14865A0
	private void LateUpdate() { }

	// RVA: 0x1486DA0 Offset: 0x1486DA0 VA: 0x1486DA0
	public void OnPan(Vector2 delta) { }

	// RVA: 0x148484C Offset: 0x148484C VA: 0x148484C
	public void ForceUpdateArrow(Bounds target_bounds) { }

	// RVA: 0x1486FDC Offset: 0x1486FDC VA: 0x1486FDC
	private void OnScrollViewMoving(Bounds target_bounds) { }

	// RVA: 0x14874F8 Offset: 0x14874F8 VA: 0x14874F8
	public void RefreshArrowObject() { }

	// RVA: 0x1482908 Offset: 0x1482908 VA: 0x1482908
	private void OnScrollViewMoving() { }

	// RVA: 0x14874FC Offset: 0x14874FC VA: 0x14874FC
	public void ManuallyStopDragging() { }

	// RVA: 0x1487528 Offset: 0x1487528 VA: 0x1487528
	public void .ctor() { }

	// RVA: 0x1487660 Offset: 0x1487660 VA: 0x1487660
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Movement // TypeDefIndex: 41568
{

	// Fields
	public int value__; // 0x0
	public const UIScrollView.Movement Horizontal = 0;
	public const UIScrollView.Movement Vertical = 1;
	public const UIScrollView.Movement Unrestricted = 2;
	public const UIScrollView.Movement Custom = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum DragEffect // TypeDefIndex: 41569
{

	// Fields
	public int value__; // 0x0
	public const UIScrollView.DragEffect None = 0;
	public const UIScrollView.DragEffect Momentum = 1;
	public const UIScrollView.DragEffect MomentumAndSpring = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum ShowCondition // TypeDefIndex: 41570
{

	// Fields
	public int value__; // 0x0
	public const UIScrollView.ShowCondition Always = 0;
	public const UIScrollView.ShowCondition OnlyIfNeeded = 1;
	public const UIScrollView.ShowCondition WhenDragging = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum ScrollBarType // TypeDefIndex: 41571
{

	// Fields
	public int value__; // 0x0
	public const UIScrollView.ScrollBarType Normal = 0;
	public const UIScrollView.ScrollBarType EasyList = 1;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnDragNotification : MulticastDelegate // TypeDefIndex: 41572
{

	// Methods

	// RVA: 0x1482424 Offset: 0x1482424 VA: 0x1482424
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1487750 Offset: 0x1487750 VA: 0x1487750 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1487764 Offset: 0x1487764 VA: 0x1487764 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14877BC Offset: 0x14877BC VA: 0x14877BC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnRestrictWithinBoundsNotify : MulticastDelegate // TypeDefIndex: 41573
{

	// Methods

	// RVA: 0x1487A40 Offset: 0x1487A40 VA: 0x1487A40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1487B64 Offset: 0x1487B64 VA: 0x1487B64 Slot: 13
	public virtual void Invoke(UIPanel panel);

	// RVA: 0x1487B78 Offset: 0x1487B78 VA: 0x1487B78 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIPanel panel, AsyncCallback callback, object object);

	// RVA: 0x1487BC8 Offset: 0x1487BC8 VA: 0x1487BC8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
