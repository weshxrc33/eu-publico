// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CreditPunishOtherInfo : IMessage // TypeDefIndex: 2349
{

	// Fields
	[ProtoMember(1)]
	public uint punish_type; // 0x10
	[ProtoMember(2)]
	public ulong sub_type; // 0x18
	[ProtoMember(3)]
	public long punish_until; // 0x20
	[ProtoMember(5)]
	public uint match_mode; // 0x28

	// Methods

	// RVA: 0x2211124 Offset: 0x2211124 VA: 0x2211124
	public void .ctor() { }

	// RVA: 0x221112C Offset: 0x221112C VA: 0x221112C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
