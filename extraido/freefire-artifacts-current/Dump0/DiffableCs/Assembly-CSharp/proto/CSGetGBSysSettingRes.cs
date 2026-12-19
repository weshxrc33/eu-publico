// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGBSysSettingRes // TypeDefIndex: 10029
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public GBSysSettingDesc setting; // 0x20
	[ProtoMember(4)]
	public List<GBSysQTEDesc> qtes; // 0x28
	[ProtoMember(5)]
	public List<GBSysQTEWeightDesc> qte_weights; // 0x30

	// Methods

	// RVA: 0x3DB97A4 Offset: 0x3DB97A4 VA: 0x3DB97A4
	public void .ctor() { }
}
