// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCPaymentController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19508
{

	// Fields
	private static readonly UIPaymentController.Tab[] UGC_TAB_ORDER_SHOP_FIRST; // 0x0
	private static readonly UIPaymentController.Tab[] UGC_TAB_ORDER; // 0x8
	private UIUGCPaymentView m_View; // 0xF0
	private UIModelPayment m_ModelPayment; // 0xF8
	private UIModelUGCCommerceIAP m_ModelUGCCommerceIAP; // 0x100
	private UIModelUser m_ModelUser; // 0x108
	private UIModelNewPlayerIAPBundle m_ModelNewPlayerIAPBundle; // 0x110
	private readonly Dictionary<int, UIPaymentTabItemController> m_TabItems; // 0x118
	private readonly Dictionary<int, UIPaymentController.PaymentTabContentController> m_Tabs; // 0x120
	private UIPaymentController.Tab m_CurrentTab; // 0x128
	private int m_CurrentSubTab; // 0x12C
	private Action m_CloseOnceCallback; // 0x130
	private static readonly List<UIUGCPaymentController> s_OpenedPaymentControllers; // 0x10
	private EUGCCommerceIAPLogInfo m_PaymentLogSource; // 0x138

	// Properties
	private static UIPaymentController.Tab[] UGCTabOrder { get; }
	public static EUGCCommerceIAPLogInfo PaymentLogSource { get; }
	public override bool NeedInGamePopupListChangeNotify { get; }

	// Methods

	// RVA: 0x2C0770C Offset: 0x2C0770C VA: 0x2C0770C
	private static UIPaymentController.Tab[] get_UGCTabOrder() { }

	// RVA: 0x2C07848 Offset: 0x2C07848 VA: 0x2C07848
	public void RegisterCloseOnce(Action onceCallback) { }

	// RVA: 0x2C078B8 Offset: 0x2C078B8 VA: 0x2C078B8
	public static EUGCCommerceIAPLogInfo get_PaymentLogSource() { }

	// RVA: 0x2C075A4 Offset: 0x2C075A4 VA: 0x2C075A4
	public void RecordPageOpenLog(EUGCCommerceIAPLogInfo logInfo) { }

	// RVA: 0x2C079BC Offset: 0x2C079BC VA: 0x2C079BC
	public static void RecordPaymentResultLog(bool isSuccess) { }

	// RVA: 0x2C07AF0 Offset: 0x2C07AF0 VA: 0x2C07AF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C07BA4 Offset: 0x2C07BA4 VA: 0x2C07BA4
	public static UIPaymentController.Tab GetDefaultVisibleUGCTab() { }

	// RVA: 0x2C07D1C Offset: 0x2C07D1C VA: 0x2C07D1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C08B38 Offset: 0x2C08B38 VA: 0x2C08B38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2C092A4 Offset: 0x2C092A4 VA: 0x2C092A4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2C093A8 Offset: 0x2C093A8 VA: 0x2C093A8 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x2C09458 Offset: 0x2C09458 VA: 0x2C09458 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C098BC Offset: 0x2C098BC VA: 0x2C098BC Slot: 74
	public override bool get_NeedInGamePopupListChangeNotify() { }

	// RVA: 0x2C0991C Offset: 0x2C0991C VA: 0x2C0991C Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x2C09A70 Offset: 0x2C09A70 VA: 0x2C09A70
	private void OnTabItemGotoTab(UiPaymentGotoTabContext parameters) { }

	// RVA: 0x2C09AF0 Offset: 0x2C09AF0 VA: 0x2C09AF0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C09F3C Offset: 0x2C09F3C VA: 0x2C09F3C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C0A04C Offset: 0x2C0A04C VA: 0x2C0A04C
	private void ShowUGCUnableGoposTips() { }

	// RVA: 0x2C08430 Offset: 0x2C08430 VA: 0x2C08430
	private void RequestGrowthFundV2PayLevelInfo() { }

	// RVA: 0x2C08688 Offset: 0x2C08688 VA: 0x2C08688
	private void CreateTabUI() { }

	// RVA: 0x2C0A144 Offset: 0x2C0A144 VA: 0x2C0A144
	private bool IsSupportedVisibleTab(UIPaymentController.Tab tab) { }

	// RVA: 0x2C09CB0 Offset: 0x2C09CB0 VA: 0x2C09CB0
	public void RefreshAll() { }

	// RVA: 0x2C0A270 Offset: 0x2C0A270 VA: 0x2C0A270
	private void RemoveInvisibleTabContents() { }

	// RVA: 0x2C0A4C0 Offset: 0x2C0A4C0 VA: 0x2C0A4C0
	private void RefreshCurrentTabContent() { }

	// RVA: 0x2C0A5F4 Offset: 0x2C0A5F4 VA: 0x2C0A5F4
	private UIPaymentController.PaymentTabContentController OpenTabContent(UIPaymentController.Tab tab) { }

	// RVA: 0x2C089CC Offset: 0x2C089CC VA: 0x2C089CC
	private void RefreshBalance() { }

	// RVA: 0x2C0A7C8 Offset: 0x2C0A7C8 VA: 0x2C0A7C8
	public void Open(UIPaymentController.Tab defaultTab, UIPaymentController.PaymentGotoParams param) { }

	// RVA: 0x2C08D30 Offset: 0x2C08D30 VA: 0x2C08D30
	public void Goto(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams param) { }

	// RVA: 0x2C0A84C Offset: 0x2C0A84C VA: 0x2C0A84C
	public void .ctor() { }

	// RVA: 0x2C0A934 Offset: 0x2C0A934 VA: 0x2C0A934
	private static void .cctor() { }

	// RVA: 0x2C0AA74 Offset: 0x2C0AA74 VA: 0x2C0AA74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C0AA7C Offset: 0x2C0AA7C VA: 0x2C0AA7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2C0AA84 Offset: 0x2C0AA84 VA: 0x2C0AA84
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2C0AA8C Offset: 0x2C0AA8C VA: 0x2C0AA8C
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x2C0AA94 Offset: 0x2C0AA94 VA: 0x2C0AA94
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2C0AA9C Offset: 0x2C0AA9C VA: 0x2C0AA9C
	public bool <>iFixBaseProxy_get_NeedInGamePopupListChangeNotify() { }

	// RVA: 0x2C0AAA4 Offset: 0x2C0AAA4 VA: 0x2C0AAA4
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
