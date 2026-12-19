// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHoodedkillerBSettingRes // TypeDefIndex: 8653
{

	// Fields
	[ProtoMember(1)]
	public HoodedkillerBSettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<HoodedkillerBMissionDesc> missions; // 0x18
	[ProtoMember(3)]
	public List<HoodedkillerBTargetResourceDesc> resources; // 0x20
	[ProtoMember(4)]
	public List<HoodedkillerBRewardDesc> rewards; // 0x28

	// Methods

	// RVA: 0x3C9F034 Offset: 0x3C9F034 VA: 0x3C9F034
	public void .ctor() { }
}
