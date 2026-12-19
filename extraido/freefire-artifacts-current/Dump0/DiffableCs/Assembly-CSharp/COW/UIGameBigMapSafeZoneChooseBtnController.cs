// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameBigMapSafeZoneChooseBtnController : UIBaseController // TypeDefIndex: 20940
{

	// Fields
	private UIGameBigMapSafeZoneChooseBtnView m_View; // 0xB0
	private Vector3 m_Position; // 0xB8
	private uint m_ObjectID; // 0xC4
	private Action m_onConfirmClick; // 0xC8
	private Action m_onCancelClick; // 0xD0

	// Methods

	// RVA: 0x32FC900 Offset: 0x32FC900 VA: 0x32FC900
	public static ResourceID GetResourceID() { }

	// RVA: 0x32FC9AC Offset: 0x32FC9AC VA: 0x32FC9AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32FCC40 Offset: 0x32FCC40 VA: 0x32FCC40
	public void SetData(uint objectID, Action onConfirmClick, Action onCancelClick) { }

	// RVA: 0x32FCCD8 Offset: 0x32FCCD8 VA: 0x32FCCD8
	public void SetPos(Vector3 mapPos) { }

	// RVA: 0x32FCD6C Offset: 0x32FCD6C VA: 0x32FCD6C
	public void OnBtnCancelClick() { }

	// RVA: 0x32FCDE8 Offset: 0x32FCDE8 VA: 0x32FCDE8
	private void OnTelescopeBtnClick() { }

	// RVA: 0x32FCE8C Offset: 0x32FCE8C VA: 0x32FCE8C
	private void OnTelescopeConfirmBtnClick() { }

	// RVA: 0x32FCFAC Offset: 0x32FCFAC VA: 0x32FCFAC
	public void ShowConfirmBtn(bool v) { }

	// RVA: 0x32FD07C Offset: 0x32FD07C VA: 0x32FD07C
	public void .ctor() { }

	// RVA: 0x32FD104 Offset: 0x32FD104 VA: 0x32FD104
	public void <>iFixBaseProxy_OnUIInit() { }
}
