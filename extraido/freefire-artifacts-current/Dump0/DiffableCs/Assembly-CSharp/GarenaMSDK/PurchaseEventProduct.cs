// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class PurchaseEventProduct : PurchaseTaskInstance // TypeDefIndex: 39691
{

	// Fields
	public long EventId; // 0x40
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, string, int> OnSuccess; // 0x48
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, string> OnFailure; // 0x50

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734D920 Offset: 0x734D920 VA: 0x734D920
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x73578D0 Offset: 0x73578D0 VA: 0x73578D0 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x7357930 Offset: 0x7357930 VA: 0x7357930 Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x7357BB0 Offset: 0x7357BB0 VA: 0x7357BB0 Slot: 13
	protected override void Start() { }

	// RVA: 0x7357E04 Offset: 0x7357E04 VA: 0x7357E04
	private void OnDistributeGoodsFinish(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x7357FC4 Offset: 0x7357FC4 VA: 0x7357FC4
	private void OnDistributeGoodsFailure(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x7358188 Offset: 0x7358188 VA: 0x7358188 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x735826C Offset: 0x735826C VA: 0x735826C Slot: 15
	protected override void Fail() { }

	// RVA: 0x735834C Offset: 0x735834C VA: 0x735834C Slot: 16
	protected override void Destroy() { }

	// RVA: 0x735840C Offset: 0x735840C VA: 0x735840C
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x7358460 Offset: 0x7358460 VA: 0x7358460
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x73584E8 Offset: 0x73584E8 VA: 0x73584E8
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x73584EC Offset: 0x73584EC VA: 0x73584EC
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7358540 Offset: 0x7358540 VA: 0x7358540
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x7358594 Offset: 0x7358594 VA: 0x7358594
	public void <>iFixBaseProxy_Destroy() { }
}
