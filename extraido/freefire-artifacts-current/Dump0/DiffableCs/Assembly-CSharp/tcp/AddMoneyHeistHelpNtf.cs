// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AddMoneyHeistHelpNtf // TypeDefIndex: 1928
{

	// Fields
	[ProtoMember(1)]
	public ulong helper_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string helper_name; // 0x18
	[ProtoMember(3)]
	public uint deposit; // 0x20
	[ProtoMember(4)]
	public uint current_speed_from_friend; // 0x24
	[ProtoMember(5)]
	public uint speed_change_time; // 0x28

	// Methods

	// RVA: 0x220A02C Offset: 0x220A02C VA: 0x220A02C
	public void .ctor() { }
}
