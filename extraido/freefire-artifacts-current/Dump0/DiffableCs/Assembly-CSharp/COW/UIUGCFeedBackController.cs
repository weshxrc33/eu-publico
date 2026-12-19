// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCFeedBackController : UIPopupWindowController // TypeDefIndex: 23689
{

	// Fields
	private UIUGCFeedBackView m_View; // 0xF0
	private UGCFeedBackConfigData m_SelectedFirstQuestionData; // 0xF8
	private UGCFeedBackConfigData m_SelectedSecondSingleQuestionData; // 0x100
	private List<UGCFeedBackConfigData> m_SelectedSecondMultipleQuestionData; // 0x108
	private List<UGCFeedBackConfigData> m_FirstQuestionList; // 0x110
	private List<UGCFeedBackConfigData> m_SecondQuestionList; // 0x118
	private List<UIUGCSingleSelectItemController> m_CachedFirstItemList; // 0x120
	private List<UIUGCSingleSelectItemController> m_CachedSecondSingleItemList; // 0x128
	private List<UIUGCMultipleSelectItemController> m_CachedSecondMultipleItemList; // 0x130
	private int m_SecondQuestionType; // 0x138
	private Action m_SubmitCallBack; // 0x140
	private EventLogger.UGCSurveySceneType m_FeedbackType; // 0x148

	// Methods

	// RVA: 0x40902F4 Offset: 0x40902F4 VA: 0x40902F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x40903A0 Offset: 0x40903A0 VA: 0x40903A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4090844 Offset: 0x4090844 VA: 0x4090844
	public void SetViewData(EventLogger.UGCSurveySceneType type) { }

	// RVA: 0x4090ABC Offset: 0x4090ABC VA: 0x4090ABC
	private void InitFirstQuestion() { }

	// RVA: 0x4090D10 Offset: 0x4090D10 VA: 0x4090D10
	private void RefreshSecondQuestion() { }

	// RVA: 0x4091450 Offset: 0x4091450 VA: 0x4091450
	private void RefreshBtn() { }

	// RVA: 0x4091604 Offset: 0x4091604 VA: 0x4091604
	private void OnFirstItemSelected(UGCFeedBackConfigData ctx) { }

	// RVA: 0x4091920 Offset: 0x4091920 VA: 0x4091920
	private void OnFirstItemDeleted(UGCFeedBackConfigData ctx) { }

	// RVA: 0x4091A18 Offset: 0x4091A18 VA: 0x4091A18
	private void OnSecondItemSelected(UGCFeedBackConfigData ctx) { }

	// RVA: 0x4091C30 Offset: 0x4091C30 VA: 0x4091C30
	private void OnSecondItemDeleted(UGCFeedBackConfigData ctx) { }

	// RVA: 0x4091E04 Offset: 0x4091E04 VA: 0x4091E04
	private void OnBtnSubmitClick() { }

	// RVA: 0x4092054 Offset: 0x4092054 VA: 0x4092054
	private void OnConfirmBtnClick() { }

	// RVA: 0x4092998 Offset: 0x4092998 VA: 0x4092998
	private void OnMaskClick() { }

	// RVA: 0x40929FC Offset: 0x40929FC VA: 0x40929FC
	private void OnInputFieldChanged() { }

	// RVA: 0x4092A8C Offset: 0x4092A8C VA: 0x4092A8C
	public void RegisterCallBack(Action cb) { }

	// RVA: 0x4092AFC Offset: 0x4092AFC VA: 0x4092AFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4092C9C Offset: 0x4092C9C VA: 0x4092C9C
	private bool <OnFirstItemSelected>b__18_1(UIUGCSingleSelectItemController e) { }

	[CompilerGenerated]
	// RVA: 0x4092CD8 Offset: 0x4092CD8 VA: 0x4092CD8
	private bool <OnFirstItemSelected>b__18_0(UGCFeedBackConfigData e) { }

	[CompilerGenerated]
	// RVA: 0x4092D08 Offset: 0x4092D08 VA: 0x4092D08
	private bool <OnSecondItemSelected>b__20_0(UIUGCSingleSelectItemController e) { }

	// RVA: 0x4092D44 Offset: 0x4092D44 VA: 0x4092D44
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 23688
{

	// Fields
	public UGCFeedBackConfigData config; // 0x10

	// Methods

	// RVA: 0x4091DFC Offset: 0x4091DFC VA: 0x4091DFC
	public void .ctor() { }

	// RVA: 0x4092D4C Offset: 0x4092D4C VA: 0x4092D4C
	internal bool <OnSecondItemDeleted>b__0(UGCFeedBackConfigData e) { }
}
