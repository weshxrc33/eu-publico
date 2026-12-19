// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopQuestionWndController : UIPopupWindowController // TypeDefIndex: 23932
{

	// Fields
	private const string OPTION_TYPE_FEEDBACK = "feedback_type";
	private const string OPTION_TYPE_MODULE = "module";
	private const int DROPDOWN_CELL_WIDTH = 260;
	private const string LOC_KEY_MODULE_LABEL = "T_54_GT_UGC_FEEDBACK_MODULE_LABEL";
	private UIWorkshopQuestionWndView m_View; // 0xF0
	private UIPopMenuSmallControler m_ReportTypeMenu; // 0xF8
	private UIPopMenuSmallControler m_ModuleTypeMenu; // 0x100
	private readonly List<UGCFeedbackOptionConfig> m_FeedbackOptions; // 0x108
	private readonly List<UIWorkshopQuestionWndUploadItemController> m_UploadItems; // 0x110
	private uint m_SelectedReportTypeID; // 0x118
	private uint m_SelectedModuleTypeID; // 0x11C
	private EventLogger.UGCSurveySceneType m_SurveySceneType; // 0x120
	private string m_ReportLog; // 0x128
	private bool m_IsSubmitting; // 0x130
	private float m_CooldownEndTime; // 0x134
	private Coroutine m_ReportDescScrollRoutine; // 0x138

	// Methods

	// RVA: 0x41E198C Offset: 0x41E198C VA: 0x41E198C
	public static ResourceID GetResourceID() { }

	// RVA: 0x41E1A40 Offset: 0x41E1A40 VA: 0x41E1A40 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x41E1AC8 Offset: 0x41E1AC8 VA: 0x41E1AC8
	public void SetReportLog(string log) { }

	// RVA: 0x41E1B80 Offset: 0x41E1B80 VA: 0x41E1B80
	public void SetSurveySceneType(EventLogger.UGCSurveySceneType sceneType) { }

	// RVA: 0x41E1BE8 Offset: 0x41E1BE8 VA: 0x41E1BE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41E34E0 Offset: 0x41E34E0 VA: 0x41E34E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41E3A70 Offset: 0x41E3A70 VA: 0x41E3A70
	private void OnClickConfirm() { }

	// RVA: 0x41E286C Offset: 0x41E286C VA: 0x41E286C
	private IEnumerable<UGCFeedbackOptionConfig> GetSortedOptionsByType(string optionType) { }

	// RVA: 0x41E4168 Offset: 0x41E4168 VA: 0x41E4168
	private bool CurrentFeedbackShowsModule() { }

	// RVA: 0x41E2E30 Offset: 0x41E2E30 VA: 0x41E2E30
	private void RefreshModuleSectionForCurrentFeedback() { }

	// RVA: 0x41E48DC Offset: 0x41E48DC VA: 0x41E48DC
	private void GenerateReportTypeData() { }

	// RVA: 0x41E4E88 Offset: 0x41E4E88 VA: 0x41E4E88
	private void OnReportTypeSelected(object obj) { }

	// RVA: 0x41E4284 Offset: 0x41E4284 VA: 0x41E4284
	private void GenerateModuleTypeData() { }

	// RVA: 0x41E4F64 Offset: 0x41E4F64 VA: 0x41E4F64
	private void OnModuleTypeSelected(object obj) { }

	// RVA: 0x41E2A70 Offset: 0x41E2A70 VA: 0x41E2A70
	private void AppendUploadSlot() { }

	// RVA: 0x41E51B4 Offset: 0x41E51B4 VA: 0x41E51B4
	private void OnUploadItemRequestDelete(UIWorkshopQuestionWndUploadItemController item) { }

	// RVA: 0x41E5674 Offset: 0x41E5674 VA: 0x41E5674
	private void OnUploadItemStateChanged(UIWorkshopQuestionWndUploadItemController item) { }

	// RVA: 0x41E590C Offset: 0x41E590C VA: 0x41E590C
	private void OnInputChanged() { }

	[IteratorStateMachine]
	// RVA: 0x41E5A20 Offset: 0x41E5A20 VA: 0x41E5A20
	private IEnumerator ScrollReportDescToBottomNextFrame() { }

	// RVA: 0x41E31D4 Offset: 0x41E31D4 VA: 0x41E31D4
	private void RefreshConfirmButtonState() { }

	// RVA: 0x41E5AFC Offset: 0x41E5AFC VA: 0x41E5AFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41E5C18 Offset: 0x41E5C18 VA: 0x41E5C18
	private bool <CurrentFeedbackShowsModule>b__24_0(UGCFeedbackOptionConfig c) { }

	[CompilerGenerated]
	// RVA: 0x41E5C94 Offset: 0x41E5C94 VA: 0x41E5C94
	private bool <RefreshModuleSectionForCurrentFeedback>b__25_0(UGCFeedbackOptionConfig c) { }

	// RVA: 0x41E5CB8 Offset: 0x41E5CB8 VA: 0x41E5CB8
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x41E5D04 Offset: 0x41E5D04 VA: 0x41E5D04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41E5D0C Offset: 0x41E5D0C VA: 0x41E5D0C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23927
{

	// Fields
	public static readonly UIWorkshopQuestionWndController.<>c <>9; // 0x0
	public static Func<string, bool> <>9__22_2; // 0x8
	public static Func<UGCFeedbackOptionConfig, uint> <>9__23_1; // 0x10

	// Methods

	// RVA: 0x41E5D14 Offset: 0x41E5D14 VA: 0x41E5D14
	private static void .cctor() { }

	// RVA: 0x41E5D78 Offset: 0x41E5D78 VA: 0x41E5D78
	public void .ctor() { }

	// RVA: 0x41E5D80 Offset: 0x41E5D80 VA: 0x41E5D80
	internal bool <OnClickConfirm>b__22_2(string url) { }

	// RVA: 0x41E5DA0 Offset: 0x41E5DA0 VA: 0x41E5DA0
	internal uint <GetSortedOptionsByType>b__23_1(UGCFeedbackOptionConfig c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 23928
{

	// Fields
	public UIWorkshopQuestionWndController <>4__this; // 0x10
	public UIModelSceneEdit model; // 0x18
	public string desc; // 0x20

	// Methods

	// RVA: 0x41E40EC Offset: 0x41E40EC VA: 0x41E40EC
	public void .ctor() { }

	// RVA: 0x41E5DB8 Offset: 0x41E5DB8 VA: 0x41E5DB8
	internal void <OnClickConfirm>b__0(bool ok, bool hasDirty, string err) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_1 // TypeDefIndex: 23929
{

	// Fields
	public List<string> screenshotUrls; // 0x10
	public UIWorkshopQuestionWndController.<>c__DisplayClass22_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x41E63F4 Offset: 0x41E63F4 VA: 0x41E63F4
	public void .ctor() { }

	// RVA: 0x41E645C Offset: 0x41E645C VA: 0x41E645C
	internal void <OnClickConfirm>b__1(bool success, string submitErr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 23930
{

	// Fields
	public string optionType; // 0x10

	// Methods

	// RVA: 0x41E4160 Offset: 0x41E4160 VA: 0x41E4160
	public void .ctor() { }

	// RVA: 0x41E6D90 Offset: 0x41E6D90 VA: 0x41E6D90
	internal bool <GetSortedOptionsByType>b__0(UGCFeedbackOptionConfig c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollReportDescToBottomNextFrame>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23931
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWorkshopQuestionWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x41E5AD0 Offset: 0x41E5AD0 VA: 0x41E5AD0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x41E6DB4 Offset: 0x41E6DB4 VA: 0x41E6DB4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x41E6DB8 Offset: 0x41E6DB8 VA: 0x41E6DB8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x41E6EF8 Offset: 0x41E6EF8 VA: 0x41E6EF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x41E6F00 Offset: 0x41E6F00 VA: 0x41E6F00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x41E6F40 Offset: 0x41E6F40 VA: 0x41E6F40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
