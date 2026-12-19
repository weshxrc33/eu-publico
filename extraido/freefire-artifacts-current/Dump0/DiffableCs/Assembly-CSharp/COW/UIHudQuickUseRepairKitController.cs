// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudQuickUseRepairKitController : UIBaseController // TypeDefIndex: 21858
{

	// Fields
	private UIHudQuickUseRepairKitView m_View; // 0xB0
	private float m_StartTime; // 0xB8
	private float m_TotalTime; // 0xBC
	private int m_RepairKitCount; // 0xC0

	// Methods

	// RVA: 0x3822C5C Offset: 0x3822C5C VA: 0x3822C5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3822D08 Offset: 0x3822D08 VA: 0x3822D08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3823358 Offset: 0x3823358 VA: 0x3823358 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3823780 Offset: 0x3823780 VA: 0x3823780
	private void Update() { }

	// RVA: 0x38239CC Offset: 0x38239CC VA: 0x38239CC
	private void OnBtnQuickUse() { }

	// RVA: 0x3823CB8 Offset: 0x3823CB8 VA: 0x3823CB8
	private void OnInventoryRepairKitChanged(int value) { }

	// RVA: 0x3824010 Offset: 0x3824010 VA: 0x3824010 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x382438C Offset: 0x382438C VA: 0x382438C
	private bool CheckToShowUse(HMGPJFPFGNN pId) { }

	// RVA: 0x382461C Offset: 0x382461C VA: 0x382461C
	private void OnPlayerTryUseVehicleItem(UiHudVehicleTryuseitemContext ctx) { }

	// RVA: 0x38248D0 Offset: 0x38248D0 VA: 0x38248D0
	private void OnPlayerCancelUseVehicleItem(uint pId, uint dataId) { }

	// RVA: 0x3824A68 Offset: 0x3824A68 VA: 0x3824A68
	private void OnVehicleHPChanged(Vehicle ctx) { }

	// RVA: 0x3824C3C Offset: 0x3824C3C VA: 0x3824C3C
	private void OnGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x3824D4C Offset: 0x3824D4C VA: 0x3824D4C
	private void OnGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x3824244 Offset: 0x3824244 VA: 0x3824244
	private void UpdateIconStatus(Player p) { }

	// RVA: 0x3823D90 Offset: 0x3823D90 VA: 0x3823D90
	private void UpdateUrgencyEffect() { }

	// RVA: 0x3824E5C Offset: 0x3824E5C VA: 0x3824E5C
	public void .ctor() { }

	// RVA: 0x3824EE4 Offset: 0x3824EE4 VA: 0x3824EE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3824EEC Offset: 0x3824EEC VA: 0x3824EEC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3824EF4 Offset: 0x3824EF4 VA: 0x3824EF4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
