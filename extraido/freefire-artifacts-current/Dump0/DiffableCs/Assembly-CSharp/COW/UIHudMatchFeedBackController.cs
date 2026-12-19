// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchFeedBackController : UIPopupWindowController // TypeDefIndex: 21651
{

	// Fields
	private UIHudMatchFeedBackView m_View; // 0xF0
	private UIModelMatch m_ModelMatch; // 0xF8
	private List<UIHudMatchFeedBackItemController> m_QuestionItemCtrlList; // 0x100
	private uint m_FirstQuestionId; // 0x108
	private uint m_GameplayFeedbackType; // 0x10C
	private bool m_CanSubmit; // 0x110
	private GameplayFeedbackQuestionDesc m_FirstQuestionDesc; // 0x118
	private HashSet<uint> m_ChildQuestions; // 0x120
	private Action m_SubmitCallBack; // 0x128

	// Methods

	// RVA: 0x36E9A80 Offset: 0x36E9A80 VA: 0x36E9A80
	public static ResourceID GetResourceID() { }

	// RVA: 0x36E9B2C Offset: 0x36E9B2C VA: 0x36E9B2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36E9F9C Offset: 0x36E9F9C VA: 0x36E9F9C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36EA000 Offset: 0x36EA000 VA: 0x36EA000
	private void RefreshUIData() { }

	// RVA: 0x36EA914 Offset: 0x36EA914 VA: 0x36EA914
	private void OnQuestionOptionUnSelected(uint optionId, uint questionId) { }

	// RVA: 0x36EB164 Offset: 0x36EB164 VA: 0x36EB164
	private void OnQuestionOptionSelected(uint optionId, uint questionId) { }

	// RVA: 0x36EAA20 Offset: 0x36EAA20 VA: 0x36EAA20
	private void FindAllChildQuestion(uint optionId, bool needShow) { }

	// RVA: 0x36EBC7C Offset: 0x36EBC7C VA: 0x36EBC7C
	private void OnSubmitBtnClick() { }

	// RVA: 0x36EAEB4 Offset: 0x36EAEB4 VA: 0x36EAEB4
	private void RefreshSubmitBtn() { }

	// RVA: 0x36EC980 Offset: 0x36EC980 VA: 0x36EC980
	public void RegisterCallBack(Action callBack) { }

	// RVA: 0x36EC9F0 Offset: 0x36EC9F0 VA: 0x36EC9F0
	public void .ctor() { }

	// RVA: 0x36ECAD0 Offset: 0x36ECAD0 VA: 0x36ECAD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36ECAD8 Offset: 0x36ECAD8 VA: 0x36ECAD8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 21650
{

	// Fields
	public uint questionId; // 0x10
	public Predicate<UIHudMatchFeedBackItemController> <>9__0; // 0x18
	public Predicate<UIHudMatchFeedBackItemController> <>9__1; // 0x20

	// Methods

	// RVA: 0x36EB7EC Offset: 0x36EB7EC VA: 0x36EB7EC
	public void .ctor() { }

	// RVA: 0x36ECAE0 Offset: 0x36ECAE0 VA: 0x36ECAE0
	internal bool <OnQuestionOptionSelected>b__0(UIHudMatchFeedBackItemController num) { }

	// RVA: 0x36ECB64 Offset: 0x36ECB64 VA: 0x36ECB64
	internal bool <OnQuestionOptionSelected>b__1(UIHudMatchFeedBackItemController result) { }
}
