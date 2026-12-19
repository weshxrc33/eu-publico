// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityTagDesc : IMessage // TypeDefIndex: 11131
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name_key; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string color; // 0x20

	// Methods

	// RVA: 0x41B2930 Offset: 0x41B2930 VA: 0x41B2930
	public void .ctor() { }

	// RVA: 0x41B29A4 Offset: 0x41B29A4 VA: 0x41B29A4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
