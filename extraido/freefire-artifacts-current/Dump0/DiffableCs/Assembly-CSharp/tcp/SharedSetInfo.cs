// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SharedSetInfo : IMessage // TypeDefIndex: 2419
{

	// Fields
	[ProtoMember(1)]
	public ulong sharer_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] shared_clothes; // 0x18
	[ProtoMember(3)]
	public uint shared_avatar_id; // 0x20
	[ProtoMember(4)]
	public List<AccountCollectionCustomItemInfo> shared_collection_customs; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string shared_nick_name; // 0x30

	// Methods

	// RVA: 0x231646C Offset: 0x231646C VA: 0x231646C
	public void .ctor() { }

	// RVA: 0x2316524 Offset: 0x2316524 VA: 0x2316524 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
