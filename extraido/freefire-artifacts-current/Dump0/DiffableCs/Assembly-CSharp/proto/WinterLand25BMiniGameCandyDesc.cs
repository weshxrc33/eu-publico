// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterLand25BMiniGameCandyDesc // TypeDefIndex: 11020
{

	// Fields
	[ProtoMember(1)]
	public uint stage_id; // 0x10
	[ProtoMember(2)]
	public uint stage_time; // 0x14
	[ProtoMember(3)]
	public List<WinterLand25BMiniGameCandyDesc.CandyInfo> candy_list; // 0x18

	// Methods

	// RVA: 0x40B0080 Offset: 0x40B0080 VA: 0x40B0080
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CandyInfo // TypeDefIndex: 11019
{

	// Fields
	[ProtoMember(1)]
	public uint candy_id; // 0x10
	[ProtoMember(2)]
	public uint total_num; // 0x14
	[ProtoMember(3)]
	public uint speed; // 0x18
	[ProtoMember(4)]
	public uint combo_num; // 0x1C

	// Methods

	// RVA: 0x40B010C Offset: 0x40B010C VA: 0x40B010C
	public void .ctor() { }
}
