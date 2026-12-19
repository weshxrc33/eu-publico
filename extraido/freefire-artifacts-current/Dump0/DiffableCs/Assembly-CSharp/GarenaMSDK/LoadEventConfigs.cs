// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class LoadEventConfigs : SDKIAPTaskInstance // TypeDefIndex: 39689
{

	// Fields
	public bool ActiveOnly; // 0x28
	private SDKIAP.LoadEventConfigsResult _Result; // 0x30
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.LoadEventConfigsResult> OnDone; // 0x38

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734D368 Offset: 0x734D368 VA: 0x734D368
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x7355EC8 Offset: 0x7355EC8 VA: 0x7355EC8 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x7355F28 Offset: 0x7355F28 VA: 0x7355F28 Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x7356074 Offset: 0x7356074 VA: 0x7356074 Slot: 11
	public override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x735617C Offset: 0x735617C VA: 0x735617C Slot: 12
	public override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x7356280 Offset: 0x7356280 VA: 0x7356280 Slot: 13
	protected override void Start() { }

	// RVA: 0x73563D8 Offset: 0x73563D8 VA: 0x73563D8
	private void OnLoadedEventConfigs(SDKIAP.LoadEventConfigsResult result) { }

	// RVA: 0x7356578 Offset: 0x7356578 VA: 0x7356578 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x735669C Offset: 0x735669C VA: 0x735669C Slot: 15
	protected override void Fail() { }

	// RVA: 0x73567C0 Offset: 0x73567C0 VA: 0x73567C0 Slot: 16
	protected override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x73568A8 Offset: 0x73568A8 VA: 0x73568A8
	private void <Succeed>b__11_0(LoadEventConfigs i) { }

	[CompilerGenerated]
	// RVA: 0x7356924 Offset: 0x7356924 VA: 0x7356924
	private void <Fail>b__12_0(LoadEventConfigs i) { }

	// RVA: 0x73569A0 Offset: 0x73569A0 VA: 0x73569A0
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x73569F4 Offset: 0x73569F4 VA: 0x73569F4
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x7356A7C Offset: 0x7356A7C VA: 0x7356A7C
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x7356A80 Offset: 0x7356A80 VA: 0x7356A80
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x7356A84 Offset: 0x7356A84 VA: 0x7356A84
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x7356AD8 Offset: 0x7356AD8 VA: 0x7356AD8
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7356B2C Offset: 0x7356B2C VA: 0x7356B2C
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x7356B80 Offset: 0x7356B80 VA: 0x7356B80
	public void <>iFixBaseProxy_Destroy() { }
}
