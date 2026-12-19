// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class OccupationUpdateInfo // TypeDefIndex: 2045
{

	// Fields
	[ProtoMember(1)]
	public uint occupation_id; // 0x10
	[ProtoMember(2)]
	public uint pre_value; // 0x14
	[ProtoMember(3)]
	public int delta_value; // 0x18
	[ProtoMember(4)]
	public uint pre_level; // 0x1C
	[ProtoMember(5)]
	public uint new_level; // 0x20

	// Methods

	// RVA: 0x220BA34 Offset: 0x220BA34 VA: 0x220BA34
	public void .ctor() { }
}
