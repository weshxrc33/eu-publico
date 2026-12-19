// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGC_LLMChatController : UIHUDUGC_InternalHudController // TypeDefIndex: 19611
{

	// Fields
	private UGCLLMChatHudRepItem m_ViewData; // 0xC8
	private UGCEntityDataStore _repDataMgr; // 0xD0
	private UIHudUGC_LLMChatView mView; // 0xD8
	private UIHUDLLMChatWindowController windowCtrl; // 0xE0
	private List<LLMMessageInfo> mLLMMessageInfoList; // 0xE8
	private int currentLocalMessageIndex; // 0xF0
	private bool isWindowShow; // 0xF4
	private bool m_IsGenerating; // 0xF5
	private int m_CurrentLocalMessageIndex; // 0xF8
	private EAIChatWindowPivot m_ChatWindowPivot; // 0xFC
	private UnityHttpRequest m_HttpRequest; // 0x100
	private UGCPersonaModule module; // 0x108
	private string personaID; // 0x110
	private bool shouldReplySystemMsg; // 0x118

	// Properties
	public List<LLMMessageInfo> LLMMessageInfoList { get; }
	public int CurrentLocalMessageIndex { get; set; }
	public bool IsWindowShow { get; }
	public bool IsGenerating { get; set; }

	// Methods

	// RVA: 0x2C6FE8C Offset: 0x2C6FE8C VA: 0x2C6FE8C Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C701A4 Offset: 0x2C701A4 VA: 0x2C701A4 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C70234 Offset: 0x2C70234 VA: 0x2C70234
	public List<LLMMessageInfo> get_LLMMessageInfoList() { }

	// RVA: 0x2C70294 Offset: 0x2C70294 VA: 0x2C70294
	public int get_CurrentLocalMessageIndex() { }

	// RVA: 0x2C702F4 Offset: 0x2C702F4 VA: 0x2C702F4
	public void set_CurrentLocalMessageIndex(int value) { }

	// RVA: 0x2C7035C Offset: 0x2C7035C VA: 0x2C7035C
	public bool get_IsWindowShow() { }

	// RVA: 0x2C703BC Offset: 0x2C703BC VA: 0x2C703BC
	public bool get_IsGenerating() { }

	// RVA: 0x2C7041C Offset: 0x2C7041C VA: 0x2C7041C
	public void set_IsGenerating(bool value) { }

	// RVA: 0x2C70484 Offset: 0x2C70484 VA: 0x2C70484
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C70530 Offset: 0x2C70530 VA: 0x2C70530 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C70970 Offset: 0x2C70970 VA: 0x2C70970 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C70A08 Offset: 0x2C70A08 VA: 0x2C70A08
	public IAIChatDraggableItem GetCurrentShowingItemNoDragging() { }

	// RVA: 0x2C70B00 Offset: 0x2C70B00 VA: 0x2C70B00
	public void HideChatWindow() { }

	// RVA: 0x2C70C14 Offset: 0x2C70C14 VA: 0x2C70C14
	private void ShowChatWindow(bool isInit) { }

	// RVA: 0x2C70D38 Offset: 0x2C70D38 VA: 0x2C70D38
	private void RefreshChatWindowPosition() { }

	// RVA: 0x2C70E1C Offset: 0x2C70E1C VA: 0x2C70E1C
	private void InitMessageData() { }

	// RVA: 0x2C70ECC Offset: 0x2C70ECC VA: 0x2C70ECC
	public void SendAIChatReq(string content) { }

	// RVA: 0x2C71264 Offset: 0x2C71264 VA: 0x2C71264
	private void OnAIChatResponseUpdate(LLMStreamResponseBase info) { }

	// RVA: 0x2C71574 Offset: 0x2C71574 VA: 0x2C71574
	private void OnAIChatResponseFinish(LLMStreamResponseBase info) { }

	// RVA: 0x2C71398 Offset: 0x2C71398 VA: 0x2C71398
	private void UpdateAIMessageContent(string content) { }

	// RVA: 0x2C71B3C Offset: 0x2C71B3C VA: 0x2C71B3C
	public void AddMessageToList(string content, bool isSelf, bool isLoading) { }

	// RVA: 0x2C71DF8 Offset: 0x2C71DF8 VA: 0x2C71DF8
	private void ChangeOffset(Vector2 offset) { }

	// RVA: 0x2C71EF8 Offset: 0x2C71EF8 VA: 0x2C71EF8
	private void ChangePersonaNickName(string nickName) { }

	// RVA: 0x2C71FEC Offset: 0x2C71FEC VA: 0x2C71FEC
	private void ChangePersonaHeadIcon(string spriteID) { }

	// RVA: 0x2C720E0 Offset: 0x2C720E0 VA: 0x2C720E0
	private void ChangeUserNickName(string nickName) { }

	// RVA: 0x2C72154 Offset: 0x2C72154 VA: 0x2C72154
	private void ChangeUserHeadIcon(string spriteID) { }

	// RVA: 0x2C72248 Offset: 0x2C72248 VA: 0x2C72248
	private void ChangePersonaID(string id) { }

	// RVA: 0x2C722B8 Offset: 0x2C722B8 VA: 0x2C722B8
	private void ChangeShouldSystemReply(bool value) { }

	// RVA: 0x2C72320 Offset: 0x2C72320 VA: 0x2C72320
	public void ShowOrHideChatWindow(bool value) { }

	// RVA: 0x2C723B8 Offset: 0x2C723B8 VA: 0x2C723B8
	public void .ctor() { }

	// RVA: 0x2C72484 Offset: 0x2C72484 VA: 0x2C72484
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C7248C Offset: 0x2C7248C VA: 0x2C7248C
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C72494 Offset: 0x2C72494 VA: 0x2C72494
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C7249C Offset: 0x2C7249C VA: 0x2C7249C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
