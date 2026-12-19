// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSQuitControlDescRes : IMessage // TypeDefIndex: 8287
{

	// Fields
	[ProtoMember(1)]
	public List<QuitControlDesc> quit_control_settings; // 0x10

	// Methods

	// RVA: 0x3BB1538 Offset: 0x3BB1538 VA: 0x3BB1538
	public void .ctor() { }

	// RVA: 0x3BB15C4 Offset: 0x3BB15C4 VA: 0x3BB15C4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
