// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EsportsMailInfo : IMessage // TypeDefIndex: 6633
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string esports_name; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string award_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string award_description; // 0x20
	[ProtoMember(4)]
	public uint rank; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string deep_link; // 0x30

	// Methods

	// RVA: 0x398BFD8 Offset: 0x398BFD8 VA: 0x398BFD8
	public void .ctor() { }

	// RVA: 0x398C06C Offset: 0x398C06C VA: 0x398C06C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
