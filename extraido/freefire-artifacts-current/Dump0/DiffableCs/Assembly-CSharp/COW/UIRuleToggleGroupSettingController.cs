// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleToggleGroupSettingController : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18587
{

	// Fields
	private UIRuleToggleSettingV2View m_View; // 0xB0
	public CToggleGroupData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0

	// Methods

	// RVA: 0x281A4CC Offset: 0x281A4CC VA: 0x281A4CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x281A578 Offset: 0x281A578 VA: 0x281A578 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x281A714 Offset: 0x281A714 VA: 0x281A714 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x281A778 Offset: 0x281A778 VA: 0x281A778 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x281A7DC Offset: 0x281A7DC VA: 0x281A7DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2819350 Offset: 0x2819350 VA: 0x2819350
	public void SetViewData(CToggleGroupData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	[IteratorStateMachine]
	// RVA: 0x281A9A0 Offset: 0x281A9A0 VA: 0x281A9A0
	private IEnumerator UpdateTipsAnchor() { }

	// RVA: 0x281AA7C Offset: 0x281AA7C VA: 0x281AA7C
	private void OnToggle(UIToggleButton btn) { }

	// RVA: 0x281ABEC Offset: 0x281ABEC VA: 0x281ABEC
	private void SetValue(int newValue) { }

	// RVA: 0x281AC94 Offset: 0x281AC94 VA: 0x281AC94 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x281AD1C Offset: 0x281AD1C VA: 0x281AD1C Slot: 57
	public UIWidget GetBindWidget() { }

	// RVA: 0x281A850 Offset: 0x281A850 VA: 0x281A850
	private void OnValueChanged() { }

	// RVA: 0x281AD84 Offset: 0x281AD84 VA: 0x281AD84
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x281AE0C Offset: 0x281AE0C VA: 0x281AE0C
	private void <SetViewData>b__8_0() { }

	// RVA: 0x281AE38 Offset: 0x281AE38 VA: 0x281AE38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x281AE40 Offset: 0x281AE40 VA: 0x281AE40
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x281AE48 Offset: 0x281AE48 VA: 0x281AE48
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x281AE50 Offset: 0x281AE50 VA: 0x281AE50
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateTipsAnchor>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18586
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRuleToggleGroupSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x281AA50 Offset: 0x281AA50 VA: 0x281AA50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x281AE58 Offset: 0x281AE58 VA: 0x281AE58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x281AE5C Offset: 0x281AE5C VA: 0x281AE5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x281AF58 Offset: 0x281AF58 VA: 0x281AF58 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x281AF60 Offset: 0x281AF60 VA: 0x281AF60 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x281AFA0 Offset: 0x281AFA0 VA: 0x281AFA0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
