// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitRemovedNtf // TypeDefIndex: 1873
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string recruit_code; // 0x18

	// Methods

	// RVA: 0x2209348 Offset: 0x2209348 VA: 0x2209348
	public void .ctor() { }
}
