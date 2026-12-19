// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GameModeStats // TypeDefIndex: 2310
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18
	[ProtoMember(3)]
	public uint play_count; // 0x1C

	// Methods

	// RVA: 0x220FDEC Offset: 0x220FDEC VA: 0x220FDEC
	public void .ctor() { }
}
