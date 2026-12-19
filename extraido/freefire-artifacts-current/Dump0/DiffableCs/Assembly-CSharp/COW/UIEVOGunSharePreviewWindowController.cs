// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEVOGunSharePreviewWindowController : UIPreviewPopUpWindowController // TypeDefIndex: 16672
{

	// Fields
	private UIEVOGunSharePreviewWindowView m_View; // 0x118
	private ulong m_AccountId; // 0x120
	private int m_WeaponSkinId; // 0x128
	private string m_Name; // 0x130
	private int m_Counter; // 0x138
	private bool m_HasKillCountRight; // 0x13C
	private UIBaseProfileInfoController m_ProfileCtrl; // 0x140
	private UIEvoGunKillCountController m_EvoGunKillCountCtrl; // 0x148
	private GameObject m_VFX; // 0x150
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x158

	// Methods

	// RVA: 0x1EAA368 Offset: 0x1EAA368 VA: 0x1EAA368
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EAA414 Offset: 0x1EAA414 VA: 0x1EAA414 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EAA78C Offset: 0x1EAA78C VA: 0x1EAA78C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1EAA7F0 Offset: 0x1EAA7F0 VA: 0x1EAA7F0 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1EAA858 Offset: 0x1EAA858 VA: 0x1EAA858 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1EA9BF0 Offset: 0x1EA9BF0 VA: 0x1EA9BF0
	public void SetUIData(ulong id, int skinId, string name, int counter, bool hasKillCountRight) { }

	// RVA: 0x1EAA8B8 Offset: 0x1EAA8B8 VA: 0x1EAA8B8
	public void UpdateUI() { }

	// RVA: 0x1EAB084 Offset: 0x1EAB084 VA: 0x1EAB084
	private void OnCloseBtnClick() { }

	// RVA: 0x1EAA9C4 Offset: 0x1EAA9C4 VA: 0x1EAA9C4
	private void UpdateProfileInfo() { }

	// RVA: 0x1EAB0E8 Offset: 0x1EAB0E8 VA: 0x1EAB0E8
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x1EAAB1C Offset: 0x1EAAB1C VA: 0x1EAAB1C
	private void RefreshView() { }

	// RVA: 0x1EAB228 Offset: 0x1EAB228 VA: 0x1EAB228
	public void .ctor() { }

	// RVA: 0x1EAB230 Offset: 0x1EAB230 VA: 0x1EAB230
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EAB238 Offset: 0x1EAB238 VA: 0x1EAB238
	public void <>iFixBaseProxy_OnUIDestory() { }
}
