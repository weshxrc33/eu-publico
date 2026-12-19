// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountPVEInfo : IMessage // TypeDefIndex: 2352
{

	// Fields
	[ProtoMember(2)]
	public HuntingGroundDetailedInfo hunting_ground_info; // 0x10
	[ProtoMember(3)]
	public List<HuntingGroundLikePVEInfo> hgl_pve_info; // 0x18
	[ProtoMember(4)]
	public PVETalentInfo talent; // 0x20

	// Methods

	// RVA: 0x22112EC Offset: 0x22112EC VA: 0x22112EC
	public void .ctor() { }

	// RVA: 0x2211378 Offset: 0x2211378 VA: 0x2211378 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
