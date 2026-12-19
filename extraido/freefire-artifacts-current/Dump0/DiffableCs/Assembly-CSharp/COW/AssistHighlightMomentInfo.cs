// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistHighlightMomentInfo : IGameAssistItemData // TypeDefIndex: 16744
{

	// Fields
	private ELobbyAssistDataType m_SubType; // 0x10
	private ulong m_AssistId; // 0x18
	private bool m_AggregatedHasRead; // 0x20
	private bool m_NeedHideLine; // 0x21
	private ulong m_DisplayMatchId; // 0x28
	private bool m_HasHighlight; // 0x30
	private bool m_HasPostReview; // 0x31
	private bool m_HighlightHasRead; // 0x32
	private bool m_PostReviewHasRead; // 0x33
	private long m_SortTimestamp; // 0x38
	private long m_PostReviewMatchDurationMs; // 0x40
	private uint m_PostReviewGameMode; // 0x48
	private uint m_PostReviewMatchMode; // 0x4C

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong DisplayMatchId { get; set; }
	public bool HasHighlight { get; set; }
	public bool HasPostReview { get; set; }
	public bool HighlightHasRead { get; set; }
	public bool PostReviewHasRead { get; set; }
	public long SortTimestamp { get; set; }
	public long PostReviewMatchDurationMs { get; set; }
	public uint PostReviewGameMode { get; set; }
	public uint PostReviewMatchMode { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x1F1B00C Offset: 0x1F1B00C VA: 0x1F1B00C Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1B064 Offset: 0x1F1B064 VA: 0x1F1B064 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1B0C4 Offset: 0x1F1B0C4 VA: 0x1F1B0C4 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1B124 Offset: 0x1F1B124 VA: 0x1F1B124 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1B18C Offset: 0x1F1B18C VA: 0x1F1B18C Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1B1EC Offset: 0x1F1B1EC VA: 0x1F1B1EC Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1B24C Offset: 0x1F1B24C VA: 0x1F1B24C
	public ulong get_DisplayMatchId() { }

	// RVA: 0x1F1B2A4 Offset: 0x1F1B2A4 VA: 0x1F1B2A4
	public void set_DisplayMatchId(ulong value) { }

	// RVA: 0x1F1B304 Offset: 0x1F1B304 VA: 0x1F1B304
	public bool get_HasHighlight() { }

	// RVA: 0x1F1B35C Offset: 0x1F1B35C VA: 0x1F1B35C
	public void set_HasHighlight(bool value) { }

	// RVA: 0x1F1B3BC Offset: 0x1F1B3BC VA: 0x1F1B3BC
	public bool get_HasPostReview() { }

	// RVA: 0x1F1B414 Offset: 0x1F1B414 VA: 0x1F1B414
	public void set_HasPostReview(bool value) { }

	// RVA: 0x1F1B474 Offset: 0x1F1B474 VA: 0x1F1B474
	public bool get_HighlightHasRead() { }

	// RVA: 0x1F1B4CC Offset: 0x1F1B4CC VA: 0x1F1B4CC
	public void set_HighlightHasRead(bool value) { }

	// RVA: 0x1F1B52C Offset: 0x1F1B52C VA: 0x1F1B52C
	public bool get_PostReviewHasRead() { }

	// RVA: 0x1F1B584 Offset: 0x1F1B584 VA: 0x1F1B584
	public void set_PostReviewHasRead(bool value) { }

	// RVA: 0x1F1B5E4 Offset: 0x1F1B5E4 VA: 0x1F1B5E4
	public long get_SortTimestamp() { }

	// RVA: 0x1F1B63C Offset: 0x1F1B63C VA: 0x1F1B63C
	public void set_SortTimestamp(long value) { }

	// RVA: 0x1F1B69C Offset: 0x1F1B69C VA: 0x1F1B69C
	public long get_PostReviewMatchDurationMs() { }

	// RVA: 0x1F1B6FC Offset: 0x1F1B6FC VA: 0x1F1B6FC
	public void set_PostReviewMatchDurationMs(long value) { }

	// RVA: 0x1F1B75C Offset: 0x1F1B75C VA: 0x1F1B75C
	public uint get_PostReviewGameMode() { }

	// RVA: 0x1F1B7BC Offset: 0x1F1B7BC VA: 0x1F1B7BC
	public void set_PostReviewGameMode(uint value) { }

	// RVA: 0x1F1B81C Offset: 0x1F1B81C VA: 0x1F1B81C
	public uint get_PostReviewMatchMode() { }

	// RVA: 0x1F1B87C Offset: 0x1F1B87C VA: 0x1F1B87C
	public void set_PostReviewMatchMode(uint value) { }

	// RVA: 0x1F1B8DC Offset: 0x1F1B8DC VA: 0x1F1B8DC Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1B93C Offset: 0x1F1B93C VA: 0x1F1B93C Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1B99C Offset: 0x1F1B99C VA: 0x1F1B99C
	public void RefreshReadState() { }

	// RVA: 0x1F1BB54 Offset: 0x1F1BB54 VA: 0x1F1BB54 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1BC08 Offset: 0x1F1BC08 VA: 0x1F1BC08 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1BCE4 Offset: 0x1F1BCE4 VA: 0x1F1BCE4
	public bool IsUnreadHighlightForBubble() { }

	// RVA: 0x1F1BDD8 Offset: 0x1F1BDD8 VA: 0x1F1BDD8
	public bool IsUnreadPostReviewForBubble(long minDurationMs) { }

	// RVA: 0x1F1BF34 Offset: 0x1F1BF34 VA: 0x1F1BF34 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1C268 Offset: 0x1F1C268 VA: 0x1F1C268
	public void .ctor() { }
}
