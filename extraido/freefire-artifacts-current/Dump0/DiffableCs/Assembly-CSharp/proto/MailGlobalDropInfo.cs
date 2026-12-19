// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MailGlobalDropInfo : IMessage // TypeDefIndex: 6630
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string url; // 0x18
	[ProtoMember(3)]
	public uint award_time; // 0x20

	// Methods

	// RVA: 0x398BBCC Offset: 0x398BBCC VA: 0x398BBCC
	public void .ctor() { }

	// RVA: 0x398BC30 Offset: 0x398BC30 VA: 0x398BC30 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
