// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountRoleInfo : IMessage // TypeDefIndex: 6617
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

	// RVA: 0x3988568 Offset: 0x3988568 VA: 0x3988568
	public void .ctor() { }

	// RVA: 0x39885CC Offset: 0x39885CC VA: 0x39885CC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
