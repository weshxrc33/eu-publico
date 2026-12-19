// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class LoadRebateOptions : SDKIAPTaskInstance // TypeDefIndex: 39679
{

	// Fields
	private SDKIAP.RebateOption[] _rebateOptions; // 0x28
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.RebateOption[]> OnDone; // 0x30

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734C23C Offset: 0x734C23C VA: 0x734C23C
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x735058C Offset: 0x735058C VA: 0x735058C Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x73505EC Offset: 0x73505EC VA: 0x73505EC Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x73506EC Offset: 0x73506EC VA: 0x73506EC Slot: 11
	public override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x73507E0 Offset: 0x73507E0 VA: 0x73507E0 Slot: 12
	public override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x73508E4 Offset: 0x73508E4 VA: 0x73508E4 Slot: 13
	protected override void Start() { }

	// RVA: 0x7350A14 Offset: 0x7350A14 VA: 0x7350A14
	private void OnLoadedRebateOptions(SDKIAP.RebateOption[] rebateOptions, ErrorCode errorCode, string errorMessage) { }

	// RVA: 0x7350BBC Offset: 0x7350BBC VA: 0x7350BBC Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7350CE0 Offset: 0x7350CE0 VA: 0x7350CE0 Slot: 15
	protected override void Fail() { }

	// RVA: 0x7350E04 Offset: 0x7350E04 VA: 0x7350E04 Slot: 16
	protected override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x7350EEC Offset: 0x7350EEC VA: 0x7350EEC
	private void <Succeed>b__10_0(LoadRebateOptions i) { }

	[CompilerGenerated]
	// RVA: 0x7350F68 Offset: 0x7350F68 VA: 0x7350F68
	private void <Fail>b__11_0(LoadRebateOptions i) { }

	// RVA: 0x7350FE4 Offset: 0x7350FE4 VA: 0x7350FE4
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x7351038 Offset: 0x7351038 VA: 0x7351038
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x73510C0 Offset: 0x73510C0 VA: 0x73510C0
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x73510C4 Offset: 0x73510C4 VA: 0x73510C4
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x73510C8 Offset: 0x73510C8 VA: 0x73510C8
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x735111C Offset: 0x735111C VA: 0x735111C
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7351170 Offset: 0x7351170 VA: 0x7351170
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x73511C4 Offset: 0x73511C4 VA: 0x73511C4
	public void <>iFixBaseProxy_Destroy() { }
}
