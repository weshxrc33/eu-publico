// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISparkPetRaycastDragHandler : MonoBehaviour // TypeDefIndex: 19201
{

	// Fields
	private UISparkPetAvatarWindowController m_SparkPetAvatarWindowController; // 0x20
	private UISparkPetAvatar m_SparkPetAvatar; // 0x28
	private Camera m_Camera; // 0x30
	public Action OnDragStartCallback; // 0x38
	public Action OnDragEndCallback; // 0x40
	public Action OnClickCallback; // 0x48
	public Action m_OnPositionChangedCallback; // 0x50
	private bool m_IsDragging; // 0x58
	private bool m_IsPressed; // 0x59
	private Vector3 m_PressPosition; // 0x5C
	private Vector3 m_LastMousePosition; // 0x68
	private float m_PressTime; // 0x74
	private float m_PressAndHoldDelay; // 0x78
	private float m_ClickThreshold; // 0x7C
	private int m_TrackedFingerId; // 0x80
	private bool m_DisabledControlAxesForPress; // 0x84
	private bool m_HasOriginalMoveAxisEnabled; // 0x85
	private bool m_OriginalMoveAxisEnabled; // 0x86
	private bool m_HasOriginalAimAxisEnabled; // 0x87
	private bool m_OriginalAimAxisEnabled; // 0x88
	private Bounds m_DragBounds; // 0x8C
	private bool m_HasDragBounds; // 0xA4
	private UIWidget m_BottomMask; // 0xA8
	private UIRoot m_UIRoot; // 0xB0
	private Transform m_SnapTargetTransform; // 0xB8
	private float m_SnapDistanceInUI; // 0xC0

	// Methods

	// RVA: 0x2AA3470 Offset: 0x2AA3470 VA: 0x2AA3470
	public void Init(UISparkPetAvatar sparkPetAvatar, Camera camera, UIWidget bottomMask, UISparkPetAvatarWindowController sparkPetAvatarWindowController) { }

	// RVA: 0x2AA3604 Offset: 0x2AA3604 VA: 0x2AA3604
	public void SetupRaycastDragHandler(Action onPositionChangedCallback) { }

	// RVA: 0x2AA3540 Offset: 0x2AA3540 VA: 0x2AA3540
	private void CacheUIRoot() { }

	// RVA: 0x2AA366C Offset: 0x2AA366C VA: 0x2AA366C
	private float GetScreenToUIRatio() { }

	// RVA: 0x2AA37D8 Offset: 0x2AA37D8 VA: 0x2AA37D8
	public void SetPressAndHoldDelay(float delay) { }

	// RVA: 0x2AA3844 Offset: 0x2AA3844 VA: 0x2AA3844
	public void SetSnapTarget(Transform targetTransform, float snapDistance = 50) { }

	// RVA: 0x2AA38C8 Offset: 0x2AA38C8 VA: 0x2AA38C8
	public void SetDragBounds(Bounds bounds) { }

	// RVA: 0x2AA395C Offset: 0x2AA395C VA: 0x2AA395C
	public void SetDragBoundsAuto(float insetX = 0, float insetY = 0, uint sparkStage = 0) { }

	// RVA: 0x2AA3F7C Offset: 0x2AA3F7C VA: 0x2AA3F7C
	public Bounds GetDragBoundsAutoWithCollab(UISparkPetAvatar dragAvatar, UISparkPetAvatar followAvatar, float insetX, float insetY, float uiSpacing, bool isModifyMaxX) { }

	// RVA: 0x2AA3E48 Offset: 0x2AA3E48 VA: 0x2AA3E48
	private void SetBottomMaskWidget(float width, float height) { }

	// RVA: 0x2AA4534 Offset: 0x2AA4534 VA: 0x2AA4534
	private void UpdateBottomMaskPosition() { }

	// RVA: 0x2AA4700 Offset: 0x2AA4700 VA: 0x2AA4700
	private void Update() { }

	// RVA: 0x2AA4844 Offset: 0x2AA4844 VA: 0x2AA4844
	private void UpdateWithTouch() { }

	// RVA: 0x2AA4B00 Offset: 0x2AA4B00 VA: 0x2AA4B00
	private void UpdateWithMouse() { }

	// RVA: 0x2AA4D00 Offset: 0x2AA4D00 VA: 0x2AA4D00
	private bool IsRaycastHitSparkPet(Vector3 screenPosition) { }

	// RVA: 0x2AA4FA8 Offset: 0x2AA4FA8 VA: 0x2AA4FA8
	private void OnPressDown(Vector3 screenPosition) { }

	// RVA: 0x2AA5368 Offset: 0x2AA5368 VA: 0x2AA5368
	private void StartDragging() { }

	// RVA: 0x2AA556C Offset: 0x2AA556C VA: 0x2AA556C
	private void OnDragMove(Vector3 screenPosition) { }

	// RVA: 0x2AA522C Offset: 0x2AA522C VA: 0x2AA522C
	private void OnPressUp(Vector3 screenPosition) { }

	// RVA: 0x2AA58A4 Offset: 0x2AA58A4 VA: 0x2AA58A4
	private void StopDragging() { }

	// RVA: 0x2AA5C98 Offset: 0x2AA5C98 VA: 0x2AA5C98
	private void TrySnapToTarget() { }

	// RVA: 0x2AA5A28 Offset: 0x2AA5A28 VA: 0x2AA5A28
	private void OnClick() { }

	// RVA: 0x2AA5B10 Offset: 0x2AA5B10 VA: 0x2AA5B10
	private void RestoreControlAxesForPress() { }

	// RVA: 0x2AA6120 Offset: 0x2AA6120 VA: 0x2AA6120
	private void OnDisable() { }

	// RVA: 0x2AA6224 Offset: 0x2AA6224 VA: 0x2AA6224
	private void OnDestroy() { }

	// RVA: 0x2AA6360 Offset: 0x2AA6360 VA: 0x2AA6360
	public void .ctor() { }
}
