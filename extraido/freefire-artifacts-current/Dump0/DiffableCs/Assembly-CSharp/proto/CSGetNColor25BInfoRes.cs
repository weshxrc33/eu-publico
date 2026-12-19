// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNColor25BInfoRes // TypeDefIndex: 9625
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint cur_free_times; // 0x20
	[ProtoMember(4)]
	public uint next_success_probability; // 0x24
	[ProtoMember(5)]
	public uint cur_challenge_times; // 0x28

	// Methods

	// RVA: 0x3DAFF3C Offset: 0x3DAFF3C VA: 0x3DAFF3C
	public void .ctor() { }
}
