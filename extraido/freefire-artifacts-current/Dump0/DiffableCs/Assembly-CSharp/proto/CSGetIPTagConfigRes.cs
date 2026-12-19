// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetIPTagConfigRes : IMessage // TypeDefIndex: 8065
{

	// Fields
	[ProtoMember(1)]
	public List<IPTagConfigDesc> ip_tag_config; // 0x10

	// Methods

	// RVA: 0x3BA5BDC Offset: 0x3BA5BDC VA: 0x3BA5BDC
	public void .ctor() { }

	// RVA: 0x3BA5C68 Offset: 0x3BA5C68 VA: 0x3BA5C68 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
