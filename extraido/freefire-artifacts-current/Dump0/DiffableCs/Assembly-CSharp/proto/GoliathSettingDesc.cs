// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GoliathSettingDesc // TypeDefIndex: 10566
{

	// Fields
	[ProtoMember(1)]
	public uint auto_departure_time; // 0x10
	[ProtoMember(2)]
	public uint web_event_open_time; // 0x14
	[ProtoMember(3)]
	public uint web_event_end_time; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string web_event_url; // 0x20
	[ProtoMember(5)]
	public uint token_id; // 0x28
	[ProtoMember(6)]
	public uint duo_extra_reward; // 0x2C
	[ProtoMember(7)]
	public uint trio_extra_reward; // 0x30
	[ProtoMember(8)]
	public uint squad_extra_reward; // 0x34

	// Methods

	// RVA: 0x3FB9710 Offset: 0x3FB9710 VA: 0x3FB9710
	public void .ctor() { }
}
