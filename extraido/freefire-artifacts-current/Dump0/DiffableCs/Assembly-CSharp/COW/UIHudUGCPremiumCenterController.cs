// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCPremiumCenterController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22197
{

	// Fields
	private UIHudUGCPremiumCenterView m_View; // 0xF0
	private UIModelUGCPremium m_PremiumModel; // 0xF8
	private UIModelMall m_MallModel; // 0x100
	private List<UIHudUGCPremiumCardItemController> m_CardItemList; // 0x108
	private List<UGCPremiumBenefitData> m_BenefitDataList; // 0x110
	private UIHudUGCPremiumCardItemController m_CurrentSelectedCardItem; // 0x118
	private bool m_InGame; // 0x120

	// Properties
	public UIHudUGCPremiumCardItemController CurrentCardItem { get; set; }

	// Methods

	// RVA: 0x39AA018 Offset: 0x39AA018 VA: 0x39AA018
	public UIHudUGCPremiumCardItemController get_CurrentCardItem() { }

	// RVA: 0x39AA078 Offset: 0x39AA078 VA: 0x39AA078
	private void set_CurrentCardItem(UIHudUGCPremiumCardItemController value) { }

	// RVA: 0x39AA258 Offset: 0x39AA258 VA: 0x39AA258
	public static ResourceID GetResourceID() { }

	// RVA: 0x39AA304 Offset: 0x39AA304 VA: 0x39AA304 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39ABEC0 Offset: 0x39ABEC0 VA: 0x39ABEC0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39AC01C Offset: 0x39AC01C VA: 0x39AC01C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x39AC0EC Offset: 0x39AC0EC VA: 0x39AC0EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39AB630 Offset: 0x39AB630 VA: 0x39AB630
	private void InitStore() { }

	// RVA: 0x39AAD68 Offset: 0x39AAD68 VA: 0x39AAD68
	private void InitBenefitDatas() { }

	// RVA: 0x39AC18C Offset: 0x39AC18C VA: 0x39AC18C
	private void OnClickCloseButton() { }

	// RVA: 0x39AC1F0 Offset: 0x39AC1F0 VA: 0x39AC1F0
	private void OnClickHelpButton() { }

	// RVA: 0x39AC328 Offset: 0x39AC328 VA: 0x39AC328
	private void OnClickIntroButton() { }

	// RVA: 0x39AC460 Offset: 0x39AC460 VA: 0x39AC460
	private void OnClickSubscribeHelpButton() { }

	// RVA: 0x39AC598 Offset: 0x39AC598 VA: 0x39AC598
	private void OnSubscibeValueChanged() { }

	// RVA: 0x39ACA0C Offset: 0x39ACA0C VA: 0x39ACA0C
	private void OnClickViewMoreButton() { }

	// RVA: 0x39ACC0C Offset: 0x39ACC0C VA: 0x39ACC0C
	private void OnClickBuyButton() { }

	// RVA: 0x39AD5B0 Offset: 0x39AD5B0 VA: 0x39AD5B0
	private void OnShowRewardWnd(uint vipType) { }

	// RVA: 0x39AA1F8 Offset: 0x39AA1F8 VA: 0x39AA1F8
	private void OnCurrentCardItemChanged() { }

	// RVA: 0x39ABF90 Offset: 0x39ABF90 VA: 0x39ABF90
	private void SendPremiumCenterState(bool state) { }

	// RVA: 0x39ABAAC Offset: 0x39ABAAC VA: 0x39ABAAC
	private void RefreshMyVipInfo() { }

	// RVA: 0x39ADB78 Offset: 0x39ADB78 VA: 0x39ADB78
	private void ShowCurrentCardInfo() { }

	// RVA: 0x39AE444 Offset: 0x39AE444 VA: 0x39AE444 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x39AE6A0 Offset: 0x39AE6A0 VA: 0x39AE6A0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x39AE75C Offset: 0x39AE75C VA: 0x39AE75C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39AE83C Offset: 0x39AE83C VA: 0x39AE83C
	private void <OnSubscibeValueChanged>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x39AE858 Offset: 0x39AE858 VA: 0x39AE858
	private void <OnSubscibeValueChanged>b__21_1() { }

	// RVA: 0x39AE884 Offset: 0x39AE884 VA: 0x39AE884
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39AE88C Offset: 0x39AE88C VA: 0x39AE88C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x39AE894 Offset: 0x39AE894 VA: 0x39AE894
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x39AE89C Offset: 0x39AE89C VA: 0x39AE89C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 22195
{

	// Fields
	public UIHudUGCPremiumCardItemController cardItem; // 0x10
	public UIHudUGCPremiumCenterController <>4__this; // 0x18

	// Methods

	// RVA: 0x39AC184 Offset: 0x39AC184 VA: 0x39AC184
	public void .ctor() { }

	// RVA: 0x39AE8A4 Offset: 0x39AE8A4 VA: 0x39AE8A4
	internal void <InitStore>b__0(UIHudUGCPremiumCardItemController item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 22196
{

	// Fields
	public UIHudUGCPremiumCenterController <>4__this; // 0x10
	public bool subscribeEnable; // 0x18
	public EWorkshop.VIPType subscribeType; // 0x1C
	public int diamondCount; // 0x20
	public uint price; // 0x24

	// Methods

	// RVA: 0x39AD5A8 Offset: 0x39AD5A8 VA: 0x39AD5A8
	public void .ctor() { }

	// RVA: 0x39AE8C4 Offset: 0x39AE8C4 VA: 0x39AE8C4
	internal void <OnClickBuyButton>b__0() { }

	// RVA: 0x39AE9C4 Offset: 0x39AE9C4 VA: 0x39AE9C4
	internal void <OnClickBuyButton>b__1() { }

	// RVA: 0x39AEAC4 Offset: 0x39AEAC4 VA: 0x39AEAC4
	internal void <OnClickBuyButton>b__2() { }
}
