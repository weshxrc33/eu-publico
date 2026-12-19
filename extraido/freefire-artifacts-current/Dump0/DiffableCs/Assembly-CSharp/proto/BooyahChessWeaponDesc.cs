// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahChessWeaponDesc // TypeDefIndex: 10601
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string desc; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string key; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon; // 0x28
	[ProtoMember(5)]
	public uint weight; // 0x30

	// Methods

	// RVA: 0x3FBA43C Offset: 0x3FBA43C VA: 0x3FBA43C
	public void .ctor() { }
}
