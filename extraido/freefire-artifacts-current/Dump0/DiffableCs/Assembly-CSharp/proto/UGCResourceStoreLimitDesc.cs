// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UGCResourceStoreLimitDesc // TypeDefIndex: 10709
{

	// Fields
	[ProtoMember(1)]
	public EWorkshop.ResourceStoreUserType user_type; // 0x10
	[ProtoMember(2)]
	public uint free_resource_limit; // 0x14
	[ProtoMember(3)]
	public uint total_upload_limit; // 0x18
	[ProtoMember(4)]
	public uint max_concurrent_upload; // 0x1C

	// Methods

	// RVA: 0x3FBE454 Offset: 0x3FBE454 VA: 0x3FBE454
	public void .ctor() { }
}
