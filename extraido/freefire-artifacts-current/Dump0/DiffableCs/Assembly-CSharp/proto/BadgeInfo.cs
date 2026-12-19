// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BadgeInfo : IMessage // TypeDefIndex: 7360
{

	// Fields
	[ProtoMember(1)]
	public BadgeType badge_type; // 0x10
	[ProtoMember(2)]
	public uint sub_type; // 0x14

	// Methods

	// RVA: 0x3A91550 Offset: 0x3A91550 VA: 0x3A91550
	public void .ctor() { }

	// RVA: 0x3A91558 Offset: 0x3A91558 VA: 0x3A91558 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
