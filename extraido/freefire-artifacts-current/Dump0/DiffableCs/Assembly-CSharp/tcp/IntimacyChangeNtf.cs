// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class IntimacyChangeNtf // TypeDefIndex: 1746
{

	// Fields
	[ProtoMember(1)]
	public ulong related_friend_id; // 0x10
	[ProtoMember(2)]
	public uint relation_type; // 0x18
	[ProtoMember(3)]
	public uint add_value; // 0x1C

	// Methods

	// RVA: 0x220234C Offset: 0x220234C VA: 0x220234C
	public void .ctor() { }
}
