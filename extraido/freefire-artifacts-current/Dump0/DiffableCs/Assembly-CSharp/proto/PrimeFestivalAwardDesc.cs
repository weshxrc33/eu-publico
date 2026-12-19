// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeFestivalAwardDesc : IMessage // TypeDefIndex: 10738
{

	// Fields
	[ProtoMember(1)]
	public uint festival_id; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> Rewards; // 0x18

	// Methods

	// RVA: 0x3FBFD34 Offset: 0x3FBFD34 VA: 0x3FBFD34
	public void .ctor() { }

	// RVA: 0x3FBFDC0 Offset: 0x3FBFDC0 VA: 0x3FBFDC0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
