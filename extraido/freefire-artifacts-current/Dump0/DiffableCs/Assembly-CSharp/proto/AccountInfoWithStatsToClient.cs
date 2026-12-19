// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountInfoWithStatsToClient // TypeDefIndex: 6963
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint games_played; // 0x18
	[ProtoMember(3)]
	public uint wins; // 0x1C
	[ProtoMember(4)]
	public uint kills; // 0x20
	[ProtoMember(5)]
	public PlayerDetailedStats detailed_stats; // 0x28

	// Methods

	// RVA: 0x3A89764 Offset: 0x3A89764 VA: 0x3A89764
	public void .ctor() { }
}
