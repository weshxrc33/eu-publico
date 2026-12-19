// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLeaderboardReq // TypeDefIndex: 7689
{

	// Fields
	[ProtoMember(1)]
	public int main_type; // 0x10
	[ProtoMember(2)]
	public int sub_type; // 0x14
	[ProtoMember(3)]
	public ulong main_key; // 0x18
	[ProtoMember(4)]
	public ulong sub_key; // 0x20
	[ProtoMember(5)]
	public uint page_index; // 0x28
	[ProtoMember(6)]
	public uint page_size; // 0x2C
	[ProtoMember(7)]
	public bool get_self; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string region; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string lock_region; // 0x40

	// Methods

	// RVA: 0x3A98F40 Offset: 0x3A98F40 VA: 0x3A98F40
	public void .ctor() { }
}
