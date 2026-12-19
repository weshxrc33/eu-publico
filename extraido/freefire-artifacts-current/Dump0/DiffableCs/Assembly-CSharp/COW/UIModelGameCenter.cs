// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGameCenter : UIBaseModel // TypeDefIndex: 26059
{

	// Fields
	private const string PLAYER_PREFS_KEY_AUTH_HANDLER_REG_TIMESTAMP_S = "GameCenterPendingAuthHandlerRegTimestamp_S";

	// Properties
	private ulong AuthHandlerRegTimestamp { get; set; }

	// Methods

	// RVA: 0x48E7320 Offset: 0x48E7320 VA: 0x48E7320 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x48E7380 Offset: 0x48E7380 VA: 0x48E7380
	private ulong get_AuthHandlerRegTimestamp() { }

	// RVA: 0x48E7464 Offset: 0x48E7464 VA: 0x48E7464
	private void set_AuthHandlerRegTimestamp(ulong value) { }

	// RVA: 0x48E7554 Offset: 0x48E7554 VA: 0x48E7554
	private void OnAuth(bool showViewController, bool willShowViewController, string error) { }

	// RVA: 0x48E77E8 Offset: 0x48E77E8 VA: 0x48E77E8
	public void MaybeAuthAfterLogin() { }

	// RVA: 0x48E7F44 Offset: 0x48E7F44 VA: 0x48E7F44
	public bool IsAuthed() { }

	// RVA: 0x48E7FEC Offset: 0x48E7FEC VA: 0x48E7FEC
	public void .ctor() { }
}
