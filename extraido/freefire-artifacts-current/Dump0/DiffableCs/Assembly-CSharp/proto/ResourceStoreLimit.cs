// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ResourceStoreLimit // TypeDefIndex: 8850
{

	// Fields
	[ProtoMember(2)]
	public uint free_resource_limit; // 0x10
	[ProtoMember(3)]
	public uint total_upload_limit; // 0x14
	[ProtoMember(4)]
	public uint max_concurrent_upload; // 0x18

	// Methods

	// RVA: 0x3CA2C64 Offset: 0x3CA2C64 VA: 0x3CA2C64
	public void .ctor() { }
}
