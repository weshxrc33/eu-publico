// Dll : Assembly-CSharp.dll
// Namespace: 
public class SocialAreaSpawnObject : MonoBehaviour // TypeDefIndex: 158
{

	// Fields
	[Tooltip("clientObject")]
	public bool ClientOnly; // 0x20
	public int TypeId; // 0x24
	public Transform[] PortalSpawnPoints; // 0x28
	private uint m_AsyncLoadTicket; // 0x30
	private ResourceID m_resId; // 0x34
	private GameObject m_Instance; // 0x38

	// Methods

	// RVA: 0x1555AD0 Offset: 0x1555AD0 VA: 0x1555AD0
	private void Start() { }

	// RVA: 0x1555C00 Offset: 0x1555C00 VA: 0x1555C00
	private void OnDestroy() { }

	// RVA: 0x1555E44 Offset: 0x1555E44 VA: 0x1555E44 Slot: 4
	public virtual void OnSyncShowObj(SocialareainfoSyncContext ctx) { }

	// RVA: 0x1555FC4 Offset: 0x1555FC4 VA: 0x1555FC4
	private void CreateInternal(string resid) { }

	// RVA: 0x1556190 Offset: 0x1556190 VA: 0x1556190
	private void OnVfxPoolInstantiated(uint ticket, bool success, Object instance) { }

	// RVA: 0x1555D10 Offset: 0x1555D10 VA: 0x1555D10
	private void RecyleInstnce() { }

	// RVA: 0x15563A8 Offset: 0x15563A8 VA: 0x15563A8
	public void .ctor() { }
}
