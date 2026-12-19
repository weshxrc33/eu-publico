// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassSecondPurchaseConfirmWndController : UIPopupWindowController // TypeDefIndex: 19896
{

	// Fields
	private UIBooyahPassSecondPurchaseConfirmWndView m_View; // 0xF0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xF8
	private UIModelPrime m_ModelPrime; // 0x100
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x108
	private const uint PURCHASE_PP_REWARD_SHOW_COUNT = 20;
	private const string PURCHASE_POPUP_TITLE = "PurchasePopup";
	private string m_PremiumType; // 0x110
	private BooyahPassStatusType m_StatusType; // 0x118
	private const uint EXPAND_SCROLLVIEW_HEIGHT = 332;

	// Methods

	// RVA: 0x2E14834 Offset: 0x2E14834 VA: 0x2E14834
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E148E0 Offset: 0x2E148E0 VA: 0x2E148E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E14BF0 Offset: 0x2E14BF0 VA: 0x2E14BF0
	private void InitBPRewardItemTemplate() { }

	// RVA: 0x2E14D78 Offset: 0x2E14D78 VA: 0x2E14D78 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E14DDC Offset: 0x2E14DDC VA: 0x2E14DDC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E14E40 Offset: 0x2E14E40 VA: 0x2E14E40 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E14EA4 Offset: 0x2E14EA4 VA: 0x2E14EA4
	private void RefreshView() { }

	// RVA: 0x2E1526C Offset: 0x2E1526C VA: 0x2E1526C
	public void SetViewData(BooyahPassStatusType statusType) { }

	// RVA: 0x2E15CD0 Offset: 0x2E15CD0 VA: 0x2E15CD0
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x2E159C0 Offset: 0x2E159C0 VA: 0x2E159C0
	private void SetupDiamondSymbol() { }

	// RVA: 0x2E15728 Offset: 0x2E15728 VA: 0x2E15728
	private void SetupPrimeDiamondSymbols() { }

	// RVA: 0x2E15EB0 Offset: 0x2E15EB0 VA: 0x2E15EB0
	private void OnPurchaseBtnClick() { }

	// RVA: 0x2E16068 Offset: 0x2E16068 VA: 0x2E16068
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E16070 Offset: 0x2E16070 VA: 0x2E16070
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x2E16124 Offset: 0x2E16124 VA: 0x2E16124
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__12_1() { }

	[CompilerGenerated]
	// RVA: 0x2E16220 Offset: 0x2E16220 VA: 0x2E16220
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__12_2() { }

	// RVA: 0x2E1631C Offset: 0x2E1631C VA: 0x2E1631C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E16324 Offset: 0x2E16324 VA: 0x2E16324
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E1632C Offset: 0x2E1632C VA: 0x2E1632C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E16334 Offset: 0x2E16334 VA: 0x2E16334
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESecondPurchaseType // TypeDefIndex: 19895
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassSecondPurchaseConfirmWndController.ESecondPurchaseType Reward = 0;
	public const UIBooyahPassSecondPurchaseConfirmWndController.ESecondPurchaseType NowGetLine = 1;
	public const UIBooyahPassSecondPurchaseConfirmWndController.ESecondPurchaseType FutureGetLine = 2;
}
