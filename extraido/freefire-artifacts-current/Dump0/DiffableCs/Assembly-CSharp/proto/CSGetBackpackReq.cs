// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBackpackReq // TypeDefIndex: 7797
{

	// Fields
	[ProtoMember(1)]
	public uint item_type; // 0x10
	[ProtoMember(2)]
	public bool is_login; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string language; // 0x18
	[ProtoMember(4)]
	public bool need_weapon_skin_custom; // 0x20

	// Methods

	// RVA: 0x3A9BB14 Offset: 0x3A9BB14 VA: 0x3A9BB14
	public void .ctor() { }

	// RVA: 0x3A9BB78 Offset: 0x3A9BB78 VA: 0x3A9BB78 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x3A9BC80 Offset: 0x3A9BC80 VA: 0x3A9BC80 Slot: 2
	public override int GetHashCode() { }
}
