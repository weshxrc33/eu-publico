// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITrainMapSlotItemController : UIEasyListItemController // TypeDefIndex: 23632
{

	// Fields
	private const int DIFFICULTY_EASY = 1;
	private const int DIFFICULTY_NORMAL = 2;
	private const int DIFFICULTY_HARD = 3;
	private UITrainMapSlotItemView m_View; // 0xC8
	private UITrainingCenterController.TrainingCourseData m_Data; // 0xD0
	private UINewDownloadInfoController m_DownloadCtrl; // 0xD8
	private UIModelSceneEdit m_ModelSceneEdit; // 0xE0
	private UIModelActivity m_ModelActivity; // 0xE8
	private EDownloadShowState m_PreDownloadState; // 0xF0

	// Methods

	// RVA: 0x40651E0 Offset: 0x40651E0 VA: 0x40651E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x4065294 Offset: 0x4065294 VA: 0x4065294 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40655B0 Offset: 0x40655B0 VA: 0x40655B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4065630 Offset: 0x4065630 VA: 0x4065630 Slot: 56
	public override void SetViewData(object data, int dataIndex) { }

	// RVA: 0x40658A4 Offset: 0x40658A4 VA: 0x40658A4
	private void RefreshUI() { }

	// RVA: 0x40659B8 Offset: 0x40659B8 VA: 0x40659B8
	private void RefreshCover() { }

	// RVA: 0x4065E04 Offset: 0x4065E04 VA: 0x4065E04
	private string GetCoverUrl() { }

	// RVA: 0x4065AEC Offset: 0x4065AEC VA: 0x4065AEC
	private void SetDifficultyTag(int difficulty) { }

	// RVA: 0x4065F80 Offset: 0x4065F80 VA: 0x4065F80
	private Color GetDifficultyColor(int difficulty) { }

	// RVA: 0x4066038 Offset: 0x4066038 VA: 0x4066038
	private string GetDifficultyText(int difficulty) { }

	// RVA: 0x4065C20 Offset: 0x4065C20 VA: 0x4065C20
	private bool CheckCourseCompleted() { }

	// RVA: 0x4065CC0 Offset: 0x4065CC0 VA: 0x4065CC0
	private void SetCompletionState(bool completed) { }

	// RVA: 0x4066170 Offset: 0x4066170 VA: 0x4066170 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x40662D0 Offset: 0x40662D0 VA: 0x40662D0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x4066350 Offset: 0x4066350 VA: 0x4066350
	private void OnCardClick() { }

	// RVA: 0x4065D58 Offset: 0x4065D58 VA: 0x4065D58
	private void RefreshDownloadUI() { }

	// RVA: 0x40666E8 Offset: 0x40666E8 VA: 0x40666E8
	private void FetchAndCheckDownloadState() { }

	// RVA: 0x40667B8 Offset: 0x40667B8 VA: 0x40667B8
	private void CheckResInfoAndRefresh() { }

	// RVA: 0x40668D4 Offset: 0x40668D4 VA: 0x40668D4
	private void EnsureDownloadTask() { }

	// RVA: 0x4066A64 Offset: 0x4066A64 VA: 0x4066A64
	private void ShowDownloadState() { }

	// RVA: 0x40657A4 Offset: 0x40657A4 VA: 0x40657A4
	private void HideDownloadProgress() { }

	// RVA: 0x4066FA8 Offset: 0x4066FA8 VA: 0x4066FA8
	public bool IsDownloaded() { }

	// RVA: 0x40670F4 Offset: 0x40670F4 VA: 0x40670F4
	public void TriggerDownload() { }

	// RVA: 0x4067528 Offset: 0x4067528 VA: 0x4067528
	private void OnDownloadBtnClick() { }

	// RVA: 0x4067AD8 Offset: 0x4067AD8 VA: 0x4067AD8
	private void OnDownloadStateChanged() { }

	// RVA: 0x4066E68 Offset: 0x4066E68 VA: 0x4066E68
	private void NotifyParentIfSelected() { }

	// RVA: 0x4067400 Offset: 0x4067400 VA: 0x4067400
	private string BuildDownloadPopupLog(string logKey) { }

	// RVA: 0x4067C40 Offset: 0x4067C40 VA: 0x4067C40
	private void OnRefreshDownloadCDNBtn() { }

	// RVA: 0x4067CBC Offset: 0x4067CBC VA: 0x4067CBC
	public void .ctor() { }

	// RVA: 0x4067CC4 Offset: 0x4067CC4 VA: 0x4067CC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4067CCC Offset: 0x4067CCC VA: 0x4067CCC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4067CD4 Offset: 0x4067CD4 VA: 0x4067CD4
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x4067CDC Offset: 0x4067CDC VA: 0x4067CDC
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
