// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderLeaderBoardEnterWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 17278
{

	// Fields
	private UIModelWeaponPower m_ModelWeaponPower; // 0xF0
	private UIModelAreaLeaderBoard m_ModelAreaLeader; // 0xF8
	private UILadderLeaderBoardEnterWndView m_View; // 0x100

	// Methods

	// RVA: 0x21962F4 Offset: 0x21962F4 VA: 0x21962F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x21963A0 Offset: 0x21963A0 VA: 0x21963A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x219691C Offset: 0x219691C VA: 0x219691C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2196980 Offset: 0x2196980 VA: 0x2196980 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x21965FC Offset: 0x21965FC VA: 0x21965FC
	private void AddDelegate() { }

	// RVA: 0x21969E4 Offset: 0x21969E4 VA: 0x21969E4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2196BD0 Offset: 0x2196BD0 VA: 0x2196BD0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2196C40 Offset: 0x2196C40 VA: 0x2196C40
	private void OnShareBtnClick() { }

	// RVA: 0x2196DB0 Offset: 0x2196DB0 VA: 0x2196DB0
	private void OnDetailGoposBtnClick() { }

	// RVA: 0x2196A54 Offset: 0x2196A54 VA: 0x2196A54
	private void SetShareUIVisiable(bool isScreenShot) { }

	// RVA: 0x2195DDC Offset: 0x2195DDC VA: 0x2195DDC
	public void ShowItemWithDifferentMode() { }

	// RVA: 0x2196F54 Offset: 0x2196F54 VA: 0x2196F54
	private void ProcessGMTitle(List<UILadderLeaderBoardEnterWndItemData> itemDataList, out int gmBRNum, out int gmCSNum) { }

	// RVA: 0x21973B0 Offset: 0x21973B0 VA: 0x21973B0
	private void ProcessNewRankTitle(List<UILadderLeaderBoardEnterWndItemData> itemDataList, int gmBRNum, int gmCSNum, out long startDateTimeStamp, out long endDateTimeStamp, out int rankingNums) { }

	// RVA: 0x2197794 Offset: 0x2197794 VA: 0x2197794
	private void ProcessNewPeakTitle(List<UILadderLeaderBoardEnterWndItemData> itemDataList, out long startDateTimeStamp, out long endDateTimeStamp, out int peakNums) { }

	// RVA: 0x2197BC4 Offset: 0x2197BC4 VA: 0x2197BC4
	private void ProcessNewWeaponTitle(List<UILadderLeaderBoardEnterWndItemData> itemDataList, out long startDateTimeStamp, out long endDateTimeStamp, out int wpNums) { }

	// RVA: 0x2197F90 Offset: 0x2197F90 VA: 0x2197F90
	private void ProcessSplitTitle(List<UILadderLeaderBoardEnterWndItemData> itemDataList, int rankNums, int wpNums, int peakNums) { }

	// RVA: 0x2196828 Offset: 0x2196828 VA: 0x2196828
	private void InitView() { }

	// RVA: 0x2198338 Offset: 0x2198338 VA: 0x2198338 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2198418 Offset: 0x2198418 VA: 0x2198418 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2198488 Offset: 0x2198488 VA: 0x2198488
	private int SortRuleGM(UILadderLeaderBoardEnterWndItemData itemA, UILadderLeaderBoardEnterWndItemData itemB) { }

	// RVA: 0x21985C8 Offset: 0x21985C8 VA: 0x21985C8
	public void .ctor() { }

	// RVA: 0x21985D0 Offset: 0x21985D0 VA: 0x21985D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21985D8 Offset: 0x21985D8 VA: 0x21985D8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x21985E0 Offset: 0x21985E0 VA: 0x21985E0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x21985E8 Offset: 0x21985E8 VA: 0x21985E8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21985F0 Offset: 0x21985F0 VA: 0x21985F0
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
