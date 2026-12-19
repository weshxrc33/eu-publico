// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB1ReSysSettingRes // TypeDefIndex: 10106
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public NB1ReSysWarmUpSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<NB1ReSysPartnerDesc> partners; // 0x28
	[ProtoMember(5)]
	public List<NB1ReSysPartnerBondDesc> parter_bonds; // 0x30

	// Methods

	// RVA: 0x3DBA8D0 Offset: 0x3DBA8D0 VA: 0x3DBA8D0
	public void .ctor() { }
}
