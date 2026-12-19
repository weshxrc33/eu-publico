// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SharedGachaAccountChangeNtf // TypeDefIndex: 2219
{

	// Fields
	[ProtoMember(1)]
	public ulong shared_gacha_id; // 0x10
	[ProtoMember(2)]
	public uint account_count; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] account_ids; // 0x20

	// Methods

	// RVA: 0x220E2F4 Offset: 0x220E2F4 VA: 0x220E2F4
	public void .ctor() { }
}
