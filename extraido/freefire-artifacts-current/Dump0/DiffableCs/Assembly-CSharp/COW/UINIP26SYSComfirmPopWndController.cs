// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26SYSComfirmPopWndController : UIPopupWindowController // TypeDefIndex: 15122
{

	// Fields
	private UINIP26SYSComfirmPopWndView m_View; // 0xF0
	private Action m_OnConfirm; // 0xF8
	private Action m_OnCancel; // 0x100
	private string m_Title; // 0x108
	private string m_Info; // 0x110
	private string m_ConfirmText; // 0x118
	private bool m_HasContent; // 0x120
	private bool m_Finished; // 0x121

	// Methods

	// RVA: 0x1889ED8 Offset: 0x1889ED8 VA: 0x1889ED8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1889F84 Offset: 0x1889F84 VA: 0x1889F84 Slot: 66
	protected override ResourceID GetFrameResourceId() { }

	// RVA: 0x188A030 Offset: 0x188A030 VA: 0x188A030 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x188A444 Offset: 0x188A444 VA: 0x188A444 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x188A60C Offset: 0x188A60C VA: 0x188A60C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x188A6C0 Offset: 0x188A6C0 VA: 0x188A6C0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x188A7BC Offset: 0x188A7BC VA: 0x188A7BC
	public void SetConfirm(string title, string info, string confirmText, Action onConfirm, Action onCancel) { }

	// RVA: 0x188A324 Offset: 0x188A324 VA: 0x188A324
	private void RefreshContent() { }

	// RVA: 0x188A8CC Offset: 0x188A8CC VA: 0x188A8CC
	private void OnClickConfirm() { }

	// RVA: 0x188A760 Offset: 0x188A760 VA: 0x188A760
	private void OnClickCancel() { }

	// RVA: 0x188A928 Offset: 0x188A928 VA: 0x188A928
	private void Finish(bool confirm) { }

	// RVA: 0x188AA18 Offset: 0x188AA18 VA: 0x188AA18
	public void .ctor() { }

	// RVA: 0x188AA20 Offset: 0x188AA20 VA: 0x188AA20
	public ResourceID <>iFixBaseProxy_GetFrameResourceId() { }

	// RVA: 0x188AA28 Offset: 0x188AA28 VA: 0x188AA28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x188AA30 Offset: 0x188AA30 VA: 0x188AA30
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x188AA38 Offset: 0x188AA38 VA: 0x188AA38
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x188AA40 Offset: 0x188AA40 VA: 0x188AA40
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
