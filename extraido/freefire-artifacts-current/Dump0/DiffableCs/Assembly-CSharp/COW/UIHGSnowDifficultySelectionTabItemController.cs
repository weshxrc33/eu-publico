// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowDifficultySelectionTabItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17055
{

	// Fields
	private PVEChapterInfoDesc m_ChapterDesc; // 0xC8
	private UIHGSnowDifficultySelectionTabItemView m_View; // 0xD0
	private UINewDownloadInfoController m_Downloader; // 0xD8
	private UIModelHuntingGround m_Model; // 0xE0
	private MapModeData m_MapModeData; // 0xE8
	private UIModelMapOpeningInfo m_ModelMap; // 0xF0
	private UIModelOptionalDownload m_ModelDownload; // 0xF8

	// Methods

	// RVA: 0x206D88C Offset: 0x206D88C VA: 0x206D88C
	public static ResourceID GetResourceID() { }

	// RVA: 0x206D938 Offset: 0x206D938 VA: 0x206D938 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x206DCC0 Offset: 0x206DCC0 VA: 0x206DCC0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x206E248 Offset: 0x206E248 VA: 0x206E248
	private void OnSelectTab(uint chapterId, bool flag1) { }

	// RVA: 0x206DEBC Offset: 0x206DEBC VA: 0x206DEBC
	private void UpdateDownloadList() { }

	// RVA: 0x206E324 Offset: 0x206E324 VA: 0x206E324
	protected void TryDownloadMapRes() { }

	// RVA: 0x206E63C Offset: 0x206E63C VA: 0x206E63C
	private void OnBtnSelectClick() { }

	// RVA: 0x206E7C4 Offset: 0x206E7C4 VA: 0x206E7C4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x206E8A4 Offset: 0x206E8A4 VA: 0x206E8A4 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x206E930 Offset: 0x206E930 VA: 0x206E930
	public void .ctor() { }

	// RVA: 0x206E938 Offset: 0x206E938 VA: 0x206E938
	public void <>iFixBaseProxy_OnUIInit() { }
}
