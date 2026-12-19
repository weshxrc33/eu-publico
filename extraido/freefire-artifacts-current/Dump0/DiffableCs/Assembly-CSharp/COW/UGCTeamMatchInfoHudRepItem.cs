// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTeamMatchInfoHudRepItem // TypeDefIndex: 14129
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1024000;
	public const int PROP_ID_LOCSWITCH = -1024001;
	public const int PROP_ID_OFFSETPOSITION = -1024002;
	public const int PROP_ID_RANK = -1024003;
	public const int PROP_ID_TEAMCOLOR = -1024004;
	public const int PROP_ID_ICONSPRITENAME = -1024005;
	public const int PROP_ID_SHOWFRAME = -1024006;
	public const int PROP_ID_SCORETEXTKEY = -1024007;
	public const int PROP_ID_SCORETEXTKEY_PARAMS = -1024008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<Vector3> OnOffsetPositionChangeEvent; // 0x28
	public Action<int> OnRankChangeEvent; // 0x30
	public Action<int> OnTeamColorChangeEvent; // 0x38
	public Action<string> OnIconSpriteNameChangeEvent; // 0x40
	public Action<bool> OnShowFrameChangeEvent; // 0x48
	public Action<string> OnScoreTextKeyChangeEvent; // 0x50
	public Action<List<object>> OnScoreTextKey_ParamsChangeEvent; // 0x58
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x61
	[CompilerGenerated]
	private Vector3 <OffsetPosition>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <Rank>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <TeamColor>k__BackingField; // 0x74
	[CompilerGenerated]
	private string <IconSpriteName>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <ShowFrame>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <ScoreTextKey>k__BackingField; // 0x88
	[CompilerGenerated]
	private List<object> <ScoreTextKey_Params>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public Vector3 OffsetPosition { get; set; }
	public int Rank { get; set; }
	public int TeamColor { get; set; }
	public string IconSpriteName { get; set; }
	public bool ShowFrame { get; set; }
	public string ScoreTextKey { get; set; }
	public List<object> ScoreTextKey_Params { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A3E24 Offset: 0x77A3E24 VA: 0x77A3E24
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77A3E2C Offset: 0x77A3E2C VA: 0x77A3E2C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E34 Offset: 0x77A3E34 VA: 0x77A3E34
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A3E3C Offset: 0x77A3E3C VA: 0x77A3E3C
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E44 Offset: 0x77A3E44 VA: 0x77A3E44
	public Vector3 get_OffsetPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A3E50 Offset: 0x77A3E50 VA: 0x77A3E50
	private void set_OffsetPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E5C Offset: 0x77A3E5C VA: 0x77A3E5C
	public int get_Rank() { }

	[CompilerGenerated]
	// RVA: 0x77A3E64 Offset: 0x77A3E64 VA: 0x77A3E64
	private void set_Rank(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E6C Offset: 0x77A3E6C VA: 0x77A3E6C
	public int get_TeamColor() { }

	[CompilerGenerated]
	// RVA: 0x77A3E74 Offset: 0x77A3E74 VA: 0x77A3E74
	private void set_TeamColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E7C Offset: 0x77A3E7C VA: 0x77A3E7C
	public string get_IconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x77A3E84 Offset: 0x77A3E84 VA: 0x77A3E84
	private void set_IconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E8C Offset: 0x77A3E8C VA: 0x77A3E8C
	public bool get_ShowFrame() { }

	[CompilerGenerated]
	// RVA: 0x77A3E94 Offset: 0x77A3E94 VA: 0x77A3E94
	private void set_ShowFrame(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A3E9C Offset: 0x77A3E9C VA: 0x77A3E9C
	public string get_ScoreTextKey() { }

	[CompilerGenerated]
	// RVA: 0x77A3EA4 Offset: 0x77A3EA4 VA: 0x77A3EA4
	private void set_ScoreTextKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A3EAC Offset: 0x77A3EAC VA: 0x77A3EAC
	public List<object> get_ScoreTextKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x77A3EB4 Offset: 0x77A3EB4 VA: 0x77A3EB4
	private void set_ScoreTextKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A3EBC Offset: 0x77A3EBC VA: 0x77A3EBC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A3EC4 Offset: 0x77A3EC4 VA: 0x77A3EC4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A3ECC Offset: 0x77A3ECC VA: 0x77A3ECC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A4198 Offset: 0x77A4198 VA: 0x77A4198
	public void OnDestroy() { }

	// RVA: 0x77A4310 Offset: 0x77A4310 VA: 0x77A4310
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
