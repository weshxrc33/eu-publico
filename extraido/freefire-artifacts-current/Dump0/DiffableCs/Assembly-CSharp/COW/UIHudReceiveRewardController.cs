// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReceiveRewardController : UIBaseController // TypeDefIndex: 21865
{

	// Fields
	private UIHudReceiveRewardView m_View; // 0xB0
	private ulong m_ReceiverPlayerID; // 0xB8

	// Methods

	// RVA: 0x38289D4 Offset: 0x38289D4 VA: 0x38289D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3828A80 Offset: 0x3828A80 VA: 0x3828A80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3828C9C Offset: 0x3828C9C VA: 0x3828C9C
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3828E5C Offset: 0x3828E5C VA: 0x3828E5C
	public void OnObserverReward(object[] data) { }

	// RVA: 0x3829174 Offset: 0x3829174 VA: 0x3829174
	private void RefreshView(string friendName, uint rewardID, ulong sendRewardUserID) { }

	// RVA: 0x38295E4 Offset: 0x38295E4 VA: 0x38295E4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3829648 Offset: 0x3829648 VA: 0x3829648 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3829700 Offset: 0x3829700 VA: 0x3829700
	public void .ctor() { }

	// RVA: 0x3829788 Offset: 0x3829788 VA: 0x3829788
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3829790 Offset: 0x3829790 VA: 0x3829790
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3829798 Offset: 0x3829798 VA: 0x3829798
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
