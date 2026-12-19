// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanActivenessRecord // TypeDefIndex: 8002
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint activeness; // 0x18
	[ProtoMember(3)]
	public EClan.ActivenessSourceType source; // 0x1C
	[ProtoMember(4)]
	public long create_at; // 0x20

	// Methods

	// RVA: 0x3BA32C8 Offset: 0x3BA32C8 VA: 0x3BA32C8
	public void .ctor() { }
}
