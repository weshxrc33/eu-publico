// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class LoadSomeIAPItems : SDKIAPTaskInstance // TypeDefIndex: 39681
{

	// Fields
	public bool Localized; // 0x28
	public int[] ItemIds; // 0x30
	public long[] RebateIds; // 0x38
	public SDKIAP.IAPItem[] _Products; // 0x40
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.IAPItem[]> OnDone; // 0x48

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734C524 Offset: 0x734C524 VA: 0x734C524
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x7351218 Offset: 0x7351218 VA: 0x7351218 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x7351278 Offset: 0x7351278 VA: 0x7351278 Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x7351730 Offset: 0x7351730 VA: 0x7351730 Slot: 11
	public override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x7351828 Offset: 0x7351828 VA: 0x7351828 Slot: 12
	public override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x735188C Offset: 0x735188C VA: 0x735188C Slot: 13
	protected override void Start() { }

	// RVA: 0x7351A2C Offset: 0x7351A2C VA: 0x7351A2C
	private void OnLoadedIAPItems(SDKIAP.IAPItem[] items, ErrorCode errorCode, string errorMessage) { }

	// RVA: 0x7351BD4 Offset: 0x7351BD4 VA: 0x7351BD4 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7351CF8 Offset: 0x7351CF8 VA: 0x7351CF8 Slot: 15
	protected override void Fail() { }

	// RVA: 0x7351E1C Offset: 0x7351E1C VA: 0x7351E1C Slot: 16
	protected override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x7351F04 Offset: 0x7351F04 VA: 0x7351F04
	private void <Succeed>b__13_0(LoadSomeIAPItems i) { }

	[CompilerGenerated]
	// RVA: 0x7351F80 Offset: 0x7351F80 VA: 0x7351F80
	private void <Fail>b__14_0(LoadSomeIAPItems i) { }

	// RVA: 0x7351FFC Offset: 0x7351FFC VA: 0x7351FFC
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x7352050 Offset: 0x7352050 VA: 0x7352050
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x73520D8 Offset: 0x73520D8 VA: 0x73520D8
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x73520DC Offset: 0x73520DC VA: 0x73520DC
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x73520E0 Offset: 0x73520E0 VA: 0x73520E0
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7352134 Offset: 0x7352134 VA: 0x7352134
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7352188 Offset: 0x7352188 VA: 0x7352188
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x73521DC Offset: 0x73521DC VA: 0x73521DC
	public void <>iFixBaseProxy_Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39680
{

	// Fields
	public static readonly LoadSomeIAPItems.<>c <>9; // 0x0
	public static Converter<int, string> <>9__8_0; // 0x8
	public static Converter<long, string> <>9__8_1; // 0x10

	// Methods

	// RVA: 0x7352230 Offset: 0x7352230 VA: 0x7352230
	private static void .cctor() { }

	// RVA: 0x7352294 Offset: 0x7352294 VA: 0x7352294
	public void .ctor() { }

	// RVA: 0x735229C Offset: 0x735229C VA: 0x735229C
	internal string <IdentifySelf>b__8_0(int id) { }

	// RVA: 0x73522C4 Offset: 0x73522C4 VA: 0x73522C4
	internal string <IdentifySelf>b__8_1(long id) { }
}
