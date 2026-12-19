// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SF50BFixedCareerDesc // TypeDefIndex: 11004
{

	// Fields
	[ProtoMember(1)]
	public uint day_id; // 0x10
	[ProtoMember(2)]
	public uint career_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] bonus_cdt_type; // 0x18

	// Methods

	// RVA: 0x40AF3B8 Offset: 0x40AF3B8 VA: 0x40AF3B8
	public void .ctor() { }
}
