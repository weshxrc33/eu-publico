// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class UpdateMMRRes // TypeDefIndex: 2232
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18
	[ProtoMember(3)]
	public uint mmr; // 0x1C
	[ProtoMember(4)]
	public uint bot_point; // 0x20
	[ProtoMember(5)]
	public uint streak_wins; // 0x24
	[ProtoMember(6)]
	public long last_update_at; // 0x28

	// Methods

	// RVA: 0x220E498 Offset: 0x220E498 VA: 0x220E498
	public void .ctor() { }
}
