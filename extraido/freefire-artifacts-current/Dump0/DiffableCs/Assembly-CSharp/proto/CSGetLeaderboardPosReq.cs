// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLeaderboardPosReq // TypeDefIndex: 7702
{

	// Fields
	[ProtoMember(1)]
	public uint main_type; // 0x10
	[ProtoMember(2)]
	public int sub_type; // 0x14
	[ProtoMember(3)]
	public ulong main_key; // 0x18
	[ProtoMember(4)]
	public ulong sub_key; // 0x20
	[ProtoMember(5)]
	public ulong unique_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string region; // 0x30

	// Methods

	// RVA: 0x3A991F4 Offset: 0x3A991F4 VA: 0x3A991F4
	public void .ctor() { }
}
