// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SamoAIClothingSkin // TypeDefIndex: 7387
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint avatar_id; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] clothes; // 0x20
	[ProtoMember(4)]
	public uint lootbox_id; // 0x28
	[ProtoMember(5)]
	public uint backpack_id; // 0x2C
	[ProtoMember(6)]
	public uint parachute_id; // 0x30
	[ProtoMember(7)]
	public uint skyboard_id; // 0x34
	[ProtoMember(8, IsPacked = true)]
	public uint[] weapons; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] vehicles; // 0x40

	// Methods

	// RVA: 0x3A91F0C Offset: 0x3A91F0C VA: 0x3A91F0C
	public void .ctor() { }
}
