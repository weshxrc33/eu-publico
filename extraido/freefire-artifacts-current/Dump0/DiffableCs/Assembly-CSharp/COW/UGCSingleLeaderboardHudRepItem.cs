// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSingleLeaderboardHudRepItem // TypeDefIndex: 14111
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1034000;
	public const int PROP_ID_PLAYERS = -1034001;
	public const int PROP_ID_PLAYERRANKS = -1034002;
	public const int PROP_ID_PLAYERSCORETYPES = -1034003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<List<object>> OnPlayersChangeEvent; // 0x20
	public Action<List<object>> OnPlayerRanksChangeEvent; // 0x28
	public Action<List<object>> OnPlayerScoreTypesChangeEvent; // 0x30
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x38
	[CompilerGenerated]
	private List<object> <Players>k__BackingField; // 0x40
	[CompilerGenerated]
	private List<object> <PlayerRanks>k__BackingField; // 0x48
	[CompilerGenerated]
	private List<object> <PlayerScoreTypes>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public bool OpenState { get; set; }
	public List<object> Players { get; set; }
	public List<object> PlayerRanks { get; set; }
	public List<object> PlayerScoreTypes { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779CF08 Offset: 0x779CF08 VA: 0x779CF08
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x779CF10 Offset: 0x779CF10 VA: 0x779CF10
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779CF18 Offset: 0x779CF18 VA: 0x779CF18
	public List<object> get_Players() { }

	[CompilerGenerated]
	// RVA: 0x779CF20 Offset: 0x779CF20 VA: 0x779CF20
	private void set_Players(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779CF28 Offset: 0x779CF28 VA: 0x779CF28
	public List<object> get_PlayerRanks() { }

	[CompilerGenerated]
	// RVA: 0x779CF30 Offset: 0x779CF30 VA: 0x779CF30
	private void set_PlayerRanks(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779CF38 Offset: 0x779CF38 VA: 0x779CF38
	public List<object> get_PlayerScoreTypes() { }

	[CompilerGenerated]
	// RVA: 0x779CF40 Offset: 0x779CF40 VA: 0x779CF40
	private void set_PlayerScoreTypes(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779CF48 Offset: 0x779CF48 VA: 0x779CF48
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779CF50 Offset: 0x779CF50 VA: 0x779CF50
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779CF58 Offset: 0x779CF58 VA: 0x779CF58
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779D16C Offset: 0x779D16C VA: 0x779D16C
	public void OnDestroy() { }

	// RVA: 0x779D294 Offset: 0x779D294 VA: 0x779D294
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
