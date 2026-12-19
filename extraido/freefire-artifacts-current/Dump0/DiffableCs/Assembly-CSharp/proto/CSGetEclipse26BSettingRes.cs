// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetEclipse26BSettingRes // TypeDefIndex: 10038
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public List<EclipseSettingDesc> settings; // 0x20
	[ProtoMember(4)]
	public List<EclipseLocalizationDesc> localizations; // 0x28
	[ProtoMember(5)]
	public List<EclipseShareSettingDesc> share_settings; // 0x30

	// Methods

	// RVA: 0x3DB9918 Offset: 0x3DB9918 VA: 0x3DB9918
	public void .ctor() { }
}
