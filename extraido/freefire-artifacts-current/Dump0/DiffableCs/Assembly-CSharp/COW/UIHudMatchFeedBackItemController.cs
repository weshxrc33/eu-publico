// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchFeedBackItemController : UIBaseController // TypeDefIndex: 21653
{

	// Fields
	private UIHudMatchFeedBackItemView m_View; // 0xB0
	private uint m_QuestionId; // 0xB8
	private uint m_PreOptionId; // 0xBC
	private bool m_IsSingle; // 0xC0
	private uint m_PreQuestionId; // 0xC4
	private UIModelMatch m_ModelMatch; // 0xC8
	private List<UIHudMatchFeedbackChoiceItemBaseController> m_FeedBackChoicesItemList; // 0xD0

	// Properties
	public uint QuestionId { get; }
	public uint PreOptionId { get; }
	public uint PreQuestionId { get; }

	// Methods

	// RVA: 0x36EB854 Offset: 0x36EB854 VA: 0x36EB854
	public uint get_QuestionId() { }

	// RVA: 0x36EB7F4 Offset: 0x36EB7F4 VA: 0x36EB7F4
	public uint get_PreOptionId() { }

	// RVA: 0x36EC778 Offset: 0x36EC778 VA: 0x36EC778
	public uint get_PreQuestionId() { }

	// RVA: 0x36EE378 Offset: 0x36EE378 VA: 0x36EE378
	public static ResourceID GetResourceID() { }

	// RVA: 0x36EE424 Offset: 0x36EE424 VA: 0x36EE424 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36EE61C Offset: 0x36EE61C VA: 0x36EE61C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36EA4A8 Offset: 0x36EA4A8 VA: 0x36EA4A8
	public void SetUIData(GameplayFeedbackQuestionDesc desc, bool isSingle) { }

	// RVA: 0x36EE680 Offset: 0x36EE680 VA: 0x36EE680
	private uint GetPreQuestionId(uint preOptionId) { }

	// RVA: 0x36EB8B4 Offset: 0x36EB8B4 VA: 0x36EB8B4
	public List<uint> GetAllSelectedOptionId() { }

	// RVA: 0x36EC4F4 Offset: 0x36EC4F4 VA: 0x36EC4F4
	public string GetInputText() { }

	// RVA: 0x36EC7D8 Offset: 0x36EC7D8 VA: 0x36EC7D8
	public bool HasAllQuestionsFilledOut() { }

	// RVA: 0x36ED954 Offset: 0x36ED954 VA: 0x36ED954
	public void ChangeHasSelectedSingleChoise(uint optionId) { }

	// RVA: 0x36E9470 Offset: 0x36E9470 VA: 0x36E9470
	public void CheckAndChangeExclusiveOption(uint optionId, bool selected) { }

	// RVA: 0x36EDCA4 Offset: 0x36EDCA4 VA: 0x36EDCA4
	public void RepositionGrid() { }

	// RVA: 0x36EE8EC Offset: 0x36EE8EC VA: 0x36EE8EC
	public void .ctor() { }

	// RVA: 0x36EE9A4 Offset: 0x36EE9A4 VA: 0x36EE9A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36EE9AC Offset: 0x36EE9AC VA: 0x36EE9AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
