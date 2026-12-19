// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipWinnerInfo // TypeDefIndex: 8464
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint championship_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(4)]
	public ulong team_id; // 0x20

	// Methods

	// RVA: 0x3C99844 Offset: 0x3C99844 VA: 0x3C99844
	public void .ctor() { }
}
