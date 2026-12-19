// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLateVisualObjectDriver // TypeDefIndex: 38406
{

	// Fields
	private readonly List<Action> m_handlers; // 0x10
	private List<Action> m_pendingRemove; // 0x18
	private bool m_ticking; // 0x20

	// Methods

	// RVA: 0x6FD0D6C Offset: 0x6FD0D6C VA: 0x6FD0D6C
	public void Register(Action handler) { }

	// RVA: 0x6FD0EE4 Offset: 0x6FD0EE4 VA: 0x6FD0EE4
	public void Unregister(Action handler) { }

	// RVA: 0x6FD10C8 Offset: 0x6FD10C8 VA: 0x6FD10C8
	public void LateUpdate() { }

	// RVA: 0x6FD12A0 Offset: 0x6FD12A0 VA: 0x6FD12A0
	public void Destroy() { }

	// RVA: 0x6FD1378 Offset: 0x6FD1378 VA: 0x6FD1378
	public void .ctor() { }
}
