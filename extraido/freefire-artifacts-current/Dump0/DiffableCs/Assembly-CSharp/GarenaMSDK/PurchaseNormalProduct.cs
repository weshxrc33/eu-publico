// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class PurchaseNormalProduct : PurchaseTaskInstance // TypeDefIndex: 39686
{

	// Fields
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, string, int> OnSuccess; // 0x40
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, string> OnFailure; // 0x48

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734CAE8 Offset: 0x734CAE8 VA: 0x734CAE8
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x7353B40 Offset: 0x7353B40 VA: 0x7353B40 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x7353BA0 Offset: 0x7353BA0 VA: 0x7353BA0 Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x7353CF4 Offset: 0x7353CF4 VA: 0x7353CF4 Slot: 13
	protected override void Start() { }

	// RVA: 0x7353F08 Offset: 0x7353F08 VA: 0x7353F08
	private void OnDistributeGoodsFinish(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x73540C8 Offset: 0x73540C8 VA: 0x73540C8
	private void OnDistributeGoodsFailure(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x735428C Offset: 0x735428C VA: 0x735428C Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7354370 Offset: 0x7354370 VA: 0x7354370 Slot: 15
	protected override void Fail() { }

	// RVA: 0x7354450 Offset: 0x7354450 VA: 0x7354450 Slot: 16
	protected override void Destroy() { }

	// RVA: 0x7354510 Offset: 0x7354510 VA: 0x7354510
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x7354564 Offset: 0x7354564 VA: 0x7354564
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x73545EC Offset: 0x73545EC VA: 0x73545EC
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x73545F0 Offset: 0x73545F0 VA: 0x73545F0
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7354644 Offset: 0x7354644 VA: 0x7354644
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x7354698 Offset: 0x7354698 VA: 0x7354698
	public void <>iFixBaseProxy_Destroy() { }
}
