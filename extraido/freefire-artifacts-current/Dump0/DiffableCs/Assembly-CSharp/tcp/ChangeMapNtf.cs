// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ChangeMapNtf // TypeDefIndex: 1835
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] map_ids; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18

	// Methods

	// RVA: 0x2208654 Offset: 0x2208654 VA: 0x2208654
	public void .ctor() { }
}
