// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountWallet : IMessage // TypeDefIndex: 7810
{

	// Fields
	[ProtoMember(1)]
	public uint coins; // 0x10
	[ProtoMember(2)]
	public int gems; // 0x14
	[ProtoMember(3)]
	public uint gop_gems; // 0x18
	[ProtoMember(4)]
	public ulong total_topup; // 0x20
	[ProtoMember(5)]
	public long last_topup_time; // 0x28
	[ProtoMember(6)]
	public int prime_gems; // 0x30
	[ProtoMember(7)]
	public long prime_gems_expire_time; // 0x38

	// Methods

	// RVA: 0x3B99690 Offset: 0x3B99690 VA: 0x3B99690
	public void .ctor() { }

	// RVA: 0x3B99698 Offset: 0x3B99698 VA: 0x3B99698 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
