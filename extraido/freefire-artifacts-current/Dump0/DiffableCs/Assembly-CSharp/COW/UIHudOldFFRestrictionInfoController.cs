// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudOldFFRestrictionInfoController : UIBaseController // TypeDefIndex: 19290
{

	// Fields
	private const float FlyingDuration = 1;
	private const float FlyingTimeout = 1.5;
	private const float HighlightDuration = 0.5;
	private const float EffectDelay = 0.1;
	private UIHudOldFFRestrictionInfoView m_View; // 0xB0
	private uint m_FlyingStartDelayCallID; // 0xB8
	private uint m_FlyingTimeoutDelayCallID; // 0xBC
	private uint m_HighlightStartDelayCallID; // 0xC0
	private uint m_HighlightDelayCallID; // 0xC4
	private bool m_IsIntroPlaying; // 0xC8
	private bool m_IsFlying; // 0xC9
	private bool m_IsIntroCompleted; // 0xCA
	private bool m_IsGameOpening; // 0xCB
	private UIClickMask m_TipsMask; // 0xD0

	// Methods

	// RVA: 0x2B2BF18 Offset: 0x2B2BF18 VA: 0x2B2BF18
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B2BFCC Offset: 0x2B2BFCC VA: 0x2B2BFCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B2C2FC Offset: 0x2B2C2FC VA: 0x2B2C2FC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2B2C620 Offset: 0x2B2C620 VA: 0x2B2C620 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B2CA10 Offset: 0x2B2CA10 VA: 0x2B2CA10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2B2CB70 Offset: 0x2B2CB70 VA: 0x2B2CB70
	private void OnGameOpeningStart() { }

	// RVA: 0x2B2CBD8 Offset: 0x2B2CBD8 VA: 0x2B2CBD8
	private void OnGameOpeningEnd() { }

	// RVA: 0x2B2C368 Offset: 0x2B2C368 VA: 0x2B2C368
	private void PlayIntro() { }

	// RVA: 0x2B2CC68 Offset: 0x2B2CC68 VA: 0x2B2CC68
	private void PlayFlying() { }

	// RVA: 0x2B2D0B4 Offset: 0x2B2D0B4 VA: 0x2B2D0B4
	private Vector3 GetFlyingStartWorldPosition(Camera uiCamera, Vector3 targetPosition) { }

	// RVA: 0x2B2D1BC Offset: 0x2B2D1BC VA: 0x2B2D1BC
	private void OnFlyingFinished(TweenPositionArc tween) { }

	// RVA: 0x2B2D410 Offset: 0x2B2D410 VA: 0x2B2D410
	private void OnFlyingTimeout() { }

	// RVA: 0x2B2D228 Offset: 0x2B2D228 VA: 0x2B2D228
	private void FinishFlying(bool isTimeout) { }

	// RVA: 0x2B2D47C Offset: 0x2B2D47C VA: 0x2B2D47C
	private void PlayHighlight(bool isTimeout) { }

	// RVA: 0x2B2D6C8 Offset: 0x2B2D6C8 VA: 0x2B2D6C8
	private void FinishHighlight() { }

	// RVA: 0x2B2C6C8 Offset: 0x2B2C6C8 VA: 0x2B2C6C8
	private void StopIntro() { }

	// RVA: 0x2B2D7AC Offset: 0x2B2D7AC VA: 0x2B2D7AC
	private void OnEntryClick() { }

	// RVA: 0x2B2C830 Offset: 0x2B2C830 VA: 0x2B2C830
	private void SetTipsVisible(bool isVisible) { }

	// RVA: 0x2B2CAEC Offset: 0x2B2CAEC VA: 0x2B2CAEC
	private void DestroyTipsMask() { }

	// RVA: 0x2B2D828 Offset: 0x2B2D828 VA: 0x2B2D828
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B2D8B0 Offset: 0x2B2D8B0 VA: 0x2B2D8B0
	private void <SetTipsVisible>b__31_0() { }

	// RVA: 0x2B2D8B8 Offset: 0x2B2D8B8 VA: 0x2B2D8B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B2D8C0 Offset: 0x2B2D8C0 VA: 0x2B2D8C0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2B2D8C8 Offset: 0x2B2D8C8 VA: 0x2B2D8C8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2B2D8D0 Offset: 0x2B2D8D0 VA: 0x2B2D8D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 19289
{

	// Fields
	public UIHudOldFFRestrictionInfoController <>4__this; // 0x10
	public bool isTimeout; // 0x18

	// Methods

	// RVA: 0x2B2D474 Offset: 0x2B2D474 VA: 0x2B2D474
	public void .ctor() { }

	// RVA: 0x2B2D8D8 Offset: 0x2B2D8D8 VA: 0x2B2D8D8
	internal void <FinishFlying>b__0() { }
}
