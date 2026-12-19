// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamLeaderboardHudRepItem // TypeDefIndex: 14146
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1025000;
	public const int PROP_ID_LEFTTEAMINDEX = -1025001;
	public const int PROP_ID_RIGHTTEAMINDEX = -1025002;
	public const int PROP_ID_LEFTTEAMSCORE = -1025003;
	public const int PROP_ID_RIGHTTEAMSCORE = -1025004;
	public const int PROP_ID_PLAYERSCORETYPES = -1025005;
	public const int PROP_ID_LEFTPLAYERARRAY = -1025006;
	public const int PROP_ID_RIGHTPLAYERARRAY = -1025007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnLeftTeamIndexChangeEvent; // 0x20
	public Action<int> OnRightTeamIndexChangeEvent; // 0x28
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x30
	public Action<int> OnRightTeamScoreChangeEvent; // 0x38
	public Action<List<object>> OnPlayerScoreTypesChangeEvent; // 0x40
	public Action<List<object>> OnLeftPlayerArrayChangeEvent; // 0x48
	public Action<List<object>> OnRightPlayerArrayChangeEvent; // 0x50
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <LeftTeamIndex>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <RightTeamIndex>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <PlayerScoreTypes>k__BackingField; // 0x70
	[CompilerGenerated]
	private List<object> <LeftPlayerArray>k__BackingField; // 0x78
	[CompilerGenerated]
	private List<object> <RightPlayerArray>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public bool OpenState { get; set; }
	public int LeftTeamIndex { get; set; }
	public int RightTeamIndex { get; set; }
	public int LeftTeamScore { get; set; }
	public int RightTeamScore { get; set; }
	public List<object> PlayerScoreTypes { get; set; }
	public List<object> LeftPlayerArray { get; set; }
	public List<object> RightPlayerArray { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AB2C4 Offset: 0x77AB2C4 VA: 0x77AB2C4
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AB2CC Offset: 0x77AB2CC VA: 0x77AB2CC
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AB2D4 Offset: 0x77AB2D4 VA: 0x77AB2D4
	public int get_LeftTeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x77AB2DC Offset: 0x77AB2DC VA: 0x77AB2DC
	private void set_LeftTeamIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AB2E4 Offset: 0x77AB2E4 VA: 0x77AB2E4
	public int get_RightTeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x77AB2EC Offset: 0x77AB2EC VA: 0x77AB2EC
	private void set_RightTeamIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AB2F4 Offset: 0x77AB2F4 VA: 0x77AB2F4
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AB2FC Offset: 0x77AB2FC VA: 0x77AB2FC
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AB304 Offset: 0x77AB304 VA: 0x77AB304
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AB30C Offset: 0x77AB30C VA: 0x77AB30C
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AB314 Offset: 0x77AB314 VA: 0x77AB314
	public List<object> get_PlayerScoreTypes() { }

	[CompilerGenerated]
	// RVA: 0x77AB31C Offset: 0x77AB31C VA: 0x77AB31C
	private void set_PlayerScoreTypes(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AB324 Offset: 0x77AB324 VA: 0x77AB324
	public List<object> get_LeftPlayerArray() { }

	[CompilerGenerated]
	// RVA: 0x77AB32C Offset: 0x77AB32C VA: 0x77AB32C
	private void set_LeftPlayerArray(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AB334 Offset: 0x77AB334 VA: 0x77AB334
	public List<object> get_RightPlayerArray() { }

	[CompilerGenerated]
	// RVA: 0x77AB33C Offset: 0x77AB33C VA: 0x77AB33C
	private void set_RightPlayerArray(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AB344 Offset: 0x77AB344 VA: 0x77AB344
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AB34C Offset: 0x77AB34C VA: 0x77AB34C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AB354 Offset: 0x77AB354 VA: 0x77AB354
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AB5F8 Offset: 0x77AB5F8 VA: 0x77AB5F8
	public void OnDestroy() { }

	// RVA: 0x77AB760 Offset: 0x77AB760 VA: 0x77AB760
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
