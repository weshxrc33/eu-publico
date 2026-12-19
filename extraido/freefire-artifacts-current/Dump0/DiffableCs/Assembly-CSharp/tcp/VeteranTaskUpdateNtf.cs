// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class VeteranTaskUpdateNtf // TypeDefIndex: 1608
{

	// Fields
	[ProtoMember(1)]
	public List<VeteranTaskUpdateInfo> tasks; // 0x10
	[ProtoMember(2)]
	public uint finished_task_cnt; // 0x18

	// Methods

	// RVA: 0x2200C18 Offset: 0x2200C18 VA: 0x2200C18
	public void .ctor() { }
}
