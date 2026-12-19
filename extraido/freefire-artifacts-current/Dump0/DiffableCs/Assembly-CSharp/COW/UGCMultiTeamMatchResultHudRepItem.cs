// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMultiTeamMatchResultHudRepItem // TypeDefIndex: 14058
{

	// Fields
	public const int PROP_ID_OPENSTATE = -193000;
	public const int PROP_ID_MATCHTITLE1 = -193001;
	public const int PROP_ID_MATCHTITLE2 = -193002;
	public const int PROP_ID_RESULT = -193003;
	public const int PROP_ID_TEAMRANK = -193004;
	public const int PROP_ID_PLAYERRANK = -193005;
	public const int PROP_ID_TEAMRANK4DISPLAY = -193006;
	public const int PROP_ID_MAINSCORETITLE = -193007;
	public const int PROP_ID_MAINSCORELIST = -193008;
	public const int PROP_ID_TITLELIST = -193009;
	public const int PROP_ID_SCORELIST1 = -193010;
	public const int PROP_ID_SCORELIST2 = -193011;
	public const int PROP_ID_SCORELIST3 = -193012;
	public const int PROP_ID_SCORELIST4 = -193013;
	public const int PROP_ID_SCORELIST5 = -193014;
	public const int PROP_ID_WINMVPLIST = -193015;
	public const int PROP_ID_LOSEMVPLIST = -193016;
	public const int PROP_ID_SHOWMATCHDETAIL = -193017;
	public const int PROP_ID_SHOWMAPEVALUATE = -193018;
	public const int PROP_ID_SHOWGIFT = -193019;
	public const int PROP_ID_SHOWREPORT = -193020;
	public const int PROP_ID_SHOWREPLAY = -193021;
	public const int PROP_ID_SHOWSHARE = -193022;
	public const int PROP_ID_SHOWLOBBY = -193023;
	public const int PROP_ID_SHOWLIKE = -193024;
	public const int PROP_ID_SHOWFRIEND = -193025;
	public const int PROP_ID_SHOWECCONOMY = -193026;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnMatchTitle1ChangeEvent; // 0x20
	public Action<string> OnMatchTitle2ChangeEvent; // 0x28
	public Action<int> OnResultChangeEvent; // 0x30
	public Action<List<object>> OnTeamRankChangeEvent; // 0x38
	public Action<List<object>> OnPlayerRankChangeEvent; // 0x40
	public Action<List<object>> OnTeamRank4DisplayChangeEvent; // 0x48
	public Action<string> OnMainScoreTitleChangeEvent; // 0x50
	public Action<List<object>> OnMainScoreListChangeEvent; // 0x58
	public Action<List<object>> OnTitleListChangeEvent; // 0x60
	public Action<List<object>> OnScoreList1ChangeEvent; // 0x68
	public Action<List<object>> OnScoreList2ChangeEvent; // 0x70
	public Action<List<object>> OnScoreList3ChangeEvent; // 0x78
	public Action<List<object>> OnScoreList4ChangeEvent; // 0x80
	public Action<List<object>> OnScoreList5ChangeEvent; // 0x88
	public Action<List<object>> OnWinMVPListChangeEvent; // 0x90
	public Action<List<object>> OnLoseMVPListChangeEvent; // 0x98
	public Action<bool> OnShowMatchDetailChangeEvent; // 0xA0
	public Action<bool> OnShowMapEvaluateChangeEvent; // 0xA8
	public Action<bool> OnShowGiftChangeEvent; // 0xB0
	public Action<bool> OnShowReportChangeEvent; // 0xB8
	public Action<bool> OnShowReplayChangeEvent; // 0xC0
	public Action<bool> OnShowShareChangeEvent; // 0xC8
	public Action<bool> OnShowLobbyChangeEvent; // 0xD0
	public Action<bool> OnShowLikeChangeEvent; // 0xD8
	public Action<bool> OnShowFriendChangeEvent; // 0xE0
	public Action<bool> OnShowEcconomyChangeEvent; // 0xE8
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0xF0
	[CompilerGenerated]
	private string <MatchTitle1>k__BackingField; // 0xF8
	[CompilerGenerated]
	private string <MatchTitle2>k__BackingField; // 0x100
	[CompilerGenerated]
	private int <Result>k__BackingField; // 0x108
	[CompilerGenerated]
	private List<object> <TeamRank>k__BackingField; // 0x110
	[CompilerGenerated]
	private List<object> <PlayerRank>k__BackingField; // 0x118
	[CompilerGenerated]
	private List<object> <TeamRank4Display>k__BackingField; // 0x120
	[CompilerGenerated]
	private string <MainScoreTitle>k__BackingField; // 0x128
	[CompilerGenerated]
	private List<object> <MainScoreList>k__BackingField; // 0x130
	[CompilerGenerated]
	private List<object> <TitleList>k__BackingField; // 0x138
	[CompilerGenerated]
	private List<object> <ScoreList1>k__BackingField; // 0x140
	[CompilerGenerated]
	private List<object> <ScoreList2>k__BackingField; // 0x148
	[CompilerGenerated]
	private List<object> <ScoreList3>k__BackingField; // 0x150
	[CompilerGenerated]
	private List<object> <ScoreList4>k__BackingField; // 0x158
	[CompilerGenerated]
	private List<object> <ScoreList5>k__BackingField; // 0x160
	[CompilerGenerated]
	private List<object> <WinMVPList>k__BackingField; // 0x168
	[CompilerGenerated]
	private List<object> <LoseMVPList>k__BackingField; // 0x170
	[CompilerGenerated]
	private bool <ShowMatchDetail>k__BackingField; // 0x178
	[CompilerGenerated]
	private bool <ShowMapEvaluate>k__BackingField; // 0x179
	[CompilerGenerated]
	private bool <ShowGift>k__BackingField; // 0x17A
	[CompilerGenerated]
	private bool <ShowReport>k__BackingField; // 0x17B
	[CompilerGenerated]
	private bool <ShowReplay>k__BackingField; // 0x17C
	[CompilerGenerated]
	private bool <ShowShare>k__BackingField; // 0x17D
	[CompilerGenerated]
	private bool <ShowLobby>k__BackingField; // 0x17E
	[CompilerGenerated]
	private bool <ShowLike>k__BackingField; // 0x17F
	[CompilerGenerated]
	private bool <ShowFriend>k__BackingField; // 0x180
	[CompilerGenerated]
	private bool <ShowEcconomy>k__BackingField; // 0x181
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x188

	// Properties
	public bool OpenState { get; set; }
	public string MatchTitle1 { get; set; }
	public string MatchTitle2 { get; set; }
	public int Result { get; set; }
	public List<object> TeamRank { get; set; }
	public List<object> PlayerRank { get; set; }
	public List<object> TeamRank4Display { get; set; }
	public string MainScoreTitle { get; set; }
	public List<object> MainScoreList { get; set; }
	public List<object> TitleList { get; set; }
	public List<object> ScoreList1 { get; set; }
	public List<object> ScoreList2 { get; set; }
	public List<object> ScoreList3 { get; set; }
	public List<object> ScoreList4 { get; set; }
	public List<object> ScoreList5 { get; set; }
	public List<object> WinMVPList { get; set; }
	public List<object> LoseMVPList { get; set; }
	public bool ShowMatchDetail { get; set; }
	public bool ShowMapEvaluate { get; set; }
	public bool ShowGift { get; set; }
	public bool ShowReport { get; set; }
	public bool ShowReplay { get; set; }
	public bool ShowShare { get; set; }
	public bool ShowLobby { get; set; }
	public bool ShowLike { get; set; }
	public bool ShowFriend { get; set; }
	public bool ShowEcconomy { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77756C0 Offset: 0x77756C0 VA: 0x77756C0
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77756C8 Offset: 0x77756C8 VA: 0x77756C8
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77756D0 Offset: 0x77756D0 VA: 0x77756D0
	public string get_MatchTitle1() { }

	[CompilerGenerated]
	// RVA: 0x77756D8 Offset: 0x77756D8 VA: 0x77756D8
	private void set_MatchTitle1(string value) { }

	[CompilerGenerated]
	// RVA: 0x77756E0 Offset: 0x77756E0 VA: 0x77756E0
	public string get_MatchTitle2() { }

	[CompilerGenerated]
	// RVA: 0x77756E8 Offset: 0x77756E8 VA: 0x77756E8
	private void set_MatchTitle2(string value) { }

	[CompilerGenerated]
	// RVA: 0x77756F4 Offset: 0x77756F4 VA: 0x77756F4
	public int get_Result() { }

	[CompilerGenerated]
	// RVA: 0x77756FC Offset: 0x77756FC VA: 0x77756FC
	private void set_Result(int value) { }

	[CompilerGenerated]
	// RVA: 0x7775704 Offset: 0x7775704 VA: 0x7775704
	public List<object> get_TeamRank() { }

	[CompilerGenerated]
	// RVA: 0x777570C Offset: 0x777570C VA: 0x777570C
	private void set_TeamRank(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7775718 Offset: 0x7775718 VA: 0x7775718
	public List<object> get_PlayerRank() { }

	[CompilerGenerated]
	// RVA: 0x7775720 Offset: 0x7775720 VA: 0x7775720
	private void set_PlayerRank(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777572C Offset: 0x777572C VA: 0x777572C
	public List<object> get_TeamRank4Display() { }

	[CompilerGenerated]
	// RVA: 0x7775734 Offset: 0x7775734 VA: 0x7775734
	private void set_TeamRank4Display(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7775740 Offset: 0x7775740 VA: 0x7775740
	public string get_MainScoreTitle() { }

	[CompilerGenerated]
	// RVA: 0x7775748 Offset: 0x7775748 VA: 0x7775748
	private void set_MainScoreTitle(string value) { }

	[CompilerGenerated]
	// RVA: 0x7775754 Offset: 0x7775754 VA: 0x7775754
	public List<object> get_MainScoreList() { }

	[CompilerGenerated]
	// RVA: 0x777575C Offset: 0x777575C VA: 0x777575C
	private void set_MainScoreList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7775768 Offset: 0x7775768 VA: 0x7775768
	public List<object> get_TitleList() { }

	[CompilerGenerated]
	// RVA: 0x7775770 Offset: 0x7775770 VA: 0x7775770
	private void set_TitleList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777577C Offset: 0x777577C VA: 0x777577C
	public List<object> get_ScoreList1() { }

	[CompilerGenerated]
	// RVA: 0x7775784 Offset: 0x7775784 VA: 0x7775784
	private void set_ScoreList1(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7775790 Offset: 0x7775790 VA: 0x7775790
	public List<object> get_ScoreList2() { }

	[CompilerGenerated]
	// RVA: 0x7775798 Offset: 0x7775798 VA: 0x7775798
	private void set_ScoreList2(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77757A4 Offset: 0x77757A4 VA: 0x77757A4
	public List<object> get_ScoreList3() { }

	[CompilerGenerated]
	// RVA: 0x77757AC Offset: 0x77757AC VA: 0x77757AC
	private void set_ScoreList3(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77757B8 Offset: 0x77757B8 VA: 0x77757B8
	public List<object> get_ScoreList4() { }

	[CompilerGenerated]
	// RVA: 0x77757C0 Offset: 0x77757C0 VA: 0x77757C0
	private void set_ScoreList4(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77757CC Offset: 0x77757CC VA: 0x77757CC
	public List<object> get_ScoreList5() { }

	[CompilerGenerated]
	// RVA: 0x77757D4 Offset: 0x77757D4 VA: 0x77757D4
	private void set_ScoreList5(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77757E0 Offset: 0x77757E0 VA: 0x77757E0
	public List<object> get_WinMVPList() { }

	[CompilerGenerated]
	// RVA: 0x77757E8 Offset: 0x77757E8 VA: 0x77757E8
	private void set_WinMVPList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77757F4 Offset: 0x77757F4 VA: 0x77757F4
	public List<object> get_LoseMVPList() { }

	[CompilerGenerated]
	// RVA: 0x77757FC Offset: 0x77757FC VA: 0x77757FC
	private void set_LoseMVPList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7775808 Offset: 0x7775808 VA: 0x7775808
	public bool get_ShowMatchDetail() { }

	[CompilerGenerated]
	// RVA: 0x7775810 Offset: 0x7775810 VA: 0x7775810
	private void set_ShowMatchDetail(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775818 Offset: 0x7775818 VA: 0x7775818
	public bool get_ShowMapEvaluate() { }

	[CompilerGenerated]
	// RVA: 0x7775820 Offset: 0x7775820 VA: 0x7775820
	private void set_ShowMapEvaluate(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775828 Offset: 0x7775828 VA: 0x7775828
	public bool get_ShowGift() { }

	[CompilerGenerated]
	// RVA: 0x7775830 Offset: 0x7775830 VA: 0x7775830
	private void set_ShowGift(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775838 Offset: 0x7775838 VA: 0x7775838
	public bool get_ShowReport() { }

	[CompilerGenerated]
	// RVA: 0x7775840 Offset: 0x7775840 VA: 0x7775840
	private void set_ShowReport(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775848 Offset: 0x7775848 VA: 0x7775848
	public bool get_ShowReplay() { }

	[CompilerGenerated]
	// RVA: 0x7775850 Offset: 0x7775850 VA: 0x7775850
	private void set_ShowReplay(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775858 Offset: 0x7775858 VA: 0x7775858
	public bool get_ShowShare() { }

	[CompilerGenerated]
	// RVA: 0x7775860 Offset: 0x7775860 VA: 0x7775860
	private void set_ShowShare(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775868 Offset: 0x7775868 VA: 0x7775868
	public bool get_ShowLobby() { }

	[CompilerGenerated]
	// RVA: 0x7775870 Offset: 0x7775870 VA: 0x7775870
	private void set_ShowLobby(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775878 Offset: 0x7775878 VA: 0x7775878
	public bool get_ShowLike() { }

	[CompilerGenerated]
	// RVA: 0x7775880 Offset: 0x7775880 VA: 0x7775880
	private void set_ShowLike(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775888 Offset: 0x7775888 VA: 0x7775888
	public bool get_ShowFriend() { }

	[CompilerGenerated]
	// RVA: 0x7775890 Offset: 0x7775890 VA: 0x7775890
	private void set_ShowFriend(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7775898 Offset: 0x7775898 VA: 0x7775898
	public bool get_ShowEcconomy() { }

	[CompilerGenerated]
	// RVA: 0x77758A0 Offset: 0x77758A0 VA: 0x77758A0
	private void set_ShowEcconomy(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77758A8 Offset: 0x77758A8 VA: 0x77758A8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77758B0 Offset: 0x77758B0 VA: 0x77758B0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77758BC Offset: 0x77758BC VA: 0x77758BC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7775E84 Offset: 0x7775E84 VA: 0x7775E84
	public void OnDestroy() { }

	// RVA: 0x777611C Offset: 0x777611C VA: 0x777611C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
