// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPBindController : UIPopupWindowController // TypeDefIndex: 18141
{

	// Fields
	private UIOTPBindView m_View; // 0xF0
	private UIModelOTP m_ModelOTP; // 0xF8
	private Stack<UIBaseController> m_StackShowedCtrls; // 0x100

	// Methods

	// RVA: 0x2653090 Offset: 0x2653090 VA: 0x2653090
	public static ResourceID GetResourceID() { }

	// RVA: 0x265313C Offset: 0x265313C VA: 0x265313C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x265354C Offset: 0x265354C VA: 0x265354C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26535C0 Offset: 0x26535C0 VA: 0x26535C0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x265361C Offset: 0x265361C VA: 0x265361C
	private void OnCloseBtnClick() { }

	// RVA: 0x26536AC Offset: 0x26536AC VA: 0x26536AC
	private void OnGoNextState(UiOtpGoNextStateContext ctx) { }

	// RVA: 0x2653918 Offset: 0x2653918 VA: 0x2653918
	private void OnBackLastState() { }

	// RVA: 0x2653B08 Offset: 0x2653B08 VA: 0x2653B08
	private void OnBackJumpState(UiOtpBackJumpStateContext ctx) { }

	// RVA: 0x2653CFC Offset: 0x2653CFC VA: 0x2653CFC
	private void OnSavePassword() { }

	// RVA: 0x265386C Offset: 0x265386C VA: 0x265386C
	private void RefreshUIDataWhenPushStack() { }

	// RVA: 0x2653A5C Offset: 0x2653A5C VA: 0x2653A5C
	private void RefreshUIDataWhenPopStack() { }

	// RVA: 0x2653E14 Offset: 0x2653E14 VA: 0x2653E14
	private void RefreshProgress() { }

	// RVA: 0x2653FEC Offset: 0x2653FEC VA: 0x2653FEC
	private void RefreshTitle() { }

	// RVA: 0x2654214 Offset: 0x2654214 VA: 0x2654214
	private void RefreshLeftImage() { }

	// RVA: 0x2654328 Offset: 0x2654328 VA: 0x2654328
	public void .ctor() { }

	// RVA: 0x26543B4 Offset: 0x26543B4 VA: 0x26543B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26543BC Offset: 0x26543BC VA: 0x26543BC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x26543C4 Offset: 0x26543C4 VA: 0x26543C4
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
