// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PunishOthersNtf // TypeDefIndex: 1695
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

	// RVA: 0x2201CC4 Offset: 0x2201CC4 VA: 0x2201CC4
	public void .ctor() { }
}
