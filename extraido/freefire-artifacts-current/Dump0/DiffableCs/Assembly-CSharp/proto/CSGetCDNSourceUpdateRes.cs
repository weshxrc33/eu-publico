// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCDNSourceUpdateRes : IMessage // TypeDefIndex: 8201
{

	// Fields
	[ProtoMember(1)]
	public List<CDNSourceUpdateDesc> cdn_source_update_descs; // 0x10

	// Methods

	// RVA: 0x3BAA52C Offset: 0x3BAA52C VA: 0x3BAA52C
	public void .ctor() { }

	// RVA: 0x3BAA5B8 Offset: 0x3BAA5B8 VA: 0x3BAA5B8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
