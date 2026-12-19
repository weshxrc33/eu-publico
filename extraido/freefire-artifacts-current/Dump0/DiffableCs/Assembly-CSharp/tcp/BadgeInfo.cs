// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BadgeInfo : IMessage // TypeDefIndex: 2417
{

	// Fields
	[ProtoMember(1)]
	public uint badge_type; // 0x10
	[ProtoMember(2)]
	public uint sub_type; // 0x14

	// Methods

	// RVA: 0x2316278 Offset: 0x2316278 VA: 0x2316278
	public void .ctor() { }

	// RVA: 0x2316280 Offset: 0x2316280 VA: 0x2316280 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
