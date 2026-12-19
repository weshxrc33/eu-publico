// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChallengeCdt : IMessage // TypeDefIndex: 8260
{

	// Fields
	[ProtoMember(1)]
	public EPChallenge_Condition_Type condition_type; // 0x10
	[ProtoMember(2)]
	public uint current_value; // 0x14
	[ProtoMember(3)]
	public uint target_value; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] sub_condition; // 0x20

	// Methods

	// RVA: 0x3BAF5B0 Offset: 0x3BAF5B0 VA: 0x3BAF5B0
	public void .ctor() { }

	// RVA: 0x3BAF5B8 Offset: 0x3BAF5B8 VA: 0x3BAF5B8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
