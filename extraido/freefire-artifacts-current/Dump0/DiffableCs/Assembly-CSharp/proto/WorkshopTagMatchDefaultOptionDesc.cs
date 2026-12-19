// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopTagMatchDefaultOptionDesc // TypeDefIndex: 10693
{

	// Fields
	[ProtoMember(1)]
	public bool is_default_hot; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] default_types; // 0x18
	[ProtoMember(3)]
	public bool force_default; // 0x20

	// Methods

	// RVA: 0x3FBDE60 Offset: 0x3FBDE60 VA: 0x3FBDE60
	public void .ctor() { }
}
