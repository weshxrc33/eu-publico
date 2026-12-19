// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFest21BSettingDesc // TypeDefIndex: 10635
{

	// Fields
	[ProtoMember(1)]
	public uint sugar_token_id; // 0x10
	[ProtoMember(2)]
	public uint exchange_token_id; // 0x14
	[ProtoMember(3)]
	public uint premission_unlock_level; // 0x18
	[ProtoMember(4)]
	public long second_period_start_time_stamp; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string cdn_url; // 0x28
	[ProtoMember(6)]
	public long second_mission_start_time_stamp; // 0x30

	// Methods

	// RVA: 0x3FBBA28 Offset: 0x3FBBA28 VA: 0x3FBBA28
	public void .ctor() { }
}
