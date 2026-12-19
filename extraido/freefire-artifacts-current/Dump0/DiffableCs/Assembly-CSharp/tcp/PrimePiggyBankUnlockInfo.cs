// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PrimePiggyBankUnlockInfo // TypeDefIndex: 2064
{

	// Fields
	[ProtoMember(1)]
	public uint t_month; // 0x10
	[ProtoMember(2)]
	public bool unlocked; // 0x14
	[ProtoMember(3)]
	public uint real_gem_spend; // 0x18
	[ProtoMember(4)]
	public uint balance; // 0x1C
	[ProtoMember(5)]
	public long expire_time; // 0x20

	// Methods

	// RVA: 0x220BDB4 Offset: 0x220BDB4 VA: 0x220BDB4
	public void .ctor() { }
}
