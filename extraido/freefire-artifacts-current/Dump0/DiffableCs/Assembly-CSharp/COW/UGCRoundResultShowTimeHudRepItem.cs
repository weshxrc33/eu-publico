// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRoundResultShowTimeHudRepItem // TypeDefIndex: 14104
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1016000;
	public const int PROP_ID_SHOWTIMETYPE = -1016001;
	public const int PROP_ID_SHOWTWOTEAMSCORE = -1016002;
	public const int PROP_ID_LEFTTEAMSCORE = -1016003;
	public const int PROP_ID_RIGHTTEAMSCORE = -1016004;
	public const int PROP_ID_PHASEENDTIME = -1016005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnShowTimeTypeChangeEvent; // 0x20
	public Action<bool> OnShowTwoTeamScoreChangeEvent; // 0x28
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x30
	public Action<int> OnRightTeamScoreChangeEvent; // 0x38
	public Action<int> OnPhaseEndTimeChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <ShowTimeType>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <ShowTwoTeamScore>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <PhaseEndTime>k__BackingField; // 0x5C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public bool OpenState { get; set; }
	public int ShowTimeType { get; set; }
	public bool ShowTwoTeamScore { get; set; }
	public int LeftTeamScore { get; set; }
	public int RightTeamScore { get; set; }
	public int PhaseEndTime { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779A228 Offset: 0x779A228 VA: 0x779A228
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x779A230 Offset: 0x779A230 VA: 0x779A230
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779A238 Offset: 0x779A238 VA: 0x779A238
	public int get_ShowTimeType() { }

	[CompilerGenerated]
	// RVA: 0x779A240 Offset: 0x779A240 VA: 0x779A240
	private void set_ShowTimeType(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A248 Offset: 0x779A248 VA: 0x779A248
	public bool get_ShowTwoTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x779A250 Offset: 0x779A250 VA: 0x779A250
	private void set_ShowTwoTeamScore(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779A258 Offset: 0x779A258 VA: 0x779A258
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x779A260 Offset: 0x779A260 VA: 0x779A260
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A268 Offset: 0x779A268 VA: 0x779A268
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x779A270 Offset: 0x779A270 VA: 0x779A270
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A278 Offset: 0x779A278 VA: 0x779A278
	public int get_PhaseEndTime() { }

	[CompilerGenerated]
	// RVA: 0x779A280 Offset: 0x779A280 VA: 0x779A280
	private void set_PhaseEndTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x779A288 Offset: 0x779A288 VA: 0x779A288
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779A290 Offset: 0x779A290 VA: 0x779A290
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779A298 Offset: 0x779A298 VA: 0x779A298
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779A4B8 Offset: 0x779A4B8 VA: 0x779A4B8
	public void OnDestroy() { }

	// RVA: 0x779A600 Offset: 0x779A600 VA: 0x779A600
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
