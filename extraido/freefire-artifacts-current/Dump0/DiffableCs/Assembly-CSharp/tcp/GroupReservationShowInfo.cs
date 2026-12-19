// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupReservationShowInfo : IMessage, IComparable // TypeDefIndex: 1853
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string nickname; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public ulong game_start_ts; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x38
	[ProtoMember(7)]
	public uint map_id; // 0x3C
	[ProtoMember(8)]
	public ExternalIconInfo external_icon_info; // 0x40
	[ProtoMember(9)]
	public uint match_mode; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string lock_region; // 0x50
	private int m_Priority; // 0x58

	// Properties
	public int Priority { get; set; }

	// Methods

	// RVA: 0x2208A14 Offset: 0x2208A14 VA: 0x2208A14
	public void .ctor() { }

	// RVA: 0x2208A94 Offset: 0x2208A94 VA: 0x2208A94
	private void OnConstructor() { }

	// RVA: 0x2208AA0 Offset: 0x2208AA0 VA: 0x2208AA0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x2208D38 Offset: 0x2208D38 VA: 0x2208D38
	public int get_Priority() { }

	// RVA: 0x2208D40 Offset: 0x2208D40 VA: 0x2208D40
	public void set_Priority(int value) { }

	// RVA: 0x2208D48 Offset: 0x2208D48 VA: 0x2208D48 Slot: 5
	public int CompareTo(object obj) { }
}
