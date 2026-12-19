// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ActivityClientInfo // TypeDefIndex: 25241
{

	// Fields
	public uint id; // 0x10
	public uint data; // 0x14
	public EActivity.State state; // 0x18
	public uint[] multi_states; // 0x20

	// Methods

	// RVA: 0x460FD8C Offset: 0x460FD8C VA: 0x460FD8C
	public EActivity.State GetMultiState(int index) { }

	[IDTag(0)]
	// RVA: 0x460FE0C Offset: 0x460FE0C VA: 0x460FE0C
	public static ActivityClientInfo op_Implicit(ActivityInfo activity) { }

	[IDTag(1)]
	// RVA: 0x460FED0 Offset: 0x460FED0 VA: 0x460FED0
	public static ActivityClientInfo op_Implicit(ActivityUpdateInfo activityUpdate) { }

	// RVA: 0x460FEC8 Offset: 0x460FEC8 VA: 0x460FEC8
	public void .ctor() { }
}
