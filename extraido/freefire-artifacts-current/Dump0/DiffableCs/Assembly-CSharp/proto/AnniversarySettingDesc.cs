// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AnniversarySettingDesc // TypeDefIndex: 10546
{

	// Fields
	[ProtoMember(1)]
	public uint process_start_timestamp; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string web_link; // 0x18
	[ProtoMember(3)]
	public uint web_open_timestamp; // 0x20
	[ProtoMember(4)]
	public uint web_close_timestamp; // 0x24

	// Methods

	// RVA: 0x3FB8C38 Offset: 0x3FB8C38 VA: 0x3FB8C38
	public void .ctor() { }
}
