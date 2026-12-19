// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelMail : UIBaseModel // TypeDefIndex: 26506
{

	// Fields
	public const string ANNUAL_KOL_MAIL_TITLE_KEY = "T_56_CY_V_MAIL_TITLE";
	private const string ANNUAL_KOL_MAIL_GLOBAL_KEY = "T_56_CY_V_MAIL_CONTENT_GLOBAL";
	private const string ANNUAL_KOL_MAIL_REGION_KEY = "T_56_CY_V_MAIL_CONTENT_REGION";
	private readonly Dictionary<ulong, ulong> m_AnnualKOLMailExpireTimes; // 0x20
	private const string READ_MAIL_KEY = "READ_MAIL";
	private const string READ_REPORT_MAIL_KEY = "READ_REPORT_MAIL";
	public const uint SpecialMailNoticeTabID = 0;
	public static readonly int MAX_MAIL_SHOW; // 0x0
	public static readonly int MAIL_EXPIRE_DAYS; // 0x4
	public static readonly int MAX_REPORT_MAIL_SHOW; // 0x8
	public static readonly int MAIL_REPORT_EXPIRE_DAYS; // 0xC
	public const uint PropID_GetMailRetOK = 2;
	public const uint PropID_GetMailRetFail = 4;
	public const uint PropID_ReadMailRetOK = 8;
	public const uint PropID_ReadMailRetFail = 16;
	public const uint PropID_GetReportMailRetOK = 32;
	public const uint PropID_GetReportMailRetFail = 64;
	public const uint PropID_ReadReportMailRetOK = 128;
	public const uint PropID_ReadReportMailRetFail = 256;
	[CompilerGenerated]
	private bool <HasNewMail>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <HasNewReportMail>k__BackingField; // 0x29
	[CompilerGenerated]
	private int <NewMailCount>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <NewReportMailCount>k__BackingField; // 0x30
	private string m_ReportMatchTime; // 0x38
	private string m_ReportMainReasons; // 0x40
	private List<uint> m_ReportTypeLists; // 0x48
	private List<MailInfo> m_CachedMailInfoList; // 0x50
	private List<MailInfo> m_ShowMailInfoList; // 0x58
	private List<MailInfo> m_NoReciveGiftMailList; // 0x60
	private List<MailInfo> m_LocalMailList; // 0x68
	private List<ReportMailInfo> m_CachedReportMailInfoList; // 0x70
	private List<ReportMailInfo> m_ShowReportMailInfoList; // 0x78
	private List<IGameAssistItemData> m_MailAssistDataList; // 0x80
	private List<SpecialMailData> m_CachedSpecialMailList; // 0x88
	private Dictionary<uint, List<SpecialMailData>> m_ShowSpecialMailLists; // 0x90
	private HashSet<string> m_ReadMailIDs; // 0x98
	private HashSet<string> m_CurrentMailIDs; // 0xA0
	private HashSet<string> m_ReadReportMailIDs; // 0xA8
	private HashSet<string> m_CurrentReportMailIDs; // 0xB0
	private Dictionary<uint, SpecialMailData> m_SpecialMailDict; // 0xB8
	private List<SpecialMailTabData> m_SpecialMailTabs; // 0xC0
	private string m_SpecialMailStateKey; // 0xC8
	public const string PREF_SUBSCRIPTION_RENEWAL_MAIL = "Subscription_RenewalMail_{0}";

	// Properties
	public bool HasNewMail { get; set; }
	public bool HasNewReportMail { get; set; }
	public int NewMailCount { get; set; }
	public int NewReportMailCount { get; set; }

	// Methods

	// RVA: 0x4A48034 Offset: 0x4A48034 VA: 0x4A48034 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x4A48094 Offset: 0x4A48094 VA: 0x4A48094
	public bool get_HasNewMail() { }

	[CompilerGenerated]
	// RVA: 0x4A4809C Offset: 0x4A4809C VA: 0x4A4809C
	public void set_HasNewMail(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A480A4 Offset: 0x4A480A4 VA: 0x4A480A4
	public bool get_HasNewReportMail() { }

	[CompilerGenerated]
	// RVA: 0x4A480AC Offset: 0x4A480AC VA: 0x4A480AC
	public void set_HasNewReportMail(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4A480B4 Offset: 0x4A480B4 VA: 0x4A480B4
	public int get_NewMailCount() { }

	[CompilerGenerated]
	// RVA: 0x4A480BC Offset: 0x4A480BC VA: 0x4A480BC
	public void set_NewMailCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x4A480C4 Offset: 0x4A480C4 VA: 0x4A480C4
	public int get_NewReportMailCount() { }

	[CompilerGenerated]
	// RVA: 0x4A480CC Offset: 0x4A480CC VA: 0x4A480CC
	public void set_NewReportMailCount(int value) { }

	// RVA: 0x4A480D4 Offset: 0x4A480D4 VA: 0x4A480D4
	public List<MailInfo> GetMailInfoList(bool sorted = true) { }

	// RVA: 0x4A4814C Offset: 0x4A4814C VA: 0x4A4814C
	private void FillShowMailInfoList() { }

	// RVA: 0x4A48438 Offset: 0x4A48438 VA: 0x4A48438
	private static ulong GetDisplayMailID(MailDisplayData data) { }

	// RVA: 0x4A484BC Offset: 0x4A484BC VA: 0x4A484BC
	public int CompareDisplayMails(MailDisplayData a, MailDisplayData b) { }

	// RVA: 0x4A48880 Offset: 0x4A48880 VA: 0x4A48880
	public List<ReportMailInfo> GetReportMailInfoList(bool sorted = true) { }

	// RVA: 0x4A48B60 Offset: 0x4A48B60 VA: 0x4A48B60
	public List<MailInfo> GetNoReciveGiftMailList() { }

	// RVA: 0x4A48D74 Offset: 0x4A48D74 VA: 0x4A48D74 Slot: 4
	public override void Init() { }

	// RVA: 0x4A48F68 Offset: 0x4A48F68 VA: 0x4A48F68 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4A48FCC Offset: 0x4A48FCC VA: 0x4A48FCC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A494EC Offset: 0x4A494EC VA: 0x4A494EC
	public void RequestMailList(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A49BD8 Offset: 0x4A49BD8 VA: 0x4A49BD8
	private void CacheAnnualKOLMailExpireTime(MailInfo mail) { }

	// RVA: 0x4A49DC4 Offset: 0x4A49DC4 VA: 0x4A49DC4
	public string GetAnnualKOLMailContent(MailInfo mail, string fallbackContent) { }

	// RVA: 0x4A49AE8 Offset: 0x4A49AE8 VA: 0x4A49AE8
	private EAnnouncement.PhoneQuality GetPhoneQuality() { }

	// RVA: 0x4A49FC8 Offset: 0x4A49FC8 VA: 0x4A49FC8
	public void RequestReportMailList(uint httpOp = 0, LoadingType loadingType = 0) { }

	// RVA: 0x4A4A234 Offset: 0x4A4A234 VA: 0x4A4A234
	private void InitMailDataToAssist(List<MailInfo> infoList, bool needRefreshAssistView, bool needUpdateAssistData) { }

	// RVA: 0x4A4A7CC Offset: 0x4A4A7CC VA: 0x4A4A7CC
	public void AddMailDataToAssist(bool needRefreshAssistView, bool needUpdateAssistData) { }

	// RVA: 0x4A48354 Offset: 0x4A48354 VA: 0x4A48354
	private void SortMailList(List<MailInfo> list) { }

	// RVA: 0x4A48A7C Offset: 0x4A48A7C VA: 0x4A48A7C
	private void SortReportMailList(List<ReportMailInfo> list) { }

	// RVA: 0x4A4A91C Offset: 0x4A4A91C VA: 0x4A4A91C
	public void SetMailStatus(EMail.Status status, MailInfo mailInfo, bool isFriendGift = false, uint receiveGiftSource = 0) { }

	// RVA: 0x4A4AD00 Offset: 0x4A4AD00 VA: 0x4A4AD00
	public void RequestReadMail(List<MailInfo> mails, EMail.Status status, bool isBatchOp, bool isFriendGift = false, uint receiveGiftSource = 0, bool needRefreshAssist = false) { }

	// RVA: 0x4A4B59C Offset: 0x4A4B59C VA: 0x4A4B59C
	public void RequestReadReportMail(List<ReportMailInfo> mails, EMail.Status status, bool isBatchOp) { }

	// RVA: 0x4A4B920 Offset: 0x4A4B920 VA: 0x4A4B920
	public void ProcessSpecialMailDescs(List<SpecialMailDesc> descs) { }

	// RVA: 0x4A4C284 Offset: 0x4A4C284 VA: 0x4A4C284
	private bool IsSpecialMailAvailable(SpecialMailData mail) { }

	// RVA: 0x4A4C370 Offset: 0x4A4C370 VA: 0x4A4C370
	public List<SpecialMailTabData> GetSpecialMailTabs() { }

	// RVA: 0x4A4C458 Offset: 0x4A4C458 VA: 0x4A4C458
	public List<SpecialMailData> GetSpecialMailList(uint tabID) { }

	// RVA: 0x4A498B8 Offset: 0x4A498B8 VA: 0x4A498B8
	public void RefreshMailDisplayLists() { }

	// RVA: 0x4A4C5AC Offset: 0x4A4C5AC VA: 0x4A4C5AC
	public void FillShowSpecialMailLists() { }

	[IDTag(1)]
	// RVA: 0x4A4C878 Offset: 0x4A4C878 VA: 0x4A4C878
	public bool HasUnreadSpecialMail() { }

	[IDTag(0)]
	// RVA: 0x4A4C984 Offset: 0x4A4C984 VA: 0x4A4C984
	public bool HasUnreadSpecialMail(uint tabID) { }

	// RVA: 0x4A4CB28 Offset: 0x4A4CB28 VA: 0x4A4CB28
	public void SetSpecialMailRead(uint id) { }

	// RVA: 0x4A4CC8C Offset: 0x4A4CC8C VA: 0x4A4CC8C
	public void DeleteSpecialMails(List<uint> ids, bool notice, bool isBatchOp) { }

	// RVA: 0x4A49348 Offset: 0x4A49348 VA: 0x4A49348
	private void ClearSpecialMails() { }

	// RVA: 0x4A4D288 Offset: 0x4A4D288 VA: 0x4A4D288
	public string GetSpecialMailText(string text) { }

	// RVA: 0x4A4D590 Offset: 0x4A4D590 VA: 0x4A4D590
	public string GetSpecialMailImageUrl(string url) { }

	// RVA: 0x4A4D6E8 Offset: 0x4A4D6E8 VA: 0x4A4D6E8
	public string GetSpecialMailStoreUrl(SpecialMailData mail) { }

	// RVA: 0x4A4D880 Offset: 0x4A4D880 VA: 0x4A4D880
	public void AddLocalMail(List<MailInfo> localMails) { }

	// RVA: 0x4A4E034 Offset: 0x4A4E034 VA: 0x4A4E034
	public void AddSubscriptionLocalMail(List<MailInfo> localMails) { }

	// RVA: 0x4A4E39C Offset: 0x4A4E39C VA: 0x4A4E39C
	private void RemoveSubscriptionLocalMails() { }

	// RVA: 0x4A4E784 Offset: 0x4A4E784 VA: 0x4A4E784
	public static bool IsLocalMailType(uint mailType) { }

	// RVA: 0x4A4E704 Offset: 0x4A4E704 VA: 0x4A4E704
	private static string GetLocalMailId(MailInfo mailInfo) { }

	// RVA: 0x4A4E7E8 Offset: 0x4A4E7E8 VA: 0x4A4E7E8
	public void DeleteLocallMail(List<MailInfo> deleteMails, bool notice, bool isBatchOp) { }

	// RVA: 0x4A4DC1C Offset: 0x4A4DC1C VA: 0x4A4DC1C
	public void ProcessLocalMail() { }

	[IDTag(0)]
	// RVA: 0x4A4EE18 Offset: 0x4A4EE18 VA: 0x4A4EE18
	public void CheckIfPopupRewards(EMail.Status type, List<ExchangedAward> exchangedAwards, AwardData awardData, ExchangeChangeData changeData) { }

	[IDTag(2)]
	// RVA: 0x4A4F13C Offset: 0x4A4F13C VA: 0x4A4F13C
	public void CheckIfPopupRewards(EMail.Status type, CSReadReportMailRes readMailRes) { }

	[IDTag(1)]
	// RVA: 0x4A4F1D8 Offset: 0x4A4F1D8 VA: 0x4A4F1D8
	public void CheckIfPopupRewards(EMail.Status type, CSReadMailRes readMailRes) { }

	[IDTag(1)]
	// RVA: 0x4A4A708 Offset: 0x4A4A708 VA: 0x4A4A708
	public bool IsMailRead(ulong id) { }

	[IDTag(0)]
	// RVA: 0x4A48730 Offset: 0x4A48730 VA: 0x4A48730
	public bool IsMailRead(MailInfo mailInfo) { }

	// RVA: 0x4A4F274 Offset: 0x4A4F274 VA: 0x4A4F274
	public bool IsReportMailRead(ulong id) { }

	[IDTag(0)]
	// RVA: 0x4A4DF70 Offset: 0x4A4DF70 VA: 0x4A4DF70
	public void SetMailRead(ulong id) { }

	[IDTag(1)]
	// RVA: 0x4A4E5AC Offset: 0x4A4E5AC VA: 0x4A4E5AC
	public void SetMailRead(MailInfo mailInfo) { }

	// RVA: 0x4A4F338 Offset: 0x4A4F338 VA: 0x4A4F338
	public void SetReportMailRead(ulong id) { }

	// RVA: 0x4A4F404 Offset: 0x4A4F404 VA: 0x4A4F404
	public void RemoveMailRead(ulong id) { }

	// RVA: 0x4A4F4C8 Offset: 0x4A4F4C8 VA: 0x4A4F4C8
	public void RemoveReportMailRead(ulong id) { }

	// RVA: 0x4A4F594 Offset: 0x4A4F594 VA: 0x4A4F594
	public void UpdateMailRead() { }

	// RVA: 0x4A4F620 Offset: 0x4A4F620 VA: 0x4A4F620
	public void UpdateReportMailRead() { }

	// RVA: 0x4A491E0 Offset: 0x4A491E0 VA: 0x4A491E0
	public void SaveMailRead() { }

	// RVA: 0x4A4F6B4 Offset: 0x4A4F6B4 VA: 0x4A4F6B4
	public bool HasUnreadMail() { }

	// RVA: 0x4A4F87C Offset: 0x4A4F87C VA: 0x4A4F87C
	public bool HasUnreadNoticeMail() { }

	// RVA: 0x4A4FAD8 Offset: 0x4A4FAD8 VA: 0x4A4FAD8
	public bool HasUnreadSystemMail() { }

	// RVA: 0x4A4FD20 Offset: 0x4A4FD20 VA: 0x4A4FD20
	public bool HasUnreadReportMail() { }

	// RVA: 0x4A4FF48 Offset: 0x4A4FF48 VA: 0x4A4FF48
	public bool HasClaimableMail() { }

	// RVA: 0x4A501B8 Offset: 0x4A501B8 VA: 0x4A501B8
	public bool HasClaimableNoticeMail() { }

	// RVA: 0x4A50448 Offset: 0x4A50448 VA: 0x4A50448
	public bool HasClaimableSystemMail() { }

	// RVA: 0x4A506DC Offset: 0x4A506DC VA: 0x4A506DC
	public bool HasNewMailNtf() { }

	// RVA: 0x4A50784 Offset: 0x4A50784 VA: 0x4A50784
	public void SetSelectedReportMailAppealInfoToWebView(string mathTime, string mainReasons, List<uint> reportTypeLists) { }

	// RVA: 0x4A50830 Offset: 0x4A50830 VA: 0x4A50830
	public string GetSelectedReportMailAppealInfoToWebView() { }

	// RVA: 0x4A50B04 Offset: 0x4A50B04 VA: 0x4A50B04
	public string ConvertAwardToString(AwardData awardData) { }

	// RVA: 0x4A5123C Offset: 0x4A5123C VA: 0x4A5123C
	public bool ConditionHasAttachmentMail(MailInfo mail) { }

	// RVA: 0x4A5133C Offset: 0x4A5133C VA: 0x4A5133C
	public bool CheckAttachmentNotNull(MailAttachment attachment) { }

	// RVA: 0x4A515E0 Offset: 0x4A515E0 VA: 0x4A515E0
	public static bool IsExchangeAwardsMailType(uint mailType) { }

	// RVA: 0x4A513D8 Offset: 0x4A513D8 VA: 0x4A513D8
	private bool CheckMailExchangeAwards(MailInfo mail) { }

	// RVA: 0x4A5163C Offset: 0x4A5163C VA: 0x4A5163C
	public bool CheckMailHasAward(MailInfo mail) { }

	// RVA: 0x4A516E8 Offset: 0x4A516E8 VA: 0x4A516E8
	public List<BaseItemInfo> GetMailAttachmentItems(MailAttachment attachment, bool includeExchangeAwards) { }

	// RVA: 0x4A51AB4 Offset: 0x4A51AB4 VA: 0x4A51AB4
	public string GetMailAttachmentFirstItemName(MailInfo mailInfo) { }

	// RVA: 0x4A5013C Offset: 0x4A5013C VA: 0x4A5013C
	public bool ConditionRecevableMail(MailInfo mail) { }

	// RVA: 0x4A51C38 Offset: 0x4A51C38 VA: 0x4A51C38
	public bool ConditionProcessableMail(MailInfo mail) { }

	// RVA: 0x4A51D30 Offset: 0x4A51D30 VA: 0x4A51D30
	public bool ConditionDeletableMail(MailInfo mail) { }

	// RVA: 0x4A51DAC Offset: 0x4A51DAC VA: 0x4A51DAC
	public bool ConditionRecevableReportMail(ReportMailInfo mail) { }

	// RVA: 0x4A51E08 Offset: 0x4A51E08 VA: 0x4A51E08
	public bool ConditionProcessableReportMail(ReportMailInfo mail) { }

	// RVA: 0x4A51E64 Offset: 0x4A51E64 VA: 0x4A51E64
	public bool ConditionDeletableReportMail(ReportMailInfo mail) { }

	// RVA: 0x4A51F18 Offset: 0x4A51F18 VA: 0x4A51F18
	public string MakeUrl(string url) { }

	// RVA: 0x4A520A4 Offset: 0x4A520A4 VA: 0x4A520A4
	public void .ctor() { }

	// RVA: 0x4A52534 Offset: 0x4A52534 VA: 0x4A52534
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4A5266C Offset: 0x4A5266C VA: 0x4A5266C
	private void <RequestReportMailList>b__65_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A52AA0 Offset: 0x4A52AA0 VA: 0x4A52AA0
	private int <SortMailList>b__68_0(MailInfo a, MailInfo b) { }

	[CompilerGenerated]
	// RVA: 0x4A52BA4 Offset: 0x4A52BA4 VA: 0x4A52BA4
	private int <SortReportMailList>b__69_0(ReportMailInfo a, ReportMailInfo b) { }

	[CompilerGenerated]
	// RVA: 0x4A52C38 Offset: 0x4A52C38 VA: 0x4A52C38
	private bool <GetSpecialMailTabs>b__78_0(SpecialMailTabData tab) { }

	[CompilerGenerated]
	// RVA: 0x4A52CC0 Offset: 0x4A52CC0 VA: 0x4A52CC0
	private bool <RefreshMailDisplayLists>b__80_0(SpecialMailData mail) { }

	[CompilerGenerated]
	// RVA: 0x4A52CD8 Offset: 0x4A52CD8 VA: 0x4A52CD8
	private bool <HasUnreadSpecialMail>b__82_0(SpecialMailTabData tab) { }

	// RVA: 0x4A52CF0 Offset: 0x4A52CF0 VA: 0x4A52CF0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A52CF8 Offset: 0x4A52CF8 VA: 0x4A52CF8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4A52D00 Offset: 0x4A52D00 VA: 0x4A52D00
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26501
{

	// Fields
	public static readonly UIModelMail.<>c <>9; // 0x0
	public static Comparison<SpecialMailData> <>9__61_1; // 0x8
	public static Comparison<MailInfo> <>9__61_2; // 0x10
	public static Comparison<ReportMailInfo> <>9__65_1; // 0x18
	public static Func<MailInfo, ulong> <>9__71_0; // 0x20
	public static Func<ReportMailInfo, ulong> <>9__72_0; // 0x28
	public static Comparison<SpecialMailData> <>9__76_0; // 0x30
	public static Comparison<SpecialMailTabData> <>9__76_1; // 0x38
	public static Predicate<SpecialMailData> <>9__83_0; // 0x40
	public static Comparison<MailInfo> <>9__90_0; // 0x48
	public static Comparison<MailInfo> <>9__91_0; // 0x50
	public static Action <>9__98_0; // 0x58

	// Methods

	// RVA: 0x4A52D08 Offset: 0x4A52D08 VA: 0x4A52D08
	private static void .cctor() { }

	// RVA: 0x4A52D6C Offset: 0x4A52D6C VA: 0x4A52D6C
	public void .ctor() { }

	// RVA: 0x4A52D74 Offset: 0x4A52D74 VA: 0x4A52D74
	internal int <RequestMailList>b__61_1(SpecialMailData a, SpecialMailData b) { }

	// RVA: 0x4A52DB4 Offset: 0x4A52DB4 VA: 0x4A52DB4
	internal int <RequestMailList>b__61_2(MailInfo a, MailInfo b) { }

	// RVA: 0x4A52DE8 Offset: 0x4A52DE8 VA: 0x4A52DE8
	internal int <RequestReportMailList>b__65_1(ReportMailInfo a, ReportMailInfo b) { }

	// RVA: 0x4A52E1C Offset: 0x4A52E1C VA: 0x4A52E1C
	internal ulong <RequestReadMail>b__71_0(MailInfo a) { }

	// RVA: 0x4A52E34 Offset: 0x4A52E34 VA: 0x4A52E34
	internal ulong <RequestReadReportMail>b__72_0(ReportMailInfo a) { }

	// RVA: 0x4A52E4C Offset: 0x4A52E4C VA: 0x4A52E4C
	internal int <ProcessSpecialMailDescs>b__76_0(SpecialMailData a, SpecialMailData b) { }

	// RVA: 0x4A52E8C Offset: 0x4A52E8C VA: 0x4A52E8C
	internal int <ProcessSpecialMailDescs>b__76_1(SpecialMailTabData a, SpecialMailTabData b) { }

	// RVA: 0x4A52EE4 Offset: 0x4A52EE4 VA: 0x4A52EE4
	internal bool <HasUnreadSpecialMail>b__83_0(SpecialMailData mail) { }

	// RVA: 0x4A52F04 Offset: 0x4A52F04 VA: 0x4A52F04
	internal int <AddLocalMail>b__90_0(MailInfo a, MailInfo b) { }

	// RVA: 0x4A52F38 Offset: 0x4A52F38 VA: 0x4A52F38
	internal int <AddSubscriptionLocalMail>b__91_0(MailInfo a, MailInfo b) { }

	// RVA: 0x4A52FC4 Offset: 0x4A52FC4 VA: 0x4A52FC4
	internal void <CheckIfPopupRewards>b__98_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 26502
{

	// Fields
	public UIModelMail <>4__this; // 0x10
	public UIModelGameAssistantIntroduction modelGameAssist; // 0x18

	// Methods

	// RVA: 0x4A498B0 Offset: 0x4A498B0 VA: 0x4A498B0
	public void .ctor() { }

	// RVA: 0x4A5305C Offset: 0x4A5305C VA: 0x4A5305C
	internal void <RequestMailList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 26503
{

	// Fields
	public EMail.Status status; // 0x10
	public List<MailInfo> mails; // 0x18
	public UIModelMail <>4__this; // 0x20
	public uint receiveGiftSource; // 0x28
	public bool needRefreshAssist; // 0x2C
	public bool isBatchOp; // 0x2D
	public bool isFriendGift; // 0x2E
	public Action<MailInfo> <>9__2; // 0x30
	public Action<MailInfo> <>9__3; // 0x38

	// Methods

	// RVA: 0x4A4B594 Offset: 0x4A4B594 VA: 0x4A4B594
	public void .ctor() { }

	// RVA: 0x4A53780 Offset: 0x4A53780 VA: 0x4A53780
	internal void <RequestReadMail>b__1(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A53CC4 Offset: 0x4A53CC4 VA: 0x4A53CC4
	internal void <RequestReadMail>b__2(MailInfo a) { }

	// RVA: 0x4A53E04 Offset: 0x4A53E04 VA: 0x4A53E04
	internal void <RequestReadMail>b__3(MailInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 26504
{

	// Fields
	public EMail.Status status; // 0x10
	public List<ReportMailInfo> mails; // 0x18
	public UIModelMail <>4__this; // 0x20
	public bool isBatchOp; // 0x28
	public Action<ReportMailInfo> <>9__2; // 0x30
	public Action<ReportMailInfo> <>9__3; // 0x38

	// Methods

	// RVA: 0x4AD073C Offset: 0x4AD073C VA: 0x4AD073C
	public void .ctor() { }

	// RVA: 0x4AD0744 Offset: 0x4AD0744 VA: 0x4AD0744
	internal void <RequestReadReportMail>b__1(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4AD0B5C Offset: 0x4AD0B5C VA: 0x4AD0B5C
	internal void <RequestReadReportMail>b__2(ReportMailInfo a) { }

	// RVA: 0x4AD0B8C Offset: 0x4AD0B8C VA: 0x4AD0B8C
	internal void <RequestReadReportMail>b__3(ReportMailInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 26505
{

	// Fields
	public SpecialMailDesc desc; // 0x10

	// Methods

	// RVA: 0x4AD0C10 Offset: 0x4AD0C10 VA: 0x4AD0C10
	public void .ctor() { }

	// RVA: 0x4AD0C18 Offset: 0x4AD0C18 VA: 0x4AD0C18
	internal bool <ProcessSpecialMailDescs>b__2(SpecialMailTabData tab) { }
}
