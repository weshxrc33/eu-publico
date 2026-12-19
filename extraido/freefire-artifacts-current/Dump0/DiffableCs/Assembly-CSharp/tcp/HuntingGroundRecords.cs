// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HuntingGroundRecords : IMessage // TypeDefIndex: 2354
{

	// Fields
	[ProtoMember(1)]
	public uint difficulty; // 0x10
	[ProtoMember(2)]
	public uint max_round; // 0x14
	[ProtoMember(3)]
	public long fastest_time; // 0x18
	[ProtoMember(4)]
	public uint max_damage; // 0x20

	// Methods

	// RVA: 0x2211A64 Offset: 0x2211A64 VA: 0x2211A64
	public void .ctor() { }

	// RVA: 0x2211A6C Offset: 0x2211A6C VA: 0x2211A6C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
