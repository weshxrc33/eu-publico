// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMoneyHeistInfoRes // TypeDefIndex: 8582
{

	// Fields
	[ProtoMember(1)]
	public uint speed_from_friend; // 0x10
	[ProtoMember(2)]
	public uint speed_from_task; // 0x14
	[ProtoMember(3)]
	public uint speed_from_tokens; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] rewarded; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public ulong[] help_other; // 0x28
	[ProtoMember(6)]
	public List<HelpPlayer> be_helped; // 0x30
	[ProtoMember(7)]
	public uint deposit; // 0x38
	[ProtoMember(8)]
	public uint speed_change_time; // 0x3C
	[ProtoMember(9)]
	public long reset_time; // 0x40

	// Methods

	// RVA: 0x3C9DE74 Offset: 0x3C9DE74 VA: 0x3C9DE74
	public void .ctor() { }
}
