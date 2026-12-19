// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EsportsGameModeDesc // TypeDefIndex: 11031
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] map_ids; // 0x18

	// Methods

	// RVA: 0x40B049C Offset: 0x40B049C VA: 0x40B049C
	public void .ctor() { }
}
