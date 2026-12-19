// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponRackRes : IMessage // TypeDefIndex: 7827
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] weapon_ids; // 0x10

	// Methods

	// RVA: 0x3B9B294 Offset: 0x3B9B294 VA: 0x3B9B294
	public void .ctor() { }

	// RVA: 0x3B9B29C Offset: 0x3B9B29C VA: 0x3B9B29C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
