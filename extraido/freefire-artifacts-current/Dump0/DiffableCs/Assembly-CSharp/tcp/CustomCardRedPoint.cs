// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CustomCardRedPoint // TypeDefIndex: 1715
{

	// Fields
	[ProtoMember(1)]
	public bool have_receive_card; // 0x10
	[ProtoMember(2)]
	public bool have_floor_reward; // 0x11
	[ProtoMember(3)]
	public uint have_free_draw; // 0x14
	[ProtoMember(4)]
	public bool have_progress_reward; // 0x18

	// Methods

	// RVA: 0x2201EBC Offset: 0x2201EBC VA: 0x2201EBC
	public void .ctor() { }
}
