// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIHUDUGC_PanelBaseController : UIHUDUGC_BaseController // TypeDefIndex: 19643
{

	// Fields
	public UGCUIPanel m_Panel; // 0xA8

	// Methods

	// RVA: 0x2C94420 Offset: 0x2C94420 VA: 0x2C94420
	public void BindWidget(UGCUIPanel widget) { }

	// RVA: 0x2C945C0 Offset: 0x2C945C0 VA: 0x2C945C0 Slot: 15
	protected override Vector3 GetRectLocalPosition() { }

	// RVA: 0x2C94628 Offset: 0x2C94628 VA: 0x2C94628 Slot: 9
	public override void DestroyEntity() { }

	// RVA: 0x2C9469C Offset: 0x2C9469C VA: 0x2C9469C Slot: 19
	protected override void OnAnchorPositionChanged(Vector3 cur) { }

	// RVA: 0x2C94928 Offset: 0x2C94928 VA: 0x2C94928 Slot: 20
	protected override void OnAnchorMinChanged(Vector2 cur) { }

	// RVA: 0x2C94B98 Offset: 0x2C94B98 VA: 0x2C94B98 Slot: 21
	protected override void OnAnchorMaxChanged(Vector2 cur) { }

	// RVA: 0x2C94E08 Offset: 0x2C94E08 VA: 0x2C94E08 Slot: 22
	protected override void OnPivotChanged(Vector2 cur) { }

	// RVA: 0x2C94F1C Offset: 0x2C94F1C VA: 0x2C94F1C Slot: 23
	protected override void OnSizeDeltaChanged(Vector2 cur) { }

	// RVA: 0x2C9518C Offset: 0x2C9518C VA: 0x2C9518C Slot: 24
	protected override void OnAngleChanged(float cur) { }

	// RVA: 0x2C95290 Offset: 0x2C95290 VA: 0x2C95290 Slot: 12
	protected override void OnParentEntityIDChanged(string cur) { }

	// RVA: 0x2C95820 Offset: 0x2C95820 VA: 0x2C95820 Slot: 30
	protected virtual void OnAlphaChanged(float cur) { }

	// RVA: 0x2C95B08 Offset: 0x2C95B08 VA: 0x2C95B08
	protected void OnBgAlphaChange(float cur) { }

	// RVA: 0x2C95C18 Offset: 0x2C95C18 VA: 0x2C95C18
	protected void OnBgColorChange(int cur) { }

	// RVA: 0x2C95D14 Offset: 0x2C95D14 VA: 0x2C95D14
	protected void OnBgFillChange(bool cur) { }

	// RVA: 0x2C95E08 Offset: 0x2C95E08 VA: 0x2C95E08
	protected void OnBgNameChange(string cur) { }

	// RVA: 0x2C95EFC Offset: 0x2C95EFC VA: 0x2C95EFC
	protected void OnBgSizeDeltaChange(Vector2 cur) { }

	// RVA: 0x2C95FFC Offset: 0x2C95FFC VA: 0x2C95FFC
	protected void OnClippingTypeChange(int cur) { }

	// RVA: 0x2C960F0 Offset: 0x2C960F0 VA: 0x2C960F0
	protected void OnMaskNameChange(string cur) { }

	// RVA: 0x2C961E4 Offset: 0x2C961E4 VA: 0x2C961E4
	protected void OnSoftnessChange(Vector2 cur) { }

	// RVA: 0x2C95308 Offset: 0x2C95308 VA: 0x2C95308
	private void TryBindWidget() { }

	// RVA: 0x2C962E4 Offset: 0x2C962E4 VA: 0x2C962E4
	public void DynamicCreateWidget(Transform parent) { }

	// RVA: 0x2C96B98 Offset: 0x2C96B98 VA: 0x2C96B98 Slot: 13
	protected override void OnHostHudEntityChanged(string cur) { }

	// RVA: 0x2C96C10 Offset: 0x2C96C10 VA: 0x2C96C10 Slot: 29
	public override void SetParentHasChanged() { }

	// RVA: 0x2C96CFC Offset: 0x2C96CFC VA: 0x2C96CFC
	protected void .ctor() { }

	// RVA: 0x2C96D04 Offset: 0x2C96D04 VA: 0x2C96D04
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C96D0C Offset: 0x2C96D0C VA: 0x2C96D0C
	public void <>iFixBaseProxy_OnAnchorPositionChanged(Vector3 P0) { }

	// RVA: 0x2C96D14 Offset: 0x2C96D14 VA: 0x2C96D14
	public void <>iFixBaseProxy_OnAnchorMinChanged(Vector2 P0) { }

	// RVA: 0x2C96D1C Offset: 0x2C96D1C VA: 0x2C96D1C
	public void <>iFixBaseProxy_OnAnchorMaxChanged(Vector2 P0) { }

	// RVA: 0x2C96D24 Offset: 0x2C96D24 VA: 0x2C96D24
	public void <>iFixBaseProxy_OnPivotChanged(Vector2 P0) { }

	// RVA: 0x2C96D2C Offset: 0x2C96D2C VA: 0x2C96D2C
	public void <>iFixBaseProxy_OnSizeDeltaChanged(Vector2 P0) { }

	// RVA: 0x2C96D34 Offset: 0x2C96D34 VA: 0x2C96D34
	public void <>iFixBaseProxy_OnAngleChanged(float P0) { }

	// RVA: 0x2C96D3C Offset: 0x2C96D3C VA: 0x2C96D3C
	public void <>iFixBaseProxy_OnParentEntityIDChanged(string P0) { }

	// RVA: 0x2C96D44 Offset: 0x2C96D44 VA: 0x2C96D44
	public void <>iFixBaseProxy_OnHostHudEntityChanged(string P0) { }

	// RVA: 0x2C96D4C Offset: 0x2C96D4C VA: 0x2C96D4C
	public void <>iFixBaseProxy_SetParentHasChanged() { }
}
