// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICheckIsNewbieOrVeteranController : UIBaseController // TypeDefIndex: 20013
{

	// Fields
	private UICheckIsNewbieOrVeteranView m_View; // 0xB0
	private EAccount.NewbieChoice m_Choice; // 0xB8
	private const string m_EnterAnimName = "FF_Newandveteran_Admission_ani";
	private const string m_ExitAnimName = "FF_Newandveteran_Appearance_ani";
	private const int m_ChosenBtnSpriteWidth = 610;
	private const int m_UnchosenBtnSpriteWidth = 590;
	private const uint m_ChosenColor = 285147322;
	private const uint m_UnChosenColor = 535887727;
	private const uint m_UnChosenColorStripe = 285175663;
	private string UnSelectAni; // 0xC0
	private string SelectAni; // 0xC8

	// Methods

	// RVA: 0x2EB33C0 Offset: 0x2EB33C0 VA: 0x2EB33C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EB346C Offset: 0x2EB346C VA: 0x2EB346C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EB3944 Offset: 0x2EB3944 VA: 0x2EB3944
	public void PlayEnterAnim() { }

	// RVA: 0x2EB3A60 Offset: 0x2EB3A60 VA: 0x2EB3A60
	public void PlayExitAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2EB3B3C Offset: 0x2EB3B3C VA: 0x2EB3B3C
	private IEnumerator CloseUICoroutine(float delay) { }

	// RVA: 0x2EB3C30 Offset: 0x2EB3C30 VA: 0x2EB3C30
	private void OnChooseNewbie() { }

	// RVA: 0x2EB3F90 Offset: 0x2EB3F90 VA: 0x2EB3F90
	private void OnChooseVeteran() { }

	// RVA: 0x2EB3FF4 Offset: 0x2EB3FF4 VA: 0x2EB3FF4
	private void OnChooseMaster() { }

	// RVA: 0x2EB3C94 Offset: 0x2EB3C94 VA: 0x2EB3C94
	private void OnChooseChange(EAccount.NewbieChoice choice) { }

	// RVA: 0x2EB4058 Offset: 0x2EB4058 VA: 0x2EB4058
	private void OnConfirmClick() { }

	// RVA: 0x2EB4134 Offset: 0x2EB4134 VA: 0x2EB4134 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2EB4198 Offset: 0x2EB4198 VA: 0x2EB4198 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2EB41FC Offset: 0x2EB41FC VA: 0x2EB41FC
	public void .ctor() { }

	// RVA: 0x2EB42B0 Offset: 0x2EB42B0 VA: 0x2EB42B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EB42B8 Offset: 0x2EB42B8 VA: 0x2EB42B8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2EB42C0 Offset: 0x2EB42C0 VA: 0x2EB42C0
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseUICoroutine>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20012
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UICheckIsNewbieOrVeteranController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2EB3C04 Offset: 0x2EB3C04 VA: 0x2EB3C04
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2EB42C8 Offset: 0x2EB42C8 VA: 0x2EB42C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2EB42CC Offset: 0x2EB42CC VA: 0x2EB42CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2EB4394 Offset: 0x2EB4394 VA: 0x2EB4394 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2EB439C Offset: 0x2EB439C VA: 0x2EB439C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2EB43DC Offset: 0x2EB43DC VA: 0x2EB43DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
