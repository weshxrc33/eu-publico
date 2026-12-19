// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PetInfo // TypeDefIndex: 2282
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	public uint level; // 0x20
	[ProtoMember(4)]
	public uint exp; // 0x24
	[ProtoMember(5)]
	public uint skin_id; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public uint[] actions; // 0x30
	[ProtoMember(8)]
	public List<PetSkillInfo> skills; // 0x38
	[ProtoMember(9)]
	public uint end_time; // 0x40

	// Methods

	// RVA: 0x220E890 Offset: 0x220E890 VA: 0x220E890
	public void .ctor() { }
}
