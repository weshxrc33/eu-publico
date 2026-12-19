// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTutorialChangeHudTypeController : UIPopupWindowController // TypeDefIndex: 22168
{

	// Fields
	private float m_Time; // 0xF0
	private int m_Second; // 0xF4
	private UIHudTutorialChangeHudTypeView m_View; // 0xF8
	private bool m_UseHudType4; // 0x100
	private Action m_HideAction; // 0x108

	// Methods

	// RVA: 0x398F9E0 Offset: 0x398F9E0 VA: 0x398F9E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x398FA94 Offset: 0x398FA94 VA: 0x398FA94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x398FFEC Offset: 0x398FFEC VA: 0x398FFEC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3990050 Offset: 0x3990050 VA: 0x3990050 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x39900B4 Offset: 0x39900B4 VA: 0x39900B4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x398FE6C Offset: 0x398FE6C VA: 0x398FE6C
	private void InitCDN() { }

	// RVA: 0x3990118 Offset: 0x3990118 VA: 0x3990118
	private void Update() { }

	// RVA: 0x39902E4 Offset: 0x39902E4 VA: 0x39902E4
	private void OnBtnType1Click() { }

	// RVA: 0x39903B4 Offset: 0x39903B4 VA: 0x39903B4
	private void OnBtnType2Click() { }

	// RVA: 0x3990488 Offset: 0x3990488 VA: 0x3990488
	private void OnConfirmBtnClick() { }

	// RVA: 0x399076C Offset: 0x399076C VA: 0x399076C
	public void SetHideAction(Action hideAction) { }

	// RVA: 0x3990664 Offset: 0x3990664 VA: 0x3990664
	private void SendChooseHudEventLog(bool isTrigger, bool isChooseHud4) { }

	// RVA: 0x39907DC Offset: 0x39907DC VA: 0x39907DC
	public void .ctor() { }

	// RVA: 0x39907F0 Offset: 0x39907F0 VA: 0x39907F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39907F8 Offset: 0x39907F8 VA: 0x39907F8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3990800 Offset: 0x3990800 VA: 0x3990800
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3990808 Offset: 0x3990808 VA: 0x3990808
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
