// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchAccountStats // TypeDefIndex: 7562
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public uint create_time; // 0x20
	[ProtoMember(4)]
	public uint end_time; // 0x24
	[ProtoMember(7)]
	public MatchIncome income; // 0x28
	[ProtoMember(8)]
	public MatchStats stats; // 0x30

	// Methods

	// RVA: 0x3A94AE8 Offset: 0x3A94AE8 VA: 0x3A94AE8
	public void .ctor() { }
}
