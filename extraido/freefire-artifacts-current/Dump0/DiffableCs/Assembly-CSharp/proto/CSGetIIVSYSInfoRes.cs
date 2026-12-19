// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetIIVSYSInfoRes // TypeDefIndex: 9753
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public long final_finish_time; // 0x20
	[ProtoMember(4)]
	public bool loading_card_reward_claimed; // 0x28

	// Methods

	// RVA: 0x3DB2830 Offset: 0x3DB2830 VA: 0x3DB2830
	public void .ctor() { }
}
