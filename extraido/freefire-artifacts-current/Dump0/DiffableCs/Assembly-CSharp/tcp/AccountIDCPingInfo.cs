// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountIDCPingInfo : IMessage // TypeDefIndex: 2326
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string idc; // 0x10
	[ProtoMember(2)]
	public int ping; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string lock_region; // 0x20

	// Methods

	// RVA: 0x22106A4 Offset: 0x22106A4 VA: 0x22106A4
	public void .ctor() { }

	// RVA: 0x2210718 Offset: 0x2210718 VA: 0x2210718 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
