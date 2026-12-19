// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTreasuryUpgradeBtnController : UIBaseController // TypeDefIndex: 22161
{

	// Fields
	private UIHudTreasuryUpgradeBtnView m_View; // 0xB0
	private uint m_CurTreasuryID; // 0xB8

	// Methods

	// RVA: 0x396FFF0 Offset: 0x396FFF0 VA: 0x396FFF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x39700A4 Offset: 0x39700A4 VA: 0x39700A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3970220 Offset: 0x3970220 VA: 0x3970220 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x39706FC Offset: 0x39706FC VA: 0x39706FC
	private void OnRemoveLevelObject(uint objectType, uint objectID) { }

	// RVA: 0x3970800 Offset: 0x3970800 VA: 0x3970800
	public void SetViewData(uint treasuryID) { }

	// RVA: 0x397093C Offset: 0x397093C VA: 0x397093C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39709A8 Offset: 0x39709A8 VA: 0x39709A8
	private void OnUpgradeButtonClick() { }

	// RVA: 0x3970BD0 Offset: 0x3970BD0 VA: 0x3970BD0
	private void OnVehicleTriggerEnter(VehicleTriggerEnterContext ctx) { }

	// RVA: 0x3970C70 Offset: 0x3970C70 VA: 0x3970C70
	private void RefreshBountyPostPrice(int playerToken) { }

	// RVA: 0x397056C Offset: 0x397056C VA: 0x397056C
	private void RefreshView() { }

	// RVA: 0x3970F2C Offset: 0x3970F2C VA: 0x3970F2C
	private void RefreshVaultKeyIcon(bool hasVaultKey) { }

	// RVA: 0x3971060 Offset: 0x3971060 VA: 0x3971060
	private void RefreshMask() { }

	// RVA: 0x3971300 Offset: 0x3971300 VA: 0x3971300
	private void OnTreasuryUpgraded(uint treasuryID) { }

	// RVA: 0x397137C Offset: 0x397137C VA: 0x397137C
	private void OnTreasuryRobbedStateChanged(uint treasuryUID, bool isRobbed) { }

	// RVA: 0x3971414 Offset: 0x3971414 VA: 0x3971414
	private void OnVaultKeyStateChanged(uint id, bool flag1) { }

	// RVA: 0x39715D8 Offset: 0x39715D8 VA: 0x39715D8
	public void .ctor() { }

	// RVA: 0x3971660 Offset: 0x3971660 VA: 0x3971660
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3971668 Offset: 0x3971668 VA: 0x3971668
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3971670 Offset: 0x3971670 VA: 0x3971670
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
