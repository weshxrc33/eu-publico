// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMoreTeamLeaderboardHudRepItem // TypeDefIndex: 14054
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1026000;
	public const int PROP_ID_TEAMINDEXS = -1026001;
	public const int PROP_ID_TEAMRANKS = -1026002;
	public const int PROP_ID_TEAMSCORES = -1026003;
	public const int PROP_ID_TEAMCOLORS = -1026004;
	public const int PROP_ID_PLAYERSCORETYPES = -1026005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<List<object>> OnTeamIndexsChangeEvent; // 0x20
	public Action<List<object>> OnTeamRanksChangeEvent; // 0x28
	public Action<List<object>> OnTeamScoresChangeEvent; // 0x30
	public Action<List<object>> OnTeamColorsChangeEvent; // 0x38
	public Action<List<object>> OnPlayerScoreTypesChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x48
	[CompilerGenerated]
	private List<object> <TeamIndexs>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<object> <TeamRanks>k__BackingField; // 0x58
	[CompilerGenerated]
	private List<object> <TeamScores>k__BackingField; // 0x60
	[CompilerGenerated]
	private List<object> <TeamColors>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <PlayerScoreTypes>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool OpenState { get; set; }
	public List<object> TeamIndexs { get; set; }
	public List<object> TeamRanks { get; set; }
	public List<object> TeamScores { get; set; }
	public List<object> TeamColors { get; set; }
	public List<object> PlayerScoreTypes { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7257998 Offset: 0x7257998 VA: 0x7257998
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x72579A0 Offset: 0x72579A0 VA: 0x72579A0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72579A8 Offset: 0x72579A8 VA: 0x72579A8
	public List<object> get_TeamIndexs() { }

	[CompilerGenerated]
	// RVA: 0x72579B0 Offset: 0x72579B0 VA: 0x72579B0
	private void set_TeamIndexs(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72579B8 Offset: 0x72579B8 VA: 0x72579B8
	public List<object> get_TeamRanks() { }

	[CompilerGenerated]
	// RVA: 0x72579C0 Offset: 0x72579C0 VA: 0x72579C0
	private void set_TeamRanks(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72579C8 Offset: 0x72579C8 VA: 0x72579C8
	public List<object> get_TeamScores() { }

	[CompilerGenerated]
	// RVA: 0x72579D0 Offset: 0x72579D0 VA: 0x72579D0
	private void set_TeamScores(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72579D8 Offset: 0x72579D8 VA: 0x72579D8
	public List<object> get_TeamColors() { }

	[CompilerGenerated]
	// RVA: 0x72579E0 Offset: 0x72579E0 VA: 0x72579E0
	private void set_TeamColors(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72579E8 Offset: 0x72579E8 VA: 0x72579E8
	public List<object> get_PlayerScoreTypes() { }

	[CompilerGenerated]
	// RVA: 0x72579F0 Offset: 0x72579F0 VA: 0x72579F0
	private void set_PlayerScoreTypes(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72579F8 Offset: 0x72579F8 VA: 0x72579F8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7257A00 Offset: 0x7257A00 VA: 0x7257A00
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7257A08 Offset: 0x7257A08 VA: 0x7257A08
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7257C84 Offset: 0x7257C84 VA: 0x7257C84
	public void OnDestroy() { }

	// RVA: 0x7257DCC Offset: 0x7257DCC VA: 0x7257DCC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
