// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class locationInfo // TypeDefIndex: 7602
{

	// Fields
	[ProtoMember(1)]
	public uint trigger_name; // 0x10
	[ProtoMember(2)]
	public uint damage; // 0x14
	[ProtoMember(3)]
	public List<wpIdAndKill> wp_ids_and_kill; // 0x18
	[ProtoMember(4)]
	public bool emote_used; // 0x20
	[ProtoMember(5)]
	public uint vehicle; // 0x24
	[ProtoMember(6)]
	public uint revival_count; // 0x28

	// Methods

	// RVA: 0x3A95BB8 Offset: 0x3A95BB8 VA: 0x3A95BB8
	public void .ctor() { }
}
