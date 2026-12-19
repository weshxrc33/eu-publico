// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class LoadIAPItems : SDKIAPTaskInstance // TypeDefIndex: 39678
{

	// Fields
	public bool Localized; // 0x28
	public bool AllItems; // 0x29
	public long RebateId; // 0x30
	private SDKIAP.IAPItem[] _items; // 0x38
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.IAPItem[]> OnDone; // 0x40

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734BF84 Offset: 0x734BF84 VA: 0x734BF84
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x734F69C Offset: 0x734F69C VA: 0x734F69C Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x734F6FC Offset: 0x734F6FC VA: 0x734F6FC Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x734F990 Offset: 0x734F990 VA: 0x734F990 Slot: 11
	public override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x734FABC Offset: 0x734FABC VA: 0x734FABC Slot: 12
	public override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x734FBE4 Offset: 0x734FBE4 VA: 0x734FBE4 Slot: 13
	protected override void Start() { }

	// RVA: 0x734FD88 Offset: 0x734FD88 VA: 0x734FD88
	private void OnLoadedIAPItems(SDKIAP.IAPItem[] items, ErrorCode errorCode, string errorMessage) { }

	// RVA: 0x734FF30 Offset: 0x734FF30 VA: 0x734FF30 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7350054 Offset: 0x7350054 VA: 0x7350054 Slot: 15
	protected override void Fail() { }

	// RVA: 0x7350178 Offset: 0x7350178 VA: 0x7350178 Slot: 16
	protected override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x7350260 Offset: 0x7350260 VA: 0x7350260
	private void <Succeed>b__13_0(LoadIAPItems i) { }

	[CompilerGenerated]
	// RVA: 0x73502DC Offset: 0x73502DC VA: 0x73502DC
	private void <Fail>b__14_0(LoadIAPItems i) { }

	// RVA: 0x7350358 Offset: 0x7350358 VA: 0x7350358
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x73503AC Offset: 0x73503AC VA: 0x73503AC
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x7350434 Offset: 0x7350434 VA: 0x7350434
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x7350438 Offset: 0x7350438 VA: 0x7350438
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x735043C Offset: 0x735043C VA: 0x735043C
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7350490 Offset: 0x7350490 VA: 0x7350490
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x73504E4 Offset: 0x73504E4 VA: 0x73504E4
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x7350538 Offset: 0x7350538 VA: 0x7350538
	public void <>iFixBaseProxy_Destroy() { }
}
