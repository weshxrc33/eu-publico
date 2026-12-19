// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBooyahDay24BSettingRes // TypeDefIndex: 9487
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public BooyahDay24BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<BooyahDay24BDimensionScoreDesc> dimension_scores; // 0x28
	[ProtoMember(5)]
	public List<BooyahDay24BDimensionBaseDesc> dimension_bases; // 0x30
	[ProtoMember(6)]
	public List<BooyahDay24BDimensionTitleDesc> dimension_titles; // 0x38
	[ProtoMember(7)]
	public List<BooyahDay24BGlobalProgressDesc> global_progresses; // 0x40
	[ProtoMember(8)]
	public List<BooyahDay24BStarDesc> star_descs; // 0x48

	// Methods

	// RVA: 0x3DACBFC Offset: 0x3DACBFC VA: 0x3DACBFC
	public void .ctor() { }
}
