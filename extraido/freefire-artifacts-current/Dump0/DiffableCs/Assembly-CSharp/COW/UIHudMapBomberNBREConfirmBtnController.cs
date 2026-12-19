// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMapBomberNBREConfirmBtnController : UIBaseController // TypeDefIndex: 21637
{

	// Fields
	private UIHudMapBomberNBREConfirmBtnView m_View; // 0xB0
	private Action<bool> m_onConfirm; // 0xB8
	private Action m_onCancel; // 0xC0
	private Vector3 m_Position; // 0xC8
	private uint m_ItemId; // 0xD4
	private List<uint> m_ItemIds; // 0xD8

	// Methods

	// RVA: 0x36DC10C Offset: 0x36DC10C VA: 0x36DC10C
	public static ResourceID GetResourceID() { }

	// RVA: 0x36DC1B8 Offset: 0x36DC1B8 VA: 0x36DC1B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36DC4C8 Offset: 0x36DC4C8 VA: 0x36DC4C8
	public void SetData(List<uint> itemIds, Action<bool> onConfirm, Action onCancel) { }

	// RVA: 0x36DC3F8 Offset: 0x36DC3F8 VA: 0x36DC3F8
	public void ShowConfirmBtn(bool v) { }

	// RVA: 0x36DC56C Offset: 0x36DC56C VA: 0x36DC56C
	public void SetPos(Vector3 mapPos) { }

	// RVA: 0x36DC5F8 Offset: 0x36DC5F8 VA: 0x36DC5F8
	private void OnConfirmBtnClick() { }

	// RVA: 0x36DCA48 Offset: 0x36DCA48 VA: 0x36DCA48
	public void ConfirmCurrentPosition() { }

	// RVA: 0x36DCAA0 Offset: 0x36DCAA0 VA: 0x36DCAA0
	public void .ctor() { }

	// RVA: 0x36DCB58 Offset: 0x36DCB58 VA: 0x36DCB58
	public void <>iFixBaseProxy_OnUIInit() { }
}
