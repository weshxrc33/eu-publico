// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetReturnPlayerSettingDescRes // TypeDefIndex: 8156
{

	// Fields
	[ProtoMember(1)]
	public ReturnPlayerSettingDesc return_player_setting_desc; // 0x10
	[ProtoMember(2)]
	public CallbackOpenInfoDesc callback_open_info_desc; // 0x18
	[ProtoMember(3)]
	public List<CallbackTaskDesc> callback_task_descs; // 0x20
	[ProtoMember(4)]
	public CallbackPointDesc callback_point_desc; // 0x28
	[ProtoMember(5)]
	public List<CallbackProcessDesc> callback_process_descs; // 0x30

	// Methods

	// RVA: 0x3BA7B50 Offset: 0x3BA7B50 VA: 0x3BA7B50
	public void .ctor() { }
}
