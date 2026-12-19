// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ChummyStateChangeNtf // TypeDefIndex: 1657
{

	// Fields
	[ProtoMember(1)]
	public ulong chummy_id; // 0x10
	[ProtoMember(2)]
	public uint multi_relation_type; // 0x18
	[ProtoMember(3)]
	public uint relation_state; // 0x1C
	[ProtoMember(4)]
	public long state_update_at; // 0x20

	// Methods

	// RVA: 0x220151C Offset: 0x220151C VA: 0x220151C
	public void .ctor() { }
}
