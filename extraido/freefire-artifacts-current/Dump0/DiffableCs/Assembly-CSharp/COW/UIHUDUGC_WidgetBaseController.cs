// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIHUDUGC_WidgetBaseController : UIHUDUGC_BaseController // TypeDefIndex: 19699
{

	// Fields
	public UGCHudWidget m_Widget; // 0xA8

	// Methods

	// RVA: 0x2CF6DFC Offset: 0x2CF6DFC VA: 0x2CF6DFC Slot: 30
	public virtual void BindWidget(UGCHudWidget widget) { }

	// RVA: 0x2CF6F9C Offset: 0x2CF6F9C VA: 0x2CF6F9C Slot: 15
	protected override Vector3 GetRectLocalPosition() { }

	// RVA: 0x2CF7004 Offset: 0x2CF7004 VA: 0x2CF7004 Slot: 9
	public override void DestroyEntity() { }

	// RVA: 0x2CF7078 Offset: 0x2CF7078 VA: 0x2CF7078 Slot: 19
	protected override void OnAnchorPositionChanged(Vector3 cur) { }

	// RVA: 0x2CF7304 Offset: 0x2CF7304 VA: 0x2CF7304 Slot: 20
	protected override void OnAnchorMinChanged(Vector2 cur) { }

	// RVA: 0x2CF7574 Offset: 0x2CF7574 VA: 0x2CF7574 Slot: 21
	protected override void OnAnchorMaxChanged(Vector2 cur) { }

	// RVA: 0x2CF77D8 Offset: 0x2CF77D8 VA: 0x2CF77D8 Slot: 22
	protected override void OnPivotChanged(Vector2 cur) { }

	// RVA: 0x2CF78EC Offset: 0x2CF78EC VA: 0x2CF78EC Slot: 23
	protected override void OnSizeDeltaChanged(Vector2 cur) { }

	// RVA: 0x2CF7B50 Offset: 0x2CF7B50 VA: 0x2CF7B50 Slot: 24
	protected override void OnAngleChanged(float cur) { }

	// RVA: 0x2CF7C54 Offset: 0x2CF7C54 VA: 0x2CF7C54
	protected void OnColorChanged(int cur) { }

	// RVA: 0x2CF7DD4 Offset: 0x2CF7DD4 VA: 0x2CF7DD4 Slot: 31
	protected virtual void OnAlphaChanged(float cur) { }

	// RVA: 0x2CF80A8 Offset: 0x2CF80A8 VA: 0x2CF80A8 Slot: 12
	protected override void OnParentEntityIDChanged(string cur) { }

	// RVA: 0x2CF8134 Offset: 0x2CF8134 VA: 0x2CF8134 Slot: 32
	protected virtual void TryBindWidget() { }

	// RVA: 0x2CF8678 Offset: 0x2CF8678 VA: 0x2CF8678 Slot: 33
	public virtual void DynamicCreateWidget(Transform parent) { }

	// RVA: 0x2CF8DDC Offset: 0x2CF8DDC VA: 0x2CF8DDC Slot: 13
	protected override void OnHostHudEntityChanged(string cur) { }

	// RVA: 0x2CF6DE4 Offset: 0x2CF6DE4 VA: 0x2CF6DE4
	protected void .ctor() { }

	// RVA: 0x2CF8E68 Offset: 0x2CF8E68 VA: 0x2CF8E68
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2CF8E70 Offset: 0x2CF8E70 VA: 0x2CF8E70
	public void <>iFixBaseProxy_OnAnchorPositionChanged(Vector3 P0) { }

	// RVA: 0x2CF8E78 Offset: 0x2CF8E78 VA: 0x2CF8E78
	public void <>iFixBaseProxy_OnAnchorMinChanged(Vector2 P0) { }

	// RVA: 0x2CF8E80 Offset: 0x2CF8E80 VA: 0x2CF8E80
	public void <>iFixBaseProxy_OnAnchorMaxChanged(Vector2 P0) { }

	// RVA: 0x2CF8E88 Offset: 0x2CF8E88 VA: 0x2CF8E88
	public void <>iFixBaseProxy_OnPivotChanged(Vector2 P0) { }

	// RVA: 0x2CF8E90 Offset: 0x2CF8E90 VA: 0x2CF8E90
	public void <>iFixBaseProxy_OnSizeDeltaChanged(Vector2 P0) { }

	// RVA: 0x2CF8E98 Offset: 0x2CF8E98 VA: 0x2CF8E98
	public void <>iFixBaseProxy_OnAngleChanged(float P0) { }

	// RVA: 0x2CF8EA0 Offset: 0x2CF8EA0 VA: 0x2CF8EA0
	public void <>iFixBaseProxy_OnParentEntityIDChanged(string P0) { }

	// RVA: 0x2CF8EA8 Offset: 0x2CF8EA8 VA: 0x2CF8EA8
	public void <>iFixBaseProxy_OnHostHudEntityChanged(string P0) { }
}
