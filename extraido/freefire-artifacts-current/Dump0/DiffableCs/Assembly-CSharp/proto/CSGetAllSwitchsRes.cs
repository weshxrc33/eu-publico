// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAllSwitchsRes : IMessage // TypeDefIndex: 8282
{

	// Fields
	[ProtoMember(1)]
	public List<SwitchDesc> switchs; // 0x10

	// Methods

	// RVA: 0x3BB09D0 Offset: 0x3BB09D0 VA: 0x3BB09D0
	public void .ctor() { }

	// RVA: 0x3BB0A5C Offset: 0x3BB0A5C VA: 0x3BB0A5C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
