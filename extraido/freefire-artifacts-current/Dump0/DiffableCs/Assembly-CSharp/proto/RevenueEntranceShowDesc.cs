// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RevenueEntranceShowDesc : IMessage // TypeDefIndex: 10870
{

	// Fields
	[ProtoMember(1)]
	public uint entrance_type; // 0x10
	[ProtoMember(2)]
	public uint priority; // 0x14

	// Methods

	// RVA: 0x40A8CF0 Offset: 0x40A8CF0 VA: 0x40A8CF0
	public void .ctor() { }

	// RVA: 0x40A8CF8 Offset: 0x40A8CF8 VA: 0x40A8CF8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
