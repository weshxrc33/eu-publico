// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudObserverRewardWndController : UIBaseController // TypeDefIndex: 21745
{

	// Fields
	private UIHudObserverRewardWndView m_View; // 0xB0
	private UIModelFriendObserve m_ModelFriendObserver; // 0xB8
	private UIHudObserverRewardWndController.ECoinState m_CoinState; // 0xC0
	private SpectateCurrencyRewardDesc m_RewardCoinDesc; // 0xC8
	private ulong m_ReceiveUserID; // 0xD0
	private Color ENOUGH_MONEY_BG_COLOR; // 0xD8
	private Color NO_MONEY_BG_COLOR; // 0xE8
	private Color NO_MONEY_LABEL_COLOR; // 0xF8

	// Methods

	// RVA: 0x3773648 Offset: 0x3773648 VA: 0x3773648
	public static ResourceID GetResourceID() { }

	// RVA: 0x37736F4 Offset: 0x37736F4 VA: 0x37736F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37739B0 Offset: 0x37739B0 VA: 0x37739B0
	private void InitView() { }

	// RVA: 0x377420C Offset: 0x377420C VA: 0x377420C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3773C84 Offset: 0x3773C84 VA: 0x3773C84
	private void UpdateCoinState() { }

	// RVA: 0x3773E30 Offset: 0x3773E30 VA: 0x3773E30
	private void RefreshView() { }

	// RVA: 0x37742AC Offset: 0x37742AC VA: 0x37742AC
	private void BtnRewardOnClick() { }

	// RVA: 0x37744F8 Offset: 0x37744F8 VA: 0x37744F8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x377455C Offset: 0x377455C VA: 0x377455C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x37745C0 Offset: 0x37745C0 VA: 0x37745C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3774624 Offset: 0x3774624 VA: 0x3774624
	public void SetViewData(ulong receiveUserID) { }

	// RVA: 0x377468C Offset: 0x377468C VA: 0x377468C
	public void .ctor() { }

	// RVA: 0x3774754 Offset: 0x3774754 VA: 0x3774754
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x377475C Offset: 0x377475C VA: 0x377475C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3774764 Offset: 0x3774764 VA: 0x3774764
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x377476C Offset: 0x377476C VA: 0x377476C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3774774 Offset: 0x3774774 VA: 0x3774774
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECoinState // TypeDefIndex: 21744
{

	// Fields
	public int value__; // 0x0
	public const UIHudObserverRewardWndController.ECoinState None = 0;
	public const UIHudObserverRewardWndController.ECoinState BiggerThanDesc = 1;
	public const UIHudObserverRewardWndController.ECoinState SmallerThanDesc = 2;
	public const UIHudObserverRewardWndController.ECoinState NoMoneyToReward = 3;
}
