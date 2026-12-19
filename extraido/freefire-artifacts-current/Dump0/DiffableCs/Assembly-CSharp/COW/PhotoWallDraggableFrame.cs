// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("PhotoWallDraggableFrame")]
public class PhotoWallDraggableFrame : MonoBehaviour // TypeDefIndex: 18206
{

	// Fields
	public UIWidget targetWidget; // 0x20
	public UIWidget dragBoundsWidget; // 0x28
	public UIWidget secondaryDragBoundsWidget; // 0x30
	public bool enableDrag; // 0x38
	public bool enableResize; // 0x39
	public bool keepInsideBounds; // 0x3A
	public bool createBoxColliderIfMissing; // 0x3B
	public Action onWidgetChanged; // 0x40
	public PhotoWallDraggableFrame forwardedDragTarget; // 0x48
	public int minWidth; // 0x50
	public int minHeight; // 0x54
	public float cornerHitSize; // 0x58
	private bool m_Pressed; // 0x5C
	private bool m_Started; // 0x5D
	private int m_TouchID; // 0x60
	private Plane m_DragPlane; // 0x64
	private Camera m_DragCamera; // 0x78
	private Vector3 m_LastWorldPosition; // 0x80
	private PhotoWallDraggableFrame.InteractionMode m_Mode; // 0x8C
	private bool m_IsForwardingDrag; // 0x90
	private Rect m_PressLocalRect; // 0x94
	private Vector2 m_FixedCornerInParent; // 0xA4
	private Vector2 m_ResizeAxisX; // 0xAC
	private Vector2 m_ResizeAxisY; // 0xB4

	// Methods

	// RVA: 0x26A94F8 Offset: 0x26A94F8 VA: 0x26A94F8
	private void Awake() { }

	// RVA: 0x26A9794 Offset: 0x26A9794 VA: 0x26A9794
	public void RefreshBounds() { }

	// RVA: 0x26A9B54 Offset: 0x26A9B54 VA: 0x26A9B54
	private void OnPress(bool pressed) { }

	// RVA: 0x26AB300 Offset: 0x26AB300 VA: 0x26AB300
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x26AA9AC Offset: 0x26AA9AC VA: 0x26AA9AC
	public void BeginForwardedDrag(int touchId, Vector3 pressWorldPosition, Camera dragCamera) { }

	// RVA: 0x26AB7B4 Offset: 0x26AB7B4 VA: 0x26AB7B4
	public void UpdateForwardedDrag(int touchId, Vector2 screenPosition) { }

	// RVA: 0x26AB174 Offset: 0x26AB174 VA: 0x26AB174
	public void EndForwardedDrag(int touchId) { }

	// RVA: 0x26A9568 Offset: 0x26A9568 VA: 0x26A9568
	private void CacheComponents() { }

	// RVA: 0x26A9674 Offset: 0x26A9674 VA: 0x26A9674
	private void EnsureBoxColliderExists() { }

	// RVA: 0x26AA1BC Offset: 0x26AA1BC VA: 0x26AA1BC
	private Camera ResolveDragCamera() { }

	// RVA: 0x26AB284 Offset: 0x26AB284 VA: 0x26AB284
	private void NotifyWidgetChanged() { }

	// RVA: 0x26A98A4 Offset: 0x26A98A4 VA: 0x26A98A4
	private void ClampToBounds() { }

	// RVA: 0x26AC0F8 Offset: 0x26AC0F8 VA: 0x26AC0F8
	private Rect GetDragBoundsRect(Transform relativeTo) { }

	// RVA: 0x26ABB28 Offset: 0x26ABB28 VA: 0x26ABB28
	private void ResizeFromCorner(Vector2 dragPoint, Transform relativeTo) { }

	// RVA: 0x26AC66C Offset: 0x26AC66C VA: 0x26AC66C
	private Rect GetProjectedDragBoundsRect(Transform relativeTo, Vector2 origin, Vector2 axisX, Vector2 axisY) { }

	// RVA: 0x26AC454 Offset: 0x26AC454 VA: 0x26AC454
	private static Rect IntersectRects(Rect a, Rect b) { }

	// RVA: 0x26AA6C0 Offset: 0x26AA6C0 VA: 0x26AA6C0
	private Vector2 GetLocalPointInWidgetSpace(Vector3 worldPoint) { }

	// RVA: 0x26AA824 Offset: 0x26AA824 VA: 0x26AA824
	private PhotoWallDraggableFrame.InteractionMode ResolveInteractionMode(Vector2 pressPoint, Rect targetRect) { }

	// RVA: 0x26AADB4 Offset: 0x26AADB4 VA: 0x26AADB4
	private static Vector2 GetFixedCornerForResize(PhotoWallDraggableFrame.InteractionMode mode, Rect targetRect) { }

	// RVA: 0x26ABA74 Offset: 0x26ABA74 VA: 0x26ABA74
	private Vector2 GetLocalPointOnDragPlane(Vector3 worldPoint, Transform relativeTo) { }

	// RVA: 0x26AA568 Offset: 0x26AA568 VA: 0x26AA568
	private static Rect GetWidgetLocalRect(UIWidget widget) { }

	// RVA: 0x26AAEE4 Offset: 0x26AAEE4 VA: 0x26AAEE4
	private static Vector2 GetPointInRelativeSpace(Transform widgetTransform, Transform relativeTo, Vector2 widgetLocalPoint) { }

	// RVA: 0x26AAF94 Offset: 0x26AAF94 VA: 0x26AAF94
	private static Vector2 GetDirectionInRelativeSpace(Transform widgetTransform, Transform relativeTo, Vector3 widgetLocalDirection) { }

	// RVA: 0x26AC8AC Offset: 0x26AC8AC VA: 0x26AC8AC
	private static Rect GetProjectedBoundsRect(UIWidget widget, Transform relativeTo, Vector2 origin, Vector2 axisX, Vector2 axisY) { }

	// RVA: 0x26AC574 Offset: 0x26AC574 VA: 0x26AC574
	private static int GetAxisSignX(PhotoWallDraggableFrame.InteractionMode mode) { }

	// RVA: 0x26AC5E8 Offset: 0x26AC5E8 VA: 0x26AC5E8
	private static int GetAxisSignY(PhotoWallDraggableFrame.InteractionMode mode) { }

	// RVA: 0x26AC2D4 Offset: 0x26AC2D4 VA: 0x26AC2D4
	private static Rect GetRectInSpace(UIWidget widget, Transform relativeTo) { }

	// RVA: 0x26ACB14 Offset: 0x26ACB14 VA: 0x26ACB14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum InteractionMode // TypeDefIndex: 18205
{

	// Fields
	public int value__; // 0x0
	public const PhotoWallDraggableFrame.InteractionMode None = 0;
	public const PhotoWallDraggableFrame.InteractionMode Move = 1;
	public const PhotoWallDraggableFrame.InteractionMode ResizeBottomLeft = 2;
	public const PhotoWallDraggableFrame.InteractionMode ResizeTopLeft = 3;
	public const PhotoWallDraggableFrame.InteractionMode ResizeTopRight = 4;
	public const PhotoWallDraggableFrame.InteractionMode ResizeBottomRight = 5;
}
