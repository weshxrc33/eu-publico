// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamLeaderboardHudV2RepItem // TypeDefIndex: 14147
{

	// Fields
	public const int PROP_ID_OPENSTATE = -437000;
	public const int PROP_ID_LEFTTEAMSCORE = -437001;
	public const int PROP_ID_RIGHTTEAMSCORE = -437002;
	public const int PROP_ID_LEFTPLAYERARRAY = -437003;
	public const int PROP_ID_RIGHTPLAYERARRAY = -437004;
	public const int PROP_ID_SCORETYPENAMES = -437005;
	public const int PROP_ID_LEFTSCORECONTENT = -437006;
	public const int PROP_ID_RIGHTSCORECONTENT = -437007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x20
	public Action<int> OnRightTeamScoreChangeEvent; // 0x28
	public Action<List<object>> OnLeftPlayerArrayChangeEvent; // 0x30
	public Action<List<object>> OnRightPlayerArrayChangeEvent; // 0x38
	public Action<List<object>> OnScoreTypeNamesChangeEvent; // 0x40
	public Action<List<object>> OnLeftScoreContentChangeEvent; // 0x48
	public Action<List<object>> OnRightScoreContentChangeEvent; // 0x50
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0x60
	[CompilerGenerated]
	private List<object> <LeftPlayerArray>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <RightPlayerArray>k__BackingField; // 0x70
	[CompilerGenerated]
	private List<object> <ScoreTypeNames>k__BackingField; // 0x78
	[CompilerGenerated]
	private List<object> <LeftScoreContent>k__BackingField; // 0x80
	[CompilerGenerated]
	private List<object> <RightScoreContent>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public bool OpenState { get; set; }
	public int LeftTeamScore { get; set; }
	public int RightTeamScore { get; set; }
	public List<object> LeftPlayerArray { get; set; }
	public List<object> RightPlayerArray { get; set; }
	public List<object> ScoreTypeNames { get; set; }
	public List<object> LeftScoreContent { get; set; }
	public List<object> RightScoreContent { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AB9C8 Offset: 0x77AB9C8 VA: 0x77AB9C8
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AB9D0 Offset: 0x77AB9D0 VA: 0x77AB9D0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AB9D8 Offset: 0x77AB9D8 VA: 0x77AB9D8
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AB9E0 Offset: 0x77AB9E0 VA: 0x77AB9E0
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AB9E8 Offset: 0x77AB9E8 VA: 0x77AB9E8
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AB9F0 Offset: 0x77AB9F0 VA: 0x77AB9F0
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AB9F8 Offset: 0x77AB9F8 VA: 0x77AB9F8
	public List<object> get_LeftPlayerArray() { }

	[CompilerGenerated]
	// RVA: 0x77ABA00 Offset: 0x77ABA00 VA: 0x77ABA00
	private void set_LeftPlayerArray(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77ABA08 Offset: 0x77ABA08 VA: 0x77ABA08
	public List<object> get_RightPlayerArray() { }

	[CompilerGenerated]
	// RVA: 0x77ABA10 Offset: 0x77ABA10 VA: 0x77ABA10
	private void set_RightPlayerArray(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77ABA18 Offset: 0x77ABA18 VA: 0x77ABA18
	public List<object> get_ScoreTypeNames() { }

	[CompilerGenerated]
	// RVA: 0x77ABA20 Offset: 0x77ABA20 VA: 0x77ABA20
	private void set_ScoreTypeNames(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77ABA28 Offset: 0x77ABA28 VA: 0x77ABA28
	public List<object> get_LeftScoreContent() { }

	[CompilerGenerated]
	// RVA: 0x77ABA30 Offset: 0x77ABA30 VA: 0x77ABA30
	private void set_LeftScoreContent(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77ABA38 Offset: 0x77ABA38 VA: 0x77ABA38
	public List<object> get_RightScoreContent() { }

	[CompilerGenerated]
	// RVA: 0x77ABA40 Offset: 0x77ABA40 VA: 0x77ABA40
	private void set_RightScoreContent(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77ABA48 Offset: 0x77ABA48 VA: 0x77ABA48
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77ABA50 Offset: 0x77ABA50 VA: 0x77ABA50
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77ABA58 Offset: 0x77ABA58 VA: 0x77ABA58
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77ABD1C Offset: 0x77ABD1C VA: 0x77ABD1C
	public void OnDestroy() { }

	// RVA: 0x77ABE84 Offset: 0x77ABE84 VA: 0x77ABE84
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
