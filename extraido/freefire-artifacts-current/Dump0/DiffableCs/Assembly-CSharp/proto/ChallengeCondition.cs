// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChallengeCondition : IMessage // TypeDefIndex: 10388
{

	// Fields
	[ProtoMember(1)]
	public uint condition; // 0x10
	[ProtoMember(2)]
	public uint target_value; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] sub_condition; // 0x18

	// Methods

	// RVA: 0x3EBF8B0 Offset: 0x3EBF8B0 VA: 0x3EBF8B0
	public void .ctor() { }

	// RVA: 0x3EBF8B8 Offset: 0x3EBF8B8 VA: 0x3EBF8B8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
