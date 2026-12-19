// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAccountAgeCtrlByStoreInfoRes // TypeDefIndex: 9960
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public EAntiAddiction.AgeCtrlStatus age_status; // 0x18
	[ProtoMember(3)]
	public uint min_age; // 0x1C
	[ProtoMember(4)]
	public uint max_age; // 0x20
	[ProtoMember(5)]
	public ulong last_validation_time; // 0x28

	// Methods

	// RVA: 0x3DB67D4 Offset: 0x3DB67D4 VA: 0x3DB67D4
	public void .ctor() { }
}
