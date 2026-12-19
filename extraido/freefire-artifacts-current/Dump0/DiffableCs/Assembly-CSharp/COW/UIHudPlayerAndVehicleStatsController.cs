// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPlayerAndVehicleStatsController : UIBaseController // TypeDefIndex: 21779
{

	// Fields
	private UIHudPlayerAndVehicleStatsView m_View; // 0xB0
	private HMGPJFPFGNN m_BindPlayer; // 0xB8
	private uint m_BindVehicleShieldId; // 0xD0
	private Player m_Player; // 0xD8
	private UIModelMatch m_ModelMatch; // 0xE0
	private uint m_UpdateCallID; // 0xE8
	private List<UIHudVehicleBufferController> m_BufferCtrls; // 0xF0
	public readonly float ColorPlayerStatsAlpha; // 0xF8
	public readonly Color ColorDisableEquipmentStat; // 0xFC
	public readonly Vector3 VehicleHPBarThumbOffset; // 0x10C
	private UIHudVehicleLevelStatsController m_LevelStatsCtrl; // 0x118

	// Methods

	// RVA: 0x37A37E4 Offset: 0x37A37E4 VA: 0x37A37E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x37A3890 Offset: 0x37A3890 VA: 0x37A3890 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37A3A78 Offset: 0x37A3A78 VA: 0x37A3A78 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x37A4418 Offset: 0x37A4418 VA: 0x37A4418
	private void OnLocalVehicleUseSkillItem(IEOBEDCFOGJ ctx) { }

	// RVA: 0x37A46F4 Offset: 0x37A46F4 VA: 0x37A46F4
	private void OnLocalVehicleGetBuff(IEOBEDCFOGJ ctx) { }

	// RVA: 0x37A49D0 Offset: 0x37A49D0 VA: 0x37A49D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37A51D8 Offset: 0x37A51D8 VA: 0x37A51D8
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x37A5790 Offset: 0x37A5790 VA: 0x37A5790
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x37A5FF0 Offset: 0x37A5FF0 VA: 0x37A5FF0
	private void OnPlayerPostInit() { }

	// RVA: 0x37A6678 Offset: 0x37A6678 VA: 0x37A6678
	private void OnHPChanged(GEvent data) { }

	// RVA: 0x37A6824 Offset: 0x37A6824 VA: 0x37A6824
	private void OnMaxHPChanged(LocalPlayerMaxhpChangedContext ctx) { }

	// RVA: 0x37A695C Offset: 0x37A695C VA: 0x37A695C
	private void OnVehicleShieldHPChanged(LevelShield shield) { }

	// RVA: 0x37A6A68 Offset: 0x37A6A68 VA: 0x37A6A68
	private void OnGetOnVehicle(uint playerId) { }

	// RVA: 0x37A61C0 Offset: 0x37A61C0 VA: 0x37A61C0
	private void RefreshHP(bool isDead) { }

	// RVA: 0x37A63EC Offset: 0x37A63EC VA: 0x37A63EC
	private void RefreshVehicleShieldHP(uint shieldHP, uint maxHP) { }

	// RVA: 0x37A6DEC Offset: 0x37A6DEC VA: 0x37A6DEC
	private string MakeHPStr(uint cur, uint max) { }

	// RVA: 0x37A6ECC Offset: 0x37A6ECC VA: 0x37A6ECC
	private void OnAddPlayer() { }

	// RVA: 0x37A702C Offset: 0x37A702C VA: 0x37A702C
	private void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x37A6BE0 Offset: 0x37A6BE0 VA: 0x37A6BE0
	private void BindAndRefreshVehicle() { }

	// RVA: 0x37A7410 Offset: 0x37A7410 VA: 0x37A7410
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x37A7570 Offset: 0x37A7570 VA: 0x37A7570
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x37A7708 Offset: 0x37A7708 VA: 0x37A7708
	private void RefreshSkillStatus() { }

	// RVA: 0x37A7C50 Offset: 0x37A7C50 VA: 0x37A7C50
	private void OnVehicleEquipmentChanged(LevelVehicle ctx) { }

	[IDTag(1)]
	// RVA: 0x37A7190 Offset: 0x37A7190 VA: 0x37A7190
	private void RefreshVehicleEquipmentStats() { }

	[IDTag(0)]
	// RVA: 0x37A7CEC Offset: 0x37A7CEC VA: 0x37A7CEC
	private void RefreshVehicleEquipmentStats(LevelVehicle veh) { }

	// RVA: 0x37A53F4 Offset: 0x37A53F4 VA: 0x37A53F4
	private void UpdateBufferView() { }

	// RVA: 0x37A7D50 Offset: 0x37A7D50 VA: 0x37A7D50
	private void OnRouteChange(int routeID) { }

	// RVA: 0x37A7DBC Offset: 0x37A7DBC VA: 0x37A7DBC
	private void OnLevelChange(uint objectID) { }

	// RVA: 0x37A59DC Offset: 0x37A59DC VA: 0x37A59DC
	private void SetLevelView(bool showAnim = false) { }

	// RVA: 0x37A7FA8 Offset: 0x37A7FA8 VA: 0x37A7FA8
	public void .ctor() { }

	// RVA: 0x37A80B8 Offset: 0x37A80B8 VA: 0x37A80B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37A80C0 Offset: 0x37A80C0 VA: 0x37A80C0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x37A80C8 Offset: 0x37A80C8 VA: 0x37A80C8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
