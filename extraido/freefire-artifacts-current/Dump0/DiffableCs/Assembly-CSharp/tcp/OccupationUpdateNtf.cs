// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class OccupationUpdateNtf // TypeDefIndex: 2044
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x1C
	[ProtoMember(4)]
	public List<OccupationUpdateInfo> scores; // 0x20
	[ProtoMember(5)]
	public List<OccupationUpdateInfo> proficients; // 0x28
	[ProtoMember(6)]
	public bool proficient_red_point; // 0x30
	[ProtoMember(7)]
	public byte[] occupation_info; // 0x38

	// Methods

	// RVA: 0x220B984 Offset: 0x220B984 VA: 0x220B984
	public void .ctor() { }
}
