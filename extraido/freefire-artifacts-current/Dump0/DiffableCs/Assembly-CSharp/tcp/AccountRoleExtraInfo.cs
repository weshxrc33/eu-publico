// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountRoleExtraInfo : IMessage // TypeDefIndex: 1564
{

	// Fields
	[ProtoMember(1)]
	public uint role; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string country_code; // 0x18
	[ProtoMember(3)]
	public uint year_obtained; // 0x20
	[ProtoMember(4)]
	public long expire_time; // 0x28

	// Methods

	// RVA: 0x2200400 Offset: 0x2200400 VA: 0x2200400
	public void .ctor() { }

	// RVA: 0x2200464 Offset: 0x2200464 VA: 0x2200464 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
