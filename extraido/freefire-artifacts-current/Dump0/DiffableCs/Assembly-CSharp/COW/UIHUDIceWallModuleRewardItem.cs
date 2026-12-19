// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDIceWallModuleRewardItem : MonoBehaviour // TypeDefIndex: 21499
{

	// Fields
	public GameObject Root; // 0x20
	public UISprite Icon; // 0x28
	public TweenPosition TweenPos; // 0x30
	public TweenAlpha TweenA; // 0x38
	public Transform VFXRoot; // 0x40
	public float[] PopDuraing; // 0x48
	public float[] PopDelay; // 0x50
	private bool m_playing; // 0x58
	private float m_StartTime; // 0x5C
	private float m_EndTime; // 0x60
	private ResourceID m_VfxResID; // 0x64
	private GameObject m_Instance; // 0x68
	private uint m_AsyncLoadTicket; // 0x70

	// Methods

	// RVA: 0x35E193C Offset: 0x35E193C VA: 0x35E193C
	public void Play(uint ItemID, int i, int count, ResourceID effectRes) { }

	// RVA: 0x35E23CC Offset: 0x35E23CC VA: 0x35E23CC
	private void Update() { }

	// RVA: 0x35E1FB4 Offset: 0x35E1FB4 VA: 0x35E1FB4
	private void ShowHide(bool value) { }

	// RVA: 0x35E2518 Offset: 0x35E2518 VA: 0x35E2518
	private void OnDestroy() { }

	// RVA: 0x35E2488 Offset: 0x35E2488 VA: 0x35E2488
	public void Stop() { }

	// RVA: 0x35E2578 Offset: 0x35E2578 VA: 0x35E2578
	private void OnVfxPoolInstantiated(uint ticket, bool success, Object instance) { }

	// RVA: 0x35E2248 Offset: 0x35E2248 VA: 0x35E2248
	private void RecyleVFX() { }

	// RVA: 0x35E2780 Offset: 0x35E2780 VA: 0x35E2780
	public void .ctor() { }
}
