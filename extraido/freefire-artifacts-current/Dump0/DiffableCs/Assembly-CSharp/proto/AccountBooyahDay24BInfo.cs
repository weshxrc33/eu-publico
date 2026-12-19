// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountBooyahDay24BInfo // TypeDefIndex: 9496
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public List<BooyahDay24BDimensionInfo> infos; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] choose_dimension_ids; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string title; // 0x28

	// Methods

	// RVA: 0x3DACEE0 Offset: 0x3DACEE0 VA: 0x3DACEE0
	public void .ctor() { }
}
