// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISensiSettingController : UISettingContentBase // TypeDefIndex: 19120
{

	// Fields
	private UISensiSettingView m_View; // 0xC0
	public static SenstitivitySubType LastClickedTypeInFrontEnd; // 0x0
	public static bool IsTrainingClicked; // 0x4
	private CommonSettingContentData m_Data; // 0xC8
	private UICommonSettingContentShortController m_Ctrl; // 0xD0
	private SensiPresetHelper m_ResetHelper; // 0xD8
	private bool m_IsUGCModel1P; // 0xE0
	public bool IsRefreshingContent; // 0xE1
	public bool IsResetting; // 0xE2

	// Methods

	// RVA: 0x2A46A94 Offset: 0x2A46A94 VA: 0x2A46A94 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A46C1C Offset: 0x2A46C1C VA: 0x2A46C1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A46CC8 Offset: 0x2A46CC8 VA: 0x2A46CC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A487D4 Offset: 0x2A487D4 VA: 0x2A487D4
	public void ShowDefaultCDN() { }

	[IteratorStateMachine]
	// RVA: 0x2A4883C Offset: 0x2A4883C VA: 0x2A4883C
	private IEnumerator ShowDefaultCDNCoroutine() { }

	// RVA: 0x2A48910 Offset: 0x2A48910 VA: 0x2A48910
	public void OnPopMenuSelected() { }

	// RVA: 0x2A48CB4 Offset: 0x2A48CB4 VA: 0x2A48CB4 Slot: 60
	public override void ResetToDefault() { }

	// RVA: 0x2A489B4 Offset: 0x2A489B4 VA: 0x2A489B4
	private void UpdateSettingsOnPresetChanged(List<float> presets) { }

	// RVA: 0x2A48778 Offset: 0x2A48778 VA: 0x2A48778
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A48F80 Offset: 0x2A48F80 VA: 0x2A48F80
	private void OnTrainingLandClicked() { }

	// RVA: 0x2A478AC Offset: 0x2A478AC VA: 0x2A478AC
	private InGameSettingItemDataSlider CreateSensitivityData() { }

	// RVA: 0x2A47664 Offset: 0x2A47664 VA: 0x2A47664
	private InGameSettingItemDataSlider CreateSensitivity1PData() { }

	// RVA: 0x2A47AF4 Offset: 0x2A47AF4 VA: 0x2A47AF4
	private InGameSettingItemDataSlider Createx1ScopeData() { }

	// RVA: 0x2A47D3C Offset: 0x2A47D3C VA: 0x2A47D3C
	private InGameSettingItemDataSlider Createx2ScopeData() { }

	// RVA: 0x2A47F80 Offset: 0x2A47F80 VA: 0x2A47F80
	private InGameSettingItemDataSlider Createx4ScopeData() { }

	// RVA: 0x2A481C8 Offset: 0x2A481C8 VA: 0x2A481C8
	private InGameSettingItemDataSlider Createx8ScopeData() { }

	// RVA: 0x2A48410 Offset: 0x2A48410 VA: 0x2A48410
	private InGameSettingItemDataSlider CreateAuxAimSensitivityData() { }

	// RVA: 0x2A49330 Offset: 0x2A49330 VA: 0x2A49330
	private void UpdateClickedSensi(SenstitivitySubType clickType) { }

	// RVA: 0x2A49450 Offset: 0x2A49450 VA: 0x2A49450
	private float GetMinusValue() { }

	// RVA: 0x2A494B0 Offset: 0x2A494B0 VA: 0x2A494B0
	private float GetPlusValue() { }

	// RVA: 0x2A46B4C Offset: 0x2A46B4C VA: 0x2A46B4C
	private void RefreshBtnsState() { }

	// RVA: 0x2A49510 Offset: 0x2A49510 VA: 0x2A49510
	public void .ctor() { }

	// RVA: 0x2A495FC Offset: 0x2A495FC VA: 0x2A495FC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2A49650 Offset: 0x2A49650 VA: 0x2A49650
	private void <CreateSensitivityData>b__19_0(float value) { }

	[CompilerGenerated]
	// RVA: 0x2A496CC Offset: 0x2A496CC VA: 0x2A496CC
	private void <CreateSensitivity1PData>b__20_0(float value) { }

	[CompilerGenerated]
	// RVA: 0x2A49748 Offset: 0x2A49748 VA: 0x2A49748
	private void <Createx1ScopeData>b__21_0(float value) { }

	[CompilerGenerated]
	// RVA: 0x2A497C4 Offset: 0x2A497C4 VA: 0x2A497C4
	private void <Createx2ScopeData>b__22_0(float value) { }

	[CompilerGenerated]
	// RVA: 0x2A49840 Offset: 0x2A49840 VA: 0x2A49840
	private void <Createx4ScopeData>b__23_0(float value) { }

	[CompilerGenerated]
	// RVA: 0x2A498BC Offset: 0x2A498BC VA: 0x2A498BC
	private void <Createx8ScopeData>b__24_0(float value) { }

	[CompilerGenerated]
	// RVA: 0x2A49938 Offset: 0x2A49938 VA: 0x2A49938
	private void <CreateAuxAimSensitivityData>b__25_0(float value) { }

	// RVA: 0x2A499B4 Offset: 0x2A499B4 VA: 0x2A499B4
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2A49A20 Offset: 0x2A49A20 VA: 0x2A49A20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A49A24 Offset: 0x2A49A24 VA: 0x2A49A24
	public void <>iFixBaseProxy_ResetToDefault() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDefaultCDNCoroutine>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19119
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISensiSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A488E4 Offset: 0x2A488E4 VA: 0x2A488E4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A49A80 Offset: 0x2A49A80 VA: 0x2A49A80 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A49A84 Offset: 0x2A49A84 VA: 0x2A49A84 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A49C2C Offset: 0x2A49C2C VA: 0x2A49C2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A49C34 Offset: 0x2A49C34 VA: 0x2A49C34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A49C74 Offset: 0x2A49C74 VA: 0x2A49C74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
