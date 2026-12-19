// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamFactionHudRepItem // TypeDefIndex: 14145
{

	// Fields
	public const int PROP_ID_LOCSWITCH = -1017000;
	public const int PROP_ID_LEFTTEAMNAME = -1017001;
	public const int PROP_ID_LEFTTEAMDESC = -1017002;
	public const int PROP_ID_RIGHTTEAMNAME = -1017003;
	public const int PROP_ID_RIGHTTEAMDESC = -1017004;
	public const int PROP_ID_OPENSTATE = -1017005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnLocSwitchChangeEvent; // 0x18
	public Action<string> OnLeftTeamNameChangeEvent; // 0x20
	public Action<string> OnLeftTeamDescChangeEvent; // 0x28
	public Action<string> OnRightTeamNameChangeEvent; // 0x30
	public Action<string> OnRightTeamDescChangeEvent; // 0x38
	public Action<bool> OnOpenStateChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <LeftTeamName>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <LeftTeamDesc>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <RightTeamName>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <RightTeamDesc>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool LocSwitch { get; set; }
	public string LeftTeamName { get; set; }
	public string LeftTeamDesc { get; set; }
	public string RightTeamName { get; set; }
	public string RightTeamDesc { get; set; }
	public bool OpenState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AAC88 Offset: 0x77AAC88 VA: 0x77AAC88
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77AAC90 Offset: 0x77AAC90 VA: 0x77AAC90
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AAC98 Offset: 0x77AAC98 VA: 0x77AAC98
	public string get_LeftTeamName() { }

	[CompilerGenerated]
	// RVA: 0x77AACA0 Offset: 0x77AACA0 VA: 0x77AACA0
	private void set_LeftTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AACA8 Offset: 0x77AACA8 VA: 0x77AACA8
	public string get_LeftTeamDesc() { }

	[CompilerGenerated]
	// RVA: 0x77AACB0 Offset: 0x77AACB0 VA: 0x77AACB0
	private void set_LeftTeamDesc(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AACB8 Offset: 0x77AACB8 VA: 0x77AACB8
	public string get_RightTeamName() { }

	[CompilerGenerated]
	// RVA: 0x77AACC0 Offset: 0x77AACC0 VA: 0x77AACC0
	private void set_RightTeamName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AACC8 Offset: 0x77AACC8 VA: 0x77AACC8
	public string get_RightTeamDesc() { }

	[CompilerGenerated]
	// RVA: 0x77AACD0 Offset: 0x77AACD0 VA: 0x77AACD0
	private void set_RightTeamDesc(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AACD8 Offset: 0x77AACD8 VA: 0x77AACD8
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AACE0 Offset: 0x77AACE0 VA: 0x77AACE0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AACE8 Offset: 0x77AACE8 VA: 0x77AACE8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AACF0 Offset: 0x77AACF0 VA: 0x77AACF0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AACF8 Offset: 0x77AACF8 VA: 0x77AACF8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AAF58 Offset: 0x77AAF58 VA: 0x77AAF58
	public void OnDestroy() { }

	// RVA: 0x77AB0A0 Offset: 0x77AB0A0 VA: 0x77AB0A0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
