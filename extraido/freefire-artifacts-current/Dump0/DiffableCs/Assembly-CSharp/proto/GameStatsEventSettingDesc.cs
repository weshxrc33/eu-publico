// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameStatsEventSettingDesc // TypeDefIndex: 11040
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string event_name; // 0x10
	[ProtoMember(2)]
	public long start_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] client_versions; // 0x28

	// Methods

	// RVA: 0x40B0B68 Offset: 0x40B0B68 VA: 0x40B0B68
	public void .ctor() { }
}
