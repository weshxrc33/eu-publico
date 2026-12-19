// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCTutorialMaskController : UIBaseController // TypeDefIndex: 18830
{

	// Fields
	private UIHudUGCTutorialMaskView m_View; // 0xB0
	private UIWidget m_TargetWidget; // 0xB8
	private int m_OriginalPanelDepth; // 0xC0
	private bool m_UpdateMask; // 0xC4
	private bool m_AbovePopup; // 0xC5
	private bool m_MaskAll; // 0xC6
	private List<UIWidget> m_AdditionalTargets; // 0xC8
	private List<UIWidget> m_AdditionalHollowCenters; // 0xD0

	// Methods

	// RVA: 0x290C520 Offset: 0x290C520 VA: 0x290C520
	public static ResourceID GetResourceID() { }

	// RVA: 0x290C5D4 Offset: 0x290C5D4 VA: 0x290C5D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x290C7E8 Offset: 0x290C7E8 VA: 0x290C7E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x290CAC0 Offset: 0x290CAC0 VA: 0x290CAC0
	private void LateUpdate() { }

	// RVA: 0x290D1E8 Offset: 0x290D1E8 VA: 0x290D1E8
	public void BindMask(string hollowType, UIWidget targetWidget, bool update = true, bool abovePopup = true, bool disableCollider = false, bool maskAll = false) { }

	// RVA: 0x290CB48 Offset: 0x290CB48 VA: 0x290CB48
	private void SyncPanelDepthWithTarget() { }

	// RVA: 0x290CE88 Offset: 0x290CE88 VA: 0x290CE88
	private void SyncTargetWidgetGeometry() { }

	// RVA: 0x290DD74 Offset: 0x290DD74 VA: 0x290DD74
	public void AddHollowTarget(UIWidget targetWidget) { }

	// RVA: 0x290C874 Offset: 0x290C874 VA: 0x290C874
	private void ClearAdditionalHollowTargets() { }

	// RVA: 0x290D034 Offset: 0x290D034 VA: 0x290D034
	private void SyncAdditionalTargets() { }

	// RVA: 0x290D840 Offset: 0x290D840 VA: 0x290D840
	private void SyncWidgetToHollow(UIWidget target, UIWidget hollowCenter) { }

	// RVA: 0x290E1F4 Offset: 0x290E1F4 VA: 0x290E1F4
	public int GetPanelDepth() { }

	// RVA: 0x290D6F0 Offset: 0x290D6F0 VA: 0x290D6F0
	public void SetInputBlocking(bool blocking) { }

	// RVA: 0x290D2F4 Offset: 0x290D2F4 VA: 0x290D2F4
	private void ApplyHollowType(string hollowType) { }

	// RVA: 0x290D538 Offset: 0x290D538 VA: 0x290D538
	private void ApplyMaskAll() { }

	// RVA: 0x290E2E0 Offset: 0x290E2E0 VA: 0x290E2E0
	public void .ctor() { }

	// RVA: 0x290E3C4 Offset: 0x290E3C4 VA: 0x290E3C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x290E3CC Offset: 0x290E3CC VA: 0x290E3CC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
