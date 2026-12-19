// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterLand25BAccountInfo // TypeDefIndex: 9763
{

	// Fields
	[ProtoMember(1)]
	public bool mini_game_begin; // 0x10
	[ProtoMember(2)]
	public List<WinterLand25BAccountInfo.DreamInfo> dream_infos; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string apply_dream_file_name; // 0x20
	[ProtoMember(4)]
	public uint dream_limited; // 0x28
	[ProtoMember(5)]
	public uint cur_dream_stage; // 0x2C

	// Methods

	// RVA: 0x3DB2980 Offset: 0x3DB2980 VA: 0x3DB2980
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class DreamInfo // TypeDefIndex: 9762
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string dream_file_name; // 0x10
	[ProtoMember(2)]
	public uint tag1; // 0x18
	[ProtoMember(3)]
	public uint tag2; // 0x1C
	[ProtoMember(4)]
	public long create_time; // 0x20

	// Methods

	// RVA: 0x3DB2A38 Offset: 0x3DB2A38 VA: 0x3DB2A38
	public void .ctor() { }
}
