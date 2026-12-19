// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetSelectorController : UIBaseController // TypeDefIndex: 19496
{

	// Fields
	private UIUGCHudWidgetSelectorView m_View; // 0xB0
	private UGCHudWidget m_Widget; // 0xB8
	private Transform m_FrameTrans; // 0xC0
	private UIModelUGCHudEdit m_Model; // 0xC8
	private bool m_IsPressWidget; // 0xD0
	private bool m_IsDrag; // 0xD1
	private Vector3 m_LastLocalPosition; // 0xD4
	private const int MIN_WIDTH = 6;
	private const int MIN_HEIGHT = 6;

	// Properties
	public int Width { get; }
	public int Height { get; }
	public Transform FrameTrans { get; }
	public UIWidget FrameWidget { get; }
	public UGCHudWidget Widget { get; }

	// Methods

	// RVA: 0x2BFA918 Offset: 0x2BFA918 VA: 0x2BFA918
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BFA9C4 Offset: 0x2BFA9C4 VA: 0x2BFA9C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BFB304 Offset: 0x2BFB304 VA: 0x2BFB304 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2BFB3B0 Offset: 0x2BFB3B0 VA: 0x2BFB3B0
	public int get_Width() { }

	// RVA: 0x2BFB420 Offset: 0x2BFB420 VA: 0x2BFB420
	public int get_Height() { }

	// RVA: 0x2BFB490 Offset: 0x2BFB490 VA: 0x2BFB490
	public Transform get_FrameTrans() { }

	// RVA: 0x2BFB4F0 Offset: 0x2BFB4F0 VA: 0x2BFB4F0
	public UIWidget get_FrameWidget() { }

	// RVA: 0x2BFB558 Offset: 0x2BFB558 VA: 0x2BFB558
	public UGCHudWidget get_Widget() { }

	// RVA: 0x2BFB5B8 Offset: 0x2BFB5B8 VA: 0x2BFB5B8
	public void BindWidget(UGCHudWidget widget) { }

	// RVA: 0x2BFBDE4 Offset: 0x2BFBDE4 VA: 0x2BFBDE4
	public void SetPosition(Vector3 positon) { }

	// RVA: 0x2BFBEF8 Offset: 0x2BFBEF8 VA: 0x2BFBEF8
	public void SetRotation(Quaternion rotation) { }

	// RVA: 0x2BFC044 Offset: 0x2BFC044 VA: 0x2BFC044
	public void ResizeWidget(UIWidget.Pivot pivot, float x, float y) { }

	// RVA: 0x2BFC344 Offset: 0x2BFC344 VA: 0x2BFC344
	public void RotateWidget(float deltaAngle) { }

	// RVA: 0x2BFC3F8 Offset: 0x2BFC3F8 VA: 0x2BFC3F8
	public void SetFrameColor(Color frameColor) { }

	// RVA: 0x2BFC4B0 Offset: 0x2BFC4B0 VA: 0x2BFC4B0
	private void OnBindWidgetPositionChanged() { }

	// RVA: 0x2BFC594 Offset: 0x2BFC594 VA: 0x2BFC594
	private void OnBindWidgetRotationChanged() { }

	// RVA: 0x2BFC69C Offset: 0x2BFC69C VA: 0x2BFC69C
	private void OnBindWidgetSizeChanged() { }

	// RVA: 0x2BFC818 Offset: 0x2BFC818 VA: 0x2BFC818
	private void OnDragStart(GameObject go) { }

	// RVA: 0x2BFCBF8 Offset: 0x2BFCBF8 VA: 0x2BFCBF8
	private void OnDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x2BFCF04 Offset: 0x2BFCF04 VA: 0x2BFCF04
	private void OnDragEnd(GameObject go) { }

	// RVA: 0x2BFD0A8 Offset: 0x2BFD0A8 VA: 0x2BFD0A8
	private void OnWidgetPress(GameObject go, bool pressed) { }

	// RVA: 0x2BFD218 Offset: 0x2BFD218 VA: 0x2BFD218
	private void OnWidgetDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x2BFD420 Offset: 0x2BFD420 VA: 0x2BFD420
	private void OnClickTopLeft(GameObject go) { }

	// RVA: 0x2BFD818 Offset: 0x2BFD818 VA: 0x2BFD818
	private void OnClickBottomLeft(GameObject go) { }

	// RVA: 0x2BFCB48 Offset: 0x2BFCB48 VA: 0x2BFCB48
	private void OnAdjustPointDragStart(UIWidget.Pivot pivotType, GameObject point) { }

	// RVA: 0x2BFCC98 Offset: 0x2BFCC98 VA: 0x2BFCC98
	private void OnAdjustPointDrag(UIWidget.Pivot pivotType, Vector2 delta, GameObject point) { }

	// RVA: 0x2BFD000 Offset: 0x2BFD000 VA: 0x2BFD000
	private void OnAdjustPointDragEnd(UIWidget.Pivot pivotType, GameObject point) { }

	// RVA: 0x2BFC894 Offset: 0x2BFC894 VA: 0x2BFC894
	private UIWidget.Pivot GetPivot(GameObject go) { }

	// RVA: 0x2BFDB1C Offset: 0x2BFDB1C VA: 0x2BFDB1C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2BFDBA4 Offset: 0x2BFDBA4 VA: 0x2BFDBA4
	private void <OnClickTopLeft>b__36_0() { }

	// RVA: 0x2BFDBC8 Offset: 0x2BFDBC8 VA: 0x2BFDBC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BFDBD0 Offset: 0x2BFDBD0 VA: 0x2BFDBD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
