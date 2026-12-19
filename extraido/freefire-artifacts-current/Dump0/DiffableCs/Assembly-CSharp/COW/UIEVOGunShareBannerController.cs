// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEVOGunShareBannerController : UIBaseController // TypeDefIndex: 16671
{

	// Fields
	private UIEVOGunShareBannerView m_View; // 0xB0
	private MessageInfo m_Data; // 0xB8
	private UIEvoGunKillCountController m_EvoGunKillCountCtrl; // 0xC0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC8
	private int m_WeaponSkinId; // 0xD0
	private string m_Name; // 0xD8
	private int m_Counter; // 0xE0
	private bool m_HasKillCountRight; // 0xE4

	// Methods

	// RVA: 0x1EA9560 Offset: 0x1EA9560 VA: 0x1EA9560
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EA960C Offset: 0x1EA960C VA: 0x1EA960C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EA9898 Offset: 0x1EA9898 VA: 0x1EA9898 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1EA98FC Offset: 0x1EA98FC VA: 0x1EA98FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1EA9960 Offset: 0x1EA9960 VA: 0x1EA9960
	private void OnBtnDetailsClick() { }

	// RVA: 0x1EA9CB0 Offset: 0x1EA9CB0 VA: 0x1EA9CB0
	public void SetUIData(MessageInfo info) { }

	// RVA: 0x1EA9EA8 Offset: 0x1EA9EA8 VA: 0x1EA9EA8
	public void UpdateUI() { }

	// RVA: 0x1EAA1D4 Offset: 0x1EAA1D4 VA: 0x1EAA1D4
	public void SetKillCountPanelDepth(int depth) { }

	// RVA: 0x1EAA2C8 Offset: 0x1EAA2C8 VA: 0x1EAA2C8
	public void .ctor() { }

	// RVA: 0x1EAA350 Offset: 0x1EAA350 VA: 0x1EAA350
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EAA358 Offset: 0x1EAA358 VA: 0x1EAA358
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1EAA360 Offset: 0x1EAA360 VA: 0x1EAA360
	public void <>iFixBaseProxy_OnUIDestory() { }
}
