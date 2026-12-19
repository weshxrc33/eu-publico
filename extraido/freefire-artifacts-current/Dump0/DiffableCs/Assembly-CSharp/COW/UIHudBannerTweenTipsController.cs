// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBannerTweenTipsController : UIBaseController // TypeDefIndex: 21130
{

	// Fields
	private UIHudBannerTweenTipsView m_View; // 0xB0
	private uint m_DelayCallID; // 0xB8
	private BannerTweenTipPriority m_Priority; // 0xBC
	private UITutorialIndicatorCharacterController m_CharacterCtrl; // 0xC0

	// Methods

	// RVA: 0x3402938 Offset: 0x3402938 VA: 0x3402938 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3402A58 Offset: 0x3402A58 VA: 0x3402A58
	public static ResourceID GetResourceID() { }

	// RVA: 0x3402B04 Offset: 0x3402B04 VA: 0x3402B04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3402C94 Offset: 0x3402C94 VA: 0x3402C94 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3402CF8 Offset: 0x3402CF8 VA: 0x3402CF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3402D64 Offset: 0x3402D64 VA: 0x3402D64
	public void SetData(string message, BannerTweenTipPriority priority, bool showCharacter, float duration, bool show, ResourceID iconRes, string broadcastKey) { }

	// RVA: 0x34030D8 Offset: 0x34030D8 VA: 0x34030D8
	private void RefreshData(string message, BannerTweenTipPriority priority, bool showCharacter, ResourceID iconRes) { }

	// RVA: 0x3403410 Offset: 0x3403410 VA: 0x3403410
	private void AutoHide() { }

	// RVA: 0x34029A4 Offset: 0x34029A4 VA: 0x34029A4
	private void CancelDelayCall() { }

	// RVA: 0x34035A4 Offset: 0x34035A4 VA: 0x34035A4
	public void .ctor() { }

	// RVA: 0x340362C Offset: 0x340362C VA: 0x340362C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3403634 Offset: 0x3403634 VA: 0x3403634
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x340363C Offset: 0x340363C VA: 0x340363C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3403644 Offset: 0x3403644 VA: 0x3403644
	public void <>iFixBaseProxy_OnUIDestory() { }
}
