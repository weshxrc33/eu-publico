// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISecondConfirmBigController : UIPopupWindowController // TypeDefIndex: 23453
{

	// Fields
	private UISecondConfirmBigView m_View; // 0xF0
	private Action m_ConfirmAction; // 0xF8
	private Action m_CancelAction; // 0x100
	private Action m_OnDestroyAction; // 0x108

	// Methods

	// RVA: 0x3FC7FA0 Offset: 0x3FC7FA0 VA: 0x3FC7FA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FC804C Offset: 0x3FC804C VA: 0x3FC804C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FC8368 Offset: 0x3FC8368 VA: 0x3FC8368 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FC83F0 Offset: 0x3FC83F0 VA: 0x3FC83F0
	public void SetTitle(string title) { }

	// RVA: 0x3FC8464 Offset: 0x3FC8464 VA: 0x3FC8464
	public void SetConfirmBtnText(string text) { }

	// RVA: 0x3FC84E0 Offset: 0x3FC84E0 VA: 0x3FC84E0
	public void SetCancelBtnText(string text) { }

	// RVA: 0x3FC855C Offset: 0x3FC855C VA: 0x3FC855C
	public void ShowCancelButton() { }

	// RVA: 0x3FC85DC Offset: 0x3FC85DC VA: 0x3FC85DC
	public void SetConfirmCallback(Action action) { }

	// RVA: 0x3FC864C Offset: 0x3FC864C VA: 0x3FC864C
	public void SetCancelCallback(Action action) { }

	// RVA: 0x3FC86BC Offset: 0x3FC86BC VA: 0x3FC86BC
	public void SetOnDestroyCallback(Action action) { }

	// RVA: 0x3FC872C Offset: 0x3FC872C VA: 0x3FC872C
	public void SetCloseCallback(EventDelegate.Callback action) { }

	// RVA: 0x3FC881C Offset: 0x3FC881C VA: 0x3FC881C
	public void SetOneText(string text, UIWidget.Pivot pivot = 4) { }

	// RVA: 0x3FC88C8 Offset: 0x3FC88C8 VA: 0x3FC88C8
	public void SetPrice(EInventory.CurrencyType priceType, int count) { }

	// RVA: 0x3FC8B70 Offset: 0x3FC8B70 VA: 0x3FC8B70 Slot: 78
	protected virtual void OnCancelClick() { }

	// RVA: 0x3FC8BEC Offset: 0x3FC8BEC VA: 0x3FC8BEC Slot: 79
	protected virtual void OnConfirmClick() { }

	// RVA: 0x3FC8C68 Offset: 0x3FC8C68 VA: 0x3FC8C68
	public void .ctor() { }

	// RVA: 0x3FC8C70 Offset: 0x3FC8C70 VA: 0x3FC8C70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FC8C78 Offset: 0x3FC8C78 VA: 0x3FC8C78
	public void <>iFixBaseProxy_OnUIDestory() { }
}
