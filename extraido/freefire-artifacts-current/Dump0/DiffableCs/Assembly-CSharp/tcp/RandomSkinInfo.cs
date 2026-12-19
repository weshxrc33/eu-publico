// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RandomSkinInfo // TypeDefIndex: 2292
{

	// Fields
	[ProtoMember(1)]
	public uint collection_type; // 0x10
	[ProtoMember(2)]
	public uint unique_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] skin_ids; // 0x18

	// Methods

	// RVA: 0x220EC10 Offset: 0x220EC10 VA: 0x220EC10
	public void .ctor() { }
}
