// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSupercarSettingRes // TypeDefIndex: 8635
{

	// Fields
	[ProtoMember(1)]
	public SupercarSettingDesc supercar_setting; // 0x10
	[ProtoMember(2)]
	public List<SupercarSpeedDesc> cars; // 0x18
	[ProtoMember(3)]
	public List<SupercarRoundAward> awards; // 0x20

	// Methods

	// RVA: 0x3C9ECEC Offset: 0x3C9ECEC VA: 0x3C9ECEC
	public void .ctor() { }
}
