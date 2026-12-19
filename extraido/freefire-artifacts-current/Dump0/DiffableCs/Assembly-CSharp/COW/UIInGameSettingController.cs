// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIInGameSettingController : UISettingContentBase // TypeDefIndex: 22384
{

	// Fields
	private UIInGameSettingView m_View; // 0xC0
	private List<UIInGameSettingTopTabController> m_Toggles; // 0xC8
	private UINewAutoPickUpSettingController m_PickUpCtrl; // 0xD0
	private UIOperationSettingController m_OperationCtrl; // 0xD8
	private UIVibrateNewSettingController m_VibrateCtrl; // 0xE0
	private UISensiSettingController m_SensiCtrl; // 0xE8
	private UIInformationSettingController m_InfoCtrl; // 0xF0
	private UIHudPreviewSettingController m_HudPreviewCtrl; // 0xF8
	private UIPopMenuSmallControler m_SensiPopMenuCtrl; // 0x100
	private Dictionary<int, string> m_SensiPopStr; // 0x108
	private UISettingContentBase m_ShowingContent; // 0x110
	private SettingMainType m_ShowingType; // 0x118
	private int m_TopToggleWidth; // 0x11C
	private Coroutine m_ShowSettingCoroutine; // 0x120

	// Methods

	// RVA: 0x3A7DD84 Offset: 0x3A7DD84 VA: 0x3A7DD84
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A7DE30 Offset: 0x3A7DE30 VA: 0x3A7DE30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A7E230 Offset: 0x3A7E230 VA: 0x3A7E230 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A7E2DC Offset: 0x3A7E2DC VA: 0x3A7E2DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3A7E388 Offset: 0x3A7E388 VA: 0x3A7E388 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3A7E434 Offset: 0x3A7E434 VA: 0x3A7E434
	public void SetViewData() { }

	// RVA: 0x3A7EC98 Offset: 0x3A7EC98 VA: 0x3A7EC98
	private void OnTipsClick() { }

	// RVA: 0x3A7EF1C Offset: 0x3A7EF1C VA: 0x3A7EF1C
	private void OnResetClick() { }

	// RVA: 0x3A7E4B4 Offset: 0x3A7E4B4 VA: 0x3A7E4B4
	private void GenerateToggleData() { }

	// RVA: 0x3A80100 Offset: 0x3A80100 VA: 0x3A80100
	private bool TryGetTargetToggle(SettingMainType settingType, out UIInGameSettingTopTabController toggle) { }

	[IteratorStateMachine]
	// RVA: 0x3A8039C Offset: 0x3A8039C VA: 0x3A8039C
	private IEnumerator ShowDefaultHUDPreview() { }

	[IteratorStateMachine]
	// RVA: 0x3A802F0 Offset: 0x3A802F0 VA: 0x3A802F0
	private IEnumerator ShowDefaultSensi() { }

	// RVA: 0x3A7F0C4 Offset: 0x3A7F0C4 VA: 0x3A7F0C4
	private void InitToggleLength() { }

	// RVA: 0x3A7F570 Offset: 0x3A7F570 VA: 0x3A7F570
	private UIInGameSettingTopTabController CreateControlsToggle() { }

	// RVA: 0x3A7F7C0 Offset: 0x3A7F7C0 VA: 0x3A7F7C0
	private UIInGameSettingTopTabController CreateInformationToggle() { }

	// RVA: 0x3A7FA10 Offset: 0x3A7FA10 VA: 0x3A7FA10
	private UIInGameSettingTopTabController CreatesSensitivtyToggle() { }

	// RVA: 0x3A7FC60 Offset: 0x3A7FC60 VA: 0x3A7FC60
	private UIInGameSettingTopTabController CreateAutoPickupToggle() { }

	// RVA: 0x3A7FEB0 Offset: 0x3A7FEB0 VA: 0x3A7FEB0
	private UIInGameSettingTopTabController CreateVibrationToggle() { }

	// RVA: 0x3A7F31C Offset: 0x3A7F31C VA: 0x3A7F31C
	private UIInGameSettingTopTabController CreateHudPreviewToggle() { }

	// RVA: 0x3A80CD4 Offset: 0x3A80CD4 VA: 0x3A80CD4
	public void SetShownSetting(SettingMainType settingType) { }

	[IteratorStateMachine]
	// RVA: 0x3A80DD8 Offset: 0x3A80DD8 VA: 0x3A80DD8
	private IEnumerator ShowSetting(SettingMainType settingType) { }

	// RVA: 0x3A80448 Offset: 0x3A80448 VA: 0x3A80448
	private void OnToggleClick(SettingMainType settingType) { }

	// RVA: 0x3A813C8 Offset: 0x3A813C8 VA: 0x3A813C8
	private void DisplayCDN() { }

	// RVA: 0x3A817B8 Offset: 0x3A817B8 VA: 0x3A817B8 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x3A81228 Offset: 0x3A81228 VA: 0x3A81228
	private void UpdatePanels(UIBaseController ctrl) { }

	// RVA: 0x3A80E9C Offset: 0x3A80E9C VA: 0x3A80E9C
	private void HideAllSetting() { }

	// RVA: 0x3A81838 Offset: 0x3A81838 VA: 0x3A81838
	private void OnHudSettingChanged() { }

	// RVA: 0x3A818B4 Offset: 0x3A818B4 VA: 0x3A818B4
	private void CloseSpecificSetting(SettingMainType settingType) { }

	// RVA: 0x3A81440 Offset: 0x3A81440 VA: 0x3A81440
	private void RefreshSensiPop() { }

	// RVA: 0x3A819C0 Offset: 0x3A819C0 VA: 0x3A819C0
	private void GenerateSensiPopMenuData() { }

	// RVA: 0x3A81D80 Offset: 0x3A81D80 VA: 0x3A81D80
	private void OnPopMenuSelected(object obj) { }

	// RVA: 0x3A81FE0 Offset: 0x3A81FE0 VA: 0x3A81FE0
	private void OnInGameItemClicked(uint id, uint state) { }

	// RVA: 0x3A82160 Offset: 0x3A82160 VA: 0x3A82160
	private void RefreshCDNContent(SettingPic settingPic) { }

	// RVA: 0x3A823C4 Offset: 0x3A823C4 VA: 0x3A823C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A824A4 Offset: 0x3A824A4 VA: 0x3A824A4
	private void <CreateControlsToggle>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x3A824AC Offset: 0x3A824AC VA: 0x3A824AC
	private void <CreateInformationToggle>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x3A824B4 Offset: 0x3A824B4 VA: 0x3A824B4
	private void <CreatesSensitivtyToggle>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x3A824BC Offset: 0x3A824BC VA: 0x3A824BC
	private void <CreateAutoPickupToggle>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x3A824C4 Offset: 0x3A824C4 VA: 0x3A824C4
	private void <CreateVibrationToggle>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x3A824CC Offset: 0x3A824CC VA: 0x3A824CC
	private void <CreateHudPreviewToggle>b__32_0() { }

	// RVA: 0x3A824D4 Offset: 0x3A824D4 VA: 0x3A824D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A824DC Offset: 0x3A824DC VA: 0x3A824DC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3A824E4 Offset: 0x3A824E4 VA: 0x3A824E4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3A824EC Offset: 0x3A824EC VA: 0x3A824EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3A824F4 Offset: 0x3A824F4 VA: 0x3A824F4
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDefaultHUDPreview>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22381
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A9CC40 Offset: 0x3A9CC40 VA: 0x3A9CC40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A9CC6C Offset: 0x3A9CC6C VA: 0x3A9CC6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A9CC70 Offset: 0x3A9CC70 VA: 0x3A9CC70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A9CCF8 Offset: 0x3A9CCF8 VA: 0x3A9CCF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A9CD00 Offset: 0x3A9CD00 VA: 0x3A9CD00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A9CD40 Offset: 0x3A9CD40 VA: 0x3A9CD40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDefaultSensi>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22382
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A9CD48 Offset: 0x3A9CD48 VA: 0x3A9CD48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A9CD74 Offset: 0x3A9CD74 VA: 0x3A9CD74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A9CD78 Offset: 0x3A9CD78 VA: 0x3A9CD78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A9CE00 Offset: 0x3A9CE00 VA: 0x3A9CE00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A9CE08 Offset: 0x3A9CE08 VA: 0x3A9CE08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A9CE48 Offset: 0x3A9CE48 VA: 0x3A9CE48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSetting>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22383
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInGameSettingController <>4__this; // 0x20
	public SettingMainType settingType; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A9CE50 Offset: 0x3A9CE50 VA: 0x3A9CE50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A9CE7C Offset: 0x3A9CE7C VA: 0x3A9CE7C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A9CE80 Offset: 0x3A9CE80 VA: 0x3A9CE80 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A9CF08 Offset: 0x3A9CF08 VA: 0x3A9CF08 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A9CF10 Offset: 0x3A9CF10 VA: 0x3A9CF10 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A9CF50 Offset: 0x3A9CF50 VA: 0x3A9CF50 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
