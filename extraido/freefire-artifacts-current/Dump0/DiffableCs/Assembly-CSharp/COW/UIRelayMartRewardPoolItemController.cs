// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartRewardPoolItemController : UIBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18428
{

	// Fields
	protected UIRelayMartRewardPoolItemView m_View; // 0xB0
	protected Transform m_RewardItemContainer; // 0xB8
	protected UIButton m_BtnCartAction; // 0xC0
	protected GameObject m_NormalState; // 0xC8
	protected GameObject m_GrayState; // 0xD0
	protected GameObject m_DiamondPriceGridContainer; // 0xD8
	protected UILabel m_ActualPrice; // 0xE0
	protected UILabel m_OriginalPrice; // 0xE8
	protected UILabel m_DiscountLabel; // 0xF0
	protected GameObject m_CoreItemVFX; // 0xF8
	protected GameObject m_OwnedState; // 0x100
	protected GameObject m_PreviewFemale; // 0x108
	protected GameObject m_PreviewMale; // 0x110
	protected GameObject m_PreviewCommon; // 0x118
	protected GameObject m_LimitedTitle; // 0x120
	protected GameObject m_OwnedTitle; // 0x128
	protected GameObject m_AddedState; // 0x130
	protected RelayMartShopDesc m_RewardItem; // 0x138
	protected UIModelRelayMart m_ModelRelayMart; // 0x140
	protected UIModelMall m_ModelMall; // 0x148
	protected UIModelInventory m_ModelInventory; // 0x150
	protected UIRelayMartItemMidController m_UIRelayMartItemMidController; // 0x158
	protected CSSharedItemData m_ItemData; // 0x160
	protected bool m_HavePurchaseTimes; // 0x168
	private ResourceID m_CoreItemVFXResId; // 0x16C
	private GameObject m_CoreItemVFXObj; // 0x170

	// Methods

	// RVA: 0x2770418 Offset: 0x2770418 VA: 0x2770418 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2770BE8 Offset: 0x2770BE8 VA: 0x2770BE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27716A0 Offset: 0x27716A0 VA: 0x27716A0 Slot: 61
	protected virtual void InitializeViewElements() { }

	// RVA: 0x27718AC Offset: 0x27718AC VA: 0x27718AC Slot: 62
	protected virtual void InitClickEvent() { }

	// RVA: 0x2771F18 Offset: 0x2771F18 VA: 0x2771F18
	public static ResourceID GetResourceID() { }

	// RVA: 0x2771FCC Offset: 0x2771FCC VA: 0x2771FCC Slot: 63
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x277265C Offset: 0x277265C VA: 0x277265C Slot: 64
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x27726E8 Offset: 0x27726E8 VA: 0x27726E8
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x2772D24 Offset: 0x2772D24 VA: 0x2772D24 Slot: 65
	protected virtual void RefreshHighLightState() { }

	// RVA: 0x2772DD0 Offset: 0x2772DD0 VA: 0x2772DD0 Slot: 66
	public virtual void OnItemBtnClick() { }

	// RVA: 0x2772EFC Offset: 0x2772EFC VA: 0x2772EFC
	public void OnRelayMartRewardPoolItemClick(UiRelaymartRewardpoolitemClickContext ctx) { }

	// RVA: 0x2771A60 Offset: 0x2771A60 VA: 0x2771A60 Slot: 67
	protected virtual void SetHighLightState(bool isSelected) { }

	// RVA: 0x2771B28 Offset: 0x2771B28 VA: 0x2771B28 Slot: 68
	protected virtual void RefreshItem() { }

	// RVA: 0x2771C4C Offset: 0x2771C4C VA: 0x2771C4C Slot: 69
	protected virtual void RepositionItemIcon() { }

	// RVA: 0x27720AC Offset: 0x27720AC VA: 0x27720AC
	private void RefreshButtonState() { }

	// RVA: 0x2772F78 Offset: 0x2772F78 VA: 0x2772F78
	private void SafeSetActive(GameObject gameObject, bool active) { }

	// RVA: 0x27721EC Offset: 0x27721EC VA: 0x27721EC
	private void RefreshRewardDiamondPrice() { }

	// RVA: 0x277240C Offset: 0x277240C VA: 0x277240C
	private void RefreshDiscountLabel() { }

	// RVA: 0x2772954 Offset: 0x2772954 VA: 0x2772954
	private void RefreshCoreItemVFX() { }

	// RVA: 0x2772C10 Offset: 0x2772C10 VA: 0x2772C10
	private void RefreshOwnedStatus() { }

	// RVA: 0x2773430 Offset: 0x2773430 VA: 0x2773430 Slot: 70
	protected virtual void SetPreviewTitle() { }

	// RVA: 0x2772B2C Offset: 0x2772B2C VA: 0x2772B2C
	private void SetLimitedTitleState() { }

	// RVA: 0x2773600 Offset: 0x2773600 VA: 0x2773600
	private void OnItemBtnCartAction() { }

	// RVA: 0x2773180 Offset: 0x2773180 VA: 0x2773180
	private void InstantCoreItemVFXObj() { }

	// RVA: 0x2771DFC Offset: 0x2771DFC VA: 0x2771DFC
	private void DestroyCoreItemVFXObj() { }

	// RVA: 0x2773830 Offset: 0x2773830 VA: 0x2773830 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x27738C4 Offset: 0x27738C4 VA: 0x27738C4 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x277395C Offset: 0x277395C VA: 0x277395C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x277151C Offset: 0x277151C VA: 0x277151C
	public void .ctor() { }

	// RVA: 0x27739F4 Offset: 0x27739F4 VA: 0x27739F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27739FC Offset: 0x27739FC VA: 0x27739FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
