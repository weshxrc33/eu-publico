// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReloadBtnController : UIHudButtonBaseController // TypeDefIndex: 21879
{

	// Fields
	private UIHudReloadBtnView m_View; // 0xB8
	private EReloadSetting m_ShowTiming; // 0xC0
	private IEnumerator m_CurrentCoroutine; // 0xC8

	// Methods

	// RVA: 0x38301E4 Offset: 0x38301E4 VA: 0x38301E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3830290 Offset: 0x3830290 VA: 0x3830290 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3830814 Offset: 0x3830814 VA: 0x3830814 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3830B50 Offset: 0x3830B50 VA: 0x3830B50 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3830E84 Offset: 0x3830E84 VA: 0x3830E84 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3830F0C Offset: 0x3830F0C VA: 0x3830F0C Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x3830F70 Offset: 0x3830F70 VA: 0x3830F70 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x3830FD4 Offset: 0x3830FD4 VA: 0x3830FD4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3831340 Offset: 0x3831340 VA: 0x3831340
	private void OnHudSettingChange() { }

	// RVA: 0x38313A8 Offset: 0x38313A8 VA: 0x38313A8
	private void OnWeaponReload(WeaponReloadContext ctx) { }

	// RVA: 0x3831464 Offset: 0x3831464 VA: 0x3831464
	private void OnReloadSpeedChangeAvailable(WeaponReloadSpeedChangeAvailableContext ctx) { }

	// RVA: 0x383155C Offset: 0x383155C VA: 0x383155C
	private void OnWeaponReloadSpeedChanged(float value, bool isLocalPlayer) { }

	// RVA: 0x3831648 Offset: 0x3831648 VA: 0x3831648
	private void OnWeaponReloadEnd() { }

	// RVA: 0x3831730 Offset: 0x3831730 VA: 0x3831730
	private void OnWeaponChanged() { }

	// RVA: 0x38317A0 Offset: 0x38317A0 VA: 0x38317A0
	private void OnItemChange(LGDPEFPFOBK i) { }

	// RVA: 0x3830BC4 Offset: 0x3830BC4 VA: 0x3830BC4
	private void UpdateShowTiming() { }

	// RVA: 0x3830C7C Offset: 0x3830C7C VA: 0x3830C7C
	private void UpdateShowHide() { }

	// RVA: 0x3831080 Offset: 0x3831080 VA: 0x3831080
	private void UpdateCd(bool reloading, float cd) { }

	[IteratorStateMachine]
	// RVA: 0x383183C Offset: 0x383183C VA: 0x383183C
	private IEnumerator StartCooldown(float f) { }

	// RVA: 0x3831930 Offset: 0x3831930 VA: 0x3831930
	public void .ctor() { }

	// RVA: 0x3831938 Offset: 0x3831938 VA: 0x3831938
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3831940 Offset: 0x3831940 VA: 0x3831940
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3831948 Offset: 0x3831948 VA: 0x3831948
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3831950 Offset: 0x3831950 VA: 0x3831950
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x3831958 Offset: 0x3831958 VA: 0x3831958
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x3831960 Offset: 0x3831960 VA: 0x3831960
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartCooldown>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21878
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float f; // 0x20
	public UIHudReloadBtnController <>4__this; // 0x28
	private float <t>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3831904 Offset: 0x3831904 VA: 0x3831904
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3831968 Offset: 0x3831968 VA: 0x3831968 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x383196C Offset: 0x383196C VA: 0x383196C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3831A80 Offset: 0x3831A80 VA: 0x3831A80 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3831A88 Offset: 0x3831A88 VA: 0x3831A88 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3831AC8 Offset: 0x3831AC8 VA: 0x3831AC8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
