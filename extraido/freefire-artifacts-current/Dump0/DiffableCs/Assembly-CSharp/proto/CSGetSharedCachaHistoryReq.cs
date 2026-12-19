// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSharedCachaHistoryReq // TypeDefIndex: 10061
{

	// Fields
	[ProtoMember(1)]
	public ulong shared_gacha_id; // 0x10
	[ProtoMember(2)]
	public uint chest_id; // 0x18
	[ProtoMember(3)]
	public uint chest_sub_id; // 0x1C
	[ProtoMember(4)]
	public bool only_owner; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public List<ESharedGacha.RareType> rare_list; // 0x28
	[ProtoMember(6)]
	public bool personal; // 0x30

	// Methods

	// RVA: 0x3DB9E94 Offset: 0x3DB9E94 VA: 0x3DB9E94
	public void .ctor() { }
}
