// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowTalentController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17058
{

	// Fields
	private UIModelHuntingGround m_Model; // 0x128
	private UIHGSnowTalentView m_View; // 0x130
	private UIHGSnowTalentNodeDetailController m_DetailNodeCtrl; // 0x138
	private UIHGSnowTalentDetailController m_TalentDetailCtrl; // 0x140
	private const string GUIDE_STEP4_KEY = "HgSnow_GuideStep4";

	// Methods

	// RVA: 0x2070178 Offset: 0x2070178 VA: 0x2070178
	public static ResourceID GetResourceID() { }

	// RVA: 0x2070224 Offset: 0x2070224 VA: 0x2070224 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2070618 Offset: 0x2070618 VA: 0x2070618 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2070E28 Offset: 0x2070E28 VA: 0x2070E28
	private void RefreshTalentCount() { }

	// RVA: 0x20709C8 Offset: 0x20709C8 VA: 0x20709C8
	private void InitTalentTree() { }

	// RVA: 0x2070ED0 Offset: 0x2070ED0 VA: 0x2070ED0
	private void RefreshTalentToken() { }

	// RVA: 0x2071090 Offset: 0x2071090 VA: 0x2071090 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2071170 Offset: 0x2071170 VA: 0x2071170 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x20711E0 Offset: 0x20711E0 VA: 0x20711E0
	private void OnShowTalentNodeDetail(UiHuntinggroundsnowShowtalentnodedetailContext ctx) { }

	// RVA: 0x207149C Offset: 0x207149C VA: 0x207149C
	public void SetDetailButtonActive(bool isActive) { }

	// RVA: 0x2071518 Offset: 0x2071518 VA: 0x2071518
	private void OnBtnDetailClick() { }

	// RVA: 0x2071690 Offset: 0x2071690 VA: 0x2071690
	private void OnBtnTalentTokenClick() { }

	// RVA: 0x20718D0 Offset: 0x20718D0 VA: 0x20718D0 Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20719AC Offset: 0x20719AC VA: 0x20719AC Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2071A38 Offset: 0x2071A38 VA: 0x2071A38
	public void .ctor() { }

	// RVA: 0x2071AC0 Offset: 0x2071AC0 VA: 0x2071AC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2071AC8 Offset: 0x2071AC8 VA: 0x2071AC8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}
