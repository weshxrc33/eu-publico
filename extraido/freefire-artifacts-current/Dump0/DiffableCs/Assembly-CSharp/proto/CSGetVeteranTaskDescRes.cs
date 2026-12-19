// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVeteranTaskDescRes // TypeDefIndex: 8536
{

	// Fields
	[ProtoMember(1)]
	public List<ClientVeteranTaskDesc> task_descs; // 0x10
	[ProtoMember(3)]
	public ulong veteran_expire_time; // 0x18
	[ProtoMember(5)]
	public List<ClientVeteranTaskDesc> short_daily_task_desc; // 0x20

	// Methods

	// RVA: 0x3C9ACDC Offset: 0x3C9ACDC VA: 0x3C9ACDC
	public void .ctor() { }
}
