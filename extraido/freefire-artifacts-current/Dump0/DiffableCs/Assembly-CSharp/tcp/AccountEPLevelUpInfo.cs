// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountEPLevelUpInfo // TypeDefIndex: 1721
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint level_before; // 0x18
	[ProtoMember(3)]
	public uint level_after; // 0x1C
	[ProtoMember(4, IsPacked = true)]
	public uint[] unlock_ids; // 0x20

	// Methods

	// RVA: 0x2201ED4 Offset: 0x2201ED4 VA: 0x2201ED4
	public void .ctor() { }
}
