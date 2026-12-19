// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReviveCardBubbleTipsController : UIBaseController // TypeDefIndex: 21927
{

	// Fields
	private const string TipsInAnimName = "UIFX_UIHudReviveCardBubbleTips_In";
	private const string TipsOutAnimName = "UIFX_UIHudReviveCardBubbleTips_Out";
	private const string FreeVfxInAnimName = "UIFX_UIHudReviveCardBubbleTips_free_kuang_In";
	private const string FreeVfxOutAnimName = "UIFX_UIHudReviveCardBubbleTips_free_kuang_Out";
	private Coroutine m_AnimCor; // 0xB0
	private UIHudReviveCardBubbleTipsView m_View; // 0xB8
	private VisualInstanceHolder m_FreeVfx; // 0xC0
	private Animation m_FreeVfxAnim; // 0xC8

	// Methods

	// RVA: 0x386707C Offset: 0x386707C VA: 0x386707C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3867130 Offset: 0x3867130 VA: 0x3867130 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38674A0 Offset: 0x38674A0 VA: 0x38674A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3867614 Offset: 0x3867614 VA: 0x3867614
	public void PlayNotice(KKFNJNOKNPO msg) { }

	[IteratorStateMachine]
	// RVA: 0x3867AD0 Offset: 0x3867AD0 VA: 0x3867AD0
	private IEnumerator PlayAnim() { }

	// RVA: 0x3867C50 Offset: 0x3867C50 VA: 0x3867C50
	private void PlayOutAnimation() { }

	// RVA: 0x3867DB8 Offset: 0x3867DB8 VA: 0x3867DB8
	private void OnReviveCardDiscountChanged() { }

	// RVA: 0x3867E14 Offset: 0x3867E14 VA: 0x3867E14
	private void OnHudEmojiShow() { }

	// RVA: 0x3867E74 Offset: 0x3867E74 VA: 0x3867E74
	private void HideNotice() { }

	// RVA: 0x38680C0 Offset: 0x38680C0 VA: 0x38680C0
	private void OnEnable() { }

	// RVA: 0x3868120 Offset: 0x3868120 VA: 0x3868120 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3867590 Offset: 0x3867590 VA: 0x3867590
	private void StopNoticeCoroutine() { }

	// RVA: 0x38681B8 Offset: 0x38681B8 VA: 0x38681B8
	private float GetAnimationLength(Animation animation, string clipName) { }

	// RVA: 0x3867B78 Offset: 0x3867B78 VA: 0x3867B78
	private int GetShowTokenValue(int tokenCount) { }

	// RVA: 0x38682FC Offset: 0x38682FC VA: 0x38682FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3868384 Offset: 0x3868384 VA: 0x3868384
	private void <OnUIInit>b__9_0(GameObject instance) { }

	// RVA: 0x38684CC Offset: 0x38684CC VA: 0x38684CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38684D4 Offset: 0x38684D4 VA: 0x38684D4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x38684DC Offset: 0x38684DC VA: 0x38684DC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21926
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReviveCardBubbleTipsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3867C24 Offset: 0x3867C24 VA: 0x3867C24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38684E4 Offset: 0x38684E4 VA: 0x38684E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38684E8 Offset: 0x38684E8 VA: 0x38684E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38687B4 Offset: 0x38687B4 VA: 0x38687B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38687BC Offset: 0x38687BC VA: 0x38687BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38687FC Offset: 0x38687FC VA: 0x38687FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
