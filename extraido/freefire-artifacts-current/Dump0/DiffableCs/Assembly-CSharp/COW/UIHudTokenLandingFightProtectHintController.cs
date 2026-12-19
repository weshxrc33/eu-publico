// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTokenLandingFightProtectHintController : UIBaseController, IScheduledNotification // TypeDefIndex: 19300
{

	// Fields
	private UIHudTokenLandingFightProtectHintView m_View; // 0xB0
	private bool m_IsProtectEnabled; // 0xB8
	private float m_NextRefreshTime; // 0xBC
	private const float RefreshInterval = 0.2;

	// Methods

	// RVA: 0x2B3D114 Offset: 0x2B3D114 VA: 0x2B3D114
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B3D1C8 Offset: 0x2B3D1C8 VA: 0x2B3D1C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B3D394 Offset: 0x2B3D394 VA: 0x2B3D394 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x2B3D5F8 Offset: 0x2B3D5F8 VA: 0x2B3D5F8 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x2B3D6A0 Offset: 0x2B3D6A0 VA: 0x2B3D6A0
	private void Update() { }

	// RVA: 0x2B3D75C Offset: 0x2B3D75C VA: 0x2B3D75C
	public void SetProtectEnabled(bool enabled) { }

	// RVA: 0x2B3D450 Offset: 0x2B3D450 VA: 0x2B3D450
	public void RefreshProtectByTeammateDistance() { }

	// RVA: 0x2B3D808 Offset: 0x2B3D808 VA: 0x2B3D808
	private bool IsAnyTeammateInRange(Player localPlayer, HGLGCJPLLHH match, float minDistance) { }

	// RVA: 0x2B3DC10 Offset: 0x2B3DC10 VA: 0x2B3DC10
	public void .ctor() { }

	// RVA: 0x2B3DC98 Offset: 0x2B3DC98 VA: 0x2B3DC98
	public void <>iFixBaseProxy_OnUIInit() { }
}
