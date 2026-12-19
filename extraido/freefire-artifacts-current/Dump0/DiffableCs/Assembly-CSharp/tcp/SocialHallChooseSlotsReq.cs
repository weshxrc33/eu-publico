// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialHallChooseSlotsReq // TypeDefIndex: 2015
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] slots; // 0x10
	[ProtoMember(2)]
	public List<PVESlotInfo> pve_slots; // 0x18

	// Methods

	// RVA: 0x220B558 Offset: 0x220B558 VA: 0x220B558
	public void .ctor() { }
}
