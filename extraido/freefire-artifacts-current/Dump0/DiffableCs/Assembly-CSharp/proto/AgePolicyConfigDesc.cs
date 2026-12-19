// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AgePolicyConfigDesc // TypeDefIndex: 11072
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string ip; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string minor_strategy; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string minor_major_change_date; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string unlegislated_expire_date; // 0x38
	[ProtoMember(7)]
	public uint ban_list_check_time; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string undisclosed_strategy; // 0x48

	// Methods

	// RVA: 0x40B1DC4 Offset: 0x40B1DC4 VA: 0x40B1DC4
	public void .ctor() { }
}
