// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamMatchInfoSimpleHudRepItem // TypeDefIndex: 14149
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1030000;
	public const int PROP_ID_LEFTTEAMSCORE = -1030001;
	public const int PROP_ID_RIGHTTEAMSCORE = -1030002;
	public const int PROP_ID_LEFTTEAMMATEALIVECOUNT = -1030003;
	public const int PROP_ID_RIGHTTEAMMATEALIVECOUNT = -1030004;
	public const int PROP_ID_LEFTICONSPRITENAME = -1030005;
	public const int PROP_ID_RIGHTICONSPRITENAME = -1030006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x20
	public Action<int> OnRightTeamScoreChangeEvent; // 0x28
	public Action<int> OnLeftTeammateAliveCountChangeEvent; // 0x30
	public Action<int> OnRightTeammateAliveCountChangeEvent; // 0x38
	public Action<string> OnLeftIconSpriteNameChangeEvent; // 0x40
	public Action<string> OnRightIconSpriteNameChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <LeftTeammateAliveCount>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <RightTeammateAliveCount>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <LeftIconSpriteName>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <RightIconSpriteName>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool OpenState { get; set; }
	public int LeftTeamScore { get; set; }
	public int RightTeamScore { get; set; }
	public int LeftTeammateAliveCount { get; set; }
	public int RightTeammateAliveCount { get; set; }
	public string LeftIconSpriteName { get; set; }
	public string RightIconSpriteName { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AC858 Offset: 0x77AC858 VA: 0x77AC858
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AC860 Offset: 0x77AC860 VA: 0x77AC860
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AC868 Offset: 0x77AC868 VA: 0x77AC868
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AC870 Offset: 0x77AC870 VA: 0x77AC870
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC878 Offset: 0x77AC878 VA: 0x77AC878
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AC880 Offset: 0x77AC880 VA: 0x77AC880
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC888 Offset: 0x77AC888 VA: 0x77AC888
	public int get_LeftTeammateAliveCount() { }

	[CompilerGenerated]
	// RVA: 0x77AC890 Offset: 0x77AC890 VA: 0x77AC890
	private void set_LeftTeammateAliveCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC898 Offset: 0x77AC898 VA: 0x77AC898
	public int get_RightTeammateAliveCount() { }

	[CompilerGenerated]
	// RVA: 0x77AC8A0 Offset: 0x77AC8A0 VA: 0x77AC8A0
	private void set_RightTeammateAliveCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AC8A8 Offset: 0x77AC8A8 VA: 0x77AC8A8
	public string get_LeftIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x77AC8B0 Offset: 0x77AC8B0 VA: 0x77AC8B0
	private void set_LeftIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AC8B8 Offset: 0x77AC8B8 VA: 0x77AC8B8
	public string get_RightIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x77AC8C0 Offset: 0x77AC8C0 VA: 0x77AC8C0
	private void set_RightIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AC8C8 Offset: 0x77AC8C8 VA: 0x77AC8C8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AC8D0 Offset: 0x77AC8D0 VA: 0x77AC8D0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AC8D8 Offset: 0x77AC8D8 VA: 0x77AC8D8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77ACB48 Offset: 0x77ACB48 VA: 0x77ACB48
	public void OnDestroy() { }

	// RVA: 0x77ACCA0 Offset: 0x77ACCA0 VA: 0x77ACCA0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
