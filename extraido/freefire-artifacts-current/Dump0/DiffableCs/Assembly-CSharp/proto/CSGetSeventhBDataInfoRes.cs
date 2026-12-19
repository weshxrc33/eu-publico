// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSeventhBDataInfoRes // TypeDefIndex: 9444
{

	// Fields
	[ProtoMember(1)]
	public SeventhBData data; // 0x10
	[ProtoMember(2)]
	public SeventhBFriendInfoRes pos_info; // 0x18
	[ProtoMember(3)]
	public List<PeakRankInfo> br_peak_rank_infos; // 0x20
	[ProtoMember(4)]
	public List<PeakRankInfo> cs_peak_rank_infos; // 0x28

	// Methods

	// RVA: 0x3DAC2A8 Offset: 0x3DAC2A8 VA: 0x3DAC2A8
	public void .ctor() { }
}
