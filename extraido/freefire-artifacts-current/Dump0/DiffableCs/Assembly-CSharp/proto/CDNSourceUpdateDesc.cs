// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CDNSourceUpdateDesc : IMessage // TypeDefIndex: 10398
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string url; // 0x18
	[ProtoMember(3)]
	public uint version_index; // 0x20
	[ProtoMember(4)]
	public uint type; // 0x24
	[DefaultValue("")]
	[ProtoMember(5)]
	public string version; // 0x28

	// Methods

	// RVA: 0x3EC11F4 Offset: 0x3EC11F4 VA: 0x3EC11F4
	public void .ctor() { }

	// RVA: 0x3EC1268 Offset: 0x3EC1268 VA: 0x3EC1268 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
