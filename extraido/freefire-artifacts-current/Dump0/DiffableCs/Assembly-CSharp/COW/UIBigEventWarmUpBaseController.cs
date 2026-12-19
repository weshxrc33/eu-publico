// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIBigEventWarmUpBaseController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 15479
{

	// Fields
	protected CountDownConfig m_Config; // 0x128
	protected UIModelBigEvent m_ModelBigEvent; // 0x130
	protected UIButton m_CloseBtn; // 0x138
	protected UICountDownLabel m_CountDown; // 0x140
	protected UINetworkTexture m_CDNTitle; // 0x148

	// Methods

	//  Slot: 79
	protected abstract ELimitedEvent.EventID GetBigEventId();

	//  Slot: 80
	protected abstract string GetTitleCDNUrl();

	// RVA: 0x19E6C4C Offset: 0x19E6C4C VA: 0x19E6C4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E6E30 Offset: 0x19E6E30 VA: 0x19E6E30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19E6E8C Offset: 0x19E6E8C VA: 0x19E6E8C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x19E6F7C Offset: 0x19E6F7C VA: 0x19E6F7C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19E7238 Offset: 0x19E7238 VA: 0x19E7238 Slot: 81
	protected virtual void SetCountDown(CountDownConfig config) { }

	// RVA: 0x19E7324 Offset: 0x19E7324 VA: 0x19E7324 Slot: 82
	protected virtual void OnTimeout() { }

	// RVA: 0x19E74A0 Offset: 0x19E74A0 VA: 0x19E74A0 Slot: 83
	protected virtual void OnCloseClick() { }

	// RVA: 0x19E7558 Offset: 0x19E7558 VA: 0x19E7558 Slot: 84
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19E75DC Offset: 0x19E75DC VA: 0x19E75DC Slot: 85
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	//  Slot: 86
	protected abstract void OnBigEventWarmupSettingCallback(List<BigEventShowAwardDesc> list);

	// RVA: 0x19E78B0 Offset: 0x19E78B0 VA: 0x19E78B0
	protected void .ctor() { }

	// RVA: 0x19E7938 Offset: 0x19E7938 VA: 0x19E7938
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19E7940 Offset: 0x19E7940 VA: 0x19E7940
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19E7948 Offset: 0x19E7948 VA: 0x19E7948
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x19E7950 Offset: 0x19E7950 VA: 0x19E7950
	public void <>iFixBaseProxy_OnUIOpen() { }
}
