// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterExploreFilterController : UIBaseController // TypeDefIndex: 18896
{

	// Fields
	private UIUGCCenterExploreFilterView m_View; // 0xB0
	private List<ExploreFilterTabData> m_TabDataList; // 0xB8
	private List<WorkshopMapPoolSortOptionDesc> m_GenreDataList; // 0xC0
	private List<UIUGCCenterExploreFilterTabItemController> m_CachedTabItems; // 0xC8
	private List<UIUGCCenterExploreFilterGenreItemController> m_CachedGenreItems; // 0xD0
	private int m_SelectedTabIndex; // 0xD8
	private uint m_SelectedGenreId; // 0xDC
	private UIClickMask m_GenreClickMask; // 0xE0
	private bool m_IsGenrePopOpen; // 0xE8
	private Action<ExploreFilterTabData> m_OnTabSelected; // 0xF0
	private Action<uint> m_OnGenreSelected; // 0xF8

	// Methods

	// RVA: 0x29377A8 Offset: 0x29377A8 VA: 0x29377A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x293785C Offset: 0x293785C VA: 0x293785C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2937A90 Offset: 0x2937A90 VA: 0x2937A90
	public void SetTabData(List<ExploreFilterTabData> tabDataList, List<WorkshopMapPoolSortOptionDesc> genreDataList, Action<ExploreFilterTabData> onTabSelected, Action<uint> onGenreSelected) { }

	// RVA: 0x2938234 Offset: 0x2938234 VA: 0x2938234
	public int GetSelectedTabIndex() { }

	// RVA: 0x2938294 Offset: 0x2938294 VA: 0x2938294
	public uint GetSelectedGenreId() { }

	// RVA: 0x2937B70 Offset: 0x2937B70 VA: 0x2937B70
	private void InitPoolView() { }

	// RVA: 0x2938640 Offset: 0x2938640 VA: 0x2938640
	public void OnTabItemSelected(int tabIndex) { }

	// RVA: 0x2938438 Offset: 0x2938438 VA: 0x2938438
	private void SelectTab(int tabIndex, bool notify) { }

	// RVA: 0x2938830 Offset: 0x2938830 VA: 0x2938830
	public void SelectTabByIndex(int tabIndex) { }

	// RVA: 0x29388A0 Offset: 0x29388A0 VA: 0x29388A0
	public UIWidget GetTabTutorialWidget(uint seriesId) { }

	// RVA: 0x2938A7C Offset: 0x2938A7C VA: 0x2938A7C
	public void ScrollToTabBySeriesId(uint seriesId) { }

	// RVA: 0x2937EAC Offset: 0x2937EAC VA: 0x2937EAC
	private void InitGenreView() { }

	// RVA: 0x2938F70 Offset: 0x2938F70 VA: 0x2938F70
	public void OnGenreItemSelected(uint genreId) { }

	// RVA: 0x2939018 Offset: 0x2939018 VA: 0x2939018
	public void SetGenreId(uint genreId) { }

	// RVA: 0x2938E78 Offset: 0x2938E78 VA: 0x2938E78
	private void RefreshGenreSelectedState() { }

	// RVA: 0x2939140 Offset: 0x2939140 VA: 0x2939140
	private void OnGenreBtnClick() { }

	// RVA: 0x29391B8 Offset: 0x29391B8 VA: 0x29391B8
	private void OpenGenrePop() { }

	// RVA: 0x29393BC Offset: 0x29393BC VA: 0x29393BC
	private void ScrollGenreToSelected() { }

	// RVA: 0x29386D0 Offset: 0x29386D0 VA: 0x29386D0
	private void CloseGenrePop() { }

	// RVA: 0x2939710 Offset: 0x2939710 VA: 0x2939710 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2939798 Offset: 0x2939798 VA: 0x2939798
	public void .ctor() { }

	// RVA: 0x29398B0 Offset: 0x29398B0 VA: 0x29398B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29398B8 Offset: 0x29398B8 VA: 0x29398B8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
