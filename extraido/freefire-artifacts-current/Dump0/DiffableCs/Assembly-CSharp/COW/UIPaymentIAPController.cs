// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPaymentIAPController : UIPaymentController.PaymentTabContentController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 22933
{

	// Fields
	private UIPaymentIAPView m_View; // 0xB0
	private UIPaymentIAPActivityView m_ActivityView; // 0xB8
	private UICenterOnChild m_CenterOnChild; // 0xC0
	private UIModelPayment m_ModelPayment; // 0xC8
	private UIModelUGCCommerceIAP m_ModelUGCCommerceIAP; // 0xD0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xD8
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xE0
	private string m_ProductIdentifier; // 0xE8
	private uint m_StarterTier; // 0xF0
	private Transform[] m_PayItemSlots; // 0xF8
	private UICountDownController m_CountDownCtrl; // 0x100
	private bool m_ShowingNewbieBonus; // 0x108
	private Vector4 m_BonusClipRegion; // 0x10C
	private List<UIPayItemController> _PayItemControllerList; // 0x120
	private List<AdvertDesc> m_CdnAds; // 0x128
	private List<UIPaymentIAPCDNItemController> m_CDNAdItems; // 0x130
	private List<UILobbyDotController> m_CDNAdDots; // 0x138
	private int m_CDNAdIndex; // 0x140
	private uint m_AutoScrollDelayCallID; // 0x144

	// Methods

	// RVA: 0x3D320D0 Offset: 0x3D320D0 VA: 0x3D320D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D3217C Offset: 0x3D3217C VA: 0x3D3217C
	private UIPaymentIAPActivityView ActivityView() { }

	// RVA: 0x3D324AC Offset: 0x3D324AC VA: 0x3D324AC
	private void ActivityViewSetActive(bool active) { }

	// RVA: 0x3D32554 Offset: 0x3D32554 VA: 0x3D32554 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D32C08 Offset: 0x3D32C08 VA: 0x3D32C08 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x3D337E4 Offset: 0x3D337E4 VA: 0x3D337E4 Slot: 61
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x3D336EC Offset: 0x3D336EC VA: 0x3D336EC
	private void UpdatePaymentActivityRedDot() { }

	// RVA: 0x3D3387C Offset: 0x3D3387C VA: 0x3D3387C
	private void OnBtnPaymentActivityClick() { }

	// RVA: 0x3D33A68 Offset: 0x3D33A68 VA: 0x3D33A68 Slot: 39
	public override void Show() { }

	// RVA: 0x3D33ACC Offset: 0x3D33ACC VA: 0x3D33ACC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D33C54 Offset: 0x3D33C54 VA: 0x3D33C54
	private void ClearPayItemControllers() { }

	// RVA: 0x3D33338 Offset: 0x3D33338 VA: 0x3D33338
	private void RefreshCdnAds() { }

	// RVA: 0x3D33FF0 Offset: 0x3D33FF0 VA: 0x3D33FF0
	private void RefreshCdnAdsUI() { }

	// RVA: 0x3D347F4 Offset: 0x3D347F4 VA: 0x3D347F4
	private void OnCDNAdItemsAutoScroll() { }

	// RVA: 0x3D34938 Offset: 0x3D34938 VA: 0x3D34938
	private void GetCdnAdsCenterItem(GameObject centerGo) { }

	// RVA: 0x3D32D1C Offset: 0x3D32D1C VA: 0x3D32D1C
	private void RefreshPayItemControllers() { }

	// RVA: 0x3D34AF0 Offset: 0x3D34AF0 VA: 0x3D34AF0
	private void OnPayItemClick(string productIdentifier, uint starterTier) { }

	// RVA: 0x3D351C8 Offset: 0x3D351C8 VA: 0x3D351C8
	private void PurchaseCurrentDiamondProduct() { }

	// RVA: 0x3D32F5C Offset: 0x3D32F5C VA: 0x3D32F5C
	private void RefreshFirstPayBonusContainer() { }

	// RVA: 0x3D35250 Offset: 0x3D35250 VA: 0x3D35250 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D353C4 Offset: 0x3D353C4 VA: 0x3D353C4 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D33E4C Offset: 0x3D33E4C VA: 0x3D33E4C
	private void RefreshScrollViewSize(AdType type) { }

	// RVA: 0x3D35454 Offset: 0x3D35454 VA: 0x3D35454
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D35644 Offset: 0x3D35644 VA: 0x3D35644
	private void <RefreshFirstPayBonusContainer>b__37_0() { }

	// RVA: 0x3D35684 Offset: 0x3D35684 VA: 0x3D35684
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D3568C Offset: 0x3D3568C VA: 0x3D3568C
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x3D356E8 Offset: 0x3D356E8 VA: 0x3D356E8
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3D356F0 Offset: 0x3D356F0 VA: 0x3D356F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
