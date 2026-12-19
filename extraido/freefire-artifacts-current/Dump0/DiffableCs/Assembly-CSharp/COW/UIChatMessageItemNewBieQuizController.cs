// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatMessageItemNewBieQuizController : UIBaseController // TypeDefIndex: 19979
{

	// Fields
	private const string CLICK_KEY_NEWBIE_DAILY_QUIZ_UNANSWERED_ITEM_CLICK = "NewbieDailyQuizUnansweredItemClick";
	private UIChatMessageItemNewBieQuizView m_View; // 0xB0
	private UIStandardItemMiniController m_RewardItemController; // 0xB8
	private RookieAnswer m_CurrentQuizData; // 0xC0

	// Methods

	// RVA: 0x2E8B5F0 Offset: 0x2E8B5F0 VA: 0x2E8B5F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E8B6A4 Offset: 0x2E8B6A4 VA: 0x2E8B6A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E8BAD0 Offset: 0x2E8BAD0 VA: 0x2E8BAD0
	public void SetUIData() { }

	// RVA: 0x2E8C09C Offset: 0x2E8C09C VA: 0x2E8C09C
	private void OnBtnQuizClick() { }

	// RVA: 0x2E8C470 Offset: 0x2E8C470 VA: 0x2E8C470
	private void OnAnswerCompleteBtnClick() { }

	// RVA: 0x2E8BDF0 Offset: 0x2E8BDF0 VA: 0x2E8BDF0
	private bool HasAnsweredNewbieDailyQuizToday() { }

	// RVA: 0x2E8C40C Offset: 0x2E8C40C VA: 0x2E8C40C
	private void OnNewbieDailyQuizAnswered() { }

	// RVA: 0x2E8BEB0 Offset: 0x2E8BEB0 VA: 0x2E8BEB0
	private void RefreshAnswerState(bool hasAnswered) { }

	// RVA: 0x2E8C2A0 Offset: 0x2E8C2A0 VA: 0x2E8C2A0
	private void ShowAlreadyAnswerTips() { }

	// RVA: 0x2E8C4D0 Offset: 0x2E8C4D0 VA: 0x2E8C4D0
	public void .ctor() { }

	// RVA: 0x2E8C558 Offset: 0x2E8C558 VA: 0x2E8C558
	public void <>iFixBaseProxy_OnUIInit() { }
}
