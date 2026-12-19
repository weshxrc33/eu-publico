// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudHGTweenTipsController : UIBaseController // TypeDefIndex: 21458
{

	// Fields
	private UIHudHGTweenTipsView m_View; // 0xB0
	private uint m_DelayCallID; // 0xB8
	private const float AnimDuration = 2;
	private float m_TimePlayed; // 0xBC
	private bool m_PauseFinished; // 0xC0
	private uint m_PauseDelay; // 0xC4
	private float m_NeedPauseSecs; // 0xC8

	// Methods

	// RVA: 0x35A7090 Offset: 0x35A7090 VA: 0x35A7090
	public static ResourceID GetResourceID() { }

	// RVA: 0x35A713C Offset: 0x35A713C VA: 0x35A713C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35A72D8 Offset: 0x35A72D8 VA: 0x35A72D8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x35A733C Offset: 0x35A733C VA: 0x35A733C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35A749C Offset: 0x35A749C VA: 0x35A749C
	private void Update() { }

	// RVA: 0x35A76B0 Offset: 0x35A76B0 VA: 0x35A76B0
	private void PauseFinished() { }

	// RVA: 0x35A7730 Offset: 0x35A7730 VA: 0x35A7730
	public void SetMessage(string message, float duration) { }

	// RVA: 0x35A780C Offset: 0x35A780C VA: 0x35A780C
	private void SetData(string message, float duration) { }

	// RVA: 0x35A79DC Offset: 0x35A79DC VA: 0x35A79DC
	private void AutoHide() { }

	// RVA: 0x35A73A8 Offset: 0x35A73A8 VA: 0x35A73A8
	private void CancelDelayCall() { }

	// RVA: 0x35A7AB8 Offset: 0x35A7AB8 VA: 0x35A7AB8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x35A7B24 Offset: 0x35A7B24 VA: 0x35A7B24
	public void .ctor() { }

	// RVA: 0x35A7BAC Offset: 0x35A7BAC VA: 0x35A7BAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35A7BB4 Offset: 0x35A7BB4 VA: 0x35A7BB4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x35A7BBC Offset: 0x35A7BBC VA: 0x35A7BBC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35A7BC4 Offset: 0x35A7BC4 VA: 0x35A7BC4
	public void <>iFixBaseProxy_OnDestroy() { }
}
