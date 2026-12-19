// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class RedeemRebateOption : SDKIAPTaskInstance // TypeDefIndex: 39688
{

	// Fields
	public int RebateID; // 0x28
	private SDKIAP.RebateRedeemResult[] _results; // 0x30
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.RebateRedeemResult[]> OnRedeemed; // 0x38

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734D0AC Offset: 0x734D0AC VA: 0x734D0AC
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x7355520 Offset: 0x7355520 VA: 0x7355520 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x7355580 Offset: 0x7355580 VA: 0x7355580 Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x7355648 Offset: 0x7355648 VA: 0x7355648 Slot: 11
	public sealed override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x73556AC Offset: 0x73556AC VA: 0x73556AC Slot: 12
	public sealed override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x7355710 Offset: 0x7355710 VA: 0x7355710 Slot: 13
	protected override void Start() { }

	// RVA: 0x7355844 Offset: 0x7355844 VA: 0x7355844
	private void OnRedeemedRebateOptions(SDKIAP.RebateRedeemResult[] results, ErrorCode errorCode, string errorMessage) { }

	// RVA: 0x73559EC Offset: 0x73559EC VA: 0x73559EC Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7355ACC Offset: 0x7355ACC VA: 0x7355ACC Slot: 15
	protected override void Fail() { }

	// RVA: 0x7355BAC Offset: 0x7355BAC VA: 0x7355BAC Slot: 16
	protected override void Destroy() { }

	// RVA: 0x7355C94 Offset: 0x7355C94 VA: 0x7355C94
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x7355CE8 Offset: 0x7355CE8 VA: 0x7355CE8
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x7355D70 Offset: 0x7355D70 VA: 0x7355D70
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x7355D74 Offset: 0x7355D74 VA: 0x7355D74
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x7355D78 Offset: 0x7355D78 VA: 0x7355D78
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7355DCC Offset: 0x7355DCC VA: 0x7355DCC
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7355E20 Offset: 0x7355E20 VA: 0x7355E20
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x7355E74 Offset: 0x7355E74 VA: 0x7355E74
	public void <>iFixBaseProxy_Destroy() { }
}
