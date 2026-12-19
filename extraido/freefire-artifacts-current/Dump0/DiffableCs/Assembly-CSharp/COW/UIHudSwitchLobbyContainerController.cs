// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSwitchLobbyContainerController : UIBaseController // TypeDefIndex: 22101
{

	// Fields
	private UIHudSwitchLobbyContainerView m_View; // 0xB0
	private bool m_IsShowLobbyContainer; // 0xB8
	private Coroutine m_ShowQuickBtnCoroutine; // 0xC0
	private UIModelGroup m_ModelGroup; // 0xC8
	private UIModelMapOpeningInfo m_ModelMap; // 0xD0

	// Methods

	// RVA: 0x3925FE8 Offset: 0x3925FE8 VA: 0x3925FE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3926094 Offset: 0x3926094 VA: 0x3926094 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3926460 Offset: 0x3926460 VA: 0x3926460 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39264E4 Offset: 0x39264E4 VA: 0x39264E4
	private void SetState(bool state) { }

	// RVA: 0x3926580 Offset: 0x3926580 VA: 0x3926580
	private void OnGetRemind(int data) { }

	// RVA: 0x39268E4 Offset: 0x39268E4 VA: 0x39268E4
	private void OnQuickBtnClick() { }

	// RVA: 0x3926618 Offset: 0x3926618 VA: 0x3926618
	private void SetQuickBtnView(EGroup.RemindType remindType) { }

	[IteratorStateMachine]
	// RVA: 0x3926A74 Offset: 0x3926A74 VA: 0x3926A74
	private IEnumerator SetButtonCoolDown(UIButton btn, float delayTime, bool needHide) { }

	// RVA: 0x3926B98 Offset: 0x3926B98 VA: 0x3926B98
	public void .ctor() { }

	// RVA: 0x3926C20 Offset: 0x3926C20 VA: 0x3926C20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3926C28 Offset: 0x3926C28 VA: 0x3926C28
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetButtonCoolDown>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22100
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UIHudSwitchLobbyContainerController <>4__this; // 0x28
	public bool needHide; // 0x30
	public UIButton btn; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3926B6C Offset: 0x3926B6C VA: 0x3926B6C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3926C30 Offset: 0x3926C30 VA: 0x3926C30 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3926C34 Offset: 0x3926C34 VA: 0x3926C34 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3926DAC Offset: 0x3926DAC VA: 0x3926DAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3926DB4 Offset: 0x3926DB4 VA: 0x3926DB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3926DF4 Offset: 0x3926DF4 VA: 0x3926DF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
