// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIExchangeMallPopWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 17643
{

	// Fields
	private UIExchangeMallPopWndView m_View; // 0xF0
	private UIModelMall m_ModelMall; // 0xF8
	private uint m_CurrencyId; // 0x100
	private uint m_CommodityId; // 0x104
	private const uint CURRENCY_BTN_GREY = 285179775;
	private const uint CURRENCY_LABEL_GREY = 285179775;
	private List<ExchangeStoreItemDesc> m_CurrentDataList; // 0x108

	// Methods

	// RVA: 0x23A49D8 Offset: 0x23A49D8 VA: 0x23A49D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x23A4A84 Offset: 0x23A4A84 VA: 0x23A4A84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23A4E74 Offset: 0x23A4E74 VA: 0x23A4E74 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23A502C Offset: 0x23A502C VA: 0x23A502C
	public void SetViewData(uint currencyId, string titleKey) { }

	// RVA: 0x23A51CC Offset: 0x23A51CC VA: 0x23A51CC
	private void RefreshViewData(bool needResort = true) { }

	// RVA: 0x23A54BC Offset: 0x23A54BC VA: 0x23A54BC
	private void OnRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x23A52D0 Offset: 0x23A52D0 VA: 0x23A52D0
	private void RefreshExchangeNum() { }

	// RVA: 0x23A56B4 Offset: 0x23A56B4 VA: 0x23A56B4
	private void OnExchangeItemSelect(uint id, uint id1) { }

	// RVA: 0x23A5738 Offset: 0x23A5738 VA: 0x23A5738
	private void RefreshItemView(uint commodityID) { }

	// RVA: 0x23A5A78 Offset: 0x23A5A78 VA: 0x23A5A78
	private void SetMoneyBtnData(ExchangeStoreItemDesc exchangeItemDesc) { }

	// RVA: 0x23A5C68 Offset: 0x23A5C68 VA: 0x23A5C68
	private void MoneyBtnColorGrey() { }

	// RVA: 0x23A5D44 Offset: 0x23A5D44 VA: 0x23A5D44
	private void MoneyBtnColorReset() { }

	// RVA: 0x23A5E14 Offset: 0x23A5E14 VA: 0x23A5E14
	private void OnBtnExchangeClick() { }

	// RVA: 0x23A620C Offset: 0x23A620C VA: 0x23A620C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23A62EC Offset: 0x23A62EC VA: 0x23A62EC Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23A635C Offset: 0x23A635C VA: 0x23A635C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23A6364 Offset: 0x23A6364 VA: 0x23A6364
	private bool <OnRewardWndClose>b__12_0(ExchangeStoreItemDesc x) { }

	// RVA: 0x23A6388 Offset: 0x23A6388 VA: 0x23A6388
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23A6390 Offset: 0x23A6390 VA: 0x23A6390
	public void <>iFixBaseProxy_OnUIDestory() { }
}
