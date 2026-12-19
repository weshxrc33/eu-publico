// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SecretMissionDesc // TypeDefIndex: 10270
{

	// Fields
	[ProtoMember(1)]
	public uint secret_mission_id; // 0x10
	[ProtoMember(2)]
	public uint max_key_exchanged_num; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string additional_message; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string prefix_code; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string mission_title; // 0x28
	[ProtoMember(6)]
	public long start_time; // 0x30
	[ProtoMember(7)]
	public long end_time; // 0x38

	// Methods

	// RVA: 0x3DBF974 Offset: 0x3DBF974 VA: 0x3DBF974
	public void .ctor() { }
}
