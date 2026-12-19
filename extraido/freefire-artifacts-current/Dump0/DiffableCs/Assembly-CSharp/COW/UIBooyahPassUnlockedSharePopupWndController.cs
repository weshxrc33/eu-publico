// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassUnlockedSharePopupWndController : UIPopupWindowController // TypeDefIndex: 16041
{

	// Fields
	private const string POPUP_WND_TITLE = "UnlockedSharePopup";
	private UIBooyahPassUnlockedSharePopupWndView m_View; // 0xF0
	private Coroutine m_ShowUnlockNewAnim; // 0xF8
	private bool m_HasShowAnim; // 0x100

	// Methods

	// RVA: 0x1BEA93C Offset: 0x1BEA93C VA: 0x1BEA93C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BEA9E0 Offset: 0x1BEA9E0 VA: 0x1BEA9E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BEAF20 Offset: 0x1BEAF20 VA: 0x1BEAF20 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1BEB010 Offset: 0x1BEB010 VA: 0x1BEB010 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1BEADB8 Offset: 0x1BEADB8 VA: 0x1BEADB8
	private void SetupDefaultState() { }

	// RVA: 0x1BEAE78 Offset: 0x1BEAE78 VA: 0x1BEAE78
	public void ShowNewUnlock() { }

	// RVA: 0x1BEB25C Offset: 0x1BEB25C VA: 0x1BEB25C Slot: 36
	protected override void OnVisibilityChanged() { }

	[IteratorStateMachine]
	// RVA: 0x1BEB308 Offset: 0x1BEB308 VA: 0x1BEB308
	private IEnumerator ShowAnimAfterBack() { }

	[IteratorStateMachine]
	// RVA: 0x1BEB1B4 Offset: 0x1BEB1B4 VA: 0x1BEB1B4
	private IEnumerator ShowUnlockNewAnim() { }

	// RVA: 0x1BEB408 Offset: 0x1BEB408 VA: 0x1BEB408
	private void SetUnlockOldNodeState(bool show) { }

	// RVA: 0x1BEAC7C Offset: 0x1BEAC7C VA: 0x1BEAC7C
	private void RefreshCdnBackground() { }

	// RVA: 0x1BEB498 Offset: 0x1BEB498 VA: 0x1BEB498
	private void RefreshRecordGroup(UIBooyahPassUnlockedSharePopupWndController.Style style) { }

	// RVA: 0x1BEB8A8 Offset: 0x1BEB8A8 VA: 0x1BEB8A8
	private void OnShareBtnClick() { }

	// RVA: 0x1BEBA98 Offset: 0x1BEBA98 VA: 0x1BEBA98
	private void OnPopToMainBtn() { }

	// RVA: 0x1BEBB30 Offset: 0x1BEBB30 VA: 0x1BEBB30
	private void OnClickContinueBtn() { }

	// RVA: 0x1BEAB80 Offset: 0x1BEAB80 VA: 0x1BEAB80
	private void AddEventDelegate() { }

	// RVA: 0x1BEBC00 Offset: 0x1BEBC00 VA: 0x1BEBC00
	public void SetStyle(UIBooyahPassUnlockedSharePopupWndController.Style style) { }

	// RVA: 0x1BEBC64 Offset: 0x1BEBC64 VA: 0x1BEBC64
	public void .ctor() { }

	// RVA: 0x1BEBC6C Offset: 0x1BEBC6C VA: 0x1BEBC6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BEBC74 Offset: 0x1BEBC74 VA: 0x1BEBC74
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1BEBC7C Offset: 0x1BEBC7C VA: 0x1BEBC7C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1BEBC84 Offset: 0x1BEBC84 VA: 0x1BEBC84
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Style // TypeDefIndex: 16038
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassUnlockedSharePopupWndController.Style None = 0;
	public const UIBooyahPassUnlockedSharePopupWndController.Style Premium = 1;
	public const UIBooyahPassUnlockedSharePopupWndController.Style PremiumPlus = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowAnimAfterBack>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16039
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassUnlockedSharePopupWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BEB3B0 Offset: 0x1BEB3B0 VA: 0x1BEB3B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BEBC8C Offset: 0x1BEBC8C VA: 0x1BEBC8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BEBC90 Offset: 0x1BEBC90 VA: 0x1BEBC90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BEC04C Offset: 0x1BEC04C VA: 0x1BEC04C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BEC054 Offset: 0x1BEC054 VA: 0x1BEC054 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BEC094 Offset: 0x1BEC094 VA: 0x1BEC094 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowUnlockNewAnim>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16040
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassUnlockedSharePopupWndController <>4__this; // 0x20
	private float <time>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BEB3DC Offset: 0x1BEB3DC VA: 0x1BEB3DC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BEC09C Offset: 0x1BEC09C VA: 0x1BEC09C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BEC0A0 Offset: 0x1BEC0A0 VA: 0x1BEC0A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BEC74C Offset: 0x1BEC74C VA: 0x1BEC74C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BEC754 Offset: 0x1BEC754 VA: 0x1BEC754 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BEC794 Offset: 0x1BEC794 VA: 0x1BEC794 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
