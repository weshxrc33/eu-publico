// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamRoundScoreBannerHudRepItem // TypeDefIndex: 14152
{

	// Fields
	public const int PROP_ID_LOCSWITCH = -1018000;
	public const int PROP_ID_ROUNDNUM = -1018001;
	public const int PROP_ID_LEFTTEAMINDEX = -1018002;
	public const int PROP_ID_LEFTTEAMNAME = -1018003;
	public const int PROP_ID_LEFTTEAMSCORE = -1018004;
	public const int PROP_ID_RIGHTTEAMNAME = -1018005;
	public const int PROP_ID_RIGHTTEAMSCORE = -1018006;
	public const int PROP_ID_OPENSTATE = -1018007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnLocSwitchChangeEvent; // 0x18
	public Action<int> OnRoundNumChangeEvent; // 0x20
	public Action<int> OnLeftTeamIndexChangeEvent; // 0x28
	public Action<string> OnLeftTeamNameChangeEvent; // 0x30
	public Action<int> OnLeftTeamScoreChangeEvent; // 0x38
	public Action<string> OnRightTeamNameChangeEvent; // 0x40
	public Action<int> OnRightTeamScoreChangeEvent; // 0x48
	public Action<bool> OnOpenStateChangeEvent; // 0x50
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <RoundNum>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <LeftTeamIndex>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <LeftTeamName>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <LeftTeamScore>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <RightTeamName>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <RightTeamScore>k__BackingField; // 0x80
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x84
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public bool LocSwitch { get; set; }
	public int RoundNum { get; set; }
	public int LeftTeamIndex { get; set; }
	public string LeftTeamName { get; set; }
	public int LeftTeamScore { get; set; }
	public string RightTeamName { get; set; }
	public int RightTeamScore { get; set; }
	public bool OpenState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AE5E8 Offset: 0x77AE5E8 VA: 0x77AE5E8
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77AE5F0 Offset: 0x77AE5F0 VA: 0x77AE5F0
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AE5F8 Offset: 0x77AE5F8 VA: 0x77AE5F8
	public int get_RoundNum() { }

	[CompilerGenerated]
	// RVA: 0x77AE600 Offset: 0x77AE600 VA: 0x77AE600
	private void set_RoundNum(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AE608 Offset: 0x77AE608 VA: 0x77AE608
	public int get_LeftTeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x77AE610 Offset: 0x77AE610 VA: 0x77AE610
	private void set_LeftTeamIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AE618 Offset: 0x77AE618 VA: 0x77AE618
	public string get_LeftTeamName() { }

	[CompilerGenerated]
	// RVA: 0x77AE620 Offset: 0x77AE620 VA: 0x77AE620
	private void set_LeftTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AE628 Offset: 0x77AE628 VA: 0x77AE628
	public int get_LeftTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AE630 Offset: 0x77AE630 VA: 0x77AE630
	private void set_LeftTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AE638 Offset: 0x77AE638 VA: 0x77AE638
	public string get_RightTeamName() { }

	[CompilerGenerated]
	// RVA: 0x77AE640 Offset: 0x77AE640 VA: 0x77AE640
	private void set_RightTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AE648 Offset: 0x77AE648 VA: 0x77AE648
	public int get_RightTeamScore() { }

	[CompilerGenerated]
	// RVA: 0x77AE650 Offset: 0x77AE650 VA: 0x77AE650
	private void set_RightTeamScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AE658 Offset: 0x77AE658 VA: 0x77AE658
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AE660 Offset: 0x77AE660 VA: 0x77AE660
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AE668 Offset: 0x77AE668 VA: 0x77AE668
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AE670 Offset: 0x77AE670 VA: 0x77AE670
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AE678 Offset: 0x77AE678 VA: 0x77AE678
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AE900 Offset: 0x77AE900 VA: 0x77AE900
	public void OnDestroy() { }

	// RVA: 0x77AEA68 Offset: 0x77AEA68 VA: 0x77AEA68
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
