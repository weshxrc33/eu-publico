// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDAIChatParentController : UIBaseController // TypeDefIndex: 15845
{

	// Fields
	private UIHUDAIChatParentView m_View; // 0xB0
	private UIModelAIChat m_ModelAIChat; // 0xB8
	private UIHUDAIChatEntranceController m_EntranceCtrl; // 0xC0
	private UIHUDAIChatBubbleController m_BubbleCtrl; // 0xC8
	private UIHUDAIChatWindowController m_WindowCtrl; // 0xD0
	private bool m_IsBubbleShow; // 0xD8
	private bool m_IsWindowShow; // 0xD9
	private bool m_IsWaitingVoice2Text; // 0xDA
	private bool m_IsGenerating; // 0xDB
	private bool m_IsCurrentPrompt; // 0xDC
	private UIClickMask m_ClickMask; // 0xE0
	private uint m_AutoCloseBubbleDelayCall; // 0xE8
	private float m_AutoCloseBubbleTime; // 0xEC
	private const int CHAT_BUBBLE_UP_OFFSET = 20;
	private const int CHAT_BUBBLE_DOWN_OFFSET = 10;
	private const int CHAT_BUBBLE_LEFT_OFFSET = 4;
	private const int CHAT_BUBBLE_RIGHT_OFFSET = 2;
	private const string AI_CHAT_ENTRANCE_POS_KEY = "AICHATENTRANCEPOSKEY_{0}_{1}_{2}";
	private List<AIMessageInfo> m_AIMessageInfoList; // 0xF0
	private int m_CurrentLocalMessageIndex; // 0xF8
	private float m_EntranceLeftAnchor; // 0xFC
	private float m_EntranceRightAnchor; // 0x100
	private EAIChatBubblePivot m_ChatBubblePivot; // 0x104
	private EAIChatWindowPivot m_ChatWindowPivot; // 0x108
	private uint m_SceneId; // 0x10C
	private UnityHttpRequest m_HttpRequest; // 0x110
	private AIFAQData m_AIFAQData; // 0x118
	private List<string> m_AIAssistKnowledgeDomainList; // 0x120
	private string roomID; // 0x128
	private uint m_KnowledgeDomainId; // 0x130
	private uint m_VoiceInputCnt; // 0x134
	private uint m_TextInputCnt; // 0x138
	private int m_CurrentAIChatDepth; // 0x13C
	private bool m_NeedAgentStatusRequest; // 0x140
	private string m_PendingChatContent; // 0x148
	private bool m_PendingChatIsAudio; // 0x150
	private bool m_PendingChatIsPrompt; // 0x151

	// Properties
	public List<AIMessageInfo> AIMessageInfoList { get; }
	public int CurrentLocalMessageIndex { get; set; }
	public bool IsGenerating { get; set; }
	public uint SceneID { get; }

	// Methods

	// RVA: 0x1B07458 Offset: 0x1B07458 VA: 0x1B07458
	public List<AIMessageInfo> get_AIMessageInfoList() { }

	// RVA: 0x1B074B0 Offset: 0x1B074B0 VA: 0x1B074B0
	public int get_CurrentLocalMessageIndex() { }

	// RVA: 0x1B07508 Offset: 0x1B07508 VA: 0x1B07508
	public void set_CurrentLocalMessageIndex(int value) { }

	// RVA: 0x1B07568 Offset: 0x1B07568 VA: 0x1B07568
	public bool get_IsGenerating() { }

	// RVA: 0x1B075C0 Offset: 0x1B075C0 VA: 0x1B075C0
	public void set_IsGenerating(bool value) { }

	// RVA: 0x1B07620 Offset: 0x1B07620 VA: 0x1B07620
	public uint get_SceneID() { }

	// RVA: 0x1B07678 Offset: 0x1B07678 VA: 0x1B07678
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B0771C Offset: 0x1B0771C VA: 0x1B0771C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B07A6C Offset: 0x1B07A6C VA: 0x1B07A6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1B07F14 Offset: 0x1B07F14 VA: 0x1B07F14
	public void SetViewData(uint sceneId, bool showEntranceTitle, uint knowledgeDomainId) { }

	// RVA: 0x1B08578 Offset: 0x1B08578 VA: 0x1B08578
	public void InitView() { }

	// RVA: 0x1B03508 Offset: 0x1B03508 VA: 0x1B03508
	public void OnChatEntranceClick() { }

	// RVA: 0x1B01228 Offset: 0x1B01228 VA: 0x1B01228
	public IAIChatDraggableItem GetCurrentShowingItemNoDragging() { }

	// RVA: 0x1B01CB8 Offset: 0x1B01CB8 VA: 0x1B01CB8
	public void RefreshWindowClickMask() { }

	// RVA: 0x1B07C8C Offset: 0x1B07C8C VA: 0x1B07C8C
	public void SaveEntrancePosition() { }

	// RVA: 0x1B091F0 Offset: 0x1B091F0 VA: 0x1B091F0
	public void HideChatWindow() { }

	// RVA: 0x1B01B5C Offset: 0x1B01B5C VA: 0x1B01B5C
	public void RefreshEntranceTowardsWithDragging() { }

	// RVA: 0x1B02314 Offset: 0x1B02314 VA: 0x1B02314
	public void ShowChatWindow() { }

	// RVA: 0x1B024BC Offset: 0x1B024BC VA: 0x1B024BC
	public void RefreshEntranceTowards() { }

	// RVA: 0x1B0815C Offset: 0x1B0815C VA: 0x1B0815C
	public void SetAIChatDepth(int depth) { }

	// RVA: 0x1B09874 Offset: 0x1B09874 VA: 0x1B09874
	public void OnAIChatChangeDepth(int depth) { }

	// RVA: 0x1B098D8 Offset: 0x1B098D8 VA: 0x1B098D8
	public void OpenTweenTips(string tips) { }

	// RVA: 0x1B08300 Offset: 0x1B08300 VA: 0x1B08300
	private void ShowEntrance(bool showEntranceTitle) { }

	// RVA: 0x1B09B00 Offset: 0x1B09B00 VA: 0x1B09B00
	private void ShowChatBubble(string text, float freezeTime = 0) { }

	// RVA: 0x1B090EC Offset: 0x1B090EC VA: 0x1B090EC
	private void HideChatBubble() { }

	// RVA: 0x1B09CE4 Offset: 0x1B09CE4 VA: 0x1B09CE4
	private void CheckChatBubblePivot() { }

	// RVA: 0x1B09530 Offset: 0x1B09530 VA: 0x1B09530
	private void CheckChatWindowPivot() { }

	// RVA: 0x1B09E44 Offset: 0x1B09E44 VA: 0x1B09E44
	private void RefreshChatBubblePosition() { }

	// RVA: 0x1B09630 Offset: 0x1B09630 VA: 0x1B09630
	private void RefreshChatWindowPosition() { }

	// RVA: 0x1B08498 Offset: 0x1B08498 VA: 0x1B08498
	private void InitEntranceAnchor() { }

	// RVA: 0x1B0A074 Offset: 0x1B0A074 VA: 0x1B0A074
	private void RefreshAutoCloseBubbleDelayCall() { }

	// RVA: 0x1B086E0 Offset: 0x1B086E0 VA: 0x1B086E0
	private void LoadEntrancePosition() { }

	// RVA: 0x1B0A300 Offset: 0x1B0A300 VA: 0x1B0A300
	private void InitMessageData() { }

	// RVA: 0x1B08C88 Offset: 0x1B08C88 VA: 0x1B08C88
	private void ShowAIChatEntranceClickGuide() { }

	// RVA: 0x1B0A3A8 Offset: 0x1B0A3A8 VA: 0x1B0A3A8
	private void OnAIChatEntranceDragGuide() { }

	// RVA: 0x1B0A55C Offset: 0x1B0A55C VA: 0x1B0A55C
	private void OnModeSettingVarCtrlJump(UGCSetParamData ctx) { }

	// RVA: 0x1B08E3C Offset: 0x1B08E3C VA: 0x1B08E3C
	private void SendPromptData() { }

	// RVA: 0x1B08648 Offset: 0x1B08648 VA: 0x1B08648
	private void InitTopTip() { }

	// RVA: 0x1B0B074 Offset: 0x1B0B074 VA: 0x1B0B074
	private void RefreshChatWindowButton(bool canChat) { }

	// RVA: 0x1B0B354 Offset: 0x1B0B354 VA: 0x1B0B354
	public void SendAgentStatusReq() { }

	// RVA: 0x1B0B634 Offset: 0x1B0B634 VA: 0x1B0B634
	private void OnAgentStatusResponseFinish(NNMNFMPCOIH errorCode, NDJMBMCHIBL warningCode, byte[] response) { }

	// RVA: 0x1B0A9C4 Offset: 0x1B0A9C4 VA: 0x1B0A9C4
	public void SendAIChatReq(string content, bool isAudio, bool isPrompt = false, bool instant = false) { }

	// RVA: 0x1B0B740 Offset: 0x1B0B740 VA: 0x1B0B740
	private void CheckRemoveFastChat() { }

	// RVA: 0x1B065C0 Offset: 0x1B065C0 VA: 0x1B065C0
	public void SendLikeOrDislike(bool isLike, string msgID) { }

	// RVA: 0x1B0BAB0 Offset: 0x1B0BAB0 VA: 0x1B0BAB0
	private void OnAIChatResponseUpdate(AIAssistantResponse info) { }

	// RVA: 0x1B0C6AC Offset: 0x1B0C6AC VA: 0x1B0C6AC
	private void OnAIChatResponseFinish(AIAssistantResponse info) { }

	// RVA: 0x1B0C480 Offset: 0x1B0C480 VA: 0x1B0C480
	private void RefreshChatMessage() { }

	// RVA: 0x1B0CA58 Offset: 0x1B0CA58 VA: 0x1B0CA58
	private void TryDisplayFastChat() { }

	// RVA: 0x1B0BC70 Offset: 0x1B0BC70 VA: 0x1B0BC70
	public void UpdateAIMessageContent(string content, string messageId, string toolName, List<ToolCallArg> args) { }

	// RVA: 0x1B0A734 Offset: 0x1B0A734 VA: 0x1B0A734
	public void AddMessageToList(string content, bool isSelf, bool isLoading, bool isTopTip = false) { }

	// RVA: 0x1B0CB88 Offset: 0x1B0CB88 VA: 0x1B0CB88
	public void AddFastChatMessageToList(List<AIAssistantSuggestedQuestionsTableDesc> fastChatData) { }

	// RVA: 0x1B0CD90 Offset: 0x1B0CD90 VA: 0x1B0CD90
	public void HttpCancel() { }

	// RVA: 0x1B0CE10 Offset: 0x1B0CE10 VA: 0x1B0CE10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B0CF10 Offset: 0x1B0CF10 VA: 0x1B0CF10
	private void <RefreshWindowClickMask>b__54_0() { }

	// RVA: 0x1B0CF18 Offset: 0x1B0CF18 VA: 0x1B0CF18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B0CF20 Offset: 0x1B0CF20 VA: 0x1B0CF20
	public void <>iFixBaseProxy_OnUIDestory() { }
}
