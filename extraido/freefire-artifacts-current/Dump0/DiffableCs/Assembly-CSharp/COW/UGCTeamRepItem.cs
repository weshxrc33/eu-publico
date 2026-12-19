// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTeamRepItem // TypeDefIndex: 14130
{

	// Fields
	public const int PROP_ID_ISACE = -15000;
	public const int PROP_ID_ALLPLAYERS = -15001;
	public const int PROP_ID_TEAMINDEX = -15002;
	public const int PROP_ID_HOSTILETEAMS = -15003;
	public const int PROP_ID_FRIENDLYTEAMS = -15004;
	public const int PROP_ID_TEAMSEQ = -15005;
	public const int PROP_ID_ISSHOWHUDNAME = -15006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<List<object>> OnHostileTeamsChangeEvent; // 0x18
	public Action<List<object>> OnFriendlyTeamsChangeEvent; // 0x20
	public Action<bool> OnIsShowHudNameChangeEvent; // 0x28
	[CompilerGenerated]
	private List<object> <HostileTeams>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<object> <FriendlyTeams>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <IsShowHudName>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public List<object> HostileTeams { get; set; }
	public List<object> FriendlyTeams { get; set; }
	public bool IsShowHudName { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A45C0 Offset: 0x77A45C0 VA: 0x77A45C0
	public List<object> get_HostileTeams() { }

	[CompilerGenerated]
	// RVA: 0x77A45C8 Offset: 0x77A45C8 VA: 0x77A45C8
	private void set_HostileTeams(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A45D0 Offset: 0x77A45D0 VA: 0x77A45D0
	public List<object> get_FriendlyTeams() { }

	[CompilerGenerated]
	// RVA: 0x77A45D8 Offset: 0x77A45D8 VA: 0x77A45D8
	private void set_FriendlyTeams(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A45E0 Offset: 0x77A45E0 VA: 0x77A45E0
	public bool get_IsShowHudName() { }

	[CompilerGenerated]
	// RVA: 0x77A45E8 Offset: 0x77A45E8 VA: 0x77A45E8
	private void set_IsShowHudName(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A45F0 Offset: 0x77A45F0 VA: 0x77A45F0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A45F8 Offset: 0x77A45F8 VA: 0x77A45F8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A4600 Offset: 0x77A4600 VA: 0x77A4600
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A47C8 Offset: 0x77A47C8 VA: 0x77A47C8
	public void OnDestroy() { }

	// RVA: 0x77A48E0 Offset: 0x77A48E0 VA: 0x77A48E0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
