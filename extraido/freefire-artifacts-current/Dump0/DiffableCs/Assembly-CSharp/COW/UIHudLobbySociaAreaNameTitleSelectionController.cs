// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbySociaAreaNameTitleSelectionController : UIBaseController, IEasyList // TypeDefIndex: 21612
{

	// Fields
	private const int UseGridItemCountMax = 2;
	private const int SingleItemBgHeight = 144;
	private const int MultiItemBgHeight = 232;
	private UIHudLobbySociaAreaNameTitleSelectionView m_View; // 0xB0
	private UIModelLobbySocial m_ModelLobbySocial; // 0xB8
	private List<TitleSelectionItemData> m_DataList; // 0xC0
	private List<UIHudLobbySociaAreaNameTitleSelectionItemController> m_GridItemControllers; // 0xC8
	private ESocialHall.TitleType m_InitialChosenTitleType; // 0xD0
	private bool m_IgnoreInitialSelection; // 0xD4
	private bool m_UseGrid; // 0xD5
	private int m_GridLastClickIndex; // 0xD8
	private UIClickMask m_ClickMask; // 0xE0

	// Methods

	// RVA: 0x36B8B88 Offset: 0x36B8B88 VA: 0x36B8B88
	public static ResourceID GetResourceID() { }

	// RVA: 0x36B8C3C Offset: 0x36B8C3C VA: 0x36B8C3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36B8F40 Offset: 0x36B8F40 VA: 0x36B8F40 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x36B9010 Offset: 0x36B9010 VA: 0x36B9010
	private void ClearClickMask() { }

	// RVA: 0x36B9094 Offset: 0x36B9094 VA: 0x36B9094
	public void Refresh(List<TitleSelectionItemData> titleList, ESocialHall.TitleType currentTitleType) { }

	// RVA: 0x36B98F8 Offset: 0x36B98F8 VA: 0x36B98F8
	private void ApplyInitialSelection() { }

	// RVA: 0x36B9B98 Offset: 0x36B9B98 VA: 0x36B9B98
	public void OnItemSelected(ESocialHall.TitleType titleType) { }

	// RVA: 0x36B9DAC Offset: 0x36B9DAC VA: 0x36B9DAC
	public void OnSelectedItemClickedAgain() { }

	// RVA: 0x36B9E50 Offset: 0x36B9E50 VA: 0x36B9E50
	private void OnGridItemSelected(int index) { }

	// RVA: 0x36B97E8 Offset: 0x36B97E8 VA: 0x36B97E8
	private void ClearGridItems() { }

	// RVA: 0x36BA120 Offset: 0x36BA120 VA: 0x36BA120
	private void OnCloseBtnClick() { }

	// RVA: 0x36B9C2C Offset: 0x36B9C2C VA: 0x36B9C2C
	private void CommitChoice(ESocialHall.TitleType chosenTitleType) { }

	// RVA: 0x36BA500 Offset: 0x36BA500 VA: 0x36BA500 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x36BA034 Offset: 0x36BA034 VA: 0x36BA034 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x36BA660 Offset: 0x36BA660 VA: 0x36BA660
	public void .ctor() { }

	// RVA: 0x36BA778 Offset: 0x36BA778 VA: 0x36BA778
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36BA780 Offset: 0x36BA780 VA: 0x36BA780
	public void <>iFixBaseProxy_OnDestroy() { }
}
