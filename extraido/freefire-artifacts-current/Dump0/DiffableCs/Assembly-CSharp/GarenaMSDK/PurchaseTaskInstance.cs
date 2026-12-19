// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class PurchaseTaskInstance : SDKIAPTaskInstance // TypeDefIndex: 39685
{

	// Fields
	public string ProductIdentifier; // 0x28
	public int Quantity; // 0x30
	protected PurchaseTaskInstance.PendingPhase Phase; // 0x34
	public bool IsOfferPersonalized; // 0x38

	// Methods

	// RVA: 0x73530E8 Offset: 0x73530E8 VA: 0x73530E8
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x7353180 Offset: 0x7353180 VA: 0x7353180 Slot: 11
	public sealed override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x73531E4 Offset: 0x73531E4 VA: 0x73531E4 Slot: 12
	public sealed override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x7353248 Offset: 0x7353248 VA: 0x7353248 Slot: 13
	protected override void Start() { }

	// RVA: 0x73533FC Offset: 0x73533FC VA: 0x73533FC
	private void OnIAPPayFinish(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x7353550 Offset: 0x7353550 VA: 0x7353550
	private void OnIAPPayFail(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x73537D4 Offset: 0x73537D4 VA: 0x73537D4
	private void OnNetworkError(SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x7353998 Offset: 0x7353998 VA: 0x7353998 Slot: 16
	protected override void Destroy() { }

	// RVA: 0x7353A90 Offset: 0x7353A90 VA: 0x7353A90
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x7353A94 Offset: 0x7353A94 VA: 0x7353A94
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x7353A98 Offset: 0x7353A98 VA: 0x7353A98
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7353AEC Offset: 0x7353AEC VA: 0x7353AEC
	public void <>iFixBaseProxy_Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum PendingPhase // TypeDefIndex: 39684
{

	// Fields
	public int value__; // 0x0
	public const PurchaseTaskInstance.PendingPhase Pending_Pay = 0;
	public const PurchaseTaskInstance.PendingPhase Pending_Distribute = 1;
	public const PurchaseTaskInstance.PendingPhase Pending_Activate = 2;
}
