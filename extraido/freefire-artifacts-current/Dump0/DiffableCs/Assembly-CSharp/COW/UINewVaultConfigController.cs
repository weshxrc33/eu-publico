// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultConfigController : UIBaseController // TypeDefIndex: 22841
{

	// Fields
	private UINewVaultConfigView m_View; // 0xB0
	private Action m_OnClose; // 0xB8
	private UIModelCollection m_modelCollection; // 0xC0
	private bool m_IsBagShowInOtherGameMode; // 0xC8
	private bool m_IsBagShowLobby; // 0xC9
	private bool m_IsBagShowInCSGame; // 0xCA
	private int m_ItemId; // 0xCC
	private UIModelNewVault m_ModelNewVault; // 0xD0
	private const int stdWidth = 386;

	// Methods

	// RVA: 0x3CEF434 Offset: 0x3CEF434 VA: 0x3CEF434
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CEF4E0 Offset: 0x3CEF4E0 VA: 0x3CEF4E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CEF8EC Offset: 0x3CEF8EC VA: 0x3CEF8EC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3CEFA5C Offset: 0x3CEFA5C VA: 0x3CEFA5C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3CEFD18 Offset: 0x3CEFD18 VA: 0x3CEFD18
	public void SetViewData(Action onClose) { }

	// RVA: 0x3CEFD88 Offset: 0x3CEFD88 VA: 0x3CEFD88
	public void CloseWithItemid(int item) { }

	// RVA: 0x3CEFDF8 Offset: 0x3CEFDF8 VA: 0x3CEFDF8
	private void OnClickMaskClick() { }

	// RVA: 0x3CEFE5C Offset: 0x3CEFE5C VA: 0x3CEFE5C
	private void OnShowInLobbyBtnClick() { }

	// RVA: 0x3CEFFEC Offset: 0x3CEFFEC VA: 0x3CEFFEC
	private void OnShowInOtherGameModeClick() { }

	// RVA: 0x3CF0174 Offset: 0x3CF0174 VA: 0x3CF0174
	private void OnShowInCSGameModeClick() { }

	// RVA: 0x3CF02FC Offset: 0x3CF02FC VA: 0x3CF02FC
	public void .ctor() { }

	// RVA: 0x3CF0390 Offset: 0x3CF0390 VA: 0x3CF0390
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CF0398 Offset: 0x3CF0398 VA: 0x3CF0398
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3CF03A0 Offset: 0x3CF03A0 VA: 0x3CF03A0
	public void <>iFixBaseProxy_OnUIClose() { }
}
