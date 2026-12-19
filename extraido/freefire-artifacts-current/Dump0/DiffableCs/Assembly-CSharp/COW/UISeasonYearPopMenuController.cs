// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearPopMenuController : UIBaseController // TypeDefIndex: 19009
{

	// Fields
	private UISeasonYearPopMenuView m_View; // 0xB0
	private UIModelSeasonYear m_ModelSeasonYear; // 0xB8
	private Action m_DataInject; // 0xC0
	private List<PopMenuData> m_DataList; // 0xC8
	private List<UISeasonYearPopMenuItemController> m_ItemCtrlList; // 0xD0
	private UIClickMask m_ClickMask; // 0xD8
	private bool m_IsShowing; // 0xE0
	private int m_CellHeight; // 0xE4
	private int m_ClipHeight; // 0xE8
	private int m_BGHeightPadding; // 0xEC
	private int m_MaxShowCount; // 0xF0
	private const int FallbackCellHeight = 38;

	// Methods

	// RVA: 0x29D1C34 Offset: 0x29D1C34 VA: 0x29D1C34
	public static ResourceID GetResourceID() { }

	// RVA: 0x29CE8C4 Offset: 0x29CE8C4 VA: 0x29CE8C4
	public void InitPopMenu(Action injectDataListAction, string text) { }

	// RVA: 0x29CEE40 Offset: 0x29CEE40 VA: 0x29CEE40
	public void SetPopViewData(List<PopMenuData> dataList) { }

	// RVA: 0x29CE9E0 Offset: 0x29CE9E0 VA: 0x29CE9E0
	public void UpdateSelectDataInfo(string text) { }

	// RVA: 0x29D0A04 Offset: 0x29D0A04 VA: 0x29D0A04
	public void SetEnable(bool enable) { }

	// RVA: 0x29D2124 Offset: 0x29D2124 VA: 0x29D2124
	public void Retract() { }

	// RVA: 0x29D0C94 Offset: 0x29D0C94 VA: 0x29D0C94
	public void RefreshGiftIcon() { }

	// RVA: 0x29D1D70 Offset: 0x29D1D70 VA: 0x29D1D70
	public void RefreshCSTag() { }

	// RVA: 0x29D280C Offset: 0x29D280C VA: 0x29D280C
	public void OnClickMenuItem(PopMenuData data) { }

	// RVA: 0x29D2890 Offset: 0x29D2890 VA: 0x29D2890 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29D2EC8 Offset: 0x29D2EC8 VA: 0x29D2EC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29D2BD0 Offset: 0x29D2BD0 VA: 0x29D2BD0
	private void CacheLayoutMetrics() { }

	// RVA: 0x29D2024 Offset: 0x29D2024 VA: 0x29D2024
	private void SetArrowState(bool isShowing) { }

	// RVA: 0x29D2350 Offset: 0x29D2350 VA: 0x29D2350
	private static uint GetSeasonYearId(PopMenuData data) { }

	// RVA: 0x29D2528 Offset: 0x29D2528 VA: 0x29D2528
	private static string GetCSTagSeenKey(uint seasonYearId) { }

	// RVA: 0x29D1CE8 Offset: 0x29D1CE8 VA: 0x29D1CE8
	private bool CallDataInject() { }

	// RVA: 0x29D2F58 Offset: 0x29D2F58 VA: 0x29D2F58
	private void OnOpenBtnClick() { }

	// RVA: 0x29D306C Offset: 0x29D306C VA: 0x29D306C
	private void ShowPopUpItem() { }

	// RVA: 0x29D3794 Offset: 0x29D3794 VA: 0x29D3794
	private void ScrollToSelectedItem() { }

	// RVA: 0x29D219C Offset: 0x29D219C VA: 0x29D219C
	private void ClosePopMenu() { }

	// RVA: 0x29D39F8 Offset: 0x29D39F8 VA: 0x29D39F8
	private void ShowGuide() { }

	// RVA: 0x29D3B98 Offset: 0x29D3B98 VA: 0x29D3B98
	public void .ctor() { }

	// RVA: 0x29D3C50 Offset: 0x29D3C50 VA: 0x29D3C50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29D3C58 Offset: 0x29D3C58 VA: 0x29D3C58
	public void <>iFixBaseProxy_OnUIDestory() { }
}
