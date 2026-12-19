// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamMatchResultHudRepItem // TypeDefIndex: 14151
{

	// Fields
	public const int PROP_ID_OPENSTATE = -190000;
	public const int PROP_ID_RESULT = -190001;
	public const int PROP_ID_LEFTTEAMNAME = -190002;
	public const int PROP_ID_RIGHTTEAMNAME = -190003;
	public const int PROP_ID_LEFTTEAM = -190004;
	public const int PROP_ID_RIGHTTEAM = -190005;
	public const int PROP_ID_PLAYERLIST = -190006;
	public const int PROP_ID_LEFTTEAMSCORE = -190007;
	public const int PROP_ID_RIGHTTEAMSCORE = -190008;
	public const int PROP_ID_TITLELIST = -190009;
	public const int PROP_ID_SCORELIST1 = -190010;
	public const int PROP_ID_SCORELIST2 = -190011;
	public const int PROP_ID_SCORELIST3 = -190012;
	public const int PROP_ID_WINMVPLIST = -190013;
	public const int PROP_ID_LOSEMVPLIST = -190014;
	public const int PROP_ID_SHOWMATCHDETAIL = -190015;
	public const int PROP_ID_SHOWMAPEVALUATE = -190016;
	public const int PROP_ID_SHOWGIFT = -190017;
	public const int PROP_ID_SHOWREPORT = -190018;
	public const int PROP_ID_SHOWREPLAY = -190019;
	public const int PROP_ID_SHOWSHARE = -190020;
	public const int PROP_ID_SHOWLOBBY = -190021;
	public const int PROP_ID_SHOWLIKE = -190022;
	public const int PROP_ID_SHOWFRIEND = -190023;
	public const int PROP_ID_SHOWECCONOMY = -190024;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnResultChangeEvent; // 0x20
	public Action<string> OnLeftTeamNameChangeEvent; // 0x28
	public Action<string> OnRightTeamNameChangeEvent; // 0x30
	public Action<string> OnLeftTeamChangeEvent; // 0x38
	public Action<string> OnRightTeamChangeEvent; // 0x40
	public Action<List<object>> OnPlayerListChangeEvent; // 0x48
	public Action<string> OnLeftTeamScoreChangeEvent; // 0x50
	public Action<string> OnRightTeamScoreChangeEvent; // 0x58
	public Action<List<object>> OnTitleListChangeEvent; // 0x60
	public Action<List<object>> OnScoreList1ChangeEvent; // 0x68
	public Action<List<object>> OnScoreList2ChangeEvent; // 0x70
	public Action<List<object>> OnScoreList3ChangeEvent; // 0x78
	public Action<List<object>> OnWinMVPListChangeEvent; // 0x80
	public Action<List<object>> OnLoseMVPListChangeEvent; // 0x88
	public Action<bool> OnShowMatchDetailChangeEvent; // 0x90
	public Action<bool> OnShowMapEvaluateChangeEvent; // 0x98
	public Action<bool> OnShowGiftChangeEvent; // 0xA0
	public Action<bool> OnShowReportChangeEvent; // 0xA8
	public Action<bool> OnShowReplayChangeEvent; // 0xB0
	public Action<bool> OnShowShareChangeEvent; // 0xB8
	public Action<bool> OnShowLobbyChangeEvent; // 0xC0
	public Action<bool> OnShowLikeChangeEvent; // 0xC8
	public Action<bool> OnShowFriendChangeEvent; // 0xD0
	public Action<bool> OnShowEcconomyChangeEvent; // 0xD8
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0xE0
	[CompilerGenerated]
	private int <Result>k__BackingField; // 0xE4
	[CompilerGenerated]
	private string <LeftTeamName>k__BackingField; // 0xE8
	[CompilerGenerated]
	private string <RightTeamName>k__BackingField; // 0xF0
	[CompilerGenerated]
	private string <LeftTeam>k__BackingField; // 0xF8
	[CompilerGenerated]
	private string <RightTeam>k__BackingField; // 0x100
	[CompilerGenerated]
	private List<object> <PlayerList>k__BackingField; // 0x108
	[CompilerGenerated]
	private string <LeftTeamScore>k__BackingField; // 0x110
	[CompilerGenerated]
	private string <RightTeamScore>k__BackingField; // 0x118
	[CompilerGenerated]
	private List<object> <TitleList>k__BackingField; // 0x120
	[CompilerGenerated]
	private List<object> <ScoreList1>k__BackingField; // 0x128
	[CompilerGenerated]
	private List<object> <ScoreList2>k__BackingField; // 0x130
	[CompilerGenerated]
	private List<object> <ScoreList3>k__BackingField; // 0x138
	[CompilerGenerated]
	private List<object> <WinMVPList>k__BackingField; // 0x140
	[CompilerGenerated]
	private List<object> <LoseMVPList>k__BackingField; // 0x148
	[CompilerGenerated]
	private bool <ShowMatchDetail>k__BackingField; // 0x150
	[CompilerGenerated]
	private bool <ShowMapEvaluate>k__BackingField; // 0x151
	[CompilerGenerated]
	private bool <ShowGift>k__BackingField; // 0x152
	[CompilerGenerated]
	private bool <ShowReport>k__BackingField; // 0x153
	[CompilerGenerated]
	private bool <ShowReplay>k__BackingField; // 0x154
	[CompilerGenerated]
	private bool <ShowShare>k__BackingField; // 0x155
	[CompilerGenerated]
	private bool <ShowLobby>k__BackingField; // 0x156
	[CompilerGenerated]
	private bool <ShowLike>k__BackingField; // 0x157
	[CompilerGenerated]
	private bool <ShowFriend>k__BackingField; // 0x158
	[CompilerGenerated]
	private bool <ShowEcconomy>k__BackingField; // 0x159
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x160

	// Properties
	public bool OpenState { get; set; }
	public int Result { get; set; }
	public string LeftTeamName { get; set; }
	public string RightTeamName { get; set; }
	public string LeftTeam { get; set; }
	public string RightTeam { get; set; }
	public List<object> PlayerList { get; set; }
	public string LeftTeamScore { get; set; }
	public string RightTeamScore { get; set; }
	public List<object> TitleList { get; set; }
	public List<object> ScoreList1 { get; set; }
	public List<object> ScoreList2 { get; set; }
	public List<object> ScoreList3 { get; set; }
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
	// RVA: 0x77AD704 Offset: 0x77AD704 VA: 0x77AD704
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AD70C Offset: 0x77AD70C VA: 0x77AD70C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD714 Offset: 0x77AD714 VA: 0x77AD714
	public int get_Result() { }

	[CompilerGenerated]
	// RVA: 0x77AD71C Offset: 0x77AD71C VA: 0x77AD71C
	private void set_Result(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AD724 Offset: 0x77AD724 VA: 0x77AD724
	public string get_LeftTeamName() { }

	[CompilerGenerated]
	// RVA: 0x77AD72C Offset: 0x77AD72C VA: 0x77AD72C
	private void set_LeftTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AD734 Offset: 0x77AD734 VA: 0x77AD734
	public string get_RightTeamName() { }

	[CompilerGenerated]
	// RVA: 0x77AD73C Offset: 0x77AD73C VA: 0x77AD73C
	private void set_RightTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AD744 Offset: 0x77AD744 VA: 0x77AD744
	public string get_LeftTeam() { }

	[CompilerGenerated]
	// RVA: 0x77AD74C Offset: 0x77AD74C VA: 0x77AD74C
	private void set_LeftTeam(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AD754 Offset: 0x77AD754 VA: 0x77AD754
	public string get_RightTeam() { }

	[CompilerGenerated]
	// RVA: 0x77AD75C Offset: 0x77AD75C VA: 0x77AD75C
	private void set_RightTeam(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AD768 Offset: 0x77AD768 VA: 0x77AD768
	public List<object> get_PlayerList() { }

	[CompilerGenerated]
	// RVA: 0x77AD770 Offset: 0x77AD770 VA: 0x77AD770
	private void set_PlayerList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD77C Offset: 0x77AD77C VA: 0x77AD77C
	public string get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AD784 Offset: 0x77AD784 VA: 0x77AD784
	private void set_LeftTeamScore(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AD790 Offset: 0x77AD790 VA: 0x77AD790
	public string get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AD798 Offset: 0x77AD798 VA: 0x77AD798
	private void set_RightTeamScore(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AD7A4 Offset: 0x77AD7A4 VA: 0x77AD7A4
	public List<object> get_TitleList() { }

	[CompilerGenerated]
	// RVA: 0x77AD7AC Offset: 0x77AD7AC VA: 0x77AD7AC
	private void set_TitleList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD7B8 Offset: 0x77AD7B8 VA: 0x77AD7B8
	public List<object> get_ScoreList1() { }

	[CompilerGenerated]
	// RVA: 0x77AD7C0 Offset: 0x77AD7C0 VA: 0x77AD7C0
	private void set_ScoreList1(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD7CC Offset: 0x77AD7CC VA: 0x77AD7CC
	public List<object> get_ScoreList2() { }

	[CompilerGenerated]
	// RVA: 0x77AD7D4 Offset: 0x77AD7D4 VA: 0x77AD7D4
	private void set_ScoreList2(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD7E0 Offset: 0x77AD7E0 VA: 0x77AD7E0
	public List<object> get_ScoreList3() { }

	[CompilerGenerated]
	// RVA: 0x77AD7E8 Offset: 0x77AD7E8 VA: 0x77AD7E8
	private void set_ScoreList3(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD7F4 Offset: 0x77AD7F4 VA: 0x77AD7F4
	public List<object> get_WinMVPList() { }

	[CompilerGenerated]
	// RVA: 0x77AD7FC Offset: 0x77AD7FC VA: 0x77AD7FC
	private void set_WinMVPList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD808 Offset: 0x77AD808 VA: 0x77AD808
	public List<object> get_LoseMVPList() { }

	[CompilerGenerated]
	// RVA: 0x77AD810 Offset: 0x77AD810 VA: 0x77AD810
	private void set_LoseMVPList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AD81C Offset: 0x77AD81C VA: 0x77AD81C
	public bool get_ShowMatchDetail() { }

	[CompilerGenerated]
	// RVA: 0x77AD824 Offset: 0x77AD824 VA: 0x77AD824
	private void set_ShowMatchDetail(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD82C Offset: 0x77AD82C VA: 0x77AD82C
	public bool get_ShowMapEvaluate() { }

	[CompilerGenerated]
	// RVA: 0x77AD834 Offset: 0x77AD834 VA: 0x77AD834
	private void set_ShowMapEvaluate(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD83C Offset: 0x77AD83C VA: 0x77AD83C
	public bool get_ShowGift() { }

	[CompilerGenerated]
	// RVA: 0x77AD844 Offset: 0x77AD844 VA: 0x77AD844
	private void set_ShowGift(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD84C Offset: 0x77AD84C VA: 0x77AD84C
	public bool get_ShowReport() { }

	[CompilerGenerated]
	// RVA: 0x77AD854 Offset: 0x77AD854 VA: 0x77AD854
	private void set_ShowReport(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD85C Offset: 0x77AD85C VA: 0x77AD85C
	public bool get_ShowReplay() { }

	[CompilerGenerated]
	// RVA: 0x77AD864 Offset: 0x77AD864 VA: 0x77AD864
	private void set_ShowReplay(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD86C Offset: 0x77AD86C VA: 0x77AD86C
	public bool get_ShowShare() { }

	[CompilerGenerated]
	// RVA: 0x77AD874 Offset: 0x77AD874 VA: 0x77AD874
	private void set_ShowShare(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD87C Offset: 0x77AD87C VA: 0x77AD87C
	public bool get_ShowLobby() { }

	[CompilerGenerated]
	// RVA: 0x77AD884 Offset: 0x77AD884 VA: 0x77AD884
	private void set_ShowLobby(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD88C Offset: 0x77AD88C VA: 0x77AD88C
	public bool get_ShowLike() { }

	[CompilerGenerated]
	// RVA: 0x77AD894 Offset: 0x77AD894 VA: 0x77AD894
	private void set_ShowLike(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD89C Offset: 0x77AD89C VA: 0x77AD89C
	public bool get_ShowFriend() { }

	[CompilerGenerated]
	// RVA: 0x77AD8A4 Offset: 0x77AD8A4 VA: 0x77AD8A4
	private void set_ShowFriend(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD8AC Offset: 0x77AD8AC VA: 0x77AD8AC
	public bool get_ShowEcconomy() { }

	[CompilerGenerated]
	// RVA: 0x77AD8B4 Offset: 0x77AD8B4 VA: 0x77AD8B4
	private void set_ShowEcconomy(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AD8BC Offset: 0x77AD8BC VA: 0x77AD8BC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AD8C4 Offset: 0x77AD8C4 VA: 0x77AD8C4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AD8D0 Offset: 0x77AD8D0 VA: 0x77AD8D0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77ADE40 Offset: 0x77ADE40 VA: 0x77ADE40
	public void OnDestroy() { }

	// RVA: 0x77AE0B8 Offset: 0x77AE0B8 VA: 0x77AE0B8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
