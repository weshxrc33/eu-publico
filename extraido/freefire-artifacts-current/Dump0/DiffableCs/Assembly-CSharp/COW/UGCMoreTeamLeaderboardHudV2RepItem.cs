// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMoreTeamLeaderboardHudV2RepItem // TypeDefIndex: 14055
{

	// Fields
	public const int PROP_ID_OPENSTATE = -438000;
	public const int PROP_ID_PLAYERS = -438001;
	public const int PROP_ID_RANKS = -438002;
	public const int PROP_ID_TOTALSCORES = -438003;
	public const int PROP_ID_SCORETYPENAMES = -438004;
	public const int PROP_ID_COLORS = -438005;
	public const int PROP_ID_SCORES = -438006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<List<object>> OnPlayersChangeEvent; // 0x20
	public Action<List<object>> OnRanksChangeEvent; // 0x28
	public Action<List<object>> OnTotalScoresChangeEvent; // 0x30
	public Action<List<object>> OnScoreTypeNamesChangeEvent; // 0x38
	public Action<List<object>> OnColorsChangeEvent; // 0x40
	public Action<List<object>> OnScoresChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<object> <Players>k__BackingField; // 0x58
	[CompilerGenerated]
	private List<object> <Ranks>k__BackingField; // 0x60
	[CompilerGenerated]
	private List<object> <TotalScores>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <ScoreTypeNames>k__BackingField; // 0x70
	[CompilerGenerated]
	private List<object> <Colors>k__BackingField; // 0x78
	[CompilerGenerated]
	private List<object> <Scores>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public bool OpenState { get; set; }
	public List<object> Players { get; set; }
	public List<object> Ranks { get; set; }
	public List<object> TotalScores { get; set; }
	public List<object> ScoreTypeNames { get; set; }
	public List<object> Colors { get; set; }
	public List<object> Scores { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7774424 Offset: 0x7774424 VA: 0x7774424
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x777442C Offset: 0x777442C VA: 0x777442C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7774434 Offset: 0x7774434 VA: 0x7774434
	public List<object> get_Players() { }

	[CompilerGenerated]
	// RVA: 0x777443C Offset: 0x777443C VA: 0x777443C
	private void set_Players(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7774444 Offset: 0x7774444 VA: 0x7774444
	public List<object> get_Ranks() { }

	[CompilerGenerated]
	// RVA: 0x777444C Offset: 0x777444C VA: 0x777444C
	private void set_Ranks(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7774454 Offset: 0x7774454 VA: 0x7774454
	public List<object> get_TotalScores() { }

	[CompilerGenerated]
	// RVA: 0x777445C Offset: 0x777445C VA: 0x777445C
	private void set_TotalScores(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7774464 Offset: 0x7774464 VA: 0x7774464
	public List<object> get_ScoreTypeNames() { }

	[CompilerGenerated]
	// RVA: 0x777446C Offset: 0x777446C VA: 0x777446C
	private void set_ScoreTypeNames(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7774474 Offset: 0x7774474 VA: 0x7774474
	public List<object> get_Colors() { }

	[CompilerGenerated]
	// RVA: 0x777447C Offset: 0x777447C VA: 0x777447C
	private void set_Colors(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7774484 Offset: 0x7774484 VA: 0x7774484
	public List<object> get_Scores() { }

	[CompilerGenerated]
	// RVA: 0x777448C Offset: 0x777448C VA: 0x777448C
	private void set_Scores(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7774494 Offset: 0x7774494 VA: 0x7774494
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777449C Offset: 0x777449C VA: 0x777449C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77744A4 Offset: 0x77744A4 VA: 0x77744A4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7774754 Offset: 0x7774754 VA: 0x7774754
	public void OnDestroy() { }

	// RVA: 0x77748AC Offset: 0x77748AC VA: 0x77748AC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
