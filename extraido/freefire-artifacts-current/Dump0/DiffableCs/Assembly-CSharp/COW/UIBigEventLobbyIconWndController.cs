// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIBigEventLobbyIconWndController : UIPopupWindowController // TypeDefIndex: 15453
{

	// Fields
	private uint m_AnimKey; // 0xF0
	private uint m_DelayCloseKey; // 0xF4
	protected Animation wndAnimation; // 0xF8
	protected EffectMovement flyMovement; // 0x100
	protected bool m_EnableDelayClose; // 0x108
	private const float flyTime = 0.35;

	// Properties
	protected abstract int EventId { get; }

	// Methods

	// RVA: 0x19D405C Offset: 0x19D405C VA: 0x19D405C Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 78
	protected abstract int get_EventId();

	// RVA: 0x19D40B8 Offset: 0x19D40B8 VA: 0x19D40B8 Slot: 79
	public virtual bool IsManualPref() { }

	// RVA: 0x19D410C Offset: 0x19D410C VA: 0x19D410C Slot: 80
	public virtual void SetManualPrefKey(string key) { }

	// RVA: 0x19D4168 Offset: 0x19D4168 VA: 0x19D4168 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19D4268 Offset: 0x19D4268 VA: 0x19D4268 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x19D42C0 Offset: 0x19D42C0 VA: 0x19D42C0
	public void StartAnimation() { }

	// RVA: 0x19D45BC Offset: 0x19D45BC VA: 0x19D45BC
	public void ExecuteFlyEffect() { }

	// RVA: 0x19D4A44 Offset: 0x19D4A44 VA: 0x19D4A44 Slot: 81
	protected virtual void PlayFlySound() { }

	// RVA: 0x19D4458 Offset: 0x19D4458 VA: 0x19D4458
	protected float GetAnimationTime(Animation animation) { }

	// RVA: 0x19D4A98 Offset: 0x19D4A98 VA: 0x19D4A98
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19D4AA0 Offset: 0x19D4AA0 VA: 0x19D4AA0
	private void <StartAnimation>b__13_0() { }

	// RVA: 0x19D4AA8 Offset: 0x19D4AA8 VA: 0x19D4AA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19D4AB0 Offset: 0x19D4AB0 VA: 0x19D4AB0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19D4AB8 Offset: 0x19D4AB8 VA: 0x19D4AB8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 15452
{

	// Fields
	public UIBigEventLobbyIconWndController <>4__this; // 0x10
	public UIBigEventLobbyEntranceBaseController banner; // 0x18

	// Methods

	// RVA: 0x19D4A3C Offset: 0x19D4A3C VA: 0x19D4A3C
	public void .ctor() { }

	// RVA: 0x19D4AC0 Offset: 0x19D4AC0 VA: 0x19D4AC0
	internal void <ExecuteFlyEffect>b__0() { }
}
