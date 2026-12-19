// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_GridController : UIHUDUGC_PanelBaseController // TypeDefIndex: 19590
{

	// Fields
	private UGCHudPanelRepItem m_PanelCmpt; // 0xB0
	private UGCHudGridRepItem m_GridCmpt; // 0xB8
	private bool m_NeedRefreshGrid; // 0xC0

	// Methods

	// RVA: 0x2C5517C Offset: 0x2C5517C VA: 0x2C5517C Slot: 27
	public override bool IsChildPositionManaged(UIHUDUGC_BaseController child) { }

	// RVA: 0x2C551E8 Offset: 0x2C551E8 VA: 0x2C551E8 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2C5534C Offset: 0x2C5534C VA: 0x2C5534C Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2C559D4 Offset: 0x2C559D4 VA: 0x2C559D4 Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2C56D70 Offset: 0x2C56D70 VA: 0x2C56D70 Slot: 26
	public override void FlushPendingChanges() { }

	// RVA: 0x2C56EC4 Offset: 0x2C56EC4 VA: 0x2C56EC4
	private void MarkGridDirty() { }

	// RVA: 0x2C55C08 Offset: 0x2C55C08 VA: 0x2C55C08
	private void OnLayoutTypeChange(int cur) { }

	// RVA: 0x2C55DDC Offset: 0x2C55DDC VA: 0x2C55DDC
	private void OnContentOriginChange(int cur) { }

	// RVA: 0x2C55FB0 Offset: 0x2C55FB0 VA: 0x2C55FB0
	private void OnFillDirectionChange(int cur) { }

	// RVA: 0x2C56184 Offset: 0x2C56184 VA: 0x2C56184
	private void OnCellSizeChange(Vector2 cur) { }

	// RVA: 0x2C56394 Offset: 0x2C56394 VA: 0x2C56394
	private void OnSpaceChange(Vector2 cur) { }

	// RVA: 0x2C565A4 Offset: 0x2C565A4 VA: 0x2C565A4
	private void OnConstraintChange(int cur) { }

	// RVA: 0x2C56778 Offset: 0x2C56778 VA: 0x2C56778
	private void OnConstraintCountChange(int cur) { }

	// RVA: 0x2C56950 Offset: 0x2C56950 VA: 0x2C56950
	private void OnOffsetUpDownChange(Vector2 cur) { }

	// RVA: 0x2C56B60 Offset: 0x2C56B60 VA: 0x2C56B60
	private void OnOffsetLeftRightChange(Vector2 cur) { }

	// RVA: 0x2C56FB8 Offset: 0x2C56FB8 VA: 0x2C56FB8 Slot: 25
	public override void RefreshAlpha() { }

	// RVA: 0x2C57048 Offset: 0x2C57048 VA: 0x2C57048
	public void .ctor() { }

	// RVA: 0x2C57050 Offset: 0x2C57050 VA: 0x2C57050
	public bool <>iFixBaseProxy_IsChildPositionManaged(UIHUDUGC_BaseController P0) { }

	// RVA: 0x2C57058 Offset: 0x2C57058 VA: 0x2C57058
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2C57060 Offset: 0x2C57060 VA: 0x2C57060
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }

	// RVA: 0x2C57068 Offset: 0x2C57068 VA: 0x2C57068
	public void <>iFixBaseProxy_FlushPendingChanges() { }

	// RVA: 0x2C57070 Offset: 0x2C57070 VA: 0x2C57070
	public void <>iFixBaseProxy_RefreshAlpha() { }
}
