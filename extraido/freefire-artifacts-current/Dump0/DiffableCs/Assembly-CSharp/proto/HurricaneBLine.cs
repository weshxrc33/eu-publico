// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HurricaneBLine // TypeDefIndex: 10751
{

	// Fields
	[ProtoMember(1)]
	public uint line_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] cells_value; // 0x18

	// Methods

	// RVA: 0x3FC0BB0 Offset: 0x3FC0BB0 VA: 0x3FC0BB0
	public void .ctor() { }
}
