// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoginQueueInfoPopupWndController : UIPopupWindowController // TypeDefIndex: 22651
{

	// Fields
	private UILoginQueueInfoPopupWndView m_View; // 0xF0
	private UIModelLogin m_ModelLogin; // 0xF8
	private uint m_Hours; // 0x100
	private uint m_Mins; // 0x104
	private uint m_Secs; // 0x108
	private uint m_RequestInterval; // 0x10C
	private CountDownConfig m_Config; // 0x110
	private ulong m_StartCountDownTime; // 0x118
	private ulong m_TotalWaitSec; // 0x120

	// Methods

	// RVA: 0x3BE9F14 Offset: 0x3BE9F14 VA: 0x3BE9F14
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BE9FC0 Offset: 0x3BE9FC0 VA: 0x3BE9FC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BEA240 Offset: 0x3BEA240 VA: 0x3BEA240
	public void UpdateQueueInfo(LoginQueueInfo info, bool IsNew = false) { }

	// RVA: 0x3BEA3F8 Offset: 0x3BEA3F8 VA: 0x3BEA3F8
	private void SetCountDown(uint sec) { }

	// RVA: 0x3BEA614 Offset: 0x3BEA614 VA: 0x3BEA614
	private void UpdateProgressBar() { }

	// RVA: 0x3BEA704 Offset: 0x3BEA704 VA: 0x3BEA704
	private void ReRequestQueueInfo() { }

	// RVA: 0x3BEA76C Offset: 0x3BEA76C VA: 0x3BEA76C
	private void OnCancleClick() { }

	// RVA: 0x3BEA870 Offset: 0x3BEA870 VA: 0x3BEA870 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3BEA8CC Offset: 0x3BEA8CC VA: 0x3BEA8CC Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x3BEA814 Offset: 0x3BEA814 VA: 0x3BEA814
	private void ClearData() { }

	// RVA: 0x3BEA930 Offset: 0x3BEA930 VA: 0x3BEA930
	public void .ctor() { }

	// RVA: 0x3BEA9A8 Offset: 0x3BEA9A8 VA: 0x3BEA9A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BEA9B0 Offset: 0x3BEA9B0 VA: 0x3BEA9B0
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x3BEA9B8 Offset: 0x3BEA9B8 VA: 0x3BEA9B8
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
