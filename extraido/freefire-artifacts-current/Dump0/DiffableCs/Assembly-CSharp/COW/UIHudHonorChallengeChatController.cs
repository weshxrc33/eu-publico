// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHonorChallengeChatController : UIBaseController // TypeDefIndex: 21487
{

	// Fields
	private const float ChatShowDuration = 3;
	private UIHudHonorChallengeChatView m_View; // 0xB0
	private Coroutine m_HideChatCoroutine; // 0xB8
	private uint m_ChatEffectUniqueID; // 0xC0

	// Methods

	// RVA: 0x35C86A8 Offset: 0x35C86A8 VA: 0x35C86A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x35C875C Offset: 0x35C875C VA: 0x35C875C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35C8A74 Offset: 0x35C8A74 VA: 0x35C8A74 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x35C8AD8 Offset: 0x35C8AD8 VA: 0x35C8AD8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x35C8D2C Offset: 0x35C8D2C VA: 0x35C8D2C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x35C8E04 Offset: 0x35C8E04 VA: 0x35C8E04
	public void SetViewData(HMGPJFPFGNN chatPlayerID, bool isWin) { }

	// RVA: 0x35C8FA8 Offset: 0x35C8FA8 VA: 0x35C8FA8
	private void CreateChatEffect(bool isWin) { }

	// RVA: 0x35C8C3C Offset: 0x35C8C3C VA: 0x35C8C3C
	private void DetachChatEffect() { }

	// RVA: 0x35C8948 Offset: 0x35C8948 VA: 0x35C8948
	private void SetChatVisible(bool visible) { }

	// RVA: 0x35C9198 Offset: 0x35C9198 VA: 0x35C9198
	private void RestartHideChatCoroutine() { }

	// RVA: 0x35C8BB0 Offset: 0x35C8BB0 VA: 0x35C8BB0
	private void StopHideChatCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x35C927C Offset: 0x35C927C VA: 0x35C927C
	private IEnumerator HideChatCoroutine() { }

	// RVA: 0x35C9358 Offset: 0x35C9358 VA: 0x35C9358
	private void OnHonorChallengeChat(uint data0, bool data1) { }

	// RVA: 0x35C9444 Offset: 0x35C9444 VA: 0x35C9444
	public void .ctor() { }

	// RVA: 0x35C94CC Offset: 0x35C94CC VA: 0x35C94CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35C94D4 Offset: 0x35C94D4 VA: 0x35C94D4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x35C94DC Offset: 0x35C94DC VA: 0x35C94DC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x35C94E4 Offset: 0x35C94E4 VA: 0x35C94E4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideChatCoroutine>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21486
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudHonorChallengeChatController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35C932C Offset: 0x35C932C VA: 0x35C932C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35C94EC Offset: 0x35C94EC VA: 0x35C94EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35C94F0 Offset: 0x35C94F0 VA: 0x35C94F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35C95D4 Offset: 0x35C95D4 VA: 0x35C95D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35C95DC Offset: 0x35C95DC VA: 0x35C95DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35C961C Offset: 0x35C961C VA: 0x35C961C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
