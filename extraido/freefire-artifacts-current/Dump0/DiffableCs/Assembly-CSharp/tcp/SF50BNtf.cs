// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SF50BNtf // TypeDefIndex: 1945
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public List<SF50BCareerInfo> career_infos; // 0x18
	[ProtoMember(3)]
	public List<SF50BCareerData> career_datas; // 0x20
	[ProtoMember(4)]
	public List<SF50BActivityInfo> activity_infos; // 0x28

	// Methods

	// RVA: 0x220A1F0 Offset: 0x220A1F0 VA: 0x220A1F0
	public void .ctor() { }
}
