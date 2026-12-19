// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponTTKGameController : UIPopupWindowController // TypeDefIndex: 23888
{

	// Fields
	private UIWeaponTTKGameView m_View; // 0xF0
	private UIPopMenuSmallControler m_VestMenuCtr; // 0xF8
	private UIPopMenuSmallControler m_HelmetMenuCtr; // 0x100
	private UIPopMenuSmallControler m_MoveTypeMenuCtr; // 0x108
	private string m_VestLevel; // 0x110
	private string m_HelmetLevel; // 0x118
	private string m_MoveType; // 0x120
	private Dictionary<string, uint> VestDict; // 0x128
	private Dictionary<string, uint> HelmetDict; // 0x130
	private bool isChangeTargetSkills; // 0x138

	// Methods

	// RVA: 0x4188414 Offset: 0x4188414 VA: 0x4188414
	public static ResourceID GetResourceID() { }

	// RVA: 0x41884C0 Offset: 0x41884C0 VA: 0x41884C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4188F18 Offset: 0x4188F18 VA: 0x4188F18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4188F7C Offset: 0x4188F7C VA: 0x4188F7C
	private void Update() { }

	// RVA: 0x4188FD8 Offset: 0x4188FD8 VA: 0x4188FD8
	private void StopRecord() { }

	// RVA: 0x4189034 Offset: 0x4189034 VA: 0x4189034
	private void Record() { }

	// RVA: 0x4189090 Offset: 0x4189090 VA: 0x4189090
	private void Replay() { }

	// RVA: 0x41890EC Offset: 0x41890EC VA: 0x41890EC
	private void StartReplay() { }

	// RVA: 0x4189148 Offset: 0x4189148 VA: 0x4189148
	private void Return() { }

	// RVA: 0x41891AC Offset: 0x41891AC VA: 0x41891AC
	public void ShowSettings(bool show) { }

	// RVA: 0x4189228 Offset: 0x4189228 VA: 0x4189228
	private void ReloadWeapon() { }

	// RVA: 0x4189284 Offset: 0x4189284 VA: 0x4189284
	private void ReloadWeaponSkin() { }

	// RVA: 0x41892E0 Offset: 0x41892E0 VA: 0x41892E0
	private void ShowSkillBuild() { }

	// RVA: 0x418933C Offset: 0x418933C VA: 0x418933C
	private void ShowTargetSkillBuild() { }

	// RVA: 0x4189398 Offset: 0x4189398 VA: 0x4189398
	private void ShowAttackerSkillBuild() { }

	// RVA: 0x41893F4 Offset: 0x41893F4 VA: 0x41893F4
	private void OnSkillIdsChanged(OnTtktplayerSkillChangeContext ctx) { }

	// RVA: 0x4189614 Offset: 0x4189614 VA: 0x4189614
	private void Confirm() { }

	// RVA: 0x4189670 Offset: 0x4189670 VA: 0x4189670
	private void ResetPlayerAndTarget() { }

	// RVA: 0x41896CC Offset: 0x41896CC VA: 0x41896CC
	private void Save() { }

	// RVA: 0x4188A5C Offset: 0x4188A5C VA: 0x4188A5C
	private void InitPopMenu() { }

	// RVA: 0x4189728 Offset: 0x4189728 VA: 0x4189728
	private void OnVestPopupClick() { }

	// RVA: 0x4189BB0 Offset: 0x4189BB0 VA: 0x4189BB0
	private void OnVestSelected(object obj) { }

	// RVA: 0x4189C98 Offset: 0x4189C98 VA: 0x4189C98
	private void OnHelmetPopupClick() { }

	// RVA: 0x418A0E0 Offset: 0x418A0E0 VA: 0x418A0E0
	private void OnHelmetSelected(object obj) { }

	// RVA: 0x418A1C8 Offset: 0x418A1C8 VA: 0x418A1C8
	private void OnMoveTypePopupClick() { }

	// RVA: 0x418A754 Offset: 0x418A754 VA: 0x418A754
	private void OnMoveTypeSelected(object obj) { }

	// RVA: 0x418A83C Offset: 0x418A83C VA: 0x418A83C
	public void .ctor() { }

	// RVA: 0x418AA9C Offset: 0x418AA9C VA: 0x418AA9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x418AAA4 Offset: 0x418AAA4 VA: 0x418AAA4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
