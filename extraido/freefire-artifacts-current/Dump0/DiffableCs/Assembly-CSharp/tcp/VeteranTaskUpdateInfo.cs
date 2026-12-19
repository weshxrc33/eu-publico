// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class VeteranTaskUpdateInfo // TypeDefIndex: 1609
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3)]
	public uint state; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string context; // 0x20

	// Methods

	// RVA: 0x2200CA4 Offset: 0x2200CA4 VA: 0x2200CA4
	public void .ctor() { }
}
