// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCChatHudListData // TypeDefIndex: 38471
{

	// Fields
	private const int MAX_FAST_MESSAGES = 12;
	private const int MAX_STICKER_TABS = 3;
	private const int MAX_STICKERS_PER_TAB = 28;

	// Methods

	// RVA: 0x6FF3C6C Offset: 0x6FF3C6C VA: 0x6FF3C6C
	public static bool TryReadFastMessages(List<object> value, out List<UGCChatFastMessageData> result, out string error) { }

	// RVA: 0x6FF45B4 Offset: 0x6FF45B4 VA: 0x6FF45B4
	public static bool TryReadStickerTabs(List<object> value, out List<UGCChatStickerTabData> result, out string error) { }

	// RVA: 0x6FF5250 Offset: 0x6FF5250 VA: 0x6FF5250
	public static List<object> WriteFastMessages(IEnumerable<UGCChatFastMessageData> messages) { }

	// RVA: 0x6FF5A88 Offset: 0x6FF5A88 VA: 0x6FF5A88
	public static List<object> WriteStickerTabs(IEnumerable<UGCChatStickerTabData> tabs) { }

	// RVA: 0x6FF6780 Offset: 0x6FF6780 VA: 0x6FF6780
	public static List<object> CopyList(List<object> source) { }

	// RVA: 0x6FF595C Offset: 0x6FF595C VA: 0x6FF595C
	private static SimpleMap Map(object[] pairs) { }

	// RVA: 0x6FF4158 Offset: 0x6FF4158 VA: 0x6FF4158
	private static bool ReadUInt(SimpleMap map, string key, out uint result) { }

	// RVA: 0x6FF4348 Offset: 0x6FF4348 VA: 0x6FF4348
	private static bool ReadString(SimpleMap map, string key, out string result) { }

	// RVA: 0x6FF4440 Offset: 0x6FF4440 VA: 0x6FF4440
	private static bool ReadBool(SimpleMap map, string key, out bool result) { }
}
