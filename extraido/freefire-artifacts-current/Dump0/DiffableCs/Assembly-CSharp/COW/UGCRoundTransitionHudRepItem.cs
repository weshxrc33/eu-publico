// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRoundTransitionHudRepItem // TypeDefIndex: 14105
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1033000;
	public const int PROP_ID_TRANSITIONSTAGE = -1033001;
	public const int PROP_ID_LEFTTEAMSCORE = -1033002;
	public const int PROP_ID_RIGHTTEAMSCORE = -1033003;
	public const int PROP_ID_LEFTTEAMNAME = -1033004;
	public const int PROP_ID_RIGHTTEAMNAME = -1033005;
	public const int PROP_ID_LEFTICONSPRITENAME = -1033006;
	public const int PROP_ID_RIGHTICONSPRITENAME = -1033007;
	public const int PROP_ID_RESULTTYPE = -1033008;
	public const int PROP_ID_WINLOC = -1033009;
	public const int PROP_ID_LOSELOC = -1033010;
	public const int PROP_ID_ROUNDINCOMETITLE = -1033011;
	public const int PROP_ID_ROUNDINCOME = -1033012;
	public const int PROP_ID_ROUNDINCOMEDETAILTITLELIST = -1033013;
	public const int PROP_ID_ROUNDINCOMEDETAILLIST = -1033014;
	public const int PROP_ID_MVP = -1033015;
	public const int PROP_ID_NEXTROUNDINDEX = -1033016;
	public const int PROP_ID_ISMATCHPOINT = -1033017;
	public const int PROP_ID_ISLASTROUND = -1033018;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnTransitionStageChangeEvent; // 0x20
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x28
	public Action<int> OnRightTeamScoreChangeEvent; // 0x30
	public Action<string> OnLeftTeamNameChangeEvent; // 0x38
	public Action<string> OnRightTeamNameChangeEvent; // 0x40
	public Action<string> OnLeftIconSpriteNameChangeEvent; // 0x48
	public Action<string> OnRightIconSpriteNameChangeEvent; // 0x50
	public Action<int> OnResultTypeChangeEvent; // 0x58
	public Action<string> OnWinLocChangeEvent; // 0x60
	public Action<string> OnLoseLocChangeEvent; // 0x68
	public Action<string> OnRoundIncomeTitleChangeEvent; // 0x70
	public Action<int> OnRoundIncomeChangeEvent; // 0x78
	public Action<List<object>> OnRoundIncomeDetailTitleListChangeEvent; // 0x80
	public Action<List<object>> OnRoundIncomeDetailListChangeEvent; // 0x88
	public Action<string> OnMVPChangeEvent; // 0x90
	public Action<int> OnNextRoundIndexChangeEvent; // 0x98
	public Action<bool> OnIsMatchPointChangeEvent; // 0xA0
	public Action<bool> OnIsLastRoundChangeEvent; // 0xA8
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0xB0
	[CompilerGenerated]
	private int <TransitionStage>k__BackingField; // 0xB4
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0xB8
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0xBC
	[CompilerGenerated]
	private string <LeftTeamName>k__BackingField; // 0xC0
	[CompilerGenerated]
	private string <RightTeamName>k__BackingField; // 0xC8
	[CompilerGenerated]
	private string <LeftIconSpriteName>k__BackingField; // 0xD0
	[CompilerGenerated]
	private string <RightIconSpriteName>k__BackingField; // 0xD8
	[CompilerGenerated]
	private int <ResultType>k__BackingField; // 0xE0
	[CompilerGenerated]
	private string <WinLoc>k__BackingField; // 0xE8
	[CompilerGenerated]
	private string <LoseLoc>k__BackingField; // 0xF0
	[CompilerGenerated]
	private string <RoundIncomeTitle>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <RoundIncome>k__BackingField; // 0x100
	[CompilerGenerated]
	private List<object> <RoundIncomeDetailTitleList>k__BackingField; // 0x108
	[CompilerGenerated]
	private List<object> <RoundIncomeDetailList>k__BackingField; // 0x110
	[CompilerGenerated]
	private string <MVP>k__BackingField; // 0x118
	[CompilerGenerated]
	private int <NextRoundIndex>k__BackingField; // 0x120
	[CompilerGenerated]
	private bool <IsMatchPoint>k__BackingField; // 0x124
	[CompilerGenerated]
	private bool <IsLastRound>k__BackingField; // 0x125
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x128

	// Properties
	public bool OpenState { get; set; }
	public int TransitionStage { get; set; }
	public int LeftTeamScore { get; set; }
	public int RightTeamScore { get; set; }
	public string LeftTeamName { get; set; }
	public string RightTeamName { get; set; }
	public string LeftIconSpriteName { get; set; }
	public string RightIconSpriteName { get; set; }
	public int ResultType { get; set; }
	public string WinLoc { get; set; }
	public string LoseLoc { get; set; }
	public string RoundIncomeTitle { get; set; }
	public int RoundIncome { get; set; }
	public List<object> RoundIncomeDetailTitleList { get; set; }
	public List<object> RoundIncomeDetailList { get; set; }
	public string MVP { get; set; }
	public int NextRoundIndex { get; set; }
	public bool IsMatchPoint { get; set; }
	public bool IsLastRound { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779A7C4 Offset: 0x779A7C4 VA: 0x779A7C4
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x779A7CC Offset: 0x779A7CC VA: 0x779A7CC
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779A7D4 Offset: 0x779A7D4 VA: 0x779A7D4
	public int get_TransitionStage() { }

	[CompilerGenerated]
	// RVA: 0x779A7DC Offset: 0x779A7DC VA: 0x779A7DC
	private void set_TransitionStage(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A7E4 Offset: 0x779A7E4 VA: 0x779A7E4
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x779A7EC Offset: 0x779A7EC VA: 0x779A7EC
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A7F4 Offset: 0x779A7F4 VA: 0x779A7F4
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x779A7FC Offset: 0x779A7FC VA: 0x779A7FC
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A804 Offset: 0x779A804 VA: 0x779A804
	public string get_LeftTeamName() { }

	[CompilerGenerated]
	// RVA: 0x779A80C Offset: 0x779A80C VA: 0x779A80C
	private void set_LeftTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A814 Offset: 0x779A814 VA: 0x779A814
	public string get_RightTeamName() { }

	[CompilerGenerated]
	// RVA: 0x779A81C Offset: 0x779A81C VA: 0x779A81C
	private void set_RightTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A824 Offset: 0x779A824 VA: 0x779A824
	public string get_LeftIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x779A82C Offset: 0x779A82C VA: 0x779A82C
	private void set_LeftIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A834 Offset: 0x779A834 VA: 0x779A834
	public string get_RightIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x779A83C Offset: 0x779A83C VA: 0x779A83C
	private void set_RightIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A844 Offset: 0x779A844 VA: 0x779A844
	public int get_ResultType() { }

	[CompilerGenerated]
	// RVA: 0x779A84C Offset: 0x779A84C VA: 0x779A84C
	private void set_ResultType(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A854 Offset: 0x779A854 VA: 0x779A854
	public string get_WinLoc() { }

	[CompilerGenerated]
	// RVA: 0x779A85C Offset: 0x779A85C VA: 0x779A85C
	private void set_WinLoc(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A864 Offset: 0x779A864 VA: 0x779A864
	public string get_LoseLoc() { }

	[CompilerGenerated]
	// RVA: 0x779A86C Offset: 0x779A86C VA: 0x779A86C
	private void set_LoseLoc(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A874 Offset: 0x779A874 VA: 0x779A874
	public string get_RoundIncomeTitle() { }

	[CompilerGenerated]
	// RVA: 0x779A87C Offset: 0x779A87C VA: 0x779A87C
	private void set_RoundIncomeTitle(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A884 Offset: 0x779A884 VA: 0x779A884
	public int get_RoundIncome() { }

	[CompilerGenerated]
	// RVA: 0x779A88C Offset: 0x779A88C VA: 0x779A88C
	private void set_RoundIncome(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A894 Offset: 0x779A894 VA: 0x779A894
	public List<object> get_RoundIncomeDetailTitleList() { }

	[CompilerGenerated]
	// RVA: 0x779A89C Offset: 0x779A89C VA: 0x779A89C
	private void set_RoundIncomeDetailTitleList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779A8A8 Offset: 0x779A8A8 VA: 0x779A8A8
	public List<object> get_RoundIncomeDetailList() { }

	[CompilerGenerated]
	// RVA: 0x779A8B0 Offset: 0x779A8B0 VA: 0x779A8B0
	private void set_RoundIncomeDetailList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779A8BC Offset: 0x779A8BC VA: 0x779A8BC
	public string get_MVP() { }

	[CompilerGenerated]
	// RVA: 0x779A8C4 Offset: 0x779A8C4 VA: 0x779A8C4
	private void set_MVP(string value) { }

	[CompilerGenerated]
	// RVA: 0x779A8D0 Offset: 0x779A8D0 VA: 0x779A8D0
	public int get_NextRoundIndex() { }

	[CompilerGenerated]
	// RVA: 0x779A8D8 Offset: 0x779A8D8 VA: 0x779A8D8
	private void set_NextRoundIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A8E0 Offset: 0x779A8E0 VA: 0x779A8E0
	public bool get_IsMatchPoint() { }

	[CompilerGenerated]
	// RVA: 0x779A8E8 Offset: 0x779A8E8 VA: 0x779A8E8
	private void set_IsMatchPoint(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779A8F0 Offset: 0x779A8F0 VA: 0x779A8F0
	public bool get_IsLastRound() { }

	[CompilerGenerated]
	// RVA: 0x779A8F8 Offset: 0x779A8F8 VA: 0x779A8F8
	private void set_IsLastRound(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779A900 Offset: 0x779A900 VA: 0x779A900
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779A908 Offset: 0x779A908 VA: 0x779A908
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779A914 Offset: 0x779A914 VA: 0x779A914
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779AD98 Offset: 0x779AD98 VA: 0x779AD98
	public void OnDestroy() { }

	// RVA: 0x779AFB0 Offset: 0x779AFB0 VA: 0x779AFB0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
