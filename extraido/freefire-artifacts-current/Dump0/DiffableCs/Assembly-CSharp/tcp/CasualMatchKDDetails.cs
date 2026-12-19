// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CasualMatchKDDetails // TypeDefIndex: 2304
{

	// Fields
	[ProtoMember(1)]
	public List<CasualMatchKDInfo> br_kd_info; // 0x10
	[ProtoMember(2)]
	public List<CasualMatchKDInfo> cs_kd_info; // 0x18
	[ProtoMember(3)]
	public List<CasualMatchKDInfo> br_ranking_kd_info; // 0x20
	[ProtoMember(4)]
	public List<CasualMatchKDInfo> cs_ranking_kd_info; // 0x28

	// Methods

	// RVA: 0x220FC48 Offset: 0x220FC48 VA: 0x220FC48
	public void .ctor() { }
}
