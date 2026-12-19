// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class GroupDismissNtfContext : IEventContext // TypeDefIndex: 12169
{

	// Fields
	public readonly EGroup.LeaveReason Reason; // 0x10
	public readonly ulong LeaverId; // 0x18
	public readonly ulong GroupId; // 0x20
	public readonly bool HasGroupId; // 0x28

	// Methods

	// RVA: 0x53491E0 Offset: 0x53491E0 VA: 0x53491E0
	public void .ctor(EGroup.LeaveReason reason, ulong leaverId, ulong groupId) { }
}
