// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTeamRoundScoreBannerHudRepItem // TypeDefIndex: 14131
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1014000;
	public const int PROP_ID_LOCSWITCH = -1014001;
	public const int PROP_ID_FIRSTSCORETITLELOCKEY = -1014002;
	public const int PROP_ID_FIRSTSCOREVALUELOCKEY = -1014003;
	public const int PROP_ID_FIRSTSCOREVALUELOCKEY_PARAMS = -1014004;
	public const int PROP_ID_SECONDSCORETITLELOCKEY = -1014005;
	public const int PROP_ID_SECONDSCOREVALUELOCKEY = -1014006;
	public const int PROP_ID_SECONDSCOREVALUELOCKEY_PARAMS = -1014007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnFirstScoreTitleLocKeyChangeEvent; // 0x28
	public Action<string> OnFirstScoreValueLocKeyChangeEvent; // 0x30
	public Action<List<object>> OnFirstScoreValueLocKey_ParamsChangeEvent; // 0x38
	public Action<string> OnSecondScoreTitleLocKeyChangeEvent; // 0x40
	public Action<string> OnSecondScoreValueLocKeyChangeEvent; // 0x48
	public Action<List<object>> OnSecondScoreValueLocKey_ParamsChangeEvent; // 0x50
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x59
	[CompilerGenerated]
	private string <FirstScoreTitleLocKey>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <FirstScoreValueLocKey>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <FirstScoreValueLocKey_Params>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <SecondScoreTitleLocKey>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <SecondScoreValueLocKey>k__BackingField; // 0x80
	[CompilerGenerated]
	private List<object> <SecondScoreValueLocKey_Params>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string FirstScoreTitleLocKey { get; set; }
	public string FirstScoreValueLocKey { get; set; }
	public List<object> FirstScoreValueLocKey_Params { get; set; }
	public string SecondScoreTitleLocKey { get; set; }
	public string SecondScoreValueLocKey { get; set; }
	public List<object> SecondScoreValueLocKey_Params { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A4A84 Offset: 0x77A4A84 VA: 0x77A4A84
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77A4A8C Offset: 0x77A4A8C VA: 0x77A4A8C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A4A94 Offset: 0x77A4A94 VA: 0x77A4A94
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A4A9C Offset: 0x77A4A9C VA: 0x77A4A9C
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A4AA4 Offset: 0x77A4AA4 VA: 0x77A4AA4
	public string get_FirstScoreTitleLocKey() { }

	[CompilerGenerated]
	// RVA: 0x77A4AAC Offset: 0x77A4AAC VA: 0x77A4AAC
	private void set_FirstScoreTitleLocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A4AB4 Offset: 0x77A4AB4 VA: 0x77A4AB4
	public string get_FirstScoreValueLocKey() { }

	[CompilerGenerated]
	// RVA: 0x77A4ABC Offset: 0x77A4ABC VA: 0x77A4ABC
	private void set_FirstScoreValueLocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A4AC4 Offset: 0x77A4AC4 VA: 0x77A4AC4
	public List<object> get_FirstScoreValueLocKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x77A4ACC Offset: 0x77A4ACC VA: 0x77A4ACC
	private void set_FirstScoreValueLocKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A4AD4 Offset: 0x77A4AD4 VA: 0x77A4AD4
	public string get_SecondScoreTitleLocKey() { }

	[CompilerGenerated]
	// RVA: 0x77A4ADC Offset: 0x77A4ADC VA: 0x77A4ADC
	private void set_SecondScoreTitleLocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A4AE4 Offset: 0x77A4AE4 VA: 0x77A4AE4
	public string get_SecondScoreValueLocKey() { }

	[CompilerGenerated]
	// RVA: 0x77A4AEC Offset: 0x77A4AEC VA: 0x77A4AEC
	private void set_SecondScoreValueLocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A4AF4 Offset: 0x77A4AF4 VA: 0x77A4AF4
	public List<object> get_SecondScoreValueLocKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x77A4AFC Offset: 0x77A4AFC VA: 0x77A4AFC
	private void set_SecondScoreValueLocKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A4B04 Offset: 0x77A4B04 VA: 0x77A4B04
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A4B0C Offset: 0x77A4B0C VA: 0x77A4B0C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A4B14 Offset: 0x77A4B14 VA: 0x77A4B14
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A4DE8 Offset: 0x77A4DE8 VA: 0x77A4DE8
	public void OnDestroy() { }

	// RVA: 0x77A4F50 Offset: 0x77A4F50 VA: 0x77A4F50
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
