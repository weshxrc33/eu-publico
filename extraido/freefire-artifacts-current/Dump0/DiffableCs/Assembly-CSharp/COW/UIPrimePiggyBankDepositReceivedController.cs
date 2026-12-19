// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePiggyBankDepositReceivedController : UIPopupWindowController // TypeDefIndex: 23041
{

	// Fields
	private UIPrimePiggyBankDepositReceivedView m_View; // 0xF0
	private UIModelPrime m_ModelPrime; // 0xF8
	private PrimePiggyBankInfo m_Data; // 0x100
	private bool m_HasMarkedShown; // 0x108
	private const string UNLOCK_IN_CLIP = "UIFX_UIPrimePiggyBankDepositReceived_In";
	private const string UNLOCK_IN02_CLIP = "UIFX_UIPrimePiggyBankDepositReceived_In02";
	private const string UNLOCK_LOOP_CLIP = "UIFX_UIPrimePiggyBankDepositReceived_Loop";
	private const float UNLOCK_CLIP_FALLBACK_SEC = 1;
	private bool m_UnlockFlowStarted; // 0x109
	private bool m_UnlockMaskClickable; // 0x10A

	// Methods

	// RVA: 0x3D8F678 Offset: 0x3D8F678 VA: 0x3D8F678
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D8F72C Offset: 0x3D8F72C VA: 0x3D8F72C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D8FCC0 Offset: 0x3D8FCC0 VA: 0x3D8FCC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D8FBC8 Offset: 0x3D8FBC8 VA: 0x3D8FBC8
	public void SetData(PrimePiggyBankInfo data) { }

	// RVA: 0x3D8FE18 Offset: 0x3D8FE18 VA: 0x3D8FE18
	private void RefreshAll() { }

	// RVA: 0x3D900DC Offset: 0x3D900DC VA: 0x3D900DC
	private void RefreshDiamonds() { }

	// RVA: 0x3D90228 Offset: 0x3D90228 VA: 0x3D90228
	private void PlayUnlockFlow() { }

	[IteratorStateMachine]
	// RVA: 0x3D9037C Offset: 0x3D9037C VA: 0x3D9037C
	private IEnumerator PlayIntroDelayed() { }

	// RVA: 0x3D90458 Offset: 0x3D90458 VA: 0x3D90458
	private void OnClickUnlockMask() { }

	// RVA: 0x3D90568 Offset: 0x3D90568 VA: 0x3D90568
	private float GetAnimClipLength(string clipName) { }

	// RVA: 0x3D906D8 Offset: 0x3D906D8 VA: 0x3D906D8
	private void OnClickOk() { }

	// RVA: 0x3D9073C Offset: 0x3D9073C VA: 0x3D9073C
	private void OnClickUse() { }

	// RVA: 0x3D90894 Offset: 0x3D90894 VA: 0x3D90894
	private void OnClickGotoBooyahPass() { }

	// RVA: 0x3D907A8 Offset: 0x3D907A8 VA: 0x3D907A8
	private void OnClickGotoGacha() { }

	// RVA: 0x3D90900 Offset: 0x3D90900 VA: 0x3D90900
	private void JumpToBooyahPass() { }

	// RVA: 0x3D8FD94 Offset: 0x3D8FD94 VA: 0x3D8FD94
	private void MarkShown() { }

	// RVA: 0x3D909C0 Offset: 0x3D909C0 VA: 0x3D909C0
	public void .ctor() { }

	// RVA: 0x3D909C8 Offset: 0x3D909C8 VA: 0x3D909C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D909D0 Offset: 0x3D909D0 VA: 0x3D909D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayIntroDelayed>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23040
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimePiggyBankDepositReceivedController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D9042C Offset: 0x3D9042C VA: 0x3D9042C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D909D8 Offset: 0x3D909D8 VA: 0x3D909D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D909DC Offset: 0x3D909DC VA: 0x3D909DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D90C24 Offset: 0x3D90C24 VA: 0x3D90C24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D90C2C Offset: 0x3D90C2C VA: 0x3D90C2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D90C6C Offset: 0x3D90C6C VA: 0x3D90C6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
