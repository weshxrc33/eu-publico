// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SpeedFromTaskChangeNtf // TypeDefIndex: 1929
{

	// Fields
	[ProtoMember(1)]
	public uint deposit; // 0x10
	[ProtoMember(2)]
	public uint current_speed_from_task; // 0x14
	[ProtoMember(3)]
	public uint speed_change_time; // 0x18

	// Methods

	// RVA: 0x220A090 Offset: 0x220A090 VA: 0x220A090
	public void .ctor() { }
}
