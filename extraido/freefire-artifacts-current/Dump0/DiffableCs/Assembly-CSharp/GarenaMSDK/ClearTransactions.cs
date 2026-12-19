// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class ClearTransactions : SDKIAPTaskInstance // TypeDefIndex: 39677
{

	// Fields
	private SDKIAP_iOS.IAPPayRequestInfo _payRequestInfo; // 0x28
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> OnSuccess; // 0x30
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> OnFailure; // 0x38

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734BCB0 Offset: 0x734BCB0 VA: 0x734BCB0
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x734E980 Offset: 0x734E980 VA: 0x734E980 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x734E9E0 Offset: 0x734E9E0 VA: 0x734E9E0 Slot: 13
	protected override void Start() { }

	// RVA: 0x734EBCC Offset: 0x734EBCC VA: 0x734EBCC
	private void OnDistributeGoodsFinish(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x734ECF0 Offset: 0x734ECF0 VA: 0x734ECF0
	private void OnDistributeGoodsFailure(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x734EE14 Offset: 0x734EE14 VA: 0x734EE14
	private void OnNetworkError(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x734EF38 Offset: 0x734EF38 VA: 0x734EF38 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x734F05C Offset: 0x734F05C VA: 0x734F05C Slot: 15
	protected override void Fail() { }

	// RVA: 0x734F180 Offset: 0x734F180 VA: 0x734F180 Slot: 16
	protected override void Destroy() { }

	// RVA: 0x734F278 Offset: 0x734F278 VA: 0x734F278 Slot: 9
	internal override string IdentifySelf() { }

	[CompilerGenerated]
	// RVA: 0x734F378 Offset: 0x734F378 VA: 0x734F378
	private void <Succeed>b__10_0(ClearTransactions i) { }

	[CompilerGenerated]
	// RVA: 0x734F3F4 Offset: 0x734F3F4 VA: 0x734F3F4
	private void <Fail>b__11_0(ClearTransactions i) { }

	// RVA: 0x734F470 Offset: 0x734F470 VA: 0x734F470
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x734F4C4 Offset: 0x734F4C4 VA: 0x734F4C4
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x734F518 Offset: 0x734F518 VA: 0x734F518
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x734F56C Offset: 0x734F56C VA: 0x734F56C
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x734F5C0 Offset: 0x734F5C0 VA: 0x734F5C0
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x734F614 Offset: 0x734F614 VA: 0x734F614
	public string <>iFixBaseProxy_IdentifySelf() { }
}
