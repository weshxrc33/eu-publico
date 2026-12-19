// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyNotificationPopUpController : UIBaseController // TypeDefIndex: 22563
{

	// Fields
	private UILobbyNotificationPopUpView m_View; // 0xB0
	private object m_Data; // 0xB8
	private ENotificationPopUpType m_NotificationType; // 0xC0
	private NotifyData m_NotifyData; // 0xC8
	private float m_Timer; // 0xD0
	private int m_BasePanelDepth; // 0xD4
	private Coroutine m_RemainingCoroutine; // 0xD8
	private const float MaxWaitingTime = 5;
	private Dictionary<uint, UILobbyNotificationPopUpContentBaseController> m_ContentDict; // 0xE0
	private UILobbyNotificationPopUpContentBaseController m_Content; // 0xE8
	[CompilerGenerated]
	private bool <IsReusable>k__BackingField; // 0xF0

	// Properties
	public ENotificationPopUpType NotificationType { get; }
	public bool IsReusable { get; set; }

	// Methods

	// RVA: 0x3B60F14 Offset: 0x3B60F14 VA: 0x3B60F14
	public ENotificationPopUpType get_NotificationType() { }

	[CompilerGenerated]
	// RVA: 0x3B60F6C Offset: 0x3B60F6C VA: 0x3B60F6C
	public bool get_IsReusable() { }

	[CompilerGenerated]
	// RVA: 0x3B60F74 Offset: 0x3B60F74 VA: 0x3B60F74
	private void set_IsReusable(bool value) { }

	// RVA: 0x3B60F7C Offset: 0x3B60F7C VA: 0x3B60F7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B61028 Offset: 0x3B61028 VA: 0x3B61028 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B5C2F8 Offset: 0x3B5C2F8 VA: 0x3B5C2F8
	public void OnBtnCloseClick() { }

	// RVA: 0x3B6125C Offset: 0x3B6125C VA: 0x3B6125C
	public void SetViewData(ENotificationPopUpType type, object data) { }

	// RVA: 0x3B6137C Offset: 0x3B6137C VA: 0x3B6137C
	private void RefreshView() { }

	// RVA: 0x3B61638 Offset: 0x3B61638 VA: 0x3B61638
	private void RefreshContent() { }

	// RVA: 0x3B61AB0 Offset: 0x3B61AB0 VA: 0x3B61AB0
	private UILobbyNotificationPopUpContentBaseController GetContent() { }

	// RVA: 0x3B61EB8 Offset: 0x3B61EB8 VA: 0x3B61EB8
	private void RefreshPanelDepth() { }

	[IteratorStateMachine]
	// RVA: 0x3B61D24 Offset: 0x3B61D24 VA: 0x3B61D24
	private IEnumerator WaitingContent() { }

	// RVA: 0x3B61DCC Offset: 0x3B61DCC VA: 0x3B61DCC
	private void PopUp() { }

	// RVA: 0x3B60088 Offset: 0x3B60088 VA: 0x3B60088
	public void PopBack() { }

	// RVA: 0x3B61FDC Offset: 0x3B61FDC VA: 0x3B61FDC
	public void InterruptNotification() { }

	// RVA: 0x3B620F0 Offset: 0x3B620F0 VA: 0x3B620F0
	private void OnInAnimFinished() { }

	// RVA: 0x3B62508 Offset: 0x3B62508 VA: 0x3B62508
	private void OnOutAnimFinished() { }

	// RVA: 0x3B627EC Offset: 0x3B627EC VA: 0x3B627EC
	private void OnOutAnimFinishedByInterrupted() { }

	[IteratorStateMachine]
	// RVA: 0x3B62200 Offset: 0x3B62200 VA: 0x3B62200
	private IEnumerator Remaining() { }

	// RVA: 0x3B628BC Offset: 0x3B628BC VA: 0x3B628BC Slot: 56
	public virtual void OnRelease(int PanelDepth) { }

	// RVA: 0x3B62990 Offset: 0x3B62990 VA: 0x3B62990 Slot: 57
	public virtual void OnCollect() { }

	// RVA: 0x3B62928 Offset: 0x3B62928 VA: 0x3B62928
	private void ResetPostion() { }

	// RVA: 0x3B62B24 Offset: 0x3B62B24 VA: 0x3B62B24
	public void .ctor() { }

	// RVA: 0x3B62BDC Offset: 0x3B62BDC VA: 0x3B62BDC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Remaining>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22561
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyNotificationPopUpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B62890 Offset: 0x3B62890 VA: 0x3B62890
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B62BE4 Offset: 0x3B62BE4 VA: 0x3B62BE4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B62BE8 Offset: 0x3B62BE8 VA: 0x3B62BE8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B62DD0 Offset: 0x3B62DD0 VA: 0x3B62DD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B62DD8 Offset: 0x3B62DD8 VA: 0x3B62DD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B62E18 Offset: 0x3B62E18 VA: 0x3B62E18 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitingContent>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22562
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyNotificationPopUpController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B61FB0 Offset: 0x3B61FB0 VA: 0x3B61FB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B62E20 Offset: 0x3B62E20 VA: 0x3B62E20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B62E24 Offset: 0x3B62E24 VA: 0x3B62E24 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B62F28 Offset: 0x3B62F28 VA: 0x3B62F28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B62F30 Offset: 0x3B62F30 VA: 0x3B62F30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B62F70 Offset: 0x3B62F70 VA: 0x3B62F70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
