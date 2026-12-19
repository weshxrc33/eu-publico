// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReportMainReasonToggleController : UIBaseController // TypeDefIndex: 21907
{

	// Fields
	private UIHudReportMainReasonToggleView m_View; // 0xB0
	private uint reason; // 0xB8
	private int m_SubReasonNum; // 0xBC

	// Methods

	// RVA: 0x384D2C8 Offset: 0x384D2C8 VA: 0x384D2C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x384D464 Offset: 0x384D464 VA: 0x384D464
	public static ResourceID GetResourceID() { }

	// RVA: 0x38463EC Offset: 0x38463EC VA: 0x38463EC
	public void SetViewData(string reasonLoc, uint reason, string descLoc) { }

	// RVA: 0x3845A2C Offset: 0x3845A2C VA: 0x3845A2C
	public uint GetSelectedReason() { }

	// RVA: 0x3845BD0 Offset: 0x3845BD0 VA: 0x3845BD0
	public void MainReasonToggleOnClick() { }

	// RVA: 0x38474D0 Offset: 0x38474D0 VA: 0x38474D0
	public void DisableToggle() { }

	// RVA: 0x3845A8C Offset: 0x3845A8C VA: 0x3845A8C
	public void InitSelectCallBack() { }

	// RVA: 0x38459C4 Offset: 0x38459C4 VA: 0x38459C4
	public UIToggleButton GetToggle() { }

	// RVA: 0x3846A7C Offset: 0x3846A7C VA: 0x3846A7C
	public UIGrid GetGrid() { }

	// RVA: 0x38479A4 Offset: 0x38479A4 VA: 0x38479A4
	public void SetSelectState(bool v) { }

	// RVA: 0x384ADD8 Offset: 0x384ADD8 VA: 0x384ADD8
	public void SetSubReasonNum(int num) { }

	// RVA: 0x384D510 Offset: 0x384D510 VA: 0x384D510
	public void SetSubReasonNumNew(int num) { }

	// RVA: 0x384D634 Offset: 0x384D634 VA: 0x384D634
	public void SetSubContainerWidgetIgnoreBoundsIncludeSelf(bool v = false) { }

	// RVA: 0x384AD50 Offset: 0x384AD50 VA: 0x384AD50
	public void SetClanReason() { }

	// RVA: 0x384D6A4 Offset: 0x384D6A4 VA: 0x384D6A4
	public void .ctor() { }

	// RVA: 0x384D72C Offset: 0x384D72C VA: 0x384D72C
	public void <>iFixBaseProxy_OnUIInit() { }
}
