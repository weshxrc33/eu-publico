// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLuckyDrawBoxBuyBtnController : UIBaseController // TypeDefIndex: 21626
{

	// Fields
	private const float BuyCooldownSeconds = 1;
	private UIHudLuckyDrawBoxBuyBtnView m_View; // 0xB0
	private uint m_CurLuckyDrawBoxID; // 0xB8
	private float m_NextBuyAllowedTime; // 0xBC

	// Methods

	// RVA: 0x36D1464 Offset: 0x36D1464 VA: 0x36D1464
	public static ResourceID GetResourceID() { }

	// RVA: 0x36D1518 Offset: 0x36D1518 VA: 0x36D1518 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36D1694 Offset: 0x36D1694 VA: 0x36D1694 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x36D19AC Offset: 0x36D19AC VA: 0x36D19AC
	public void SetViewData(uint luckyDrawBoxID) { }

	// RVA: 0x36D1E5C Offset: 0x36D1E5C VA: 0x36D1E5C
	public void OnBoxStateChanged(uint luckyDrawBoxID) { }

	// RVA: 0x36D1ED4 Offset: 0x36D1ED4 VA: 0x36D1ED4
	public void HideForBox(uint luckyDrawBoxID) { }

	// RVA: 0x36D1FC8 Offset: 0x36D1FC8 VA: 0x36D1FC8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x36D1A1C Offset: 0x36D1A1C VA: 0x36D1A1C
	private void SetCommonActionVisible(bool visible) { }

	// RVA: 0x36D1F4C Offset: 0x36D1F4C VA: 0x36D1F4C
	private void ClearCurrentBox() { }

	// RVA: 0x36D2040 Offset: 0x36D2040 VA: 0x36D2040
	private LevelNewLuckyDrawBox GetCurrentBox() { }

	// RVA: 0x36D213C Offset: 0x36D213C VA: 0x36D213C
	private void OnBuyButtonClick() { }

	// RVA: 0x36D1AEC Offset: 0x36D1AEC VA: 0x36D1AEC
	private void RefreshView() { }

	// RVA: 0x36D23E0 Offset: 0x36D23E0 VA: 0x36D23E0
	private void OnTokenChanged(int tokenCount) { }

	// RVA: 0x36D2448 Offset: 0x36D2448 VA: 0x36D2448
	private void OnLuckyDrawBoxRefresh(uint luckyDrawBoxID, uint reason) { }

	// RVA: 0x36D251C Offset: 0x36D251C VA: 0x36D251C
	private void OnLuckyDrawBoxLevelUp(uint luckyDrawBoxID) { }

	// RVA: 0x36D25BC Offset: 0x36D25BC VA: 0x36D25BC
	private void OnVehicleTriggerEnter(VehicleTriggerEnterContext context) { }

	// RVA: 0x36D2648 Offset: 0x36D2648 VA: 0x36D2648
	private void OnObserverSwitch(ObserverSwitchContext context) { }

	// RVA: 0x36D26B0 Offset: 0x36D26B0 VA: 0x36D26B0
	public void .ctor() { }

	// RVA: 0x36D2738 Offset: 0x36D2738 VA: 0x36D2738
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36D2740 Offset: 0x36D2740 VA: 0x36D2740
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x36D2748 Offset: 0x36D2748 VA: 0x36D2748
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
