// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleVScrollTableContainerController : UIRuleTabPanelBaseController // TypeDefIndex: 18592
{

	// Fields
	private UIRuleVScrollTableContainerView m_View; // 0xC0
	private float m_Width; // 0xC8
	public CVScrollTableContainerData Data; // 0xD0

	// Methods

	// RVA: 0x281E5A0 Offset: 0x281E5A0 VA: 0x281E5A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x281E64C Offset: 0x281E64C VA: 0x281E64C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x281E8D8 Offset: 0x281E8D8 VA: 0x281E8D8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x281E93C Offset: 0x281E93C VA: 0x281E93C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x281E9A0 Offset: 0x281E9A0 VA: 0x281E9A0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x281EA4C Offset: 0x281EA4C VA: 0x281EA4C
	private void OnScrollViewDragStarted() { }

	// RVA: 0x281EB14 Offset: 0x281EB14 VA: 0x281EB14
	public void SetViewData(CVScrollTableContainerData data, float width) { }

	// RVA: 0x281EE14 Offset: 0x281EE14 VA: 0x281EE14
	private void BuildChildComponent(Transform container, IModeEditComponentData componentData, bool isLastOne, bool isFirstOne) { }

	// RVA: 0x281F2D4 Offset: 0x281F2D4 VA: 0x281F2D4
	private void Reposition() { }

	// RVA: 0x281F354 Offset: 0x281F354 VA: 0x281F354 Slot: 56
	public override void ScrollToTargetUIRuleCtrl(int id) { }

	// RVA: 0x281F8B4 Offset: 0x281F8B4 VA: 0x281F8B4 Slot: 57
	public override void ScrollToTargetShopCtrl(string shopID) { }

	// RVA: 0x281FC64 Offset: 0x281FC64 VA: 0x281FC64
	public void .ctor() { }

	// RVA: 0x281FCEC Offset: 0x281FCEC VA: 0x281FCEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x281FCF4 Offset: 0x281FCF4 VA: 0x281FCF4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x281FCFC Offset: 0x281FCFC VA: 0x281FCFC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x281FD04 Offset: 0x281FD04 VA: 0x281FD04
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x281FD0C Offset: 0x281FD0C VA: 0x281FD0C
	public void <>iFixBaseProxy_ScrollToTargetUIRuleCtrl(int P0) { }

	// RVA: 0x281FD70 Offset: 0x281FD70 VA: 0x281FD70
	public void <>iFixBaseProxy_ScrollToTargetShopCtrl(string P0) { }
}
