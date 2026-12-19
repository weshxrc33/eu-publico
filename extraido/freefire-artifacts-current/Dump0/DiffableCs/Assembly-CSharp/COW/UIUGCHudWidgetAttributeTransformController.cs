// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetAttributeTransformController : UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData> // TypeDefIndex: 19462
{

	// Fields
	private UIUGCHudWidgetAttributeTransformView m_View; // 0xD8
	private UIUGCHudWidgetAttributeTransformItemController m_ItemX; // 0xE0
	private UIUGCHudWidgetAttributeTransformItemController m_ItemY; // 0xE8
	private UIUGCHudWidgetAttributeTransformItemController m_ItemWidth; // 0xF0
	private UIUGCHudWidgetAttributeTransformItemController m_ItemHeight; // 0xF8
	private UIUGCHudWidgetAttributeTransformItemController m_ItemAngle; // 0x100
	private bool m_IsExtend; // 0x108

	// Properties
	public override UIUGCHudWidgetAttributeTransformController.TransformData AttributeData { get; set; }

	// Methods

	// RVA: 0x2BBE3AC Offset: 0x2BBE3AC VA: 0x2BBE3AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BBE458 Offset: 0x2BBE458 VA: 0x2BBE458 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BBEAB4 Offset: 0x2BBEAB4 VA: 0x2BBEAB4 Slot: 56
	protected override UIUGCHudWidgetAttributeEnum GetAttributeEnum() { }

	// RVA: 0x2BBEB14 Offset: 0x2BBEB14 VA: 0x2BBEB14 Slot: 63
	public override void InitAttribute(UIUGCHudWidgetAttributeTransformController.TransformData data) { }

	// RVA: 0x2BBF184 Offset: 0x2BBF184 VA: 0x2BBF184 Slot: 61
	public override UIUGCHudWidgetAttributeTransformController.TransformData get_AttributeData() { }

	// RVA: 0x2BBF1F8 Offset: 0x2BBF1F8 VA: 0x2BBF1F8 Slot: 62
	public override void set_AttributeData(UIUGCHudWidgetAttributeTransformController.TransformData value) { }

	// RVA: 0x2BBF440 Offset: 0x2BBF440 VA: 0x2BBF440
	public void InitAttributePosition(int x, int y) { }

	// RVA: 0x2BBF75C Offset: 0x2BBF75C VA: 0x2BBF75C
	public void InitAttributeSize(int width, int height) { }

	// RVA: 0x2BBFA74 Offset: 0x2BBFA74 VA: 0x2BBFA74
	public void InitAttributeAngle(int angle) { }

	// RVA: 0x2BBE694 Offset: 0x2BBE694 VA: 0x2BBE694
	private void InitTransformItems() { }

	// RVA: 0x2BBFC30 Offset: 0x2BBFC30 VA: 0x2BBFC30
	private void OnXChanged() { }

	// RVA: 0x2BBFE24 Offset: 0x2BBFE24 VA: 0x2BBFE24
	private void OnYChanged() { }

	// RVA: 0x2BBFFB8 Offset: 0x2BBFFB8 VA: 0x2BBFFB8
	private void OnWidthChanged() { }

	// RVA: 0x2BC014C Offset: 0x2BC014C VA: 0x2BC014C
	private void OnHeightChanged() { }

	// RVA: 0x2BC02E0 Offset: 0x2BC02E0 VA: 0x2BC02E0
	private void OnAngleChanged() { }

	// RVA: 0x2BC0474 Offset: 0x2BC0474 VA: 0x2BC0474
	private void OnClickBtn() { }

	// RVA: 0x2BC0604 Offset: 0x2BC0604 VA: 0x2BC0604
	public void .ctor() { }

	// RVA: 0x2BC065C Offset: 0x2BC065C VA: 0x2BC065C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct TransformData : IEquatable<UIUGCHudWidgetAttributeTransformController.TransformData> // TypeDefIndex: 19461
{

	// Fields
	public int X; // 0x0
	public int Y; // 0x4
	public int Width; // 0x8
	public int Height; // 0xC
	public int Angle; // 0x10

	// Methods

	// RVA: 0x2BBF68C Offset: 0x2BBF68C VA: 0x2BBF68C
	public void SetX(int x) { }

	// RVA: 0x2BBF6F4 Offset: 0x2BBF6F4 VA: 0x2BBF6F4
	public void SetY(int y) { }

	// RVA: 0x2BBF9A4 Offset: 0x2BBF9A4 VA: 0x2BBF9A4
	public void SetWidth(int width) { }

	// RVA: 0x2BBFA0C Offset: 0x2BBFA0C VA: 0x2BBFA0C
	public void SetHeight(int height) { }

	// RVA: 0x2BBFBC8 Offset: 0x2BBFBC8 VA: 0x2BBFBC8
	public void SetAngle(int angle) { }

	// RVA: 0x2BC086C Offset: 0x2BC086C VA: 0x2BC086C
	public static UIUGCHudWidgetAttributeTransformController.TransformData Create(Vector2 localPosition, int width, int height, float angle) { }

	[IDTag(0)]
	// RVA: 0x2BBF358 Offset: 0x2BBF358 VA: 0x2BBF358 Slot: 4
	public bool Equals(UIUGCHudWidgetAttributeTransformController.TransformData other) { }

	[IDTag(1)]
	// RVA: 0x2BC0CD0 Offset: 0x2BC0CD0 VA: 0x2BC0CD0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2BC0E78 Offset: 0x2BC0E78 VA: 0x2BC0E78 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2BC0F90 Offset: 0x2BC0F90 VA: 0x2BC0F90
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x2BC1090 Offset: 0x2BC1090 VA: 0x2BC1090
	public int <>iFixBaseProxy_GetHashCode() { }
}
