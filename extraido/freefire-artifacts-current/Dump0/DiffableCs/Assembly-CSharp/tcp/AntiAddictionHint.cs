// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AntiAddictionHint // TypeDefIndex: 1598
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(3)]
	public string hint_string; // 0x18
	[ProtoMember(4)]
	public uint play_time; // 0x20
	[ProtoMember(5)]
	public uint ban_mode; // 0x24
	[ProtoMember(6)]
	public uint unban_time; // 0x28
	[ProtoMember(7)]
	public uint age_state; // 0x2C

	// Methods

	// RVA: 0x2200B20 Offset: 0x2200B20 VA: 0x2200B20
	public void .ctor() { }
}
