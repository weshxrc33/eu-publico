// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BatchShowContentDesc // TypeDefIndex: 10311
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string content; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string lang; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string pre_start_time; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string start_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string end_time; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string gopos; // 0x40
	[ProtoMember(9)]
	public long pre_start_timestamp; // 0x48
	[ProtoMember(10)]
	public long start_timestamp; // 0x50
	[ProtoMember(11)]
	public long end_timestamp; // 0x58

	// Methods

	// RVA: 0x3DC1A34 Offset: 0x3DC1A34 VA: 0x3DC1A34
	public void .ctor() { }
}
