// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISecondConfirmSmallContoller : UIPopupWindowController // TypeDefIndex: 23456
{

	// Fields
	private UISecondConfirmSmallView m_View; // 0xF0
	private Action m_ConfirmAction; // 0xF8
	private Action m_ExtraConfirmAction; // 0x100
	private Action m_CancelAction; // 0x108
	private Action m_CloseAction; // 0x110
	private bool m_IgnoreESC; // 0x118
	private bool m_ConfirmNoClose; // 0x119

	// Methods

	// RVA: 0x3FCB3C8 Offset: 0x3FCB3C8 VA: 0x3FCB3C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FCB474 Offset: 0x3FCB474 VA: 0x3FCB474 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FCB89C Offset: 0x3FCB89C VA: 0x3FCB89C Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x3FCB95C Offset: 0x3FCB95C VA: 0x3FCB95C Slot: 78
	protected virtual void OnCancelClick() { }

	// RVA: 0x3FCB9D0 Offset: 0x3FCB9D0 VA: 0x3FCB9D0 Slot: 79
	protected virtual void OnConfirmClick() { }

	// RVA: 0x3FCBA9C Offset: 0x3FCBA9C VA: 0x3FCBA9C
	private void OnExtraBtnClick() { }

	// RVA: 0x3FCBB18 Offset: 0x3FCBB18 VA: 0x3FCBB18
	public void SetExtraSelected(bool selected) { }

	// RVA: 0x3FCB7A0 Offset: 0x3FCB7A0 VA: 0x3FCB7A0
	public void SetExtraContainerVisible(bool visible, string extraLabel = "") { }

	[IDTag(0)]
	// RVA: 0x3FCBBA8 Offset: 0x3FCBBA8 VA: 0x3FCBBA8
	public void SetData(string text = "") { }

	[IDTag(1)]
	// RVA: 0x3FCBC1C Offset: 0x3FCBC1C VA: 0x3FCBC1C
	public void SetData(string text, List<ResourceID> iconResList) { }

	// RVA: 0x3FCBCE0 Offset: 0x3FCBCE0 VA: 0x3FCBCE0
	public void SetOneTextOverflow(UILabel.Overflow overflow) { }

	// RVA: 0x3FCBD5C Offset: 0x3FCBD5C VA: 0x3FCBD5C
	public void SetOneTextAlignment(NGUIText.Alignment alignment) { }

	// RVA: 0x3FCBDD0 Offset: 0x3FCBDD0 VA: 0x3FCBDD0
	public void SetTitle(string title) { }

	// RVA: 0x3FCBE3C Offset: 0x3FCBE3C VA: 0x3FCBE3C
	public void SetCloseBtnView(bool isShow) { }

	// RVA: 0x3FCBEA8 Offset: 0x3FCBEA8 VA: 0x3FCBEA8
	public void ShowCancelButton() { }

	// RVA: 0x3FCBF20 Offset: 0x3FCBF20 VA: 0x3FCBF20
	public void SetConfirmView(bool isShow = true) { }

	// RVA: 0x3FCBFA0 Offset: 0x3FCBFA0 VA: 0x3FCBFA0
	public void SetConfirmBtnLabel(string key) { }

	// RVA: 0x3FCC064 Offset: 0x3FCC064 VA: 0x3FCC064
	public void SetCancelBtnLabel(string key) { }

	// RVA: 0x3FCC128 Offset: 0x3FCC128 VA: 0x3FCC128
	public void SetConfirmCallback(Action action) { }

	// RVA: 0x3FCC190 Offset: 0x3FCC190 VA: 0x3FCC190
	public void SetExtralConfirmCallback(Action action) { }

	// RVA: 0x3FCC1F8 Offset: 0x3FCC1F8 VA: 0x3FCC1F8
	public void SetCancelCallback(Action action) { }

	// RVA: 0x3FCC260 Offset: 0x3FCC260 VA: 0x3FCC260
	public void SetIgnoreESC(bool ignoreESC = false) { }

	// RVA: 0x3FCC2C8 Offset: 0x3FCC2C8 VA: 0x3FCC2C8
	public void SetConfirmNotClose(bool confirmNotClose = false) { }

	// RVA: 0x3FCC330 Offset: 0x3FCC330 VA: 0x3FCC330 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x3FCC438 Offset: 0x3FCC438 VA: 0x3FCC438 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x3FCC498 Offset: 0x3FCC498 VA: 0x3FCC498
	public void SetCloseAction(Action act) { }

	// RVA: 0x3FCC500 Offset: 0x3FCC500 VA: 0x3FCC500 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3FCC580 Offset: 0x3FCC580 VA: 0x3FCC580
	public void .ctor() { }

	// RVA: 0x3FCC588 Offset: 0x3FCC588 VA: 0x3FCC588
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3FCC590 Offset: 0x3FCC590 VA: 0x3FCC590
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FCC598 Offset: 0x3FCC598 VA: 0x3FCC598
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x3FCC5A0 Offset: 0x3FCC5A0 VA: 0x3FCC5A0
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x3FCC5A8 Offset: 0x3FCC5A8 VA: 0x3FCC5A8
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
