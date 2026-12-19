// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShortWorkshopCodeInfo // TypeDefIndex: 2389
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string short_workshop_code; // 0x18
	[ProtoMember(3)]
	public long update_time; // 0x20

	// Methods

	// RVA: 0x2314C78 Offset: 0x2314C78 VA: 0x2314C78
	public void .ctor() { }
}
