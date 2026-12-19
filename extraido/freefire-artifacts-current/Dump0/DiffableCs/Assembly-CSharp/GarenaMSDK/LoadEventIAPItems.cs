// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal class LoadEventIAPItems : SDKIAPTaskInstance // TypeDefIndex: 39690
{

	// Fields
	public bool Localized; // 0x28
	private SDKIAP.LoadEventIAPResult _Result; // 0x30
	public Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.LoadEventIAPResult> OnDone; // 0x38

	// Properties
	public override SDKIAPTask Task { get; }

	// Methods

	// RVA: 0x734D610 Offset: 0x734D610 VA: 0x734D610
	public void .ctor(SDKIAPTaskInfo info) { }

	// RVA: 0x7356BD4 Offset: 0x7356BD4 VA: 0x7356BD4 Slot: 4
	public override SDKIAPTask get_Task() { }

	// RVA: 0x7356C34 Offset: 0x7356C34 VA: 0x7356C34 Slot: 9
	internal override string IdentifySelf() { }

	// RVA: 0x7356D80 Offset: 0x7356D80 VA: 0x7356D80 Slot: 11
	public override bool IsDuplicateOf(SDKIAPTaskInstance peer) { }

	// RVA: 0x7356E88 Offset: 0x7356E88 VA: 0x7356E88 Slot: 12
	public override bool CanFinishWith(SDKIAPTaskInstance peer) { }

	// RVA: 0x7356F70 Offset: 0x7356F70 VA: 0x7356F70 Slot: 13
	protected override void Start() { }

	// RVA: 0x73570D4 Offset: 0x73570D4 VA: 0x73570D4
	private void OnLoadedEventIAPItems(SDKIAP.LoadEventIAPResult result) { }

	// RVA: 0x7357274 Offset: 0x7357274 VA: 0x7357274 Slot: 14
	protected override void Succeed() { }

	// RVA: 0x7357398 Offset: 0x7357398 VA: 0x7357398 Slot: 15
	protected override void Fail() { }

	// RVA: 0x73574BC Offset: 0x73574BC VA: 0x73574BC Slot: 16
	protected override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x73575A4 Offset: 0x73575A4 VA: 0x73575A4
	private void <Succeed>b__11_0(LoadEventIAPItems i) { }

	[CompilerGenerated]
	// RVA: 0x7357620 Offset: 0x7357620 VA: 0x7357620
	private void <Fail>b__12_0(LoadEventIAPItems i) { }

	// RVA: 0x735769C Offset: 0x735769C VA: 0x735769C
	public SDKIAPTask <>iFixBaseProxy_get_Task() { }

	// RVA: 0x73576F0 Offset: 0x73576F0 VA: 0x73576F0
	public string <>iFixBaseProxy_IdentifySelf() { }

	// RVA: 0x7357778 Offset: 0x7357778 VA: 0x7357778
	public bool <>iFixBaseProxy_IsDuplicateOf(SDKIAPTaskInstance P0) { }

	// RVA: 0x735777C Offset: 0x735777C VA: 0x735777C
	public bool <>iFixBaseProxy_CanFinishWith(SDKIAPTaskInstance P0) { }

	// RVA: 0x7357780 Offset: 0x7357780 VA: 0x7357780
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x73577D4 Offset: 0x73577D4 VA: 0x73577D4
	public void <>iFixBaseProxy_Succeed() { }

	// RVA: 0x7357828 Offset: 0x7357828 VA: 0x7357828
	public void <>iFixBaseProxy_Fail() { }

	// RVA: 0x735787C Offset: 0x735787C VA: 0x735787C
	public void <>iFixBaseProxy_Destroy() { }
}
