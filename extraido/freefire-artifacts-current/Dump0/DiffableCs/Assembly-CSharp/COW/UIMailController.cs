// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMailController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22680
{

	// Fields
	private UIMailView m_View; // 0x128
	private UIModelMail m_Model; // 0x130
	private MailTab m_CurrentTab; // 0x138
	private List<MailInfo> m_MailInfoList; // 0x140
	private List<MailDisplayData> m_MailDisplayList; // 0x148
	private List<MailInfo> m_NoticeInfoList; // 0x150
	private List<MailInfo> m_SystemInfoList; // 0x158
	private int m_CurrentIndex; // 0x160
	private MailInfo m_CurrentMailInfo; // 0x168
	private ulong m_CurrentMailId; // 0x170
	private List<MailInfo> m_ShouldUpdateMail; // 0x178
	private List<MailInfo> m_ShouldDelayUpdateMail; // 0x180
	private SpecialMailData m_CurrentSpecialMail; // 0x188
	private bool m_SpecialMailDetailShown; // 0x190
	private uint m_CurrentSpecialTabID; // 0x194
	private List<ReportMailInfo> m_ReportMailInfoList; // 0x198
	private int m_CurrentReportIndex; // 0x1A0
	private ReportMailInfo m_CurrentReportMailInfo; // 0x1A8
	private ulong m_CurrentReportMailId; // 0x1B0
	private List<ReportMailInfo> m_ShouldUpdateReportMail; // 0x1B8
	private List<ReportMailInfo> m_ShouldDelayUpdateReportMail; // 0x1C0
	private UIMailReportReasonItemController m_UIMailReportReason; // 0x1C8
	private Action m_ActionOnActive; // 0x1D0
	private UIMallV2IntimacyProfileInfoController m_GiftMailCallsignCtrl; // 0x1D8
	private FriendInfo m_GiftMailSenderInfo; // 0x1E0
	private UIStandardItemMAXBController m_GiftMailItemCtrl; // 0x1E8
	private const int MailNoRewardBottom = 20;
	private const int MailRewardBottom = 140;
	private const string GoPosToRelationShipLabelKey = "T_38_AG_BUDDY_MAIL";
	private const string GoPosToCreditReportKey = "T_41_WCL_CREDITPENALTY_MAILGOPOS";
	private const string GoPosToTournamentKey = "T_51_ZF_ESPORTS_TOURNAMENT_JOIN_TEAM";
	private string mainReasons; // 0x1F0
	private string matchTimeStamp; // 0x1F8
	private string reportTimeStamp; // 0x200
	private bool outGameFlg; // 0x208
	private List<uint> m_ReportTypeLists; // 0x210
	private uint m_GoPos; // 0x218
	private string m_subGoPos; // 0x220
	private ReportFeedbackMailData m_ReportFeedbackMailData; // 0x228
	private bool m_PageOpening; // 0x230
	private uint m_GoPosSpecialMailId; // 0x234
	private Coroutine m_DelayCreateCoroutine; // 0x238
	private UIMailTopTabController m_MailTopTabController; // 0x240

	// Properties
	private UIMailTopTabController MailTopTabController { get; }

	// Methods

	// RVA: 0x3BECB88 Offset: 0x3BECB88 VA: 0x3BECB88
	private UIMailTopTabController get_MailTopTabController() { }

	// RVA: 0x3BECCD0 Offset: 0x3BECCD0 VA: 0x3BECCD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BECD7C Offset: 0x3BECD7C VA: 0x3BECD7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BEDA88 Offset: 0x3BEDA88 VA: 0x3BEDA88 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3BEDD0C Offset: 0x3BEDD0C VA: 0x3BEDD0C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3BEDDA4 Offset: 0x3BEDDA4 VA: 0x3BEDDA4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3BEE93C Offset: 0x3BEE93C VA: 0x3BEE93C
	private void OnReceiveAllBtnClick() { }

	// RVA: 0x3BEEE28 Offset: 0x3BEEE28 VA: 0x3BEEE28
	private void OnDeleteAllBtnClick() { }

	// RVA: 0x3BEF904 Offset: 0x3BEF904 VA: 0x3BEF904
	private void OnRejectBtnClick() { }

	// RVA: 0x3BEFAF8 Offset: 0x3BEFAF8 VA: 0x3BEFAF8
	public void SelectMail(uint type) { }

	// RVA: 0x3BEFE2C Offset: 0x3BEFE2C VA: 0x3BEFE2C
	private void OnAcceptBtnClick() { }

	// RVA: 0x3BEFF1C Offset: 0x3BEFF1C VA: 0x3BEFF1C
	private void OnReceiveBtnClick() { }

	// RVA: 0x3BF014C Offset: 0x3BF014C VA: 0x3BF014C
	private void OnOpenBtnClick() { }

	// RVA: 0x3BF02B4 Offset: 0x3BF02B4 VA: 0x3BF02B4
	private void OnClickGoToCreditButton() { }

	// RVA: 0x3BF0408 Offset: 0x3BF0408 VA: 0x3BF0408
	private void OnClickGoPosBtn() { }

	// RVA: 0x3BECBFC Offset: 0x3BECBFC VA: 0x3BECBFC
	private void UrgentCreateTopTab() { }

	[IteratorStateMachine]
	// RVA: 0x3BED9D4 Offset: 0x3BED9D4 VA: 0x3BED9D4
	private IEnumerator DelayCreateTopTab() { }

	// RVA: 0x3BF0938 Offset: 0x3BF0938 VA: 0x3BF0938
	private void CreateMailTopTab() { }

	// RVA: 0x3BF0B20 Offset: 0x3BF0B20 VA: 0x3BF0B20
	public void ChangeTab(MailTab tab, uint specialTabID = 0) { }

	// RVA: 0x3BF0234 Offset: 0x3BF0234 VA: 0x3BF0234
	public void ShowGetGiftPanel(MailInfo mailInfo) { }

	// RVA: 0x3BF0C7C Offset: 0x3BF0C7C VA: 0x3BF0C7C
	private void OnDeleteBtnClick() { }

	// RVA: 0x3BEF968 Offset: 0x3BEF968 VA: 0x3BEF968
	public void SetMailStatus(EMail.Status status) { }

	// RVA: 0x3BEFFC8 Offset: 0x3BEFFC8 VA: 0x3BEFFC8
	public void SetReportMailStatus(EMail.Status status) { }

	// RVA: 0x3BED830 Offset: 0x3BED830 VA: 0x3BED830
	private void SetMailContentBtnStatus(bool del = true, bool rec = false, bool acc = false, bool rej = false, bool open = false, bool gotoHistoryDetail = false) { }

	// RVA: 0x3BF1040 Offset: 0x3BF1040 VA: 0x3BF1040
	private void GotoHistoryDetail() { }

	// RVA: 0x3BF1118 Offset: 0x3BF1118 VA: 0x3BF1118
	private void UpdateMailView(int value, int value1) { }

	// RVA: 0x3BF508C Offset: 0x3BF508C VA: 0x3BF508C
	private void ShowSpecialMail(SpecialMailData mail) { }

	// RVA: 0x3BF63FC Offset: 0x3BF63FC VA: 0x3BF63FC
	private void SetCDNContent() { }

	// RVA: 0x3BF895C Offset: 0x3BF895C VA: 0x3BF895C
	private void OnCDNContentBtnClick() { }

	// RVA: 0x3BF6688 Offset: 0x3BF6688 VA: 0x3BF6688
	private void SetButtonStateByMailType() { }

	// RVA: 0x3BF53DC Offset: 0x3BF53DC VA: 0x3BF53DC
	private void RefreshBatchOperationBtns() { }

	// RVA: 0x3BEDF48 Offset: 0x3BEDF48 VA: 0x3BEDF48
	private void RefreshRewardData() { }

	// RVA: 0x3BF8B18 Offset: 0x3BF8B18 VA: 0x3BF8B18
	private void SetMailGrid(UIGrid grid, MailAttachment attachment, EMail.Status status, bool includeExchangeAwards = false) { }

	// RVA: 0x3BF88B4 Offset: 0x3BF88B4 VA: 0x3BF88B4
	private void SetRewardContainerActive(bool active) { }

	// RVA: 0x3BF8E24 Offset: 0x3BF8E24 VA: 0x3BF8E24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BF8FC8 Offset: 0x3BF8FC8 VA: 0x3BF8FC8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3BF9080 Offset: 0x3BF9080 VA: 0x3BF9080 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BF9D5C Offset: 0x3BF9D5C VA: 0x3BF9D5C
	private void CheckIfPopupRewards(object[] objects) { }

	// RVA: 0x3BFA094 Offset: 0x3BFA094 VA: 0x3BFA094
	private void CheckIfPopupRewardsReport(object[] objects) { }

	// RVA: 0x3BF0B9C Offset: 0x3BF0B9C VA: 0x3BF0B9C
	private void GetMailRefreshUIData() { }

	[IteratorStateMachine]
	// RVA: 0x3BFA66C Offset: 0x3BFA66C VA: 0x3BFA66C
	private IEnumerator GetMailRefreshUIDataDelay() { }

	// RVA: 0x3BFA718 Offset: 0x3BFA718 VA: 0x3BFA718
	private void GetMailRefreshUIDataImmediately() { }

	// RVA: 0x3BFB8E4 Offset: 0x3BFB8E4 VA: 0x3BFB8E4
	private void BuildMailDisplayList(bool sorted) { }

	// RVA: 0x3BFC0CC Offset: 0x3BFC0CC VA: 0x3BFC0CC
	private void AddMailDisplayData(List<MailDisplayData> mails, MailInfo mail, SpecialMailData specialMail) { }

	// RVA: 0x3BF9BC8 Offset: 0x3BF9BC8 VA: 0x3BF9BC8
	private void RefreshTabs(MailTab tab, uint specialTabID) { }

	// RVA: 0x3BF9EA8 Offset: 0x3BF9EA8 VA: 0x3BF9EA8
	private void ReadMailRefreshUIData(object[] objects) { }

	// RVA: 0x3BFA1E8 Offset: 0x3BFA1E8 VA: 0x3BFA1E8
	private void ReadReportMailRefreshUIData(object[] objects) { }

	// RVA: 0x3BFC56C Offset: 0x3BFC56C VA: 0x3BFC56C
	private void SelectMailItem(int index) { }

	// RVA: 0x3BFBF10 Offset: 0x3BFBF10 VA: 0x3BFBF10
	private void LogAutoOpenSpecialMail(int index) { }

	// RVA: 0x3BFC444 Offset: 0x3BFC444 VA: 0x3BFC444
	private void SelectReportMailItem(int index) { }

	// RVA: 0x3BFBD48 Offset: 0x3BFBD48 VA: 0x3BFBD48
	private void RefreshMailUI(bool show) { }

	// RVA: 0x3BFC6A0 Offset: 0x3BFC6A0 VA: 0x3BFC6A0 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BFC78C Offset: 0x3BFC78C VA: 0x3BFC78C Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3BFC86C Offset: 0x3BFC86C VA: 0x3BFC86C Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3BF68C0 Offset: 0x3BF68C0 VA: 0x3BF68C0
	private void RefreshReportMailView() { }

	// RVA: 0x3BFCC74 Offset: 0x3BFCC74 VA: 0x3BFCC74
	private void RefreshReportGoPosBtn(ReportFeedbackMailData data) { }

	// RVA: 0x3BFCE8C Offset: 0x3BFCE8C VA: 0x3BFCE8C
	private void OnReportGoPosBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x3BFCDB4 Offset: 0x3BFCDB4 VA: 0x3BFCDB4
	private IEnumerator tReasonTableReposition(bool isReportHack, bool isRankCreditPunish) { }

	// RVA: 0x3BF5BB0 Offset: 0x3BF5BB0 VA: 0x3BF5BB0
	private void SetMailContentText(string text) { }

	// RVA: 0x3BF5F00 Offset: 0x3BF5F00 VA: 0x3BF5F00
	private void SetMailContextTextWithSpritesMixed(string text, string[] spriteNames) { }

	// RVA: 0x3BF5E68 Offset: 0x3BF5E68 VA: 0x3BF5E68
	private void SetGiftMailMessageText(string text) { }

	// RVA: 0x3BF62B0 Offset: 0x3BF62B0 VA: 0x3BF62B0
	private string GetRareColorItemText(CSSharedItemData itemData, string text) { }

	// RVA: 0x3BFC8DC Offset: 0x3BFC8DC VA: 0x3BFC8DC
	private string FixRichTextToBlack(string str) { }

	// RVA: 0x3BFC9D8 Offset: 0x3BFC9D8 VA: 0x3BFC9D8
	private string GetMainReason(uint reason) { }

	// RVA: 0x3BF5C94 Offset: 0x3BF5C94 VA: 0x3BF5C94
	private void RefreshGiftMailAddFriendBtn() { }

	// RVA: 0x3BFCF5C Offset: 0x3BFCF5C VA: 0x3BFCF5C
	private void OnClickGiftMailAddFriendBtn() { }

	// RVA: 0x3BFD138 Offset: 0x3BFD138 VA: 0x3BFD138
	private void OnClickApplyJoinClan() { }

	// RVA: 0x3BFD238 Offset: 0x3BFD238 VA: 0x3BFD238
	private void RefreshCallsignView() { }

	// RVA: 0x3BFD408 Offset: 0x3BFD408 VA: 0x3BFD408
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x3BFD608 Offset: 0x3BFD608 VA: 0x3BFD608
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BFD8F0 Offset: 0x3BFD8F0 VA: 0x3BFD8F0
	private bool <OnDeleteAllBtnClick>b__51_0(MailInfo a) { }

	[CompilerGenerated]
	// RVA: 0x3BFD90C Offset: 0x3BFD90C VA: 0x3BFD90C
	private void <OnDeleteAllBtnClick>b__51_1() { }

	[CompilerGenerated]
	// RVA: 0x3BFD980 Offset: 0x3BFD980 VA: 0x3BFD980
	private bool <OnDeleteAllBtnClick>b__51_3(MailInfo a) { }

	[CompilerGenerated]
	// RVA: 0x3BFD99C Offset: 0x3BFD99C VA: 0x3BFD99C
	private void <OnDeleteAllBtnClick>b__51_4() { }

	[CompilerGenerated]
	// RVA: 0x3BFDA10 Offset: 0x3BFDA10 VA: 0x3BFDA10
	private void <OnDeleteAllBtnClick>b__51_5() { }

	[CompilerGenerated]
	// RVA: 0x3BFDC68 Offset: 0x3BFDC68 VA: 0x3BFDC68
	private bool <OnDeleteAllBtnClick>b__51_6(ReportMailInfo a) { }

	[CompilerGenerated]
	// RVA: 0x3BFDC84 Offset: 0x3BFDC84 VA: 0x3BFDC84
	private void <OnDeleteAllBtnClick>b__51_7() { }

	[CompilerGenerated]
	// RVA: 0x3BFDCF8 Offset: 0x3BFDCF8 VA: 0x3BFDCF8
	private void <OnDeleteAllBtnClick>b__51_8() { }

	[CompilerGenerated]
	// RVA: 0x3BFDD24 Offset: 0x3BFDD24 VA: 0x3BFDD24
	private bool <OnDataChanged>b__80_0(SpecialMailData mail) { }

	[CompilerGenerated]
	// RVA: 0x3BFDD54 Offset: 0x3BFDD54 VA: 0x3BFDD54
	private bool <OnDataChanged>b__80_1(SpecialMailData mail) { }

	[CompilerGenerated]
	// RVA: 0x3BFDD84 Offset: 0x3BFDD84 VA: 0x3BFDD84
	private bool <GetMailRefreshUIDataImmediately>b__85_0(MailDisplayData item) { }

	[CompilerGenerated]
	// RVA: 0x3BFDDC8 Offset: 0x3BFDDC8 VA: 0x3BFDDC8
	private bool <ReadReportMailRefreshUIData>b__90_0(ReportMailInfo a) { }

	// RVA: 0x3BFDDEC Offset: 0x3BFDDEC VA: 0x3BFDDEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BFDDF4 Offset: 0x3BFDDF4 VA: 0x3BFDDF4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3BFDDFC Offset: 0x3BFDDFC VA: 0x3BFDDFC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3BFDE04 Offset: 0x3BFDE04 VA: 0x3BFDE04
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3BFDE0C Offset: 0x3BFDE0C VA: 0x3BFDE0C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3BFDE14 Offset: 0x3BFDE14 VA: 0x3BFDE14
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 22674
{

	// Fields
	public List<uint> specialMailIDs; // 0x10
	public UIMailController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C120F0 Offset: 0x3C120F0 VA: 0x3C120F0
	public void .ctor() { }

	// RVA: 0x3C120F8 Offset: 0x3C120F8 VA: 0x3C120F8
	internal void <OnDeleteAllBtnClick>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 22675
{

	// Fields
	public uint type; // 0x10

	// Methods

	// RVA: 0x3C12398 Offset: 0x3C12398 VA: 0x3C12398
	public void .ctor() { }

	// RVA: 0x3C123A0 Offset: 0x3C123A0 VA: 0x3C123A0
	internal bool <SelectMail>b__0(MailInfo mail) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 22676
{

	// Fields
	public UIMailController <>4__this; // 0x10
	public EMail.Status type; // 0x18
	public bool isBatchOp; // 0x1C
	public Predicate<MailDisplayData> <>9__1; // 0x20
	public Predicate<MailInfo> <>9__2; // 0x28
	public Predicate<MailInfo> <>9__3; // 0x30

	// Methods

	// RVA: 0x3C123D8 Offset: 0x3C123D8 VA: 0x3C123D8
	public void .ctor() { }

	// RVA: 0x3C123E0 Offset: 0x3C123E0 VA: 0x3C123E0
	internal void <ReadMailRefreshUIData>b__0() { }

	// RVA: 0x3C13124 Offset: 0x3C13124 VA: 0x3C13124
	internal bool <ReadMailRefreshUIData>b__1(MailDisplayData item) { }

	// RVA: 0x3C13180 Offset: 0x3C13180 VA: 0x3C13180
	internal bool <ReadMailRefreshUIData>b__2(MailInfo a) { }

	// RVA: 0x3C131B0 Offset: 0x3C131B0 VA: 0x3C131B0
	internal bool <ReadMailRefreshUIData>b__3(MailInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCreateTopTab>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22677
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMailController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C131E0 Offset: 0x3C131E0 VA: 0x3C131E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C1320C Offset: 0x3C1320C VA: 0x3C1320C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C13210 Offset: 0x3C13210 VA: 0x3C13210 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C132A4 Offset: 0x3C132A4 VA: 0x3C132A4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C132AC Offset: 0x3C132AC VA: 0x3C132AC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C132EC Offset: 0x3C132EC VA: 0x3C132EC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetMailRefreshUIDataDelay>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22678
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMailController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C132F4 Offset: 0x3C132F4 VA: 0x3C132F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C13320 Offset: 0x3C13320 VA: 0x3C13320 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C13324 Offset: 0x3C13324 VA: 0x3C13324 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C133A8 Offset: 0x3C133A8 VA: 0x3C133A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C133B0 Offset: 0x3C133B0 VA: 0x3C133B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C133F0 Offset: 0x3C133F0 VA: 0x3C133F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <tReasonTableReposition>d__101 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22679
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMailController <>4__this; // 0x20
	public bool isReportHack; // 0x28
	public bool isRankCreditPunish; // 0x29

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C133F8 Offset: 0x3C133F8 VA: 0x3C133F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C13424 Offset: 0x3C13424 VA: 0x3C13424 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C13428 Offset: 0x3C13428 VA: 0x3C13428 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C13C6C Offset: 0x3C13C6C VA: 0x3C13C6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C13C74 Offset: 0x3C13C74 VA: 0x3C13C74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C13CB4 Offset: 0x3C13CB4 VA: 0x3C13CB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
