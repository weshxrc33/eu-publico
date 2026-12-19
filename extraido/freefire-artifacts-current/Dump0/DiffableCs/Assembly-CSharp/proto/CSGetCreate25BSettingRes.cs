// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCreate25BSettingRes // TypeDefIndex: 9594
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public Create25BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<Create25BBuildingDesc> buildings; // 0x28
	[ProtoMember(5)]
	public List<Create25BAtlasDesc> atlases; // 0x30

	// Methods

	// RVA: 0x3DAF30C Offset: 0x3DAF30C VA: 0x3DAF30C
	public void .ctor() { }
}
