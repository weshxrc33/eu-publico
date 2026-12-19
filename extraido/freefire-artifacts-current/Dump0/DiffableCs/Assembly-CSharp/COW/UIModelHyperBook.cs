// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelHyperBook : UIBaseModel // TypeDefIndex: 26172
{

	// Fields
	private const byte STEP1_READY = 1;
	private const byte STEP2_READY = 2;
	private const byte ALL_STEP_READY = 3;
	private byte m_ReadyFlag; // 0x1C
	public const uint PropID_HyperBookReady = 1;
	public const uint PropID_HyperBookSpinNumChanged = 2;
	public const uint PropID_HyperBookPageUnlocked = 4;
	public const uint PropID_SpinHiddenPageFinished = 16;
	public const uint PropID_HyperBookInfoRefresh = 32;
	public const uint PropID_ExchangeBookToken = 64;
	public const string PlayerPresKey_HyperBook_UnlockAvailable_TipsShow = "HyperBook_UnlockAvailable_TipsShow_{0}_{1}_{2}";
	public const string PlayerPresKey_HyperBook_UnlockAvailable_Click = "HyperBook_UnlockAvailable_Click_{0}_{1}_{2}";
	public const string PlayerPresKey_HyperBook_DrawAvailable_TipsShow = "HyperBook_DrawAvailable_TipsShow_{0}_{1}";
	public const string PlayerPresKey_HyperBook_DrawAvailable_LastDrawNum = "HyperBook_DrawAvailable_LastDrawNum_{0}_{1}";
	public const string BookID_PageID_Format = "{0}_{1}";
	public const string PLAYERPREF_CLAIM_GUIDE = "PlayerPref_HyperBook_Content_Claim_Guide_{0}";
	public const string PLAYERPREF_SECOND_PAGE_GUIDE = "PlayerPref_HyperBook_Content_SecondPage_Guide_{0}";
	public const string PLAYERPREF_HIDDEN_PAGE_GUIDE = "PlayerPref_HyperBook_Content_HiddenPage_Guide_{0}";
	public const string PLAYERPREF_BOOK_ENTRANCE_GUIDE = "PlayerPref_HyperBook_Entrance_Guide_{0}_{1}";
	private readonly WaitingResponseHandler m_WaitingResponseHandler; // 0x20
	private readonly Dictionary<uint, CollectionBookDesc> m_HyperBookDescDict; // 0x28
	private readonly Dictionary<uint, HyperBookInfo> m_HyperBookInfoDict; // 0x30
	[CompilerGenerated]
	private bool <PendingAutoUnlock>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <PendingAutoUnlockBookId>k__BackingField; // 0x3C
	private Dictionary<string, bool> m_BookIDToPageIDRedTipsCachedDict; // 0x40
	private Dictionary<uint, BaseItemInfo> m_RemainExchangeBookIdToItemInfoDict; // 0x48
	private Dictionary<uint, CollectionBookItemDesc> m_ItemIdToHyperBookDescDict; // 0x50
	private Dictionary<uint, List<uint>> m_BookIdToPageItemIDDict; // 0x58
	[CompilerGenerated]
	private uint <GeneralTokenId>k__BackingField; // 0x60

	// Properties
	public bool PendingAutoUnlock { get; set; }
	public uint PendingAutoUnlockBookId { get; set; }
	private byte ReadyFlag { get; set; }
	private bool IsReady { get; }
	public Dictionary<uint, BaseItemInfo> RemainExchangeBookIdToItemInfoDict { get; }
	public uint GeneralTokenId { get; set; }

	// Methods

	// RVA: 0x4911E70 Offset: 0x4911E70 VA: 0x4911E70
	public CollectionBookDesc GetCollectionBookDesc(uint bookID) { }

	[CompilerGenerated]
	// RVA: 0x4911F3C Offset: 0x4911F3C VA: 0x4911F3C
	public bool get_PendingAutoUnlock() { }

	[CompilerGenerated]
	// RVA: 0x4911F44 Offset: 0x4911F44 VA: 0x4911F44
	public void set_PendingAutoUnlock(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4911F4C Offset: 0x4911F4C VA: 0x4911F4C
	public uint get_PendingAutoUnlockBookId() { }

	[CompilerGenerated]
	// RVA: 0x4911F54 Offset: 0x4911F54 VA: 0x4911F54
	public void set_PendingAutoUnlockBookId(uint value) { }

	// RVA: 0x4911F5C Offset: 0x4911F5C VA: 0x4911F5C
	private byte get_ReadyFlag() { }

	// RVA: 0x4911FB4 Offset: 0x4911FB4 VA: 0x4911FB4
	private void set_ReadyFlag(byte value) { }

	// RVA: 0x49120D4 Offset: 0x49120D4 VA: 0x49120D4
	private bool get_IsReady() { }

	// RVA: 0x4912134 Offset: 0x4912134 VA: 0x4912134
	public Dictionary<uint, BaseItemInfo> get_RemainExchangeBookIdToItemInfoDict() { }

	[CompilerGenerated]
	// RVA: 0x4912194 Offset: 0x4912194 VA: 0x4912194
	public uint get_GeneralTokenId() { }

	[CompilerGenerated]
	// RVA: 0x491219C Offset: 0x491219C VA: 0x491219C
	public void set_GeneralTokenId(uint value) { }

	// RVA: 0x49121A4 Offset: 0x49121A4 VA: 0x49121A4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4912204 Offset: 0x4912204 VA: 0x4912204 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4912370 Offset: 0x4912370 VA: 0x4912370
	public void RequestHyperBookSetting(bool silence, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4912584 Offset: 0x4912584 VA: 0x4912584
	private void OnRequestHyperBookSettingFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x49131EC Offset: 0x49131EC VA: 0x49131EC
	public void RequestHyperBookInfo(bool silence, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4913400 Offset: 0x4913400 VA: 0x4913400
	private void OnRequestHyperBookInfoFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x4913F84 Offset: 0x4913F84 VA: 0x4913F84
	public void RequestAutoUnlockOwnedPages(uint bookID, List<uint> sort_ids) { }

	// RVA: 0x4914248 Offset: 0x4914248 VA: 0x4914248
	public void RequestUnlockHyperBookPage(uint bookID, int pageIdx) { }

	// RVA: 0x49146D8 Offset: 0x49146D8 VA: 0x49146D8
	private void OnRequestUnlockHyperBookPageFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x491567C Offset: 0x491567C VA: 0x491567C
	public void RequestSpinHyperBookHiddenPage(uint bookID) { }

	// RVA: 0x4915898 Offset: 0x4915898 VA: 0x4915898
	private void OnRequestSpinHyperBookHiddenPageFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x491610C Offset: 0x491610C VA: 0x491610C
	public bool ResendRequestIfPreviousFailed() { }

	// RVA: 0x4916374 Offset: 0x4916374 VA: 0x4916374
	public void OnInventoryNewItemsNtf(InventoryChangeMessage message) { }

	// RVA: 0x4912DF8 Offset: 0x4912DF8 VA: 0x4912DF8
	private void CheckIsNeedtUnlockHyperBookByBookId(HashSet<uint> bookIdList) { }

	// RVA: 0x4915D00 Offset: 0x4915D00 VA: 0x4915D00
	private static void LogSpinHyperBookHiddenPageResult(uint bookID, int pageIdx, CSSpinHyperBookHiddenPageRes res) { }

	// RVA: 0x4916A00 Offset: 0x4916A00 VA: 0x4916A00
	private UIModelHyperBook.HyperBookState GetHyperBookStateInternal(uint bookID) { }

	// RVA: 0x4914498 Offset: 0x4914498 VA: 0x4914498
	private bool GetHyperBookPageDescInternal(uint bookID, int pageIdx, out CollectionBookItemDesc itemDesc) { }

	// RVA: 0x4914AC4 Offset: 0x4914AC4 VA: 0x4914AC4
	private bool GetHyperBookPageInfoInternal(uint bookID, int pageIdx, out HyperBookPage pageInfo) { }

	// RVA: 0x4916CEC Offset: 0x4916CEC VA: 0x4916CEC
	private int GetFirstLockedPageIdxInternal(uint bookID) { }

	// RVA: 0x4916EFC Offset: 0x4916EFC VA: 0x4916EFC
	private int GetHyperBookPageTokenNumInternal(uint bookID, int pageIdx) { }

	// RVA: 0x4913900 Offset: 0x4913900 VA: 0x4913900
	private int GetHyperBookRemainSpinNumInternal(uint bookID) { }

	// RVA: 0x4917210 Offset: 0x4917210 VA: 0x4917210
	private bool IsHyperBookVisibleInternal(uint bookID) { }

	// RVA: 0x4917284 Offset: 0x4917284 VA: 0x4917284
	private bool IsHyperBookContentAvailableInternal(uint bookID) { }

	// RVA: 0x4916E5C Offset: 0x4916E5C VA: 0x4916E5C
	private bool IsHyperBookOwnedInternal(uint bookID) { }

	// RVA: 0x49172F8 Offset: 0x49172F8 VA: 0x49172F8
	public bool IsSystemAvailable() { }

	// RVA: 0x4917378 Offset: 0x4917378 VA: 0x4917378
	public bool IsHyperBookContentAvailable(uint bookID) { }

	// RVA: 0x4916BC4 Offset: 0x4916BC4 VA: 0x4916BC4
	public bool IsHyperBookOwned(uint bookID) { }

	// RVA: 0x4917464 Offset: 0x4917464 VA: 0x4917464
	public bool IsHasOwnAllItemInHyperBook(uint boolID) { }

	// RVA: 0x49175E0 Offset: 0x49175E0 VA: 0x49175E0
	public bool IsHasOwnOneItemInHyperBook(uint boolID) { }

	// RVA: 0x4917760 Offset: 0x4917760 VA: 0x4917760
	public bool IsHyperBookHiddenPage(uint bookID, int pageIdx) { }

	// RVA: 0x4917864 Offset: 0x4917864 VA: 0x4917864
	public bool IsHyperBookPageUnlocked(uint bookID, int pageIdx) { }

	// RVA: 0x4917968 Offset: 0x4917968 VA: 0x4917968
	public UIModelHyperBook.HyperBookState GetHyperBookState(uint bookID) { }

	// RVA: 0x4917A18 Offset: 0x4917A18 VA: 0x4917A18
	public bool GetHyperBookType(uint bookID, out EStore.HyperBookType bookType) { }

	// RVA: 0x4917B64 Offset: 0x4917B64 VA: 0x4917B64
	public int GetHyperBookPageCount(uint bookID) { }

	// RVA: 0x4917D24 Offset: 0x4917D24 VA: 0x4917D24
	public bool IsBookUnlockEntirelyExceptBigPrize(uint bookID) { }

	// RVA: 0x4917FA8 Offset: 0x4917FA8 VA: 0x4917FA8
	public int GetFirstLockedPageIdx(uint bookID) { }

	// RVA: 0x4918060 Offset: 0x4918060 VA: 0x4918060
	public int GetHyperBookRemainSpinNum(uint bookID) { }

	// RVA: 0x4918118 Offset: 0x4918118 VA: 0x4918118
	public int GetHyperBookHiddenPageIdx(uint bookID) { }

	// RVA: 0x4918238 Offset: 0x4918238 VA: 0x4918238
	public UIModelHyperBook.HyperBookPageState GetHyperBookPageState(uint bookID, int pageIdx) { }

	// RVA: 0x4918494 Offset: 0x4918494 VA: 0x4918494
	public bool GetHyperBookPageDesc(uint bookID, int pageIdx, out CollectionBookItemDesc itemDesc) { }

	// RVA: 0x49185C0 Offset: 0x49185C0 VA: 0x49185C0
	public bool GetHyperBookPageInfo(uint bookID, int pageIdx, out HyperBookPage pageInfo) { }

	// RVA: 0x49186EC Offset: 0x49186EC VA: 0x49186EC
	public int GetHyperBookPageTokenNum(uint bookID, int pageIdx) { }

	// RVA: 0x49187C0 Offset: 0x49187C0 VA: 0x49187C0
	public int GetMaximumTokenNum(uint bookID, int curPageIdx) { }

	// RVA: 0x4918984 Offset: 0x4918984 VA: 0x4918984
	public bool GetHyperBookPageItemBelongsTo(uint itemID, out uint bookID, out int pageIdx) { }

	// RVA: 0x4918C94 Offset: 0x4918C94 VA: 0x4918C94
	public uint[] GetVisibleHyperBookIDArray() { }

	// RVA: 0x49154E0 Offset: 0x49154E0 VA: 0x49154E0
	public void AutoExchangeRemainToken(uint bookID) { }

	// RVA: 0x49190D8 Offset: 0x49190D8 VA: 0x49190D8
	public void RequestExchangeBookUnlockToken(List<uint> bookIds, bool isAuto = false) { }

	// RVA: 0x4916794 Offset: 0x4916794 VA: 0x4916794
	public void RequestUnlockHyperBookHavingAllItems(uint bookId) { }

	// RVA: 0x4919314 Offset: 0x4919314 VA: 0x4919314
	public void RefreshRemainTokenForAllBooks() { }

	// RVA: 0x4919638 Offset: 0x4919638 VA: 0x4919638
	public uint[] GetVisibleSortedHyperBookIDArray() { }

	// RVA: 0x4919AEC Offset: 0x4919AEC VA: 0x4919AEC
	public bool GetHyperBookAwardList(uint bookID, out List<AwardDesc> awardDesc) { }

	// RVA: 0x4919D70 Offset: 0x4919D70 VA: 0x4919D70
	public bool GetHyperBookPageAward(uint bookID, int pageIdx, out AwardDesc awardDesc) { }

	// RVA: 0x4919EB4 Offset: 0x4919EB4 VA: 0x4919EB4
	public bool GetHyperBookOpenEndTimeByID(uint bookID) { }

	// RVA: 0x491A020 Offset: 0x491A020 VA: 0x491A020
	public bool GetHyperBookHiddenPageSpinProbability(uint bookID, int pageID, out string probability) { }

	// RVA: 0x491A1F8 Offset: 0x491A1F8 VA: 0x491A1F8
	public bool GetHyperBookUnlockGopos(uint bookID, out uint goPos, out string subGoPos) { }

	// RVA: 0x491A39C Offset: 0x491A39C VA: 0x491A39C
	public bool GetHyperBookObtainGoPos(uint bookID, out uint goPos, out string subGoPos) { }

	// RVA: 0x491A548 Offset: 0x491A548 VA: 0x491A548
	public bool CheckIsHyperBookItem(uint itemId) { }

	// RVA: 0x491A600 Offset: 0x491A600 VA: 0x491A600
	public void GotoHyperBook(uint itemId) { }

	// RVA: 0x4915148 Offset: 0x4915148 VA: 0x4915148
	private void UpdateBookUnlockAvailableRedTipsInternal(uint bookID) { }

	// RVA: 0x491A728 Offset: 0x491A728 VA: 0x491A728
	public void UpdateUnlockAvailableRedTips() { }

	// RVA: 0x4914CC0 Offset: 0x4914CC0 VA: 0x4914CC0
	private void UpdateUnlockRedtipsAfterUnlockSucess(uint bookID, int pageIdx) { }

	// RVA: 0x4913BC4 Offset: 0x4913BC4 VA: 0x4913BC4
	private void UpdateDrawRedTips(uint bookID, int remainNum, bool hiddenPageUnlocked = false) { }

	// RVA: 0x4915038 Offset: 0x4915038 VA: 0x4915038
	private void UpdateDrawRedTipsAfterUnlock(uint bookID, int remainNum) { }

	// RVA: 0x491A984 Offset: 0x491A984 VA: 0x491A984
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x491ABDC Offset: 0x491ABDC VA: 0x491ABDC
	private void <RequestExchangeBookUnlockToken>b__94_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x491AD78 Offset: 0x491AD78 VA: 0x491AD78
	private int <GetVisibleSortedHyperBookIDArray>b__97_0(uint bookA, uint bookB) { }

	// RVA: 0x491AE10 Offset: 0x491AE10 VA: 0x491AE10
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HyperBookState // TypeDefIndex: 26168
{

	// Fields
	public int value__; // 0x0
	public const UIModelHyperBook.HyperBookState Unknown = 0;
	public const UIModelHyperBook.HyperBookState NotFound = 1;
	public const UIModelHyperBook.HyperBookState BeforePre = 2;
	public const UIModelHyperBook.HyperBookState Pre = 3;
	public const UIModelHyperBook.HyperBookState Open = 4;
	public const UIModelHyperBook.HyperBookState Closed = 5;
	public const UIModelHyperBook.HyperBookState Hide = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HyperBookPageState // TypeDefIndex: 26169
{

	// Fields
	public int value__; // 0x0
	public const UIModelHyperBook.HyperBookPageState Unknown = 0;
	public const UIModelHyperBook.HyperBookPageState OutOfDate = 1;
	public const UIModelHyperBook.HyperBookPageState BookNotOwned = 2;
	public const UIModelHyperBook.HyperBookPageState AwardClaimed = 3;
	public const UIModelHyperBook.HyperBookPageState FirstLockedAvailable = 4;
	public const UIModelHyperBook.HyperBookPageState FirstLockedNotAvailable = 5;
	public const UIModelHyperBook.HyperBookPageState WaitForPrevious = 6;
	public const UIModelHyperBook.HyperBookPageState DrawAvailable = 7;
	public const UIModelHyperBook.HyperBookPageState DrawNotAvailable = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26170
{

	// Fields
	public static readonly UIModelHyperBook.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__95_0; // 0x8

	// Methods

	// RVA: 0x494F2C4 Offset: 0x494F2C4 VA: 0x494F2C4
	private static void .cctor() { }

	// RVA: 0x494F328 Offset: 0x494F328 VA: 0x494F328
	public void .ctor() { }

	// RVA: 0x494F330 Offset: 0x494F330 VA: 0x494F330
	internal void <RequestUnlockHyperBookHavingAllItems>b__95_0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 26171
{

	// Fields
	public UIModelHyperBook <>4__this; // 0x10
	public uint bookID; // 0x18

	// Methods

	// RVA: 0x494F334 Offset: 0x494F334 VA: 0x494F334
	public void .ctor() { }

	// RVA: 0x494F33C Offset: 0x494F33C VA: 0x494F33C
	internal void <RequestAutoUnlockOwnedPages>b__0(HttpErrorCode errorCode, object result) { }
}
