// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBCharMissionDesc // TypeDefIndex: 10582
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint mission_type; // 0x14
	[ProtoMember(3)]
	public uint misson_content; // 0x18
	[ProtoMember(4)]
	public uint character; // 0x1C
	[ProtoMember(6)]
	public uint progress_value; // 0x20
	[DefaultValue("")]
	[ProtoMember(7)]
	public string content_key; // 0x28
	[ProtoMember(8)]
	public long start_time; // 0x30
	[ProtoMember(9)]
	public long end_time; // 0x38

	// Methods

	// RVA: 0x3FB9C54 Offset: 0x3FB9C54 VA: 0x3FB9C54
	public void .ctor() { }
}
