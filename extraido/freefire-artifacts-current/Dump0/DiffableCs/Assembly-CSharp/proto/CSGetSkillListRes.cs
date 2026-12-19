// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSkillListRes : IMessage // TypeDefIndex: 8050
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] skills; // 0x18

	// Methods

	// RVA: 0x3BA520C Offset: 0x3BA520C VA: 0x3BA520C
	public void .ctor() { }

	// RVA: 0x3BA5214 Offset: 0x3BA5214 VA: 0x3BA5214 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
