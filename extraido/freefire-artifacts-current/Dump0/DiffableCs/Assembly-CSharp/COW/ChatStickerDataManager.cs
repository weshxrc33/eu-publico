// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChatStickerDataManager : SingletonModule<ChatStickerDataManager> // TypeDefIndex: 11311
{

	// Fields
	private Dictionary<uint, List<ChatStickerData>> m_StickerDic; // 0x18
	private List<ChatStickerPrice> m_StickerPriceList; // 0x20
	private Dictionary<uint, ChatStickerData> m_EmojiDict; // 0x28

	// Methods

	// RVA: 0x4516E54 Offset: 0x4516E54 VA: 0x4516E54 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4516F20 Offset: 0x4516F20 VA: 0x4516F20 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x451768C Offset: 0x451768C VA: 0x451768C
	public List<ChatStickerPrice> GetChatStickerPrices() { }

	// RVA: 0x45176E4 Offset: 0x45176E4 VA: 0x45176E4
	public ChatStickerPrice GetChatStickerPrice(uint id) { }

	// RVA: 0x4517804 Offset: 0x4517804 VA: 0x4517804
	public ChatStickerData GetStickerDataByEmojiId(uint emojiID) { }

	[IDTag(0)]
	// RVA: 0x4517904 Offset: 0x4517904 VA: 0x4517904
	public string GetStickerMessageString(ChatStickerData stickerData) { }

	[IDTag(1)]
	// RVA: 0x4517A48 Offset: 0x4517A48 VA: 0x4517A48
	public string GetStickerMessageString(uint itemID, uint stickerID) { }

	// RVA: 0x4517B6C Offset: 0x4517B6C VA: 0x4517B6C
	public ChatStickerData IsThisASticker(string strMsg, out bool isSticker, out uint itemId) { }

	// RVA: 0x4517F44 Offset: 0x4517F44 VA: 0x4517F44
	public List<ChatStickerData> GetChatStickerDatas(uint itemID) { }

	// RVA: 0x4518000 Offset: 0x4518000 VA: 0x4518000
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 11310
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45177FC Offset: 0x45177FC VA: 0x45177FC
	public void .ctor() { }

	// RVA: 0x4518150 Offset: 0x4518150 VA: 0x4518150
	internal bool <GetChatStickerPrice>b__0(ChatStickerPrice x) { }
}
