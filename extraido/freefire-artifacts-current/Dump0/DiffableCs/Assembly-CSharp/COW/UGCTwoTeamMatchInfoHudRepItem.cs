// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamMatchInfoHudRepItem // TypeDefIndex: 14148
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1023000;
	public const int PROP_ID_SHOWTEAMSCORE = -1023001;
	public const int PROP_ID_LEFTTEAMSCORE = -1023002;
	public const int PROP_ID_RIGHTTEAMSCORE = -1023003;
	public const int PROP_ID_SHOWTEAMMATESTATE = -1023004;
	public const int PROP_ID_LEFTTEAMMATESTATEARRAY = -1023005;
	public const int PROP_ID_RIGHTTEAMMATESTATEARRAY = -1023006;
	public const int PROP_ID_LEFTTEAMMATEFLAGCOUNT = -1023007;
	public const int PROP_ID_RIGHTTEAMMATEFLAGCOUNT = -1023008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnShowTeamScoreChangeEvent; // 0x20
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x28
	public Action<int> OnRightTeamScoreChangeEvent; // 0x30
	public Action<bool> OnShowTeammateStateChangeEvent; // 0x38
	public Action<List<object>> OnLeftTeammateStateArrayChangeEvent; // 0x40
	public Action<List<object>> OnRightTeammateStateArrayChangeEvent; // 0x48
	public Action<int> OnLeftTeammateFlagCountChangeEvent; // 0x50
	public Action<int> OnRightTeammateFlagCountChangeEvent; // 0x58
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <ShowTeamScore>k__BackingField; // 0x61
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <ShowTeammateState>k__BackingField; // 0x6C
	[CompilerGenerated]
	private List<object> <LeftTeammateStateArray>k__BackingField; // 0x70
	[CompilerGenerated]
	private List<object> <RightTeammateStateArray>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <LeftTeammateFlagCount>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <RightTeammateFlagCount>k__BackingField; // 0x84
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public bool OpenState { get; set; }
	public bool ShowTeamScore { get; set; }
	public int LeftTeamScore { get; set; }
	public int RightTeamScore { get; set; }
	public bool ShowTeammateState { get; set; }
	public List<object> LeftTeammateStateArray { get; set; }
	public List<object> RightTeammateStateArray { get; set; }
	public int LeftTeammateFlagCount { get; set; }
	public int RightTeammateFlagCount { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AC110 Offset: 0x77AC110 VA: 0x77AC110
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AC118 Offset: 0x77AC118 VA: 0x77AC118
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AC120 Offset: 0x77AC120 VA: 0x77AC120
	public bool get_ShowTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AC128 Offset: 0x77AC128 VA: 0x77AC128
	private void set_ShowTeamScore(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AC130 Offset: 0x77AC130 VA: 0x77AC130
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AC138 Offset: 0x77AC138 VA: 0x77AC138
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC140 Offset: 0x77AC140 VA: 0x77AC140
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AC148 Offset: 0x77AC148 VA: 0x77AC148
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC150 Offset: 0x77AC150 VA: 0x77AC150
	public bool get_ShowTeammateState() { }

	[CompilerGenerated]
	// RVA: 0x77AC158 Offset: 0x77AC158 VA: 0x77AC158
	private void set_ShowTeammateState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AC160 Offset: 0x77AC160 VA: 0x77AC160
	public List<object> get_LeftTeammateStateArray() { }

	[CompilerGenerated]
	// RVA: 0x77AC168 Offset: 0x77AC168 VA: 0x77AC168
	private void set_LeftTeammateStateArray(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AC170 Offset: 0x77AC170 VA: 0x77AC170
	public List<object> get_RightTeammateStateArray() { }

	[CompilerGenerated]
	// RVA: 0x77AC178 Offset: 0x77AC178 VA: 0x77AC178
	private void set_RightTeammateStateArray(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AC180 Offset: 0x77AC180 VA: 0x77AC180
	public int get_LeftTeammateFlagCount() { }

	[CompilerGenerated]
	// RVA: 0x77AC188 Offset: 0x77AC188 VA: 0x77AC188
	private void set_LeftTeammateFlagCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC190 Offset: 0x77AC190 VA: 0x77AC190
	public int get_RightTeammateFlagCount() { }

	[CompilerGenerated]
	// RVA: 0x77AC198 Offset: 0x77AC198 VA: 0x77AC198
	private void set_RightTeammateFlagCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC1A0 Offset: 0x77AC1A0 VA: 0x77AC1A0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AC1A8 Offset: 0x77AC1A8 VA: 0x77AC1A8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AC1B0 Offset: 0x77AC1B0 VA: 0x77AC1B0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AC45C Offset: 0x77AC45C VA: 0x77AC45C
	public void OnDestroy() { }

	// RVA: 0x77AC5D4 Offset: 0x77AC5D4 VA: 0x77AC5D4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
