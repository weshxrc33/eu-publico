// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPony25BSettingRes // TypeDefIndex: 9641
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public Pony25BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<Pony25BPOIBaseDesc> poi_bases; // 0x28
	[ProtoMember(5)]
	public List<Pony25BPOIExploreDesc> poi_explores; // 0x30

	// Methods

	// RVA: 0x3DB0220 Offset: 0x3DB0220 VA: 0x3DB0220
	public void .ctor() { }
}
