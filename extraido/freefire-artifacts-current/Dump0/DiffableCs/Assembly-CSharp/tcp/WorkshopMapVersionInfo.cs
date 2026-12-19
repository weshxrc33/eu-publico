// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopMapVersionInfo : IMessage // TypeDefIndex: 2421
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public long update_time; // 0x18

	// Methods

	// RVA: 0x2316888 Offset: 0x2316888 VA: 0x2316888
	public void .ctor() { }

	// RVA: 0x23168EC Offset: 0x23168EC VA: 0x23168EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
