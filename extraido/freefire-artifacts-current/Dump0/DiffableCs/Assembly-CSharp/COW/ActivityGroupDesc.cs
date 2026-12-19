// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ActivityGroupDesc // TypeDefIndex: 25243
{

	// Fields
	public uint group_id; // 0x10
	public string act_title; // 0x18
	public string act_text; // 0x20
	public uint act_style; // 0x28
	public string image_url; // 0x30
	public string image_url_for_lobby; // 0x38
	public string image_url_for_top_up; // 0x40
	public uint activity_type; // 0x48
	public uint activity_id; // 0x4C
	public uint sort_id; // 0x50
	public uint is_process_show; // 0x54
	public uint act_tag; // 0x58
	public uint go_pos; // 0x5C
	public ulong show_time; // 0x60
	public ulong start_time; // 0x68
	public ulong end_time; // 0x70
	public uint cdt_value; // 0x78
	public string cfg_starttime; // 0x80
	public string cfg_endtime; // 0x88
	public uint table_type; // 0x90
	public EActivity.SubType sub_type; // 0x94
	public ulong[] hint_reset_times; // 0x98
	public AwardDesc award_model; // 0xA0
	public List<ClientActivityDesc> activityList; // 0xA8
	public uint recharge_show; // 0xB0
	public bool is_stay_after_finished; // 0xB4
	public bool is_hide_end_time; // 0xB5
	public long show_end_time; // 0xB8
	public uint show_end_time_style; // 0xC0
	public long real_end_time; // 0xC8
	[CompilerGenerated]
	private Dictionary<uint, List<ClientActivityDesc>> <ThirdTabDict>k__BackingField; // 0xD0
	public bool awarded; // 0xD8
	public bool IsActivityOpenByFriendReunion; // 0xD9

	// Properties
	public Dictionary<uint, List<ClientActivityDesc>> ThirdTabDict { get; set; }
	public bool AwardedAndHide { get; }
	public bool IsFriendReunionActivity { get; }
	public bool IsFriendReunionActivityBigEvent { get; }
	public bool IsActivityOpen { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x460FF8C Offset: 0x460FF8C VA: 0x460FF8C
	private void set_ThirdTabDict(Dictionary<uint, List<ClientActivityDesc>> value) { }

	[CompilerGenerated]
	// RVA: 0x460FF94 Offset: 0x460FF94 VA: 0x460FF94
	public Dictionary<uint, List<ClientActivityDesc>> get_ThirdTabDict() { }

	// RVA: 0x460FF9C Offset: 0x460FF9C VA: 0x460FF9C
	public bool get_AwardedAndHide() { }

	// RVA: 0x4610018 Offset: 0x4610018 VA: 0x4610018
	public bool get_IsFriendReunionActivity() { }

	// RVA: 0x4610098 Offset: 0x4610098 VA: 0x4610098
	public bool get_IsFriendReunionActivityBigEvent() { }

	// RVA: 0x461011C Offset: 0x461011C VA: 0x461011C
	public bool get_IsActivityOpen() { }

	// RVA: 0x46101F4 Offset: 0x46101F4 VA: 0x46101F4
	public void .ctor(List<ClientActivityDesc> actList) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25242
{

	// Fields
	public static readonly ActivityGroupDesc.<>c <>9; // 0x0
	public static Comparison<ClientActivityDesc> <>9__44_0; // 0x8

	// Methods

	// RVA: 0x4610814 Offset: 0x4610814 VA: 0x4610814
	private static void .cctor() { }

	// RVA: 0x4610878 Offset: 0x4610878 VA: 0x4610878
	public void .ctor() { }

	// RVA: 0x4610880 Offset: 0x4610880 VA: 0x4610880
	internal int <.ctor>b__44_0(ClientActivityDesc a, ClientActivityDesc b) { }
}
