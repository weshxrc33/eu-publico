// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomShowWinRateToggleController : UIBaseController // TypeDefIndex: 23370
{

	// Fields
	public Action OnUserEdited; // 0xB0
	private const string ShowWinRateTipsKey = "T_54_D_SHOWWINRATE_SWITCHINFO";
	private UIRoomShowWinRateToggleView m_View; // 0xB8
	private UIModelCustomRoom m_CustomRoomModel; // 0xC0
	private bool m_IgnoreToggleChange; // 0xC8
	private bool m_SaveShowWinSelectedPlayerPref; // 0xC9
	private uint m_CurrentGameMode; // 0xCC

	// Methods

	// RVA: 0x3F44448 Offset: 0x3F44448 VA: 0x3F44448
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F444FC Offset: 0x3F444FC VA: 0x3F444FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F44C20 Offset: 0x3F44C20 VA: 0x3F44C20 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F44CB4 Offset: 0x3F44CB4 VA: 0x3F44CB4
	public void Init() { }

	// RVA: 0x3F44D14 Offset: 0x3F44D14 VA: 0x3F44D14
	public void SetToggleState(bool isOn) { }

	// RVA: 0x3F44E6C Offset: 0x3F44E6C VA: 0x3F44E6C
	public void RefreshByGameMode(uint gameMode, bool forceRefresh = false) { }

	// RVA: 0x3F4523C Offset: 0x3F4523C VA: 0x3F4523C
	public bool IsOn() { }

	// RVA: 0x3F44F84 Offset: 0x3F44F84 VA: 0x3F44F84
	private void RefreshStats(RoomWinRateModeData data) { }

	// RVA: 0x3F449F8 Offset: 0x3F449F8 VA: 0x3F449F8
	private void RefreshEmptyStats() { }

	// RVA: 0x3F448F8 Offset: 0x3F448F8 VA: 0x3F448F8
	private void RefreshNewTag() { }

	// RVA: 0x3F447FC Offset: 0x3F447FC VA: 0x3F447FC
	private void RefreshCheckView(bool isOn) { }

	// RVA: 0x3F45328 Offset: 0x3F45328 VA: 0x3F45328
	private void OnCheckBtnChanged() { }

	// RVA: 0x3F45408 Offset: 0x3F45408 VA: 0x3F45408
	private void OnHelpBtnClick() { }

	// RVA: 0x3F45540 Offset: 0x3F45540 VA: 0x3F45540
	public void .ctor() { }

	// RVA: 0x3F455D8 Offset: 0x3F455D8 VA: 0x3F455D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F455E0 Offset: 0x3F455E0 VA: 0x3F455E0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
