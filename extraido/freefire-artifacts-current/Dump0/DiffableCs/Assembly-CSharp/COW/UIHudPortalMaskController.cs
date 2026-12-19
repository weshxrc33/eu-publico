// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPortalMaskController : UIBaseController // TypeDefIndex: 19318
{

	// Fields
	private UIHudPortalMaskView m_View; // 0xB0
	private bool m_IsToBlack; // 0xB8
	private Action m_OnBackCallBack; // 0xC0

	// Methods

	// RVA: 0x2B50FD8 Offset: 0x2B50FD8 VA: 0x2B50FD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B51084 Offset: 0x2B51084 VA: 0x2B51084 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B512C4 Offset: 0x2B512C4 VA: 0x2B512C4
	public void StartMask(Action black_call_back, float dur = 1) { }

	// RVA: 0x2B51384 Offset: 0x2B51384 VA: 0x2B51384
	private void OnTweenEnd() { }

	// RVA: 0x2B51488 Offset: 0x2B51488 VA: 0x2B51488
	public void ShowMaskOnlyForward(float dur = 1) { }

	// RVA: 0x2B51520 Offset: 0x2B51520 VA: 0x2B51520
	public void EnableTween(bool enable) { }

	// RVA: 0x2B5159C Offset: 0x2B5159C VA: 0x2B5159C
	public void ResetTween() { }

	// RVA: 0x2B5160C Offset: 0x2B5160C VA: 0x2B5160C
	public void .ctor() { }

	// RVA: 0x2B51694 Offset: 0x2B51694 VA: 0x2B51694
	public void <>iFixBaseProxy_OnUIInit() { }
}
