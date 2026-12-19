// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCAnimationControllerEntity // TypeDefIndex: 32867
{

	// Fields
	private UGCAnimationModule m_module; // 0x10
	private UGCEntityDataStore m_repDataMgr; // 0x18
	protected UGCAnimationController m_controller; // 0x20
	protected UGCAnimationControllerRepItem m_repEntity; // 0x28
	protected UGCAnimationStateEntity m_currentState; // 0x30
	protected UGCAnimationClipEntity m_clipEntity; // 0x38
	private bool m_isWaitSyncState; // 0x40
	private float m_nextDebugTime; // 0x44

	// Properties
	public UGCAnimationController Controller { get; }

	// Methods

	// RVA: 0x577D14C Offset: 0x577D14C VA: 0x577D14C
	public UGCAnimationController get_Controller() { }

	// RVA: 0x577D1A4 Offset: 0x577D1A4 VA: 0x577D1A4
	public void SetModule(UGCAnimationModule module) { }

	// RVA: 0x577D20C Offset: 0x577D20C VA: 0x577D20C
	public void AttachEntity(string entityID) { }

	// RVA: 0x577D68C Offset: 0x577D68C VA: 0x577D68C
	public void Destroy() { }

	// RVA: 0x577D758 Offset: 0x577D758 VA: 0x577D758
	public void InitWithAnimation(Animation animation) { }

	// RVA: 0x577D7C4 Offset: 0x577D7C4 VA: 0x577D7C4
	public void InitWithGameObject(GameObject obj) { }

	// RVA: 0x577D838 Offset: 0x577D838 VA: 0x577D838
	public void Update(float deltaTime) { }

	// RVA: 0x577D8DC Offset: 0x577D8DC VA: 0x577D8DC
	public bool TryAttachCurrentStateClip() { }

	// RVA: 0x577D9C4 Offset: 0x577D9C4 VA: 0x577D9C4
	public void TryRestoreSyncState() { }

	// RVA: 0x577DB78 Offset: 0x577DB78 VA: 0x577DB78
	private void OnResUUIDChange(string value) { }

	// RVA: 0x577DBEC Offset: 0x577DBEC VA: 0x577DBEC
	private void OnAttachTargetChange(string value) { }

	// RVA: 0x577DC60 Offset: 0x577DC60 VA: 0x577DC60
	private void OnCurrentStateChange(string value) { }

	// RVA: 0x577DCC4 Offset: 0x577DCC4 VA: 0x577DCC4
	private void OnCurrentClipChange(string value) { }

	// RVA: 0x577DD28 Offset: 0x577DD28 VA: 0x577DD28
	public void .ctor() { }
}
