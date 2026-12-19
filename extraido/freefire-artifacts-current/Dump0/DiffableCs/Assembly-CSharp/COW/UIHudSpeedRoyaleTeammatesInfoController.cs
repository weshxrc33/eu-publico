// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSpeedRoyaleTeammatesInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22067
{

	// Fields
	private UIHudSpeedRoyaleTeammatesInfoView m_View; // 0xB0
	private Dictionary<uint, UIHudSpeedRoyaleTeammateGroup> m_VehicleGroups; // 0xB8
	private Dictionary<ulong, UIHudSpeedRoyaleTeammateItem> m_TeammatesWithAccountID; // 0xC0
	private Dictionary<uint, uint> m_PlayerIDToVehicleID; // 0xC8
	private UIModelMatch m_MatchModel; // 0xD0

	// Methods

	// RVA: 0x38FB504 Offset: 0x38FB504 VA: 0x38FB504
	public static ResourceID GetResourceID() { }

	// RVA: 0x38FB5B0 Offset: 0x38FB5B0 VA: 0x38FB5B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38FB914 Offset: 0x38FB914 VA: 0x38FB914 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x38FC014 Offset: 0x38FC014 VA: 0x38FC014 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38FC728 Offset: 0x38FC728 VA: 0x38FC728
	private UIHudSpeedRoyaleTeammateItem AddTeammateItem(HMGPJFPFGNN playerID) { }

	// RVA: 0x38FCC44 Offset: 0x38FCC44 VA: 0x38FCC44 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x38FD194 Offset: 0x38FD194 VA: 0x38FD194 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x38FD220 Offset: 0x38FD220 VA: 0x38FD220
	private UIHudSpeedRoyaleTeammateItem GetTeammateItem(HMGPJFPFGNN pId) { }

	// RVA: 0x38FD428 Offset: 0x38FD428 VA: 0x38FD428
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x38FD5F8 Offset: 0x38FD5F8 VA: 0x38FD5F8
	private void OnVehicleHPChanged(Vehicle ctx) { }

	// RVA: 0x38FD6D4 Offset: 0x38FD6D4 VA: 0x38FD6D4
	private void OnVehicleDead(Vehicle ctx) { }

	// RVA: 0x38FD810 Offset: 0x38FD810 VA: 0x38FD810
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x38FD9E4 Offset: 0x38FD9E4 VA: 0x38FD9E4
	private void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x38FDB20 Offset: 0x38FDB20 VA: 0x38FDB20
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x38FDC44 Offset: 0x38FDC44 VA: 0x38FDC44
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x38FDD68 Offset: 0x38FDD68 VA: 0x38FDD68
	private void OnTeammateQuit(uint playerID) { }

	// RVA: 0x38FDEC0 Offset: 0x38FDEC0 VA: 0x38FDEC0
	private void OnTeamateVadStateChange(string accountID_str, bool vad_flag) { }

	// RVA: 0x38FDFB8 Offset: 0x38FDFB8 VA: 0x38FDFB8
	private void OnTeamateStateChange(uint id) { }

	// RVA: 0x38FE178 Offset: 0x38FE178 VA: 0x38FE178
	private void OnTeamInfoGet(UiSyncteaminfoContext ctx) { }

	// RVA: 0x38FCDDC Offset: 0x38FCDDC VA: 0x38FCDDC
	private bool CheckToShow(HMGPJFPFGNN pId) { }

	// RVA: 0x38FE47C Offset: 0x38FE47C VA: 0x38FE47C
	public void .ctor() { }

	// RVA: 0x38FE504 Offset: 0x38FE504 VA: 0x38FE504
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38FE50C Offset: 0x38FE50C VA: 0x38FE50C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38FE514 Offset: 0x38FE514 VA: 0x38FE514
	public void <>iFixBaseProxy_OnUIDestory() { }
}
