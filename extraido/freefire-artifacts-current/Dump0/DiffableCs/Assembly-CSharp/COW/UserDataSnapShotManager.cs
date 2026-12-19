// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UserDataSnapShotManager : SingletonModule<UserDataSnapShotManager> // TypeDefIndex: 27505
{

	// Fields
	private byte m_ReadyFlag; // 0x12
	private const byte ALL_STEP_READY = 3;
	private EventLogger.EventTypeLoginSummary m_UserDataSnapShotData; // 0x18

	// Properties
	private byte ReadyFlag { get; set; }
	private bool IsAllReady { get; }

	// Methods

	// RVA: 0x4E36B44 Offset: 0x4E36B44 VA: 0x4E36B44
	private byte get_ReadyFlag() { }

	// RVA: 0x4E36B9C Offset: 0x4E36B9C VA: 0x4E36B9C
	private void set_ReadyFlag(byte value) { }

	// RVA: 0x4E36ED0 Offset: 0x4E36ED0 VA: 0x4E36ED0
	private bool get_IsAllReady() { }

	// RVA: 0x4E36F70 Offset: 0x4E36F70 VA: 0x4E36F70 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E37014 Offset: 0x4E37014 VA: 0x4E37014 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E36D74 Offset: 0x4E36D74 VA: 0x4E36D74
	private void SendLog() { }

	// RVA: 0x4E3707C Offset: 0x4E3707C VA: 0x4E3707C
	public void NotifySnapShotDataReady(UserDataSnapShotType type, string nameField, object data) { }

	// RVA: 0x4E37168 Offset: 0x4E37168 VA: 0x4E37168
	public void SetValue(string nameField, object data) { }

	// RVA: 0x4E37444 Offset: 0x4E37444 VA: 0x4E37444
	public void .ctor() { }
}
