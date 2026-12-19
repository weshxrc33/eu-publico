// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMilestone_MissionPopupWndController : UIBigEvent_Template_MissionPopupWndBaseController // TypeDefIndex: 14996
{

	// Fields
	private UIMilestone_MissionPopupWndView m_View; // 0x188
	private List<MilestoneMissionData> m_ListMissionDatas; // 0x190
	private List<UIBaseController> m_ListControllers; // 0x198

	// Properties
	protected override UICommonRewardWndController.WndStyleEnum WndStyle { get; }

	// Methods

	// RVA: 0x1805DB4 Offset: 0x1805DB4 VA: 0x1805DB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1805E60 Offset: 0x1805E60 VA: 0x1805E60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18061F8 Offset: 0x18061F8 VA: 0x18061F8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1806250 Offset: 0x1806250 VA: 0x1806250
	private void OnClickBtnMaskClose() { }

	// RVA: 0x18062AC Offset: 0x18062AC VA: 0x18062AC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1806348 Offset: 0x1806348 VA: 0x1806348 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1806554 Offset: 0x1806554 VA: 0x1806554 Slot: 89
	public override EBigEventTemplateType GetTemplateType() { }

	// RVA: 0x18065AC Offset: 0x18065AC VA: 0x18065AC Slot: 85
	protected override UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x1806604 Offset: 0x1806604 VA: 0x1806604 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1806668 Offset: 0x1806668 VA: 0x1806668
	private void InitCloseBtnShowState() { }

	// RVA: 0x1806878 Offset: 0x1806878 VA: 0x1806878 Slot: 88
	protected override void ReloadMissionList() { }

	// RVA: 0x1807418 Offset: 0x1807418 VA: 0x1807418
	private MilestoneMissionData GetMilestoneMissionData(int index) { }

	// RVA: 0x18075A4 Offset: 0x18075A4 VA: 0x18075A4 Slot: 87
	protected override void OnClickAllClaimedBtn() { }

	// RVA: 0x1807D88 Offset: 0x1807D88 VA: 0x1807D88
	public void .ctor() { }

	// RVA: 0x1807D90 Offset: 0x1807D90 VA: 0x1807D90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1807D98 Offset: 0x1807D98 VA: 0x1807D98
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1807DA0 Offset: 0x1807DA0 VA: 0x1807DA0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1807DA8 Offset: 0x1807DA8 VA: 0x1807DA8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1807DB0 Offset: 0x1807DB0 VA: 0x1807DB0
	public EBigEventTemplateType <>iFixBaseProxy_GetTemplateType() { }

	// RVA: 0x1807DB8 Offset: 0x1807DB8 VA: 0x1807DB8
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_get_WndStyle() { }

	// RVA: 0x1807DC0 Offset: 0x1807DC0 VA: 0x1807DC0
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x1807DC8 Offset: 0x1807DC8 VA: 0x1807DC8
	public void <>iFixBaseProxy_ReloadMissionList() { }

	// RVA: 0x1807DD0 Offset: 0x1807DD0 VA: 0x1807DD0
	public void <>iFixBaseProxy_OnClickAllClaimedBtn() { }
}
