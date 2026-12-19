// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameChatMessageItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 19531
{

	// Fields
	public UIInGameChatMessageTable2ItemView m_View; // 0xB0
	private ClientInGameChatMessage m_InGameChatMessageInfo; // 0xB8
	private UIChatMessageItemTipsController m_ChatMessageItemTipsController; // 0xC0
	private UISprite m_StickerLeft; // 0xC8
	private UISprite m_StickerRight; // 0xD0
	private static readonly ConditionalWeakTable<ClientInGameChatMessage, MessageInfo> s_ReportMessageInfoCache; // 0x0
	public const int POPMENU_POS_X = 800;
	public const int POPMENU_POS_Y = 190;

	// Properties
	public Bounds bounds { get; }

	// Methods

	// RVA: 0x2C1B0F0 Offset: 0x2C1B0F0 VA: 0x2C1B0F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C1B1A4 Offset: 0x2C1B1A4 VA: 0x2C1B1A4
	public Bounds get_bounds() { }

	// RVA: 0x2C1B220 Offset: 0x2C1B220 VA: 0x2C1B220 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C1A3E8 Offset: 0x2C1A3E8 VA: 0x2C1A3E8
	public void SetUIData(ClientInGameChatMessage info) { }

	// RVA: 0x2C1BDE0 Offset: 0x2C1BDE0 VA: 0x2C1BDE0
	private void AdjustChatTable2Layout(GameObject view, bool isSelf) { }

	// RVA: 0x2C1B4D0 Offset: 0x2C1B4D0 VA: 0x2C1B4D0
	private UISprite FindStickerSprite(GameObject layout) { }

	// RVA: 0x2C1B874 Offset: 0x2C1B874 VA: 0x2C1B874
	private ChatStickerData GetStickerData(string message) { }

	// RVA: 0x2C1BABC Offset: 0x2C1BABC VA: 0x2C1BABC
	private void SetMessageContent(UILabel contentLabel, UIButton banner, UISprite stickerSprite, string message, ChatStickerData stickerData) { }

	// RVA: 0x2C1B60C Offset: 0x2C1B60C VA: 0x2C1B60C
	private void InitView() { }

	// RVA: 0x2C1BF34 Offset: 0x2C1BF34 VA: 0x2C1BF34
	private void OnContentClick() { }

	// RVA: 0x2C1C77C Offset: 0x2C1C77C VA: 0x2C1C77C
	private void GoToReportBoard(object content) { }

	// RVA: 0x2C1C60C Offset: 0x2C1C60C VA: 0x2C1C60C
	private MessageInfo GetOrCreateReportMessageInfo(ClientInGameChatMessage source) { }

	// RVA: 0x2C1CFBC Offset: 0x2C1CFBC VA: 0x2C1CFBC
	private MessageInfo CreateReportMessageInfo(ClientInGameChatMessage source) { }

	// RVA: 0x2C1CBE0 Offset: 0x2C1CBE0 VA: 0x2C1CBE0
	private List<MessageInfo> GetReportContext(ClientInGameChatMessage targetSource, MessageInfo reportMessage) { }

	// RVA: 0x2C1C4F0 Offset: 0x2C1C4F0 VA: 0x2C1C4F0
	private static ulong GetTargetAccountID(uint playerID) { }

	// RVA: 0x2C1D14C Offset: 0x2C1D14C VA: 0x2C1D14C
	private static void CopyToClipBoard(object content) { }

	// RVA: 0x2C1D374 Offset: 0x2C1D374 VA: 0x2C1D374 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2C1D470 Offset: 0x2C1D470 VA: 0x2C1D470 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2C1D508 Offset: 0x2C1D508 VA: 0x2C1D508 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2C1D600 Offset: 0x2C1D600 VA: 0x2C1D600
	public void .ctor() { }

	// RVA: 0x2C1D688 Offset: 0x2C1D688 VA: 0x2C1D688
	private static void .cctor() { }

	// RVA: 0x2C1D71C Offset: 0x2C1D71C VA: 0x2C1D71C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ReportCallbackData // TypeDefIndex: 19530
{

	// Fields
	public ClientInGameChatMessage Source; // 0x10
	public MessageInfo ReportMessage; // 0x18

	// Methods

	// RVA: 0x2C1C774 Offset: 0x2C1C774 VA: 0x2C1C774
	public void .ctor() { }
}
