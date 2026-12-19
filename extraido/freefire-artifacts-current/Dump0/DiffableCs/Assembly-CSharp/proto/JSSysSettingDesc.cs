// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class JSSysSettingDesc // TypeDefIndex: 11138
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint min_token_consume; // 0x14
	[ProtoMember(3)]
	public uint event_trigger_range; // 0x18
	[ProtoMember(4)]
	public uint event_waiting_time; // 0x1C
	[ProtoMember(5)]
	public AwardDesc award; // 0x20
	[ProtoMember(6)]
	public uint go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string sub_go_pos; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string backup_sub_go_pos; // 0x38

	// Methods

	// RVA: 0x41B2E44 Offset: 0x41B2E44 VA: 0x41B2E44
	public void .ctor() { }
}
