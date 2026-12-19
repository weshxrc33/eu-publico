// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAdvertRes : IMessage // TypeDefIndex: 8194
{

	// Fields
	[ProtoMember(1)]
	public List<AdvertDesc> advert_items; // 0x10

	// Methods

	// RVA: 0x3BA97D0 Offset: 0x3BA97D0 VA: 0x3BA97D0
	public void .ctor() { }

	// RVA: 0x3BA985C Offset: 0x3BA985C VA: 0x3BA985C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
