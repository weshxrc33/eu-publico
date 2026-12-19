// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WL26SysBoardDesc // TypeDefIndex: 11153
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.WL26SysTileType tile_type; // 0x14
	[ProtoMember(3)]
	public ELimitedEvent.WL26SysEventType event_id; // 0x18
	[ProtoMember(4)]
	public AwardDesc award; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string sprite_name; // 0x28
	[ProtoMember(6)]
	public uint award_cdn_id; // 0x30

	// Methods

	// RVA: 0x41B382C Offset: 0x41B382C VA: 0x41B382C
	public void .ctor() { }
}
