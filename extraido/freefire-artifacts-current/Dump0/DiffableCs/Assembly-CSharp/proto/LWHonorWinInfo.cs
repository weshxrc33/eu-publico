// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LWHonorWinInfo : IMessage // TypeDefIndex: 7459
{

	// Fields
	[ProtoMember(1)]
	public ulong opponent_id; // 0x10
	[ProtoMember(2)]
	public long expire_at; // 0x18

	// Methods

	// RVA: 0x3A9328C Offset: 0x3A9328C VA: 0x3A9328C
	public void .ctor() { }

	// RVA: 0x3A93294 Offset: 0x3A93294 VA: 0x3A93294 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
