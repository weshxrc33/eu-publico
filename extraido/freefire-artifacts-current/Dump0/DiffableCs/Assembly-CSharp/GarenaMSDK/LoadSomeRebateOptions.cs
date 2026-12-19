// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class LoadSomeRebateOptions : SDKIAPTaskInstance // TypeDefIndex: 39683
{

	// Fields
	public long[] RebateIds; // 0x28
	private SDKIAP.RebateOption[] _RebateOptions; // 0x30
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.RebateOption[]> OnDone; // 0x38

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734C7E4 Offset: 0x734C7E4 VA: 0x734C7E4
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x73522EC Offset: 0x73522EC VA: 0x73522EC Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x735234C Offset: 0x735234C VA: 0x735234C Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x73525C0 Offset: 0x73525C0 VA: 0x73525C0 Slot: 11
	public override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x73526B8 Offset: 0x73526B8 VA: 0x73526B8 Slot: 12
	public override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x735271C Offset: 0x735271C VA: 0x735271C Slot: 13
	protected override void Start() { }

	// RVA: 0x7352850 Offset: 0x7352850 VA: 0x7352850
	private void OnLoadedRebateOptions(SDKIAP.RebateOption[] rebateOptions, ErrorCode errorCode, string errorMessage) { }

	// RVA: 0x73529F8 Offset: 0x73529F8 VA: 0x73529F8 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7352B1C Offset: 0x7352B1C VA: 0x7352B1C Slot: 15
	protected override void Fail() { }

	// RVA: 0x7352C40 Offset: 0x7352C40 VA: 0x7352C40 Slot: 16
	protected override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x7352D28 Offset: 0x7352D28 VA: 0x7352D28
	private void <Succeed>b__11_0(LoadSomeRebateOptions i) { }

	[CompilerGenerated]
	// RVA: 0x7352DA4 Offset: 0x7352DA4 VA: 0x7352DA4
	private void <Fail>b__12_0(LoadSomeRebateOptions i) { }

	// RVA: 0x7352E20 Offset: 0x7352E20 VA: 0x7352E20
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x7352E74 Offset: 0x7352E74 VA: 0x7352E74
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x7352EFC Offset: 0x7352EFC VA: 0x7352EFC
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x7352F00 Offset: 0x7352F00 VA: 0x7352F00
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x7352F04 Offset: 0x7352F04 VA: 0x7352F04
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7352F58 Offset: 0x7352F58 VA: 0x7352F58
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7352FAC Offset: 0x7352FAC VA: 0x7352FAC
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x7353000 Offset: 0x7353000 VA: 0x7353000
	public void <>iFixBaseProxy_Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39682
{

	// Fields
	public static readonly LoadSomeRebateOptions.<>c <>9; // 0x0
	public static Converter<long, string> <>9__6_0; // 0x8

	// Methods

	// RVA: 0x7353054 Offset: 0x7353054 VA: 0x7353054
	private static void .cctor() { }

	// RVA: 0x73530B8 Offset: 0x73530B8 VA: 0x73530B8
	public void .ctor() { }

	// RVA: 0x73530C0 Offset: 0x73530C0 VA: 0x73530C0
	internal string <IdentifySelf>b__6_0(long id) { }
}
