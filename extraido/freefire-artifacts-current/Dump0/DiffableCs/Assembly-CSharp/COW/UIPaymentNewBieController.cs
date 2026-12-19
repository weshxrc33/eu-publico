// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentNewBieController : UIPaymentController.PaymentTabContentController, IUIModelDataChangeObserver // TypeDefIndex: 22938
{

	// Fields
	private UIPaymentNewBieView m_View; // 0xB0
	private UICountDownController m_CountDownCtrl; // 0xB8
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xC0
	private UIModelNewPlayerIAPBundle m_ModelNewPlayerIAPBundle; // 0xC8

	// Methods

	// RVA: 0x3D38124 Offset: 0x3D38124 VA: 0x3D38124
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D381D0 Offset: 0x3D381D0 VA: 0x3D381D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D384A8 Offset: 0x3D384A8 VA: 0x3D384A8 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x3D3866C Offset: 0x3D3866C VA: 0x3D3866C
	private void RefreshCountDown() { }

	// RVA: 0x3D3898C Offset: 0x3D3898C VA: 0x3D3898C
	private void RefreshViewData() { }

	// RVA: 0x3D39090 Offset: 0x3D39090 VA: 0x3D39090
	private void OnBtnPurchaseClick() { }

	// RVA: 0x3D38F3C Offset: 0x3D38F3C VA: 0x3D38F3C
	private void RefreshCDNBG() { }

	// RVA: 0x3D392D4 Offset: 0x3D392D4 VA: 0x3D392D4 Slot: 61
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D39360 Offset: 0x3D39360 VA: 0x3D39360 Slot: 62
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D39530 Offset: 0x3D39530 VA: 0x3D39530
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D39538 Offset: 0x3D39538 VA: 0x3D39538
	private void <RefreshCountDown>b__7_0() { }

	// RVA: 0x3D39700 Offset: 0x3D39700 VA: 0x3D39700
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D39708 Offset: 0x3D39708 VA: 0x3D39708
	public void <>iFixBaseProxy_RefreshContent() { }
}
