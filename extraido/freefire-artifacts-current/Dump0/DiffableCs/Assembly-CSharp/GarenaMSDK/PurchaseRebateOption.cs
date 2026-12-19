// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class PurchaseRebateOption : PurchaseTaskInstance // TypeDefIndex: 39687
{

	// Fields
	public long RebateID; // 0x40
	private long _rebateID; // 0x48
	private int _remainingDays; // 0x50
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAPManager.RebateOptionPurchaseResult> OnSuccess; // 0x58
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAPManager.RebateOptionPurchaseResult> OnFailure; // 0x60

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734CDF0 Offset: 0x734CDF0 VA: 0x734CDF0
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x735469C Offset: 0x735469C VA: 0x735469C Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x73546FC Offset: 0x73546FC VA: 0x73546FC Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x73547D8 Offset: 0x73547D8 VA: 0x73547D8 Slot: 13
	protected override void Start() { }

	// RVA: 0x7354A60 Offset: 0x7354A60 VA: 0x7354A60
	private void OnDistributeGoodsFinish(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x7354C0C Offset: 0x7354C0C VA: 0x7354C0C
	private void OnDistributeGoodsFailure(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x7354DD0 Offset: 0x7354DD0 VA: 0x7354DD0
	private void OnPurchasedRebateOption(SDKIAP_iOS.RebatePurchaseRet ret) { }

	// RVA: 0x7355010 Offset: 0x7355010 VA: 0x7355010 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7355168 Offset: 0x7355168 VA: 0x7355168 Slot: 15
	protected override void Fail() { }

	// RVA: 0x73552C0 Offset: 0x73552C0 VA: 0x73552C0 Slot: 16
	protected override void Destroy() { }

	// RVA: 0x7355394 Offset: 0x7355394 VA: 0x7355394
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x73553E8 Offset: 0x73553E8 VA: 0x73553E8
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x7355470 Offset: 0x7355470 VA: 0x7355470
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7355474 Offset: 0x7355474 VA: 0x7355474
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x73554C8 Offset: 0x73554C8 VA: 0x73554C8
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x735551C Offset: 0x735551C VA: 0x735551C
	public void <>iFixBaseProxy_Destroy() { }
}
