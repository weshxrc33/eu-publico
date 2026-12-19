// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisPreStartRecommendController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16972
{

	// Fields
	private UIHippoCrisisPreStartRecommendView m_View; // 0x128
	private UIHippoCrisisCommonTopCurrencyController m_CurrencyCtrl; // 0x130
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x138
	private List<UIHippoCrisisRecommendEquipmentController> m_Ctrls; // 0x140

	// Methods

	// RVA: 0x2030F14 Offset: 0x2030F14 VA: 0x2030F14
	public static ResourceID GetResourceID() { }

	// RVA: 0x2030FC0 Offset: 0x2030FC0 VA: 0x2030FC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x203143C Offset: 0x203143C VA: 0x203143C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2031AE8 Offset: 0x2031AE8 VA: 0x2031AE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2031B4C Offset: 0x2031B4C VA: 0x2031B4C Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x20312E8 Offset: 0x20312E8 VA: 0x20312E8
	private void InitTopRightBar() { }

	// RVA: 0x2031BAC Offset: 0x2031BAC VA: 0x2031BAC
	private void OnCloseBtnClick() { }

	// RVA: 0x2031C6C Offset: 0x2031C6C VA: 0x2031C6C
	private void OnHelpBtnClick() { }

	// RVA: 0x20314A8 Offset: 0x20314A8 VA: 0x20314A8
	private void InitRecommendPreset() { }

	// RVA: 0x2031DB0 Offset: 0x2031DB0 VA: 0x2031DB0
	private void AddBestOwnedEquipments() { }

	// RVA: 0x2032020 Offset: 0x2032020 VA: 0x2032020 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2032248 Offset: 0x2032248 VA: 0x2032248 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x20322D4 Offset: 0x20322D4 VA: 0x20322D4 Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x2032388 Offset: 0x2032388 VA: 0x2032388
	public void .ctor() { }

	// RVA: 0x2032440 Offset: 0x2032440 VA: 0x2032440
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2032448 Offset: 0x2032448 VA: 0x2032448
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2032450 Offset: 0x2032450 VA: 0x2032450
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2032458 Offset: 0x2032458 VA: 0x2032458
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x2032460 Offset: 0x2032460 VA: 0x2032460
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
