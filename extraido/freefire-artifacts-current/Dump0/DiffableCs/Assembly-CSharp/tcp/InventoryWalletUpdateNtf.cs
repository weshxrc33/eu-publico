// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InventoryWalletUpdateNtf // TypeDefIndex: 1907
{

	// Fields
	[ProtoMember(1)]
	public uint coins; // 0x10
	[ProtoMember(2)]
	public int gems; // 0x14
	[ProtoMember(3)]
	public uint coins_out_game_weekly; // 0x18
	[ProtoMember(4)]
	public int prime_gems; // 0x1C
	[ProtoMember(5)]
	public long prime_gems_expire_time; // 0x20

	// Methods

	// RVA: 0x2209A3C Offset: 0x2209A3C VA: 0x2209A3C
	public void .ctor() { }
}
