// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_HeartbeatEffectController : UIHUDUGC_InternalHudController // TypeDefIndex: 19591
{

	// Fields
	private UIHUDUGC_HeartbeatEffectView m_View; // 0xC8
	private UGCHeartbeatEffectHudRepItem m_Component; // 0xD0
	private const string EFFECT_SLOW = "UGC_EFFECT_HEARTBEAT_SLOW";
	private const string EFFECT_NORMAL = "UGC_EFFECT_HEARTBEAT_NORMAL";
	private const string EFFECT_QUICK = "UGC_EFFECT_HEARTBEAT_QUICK";
	private string CurRes; // 0xD8
	private GameObject ParticleObj; // 0xE0
	private Renderer[] CacheRenders; // 0xE8
	private Color CurColor; // 0xF0

	// Methods

	// RVA: 0x2C57078 Offset: 0x2C57078 VA: 0x2C57078
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C57124 Offset: 0x2C57124 VA: 0x2C57124 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C572C0 Offset: 0x2C572C0 VA: 0x2C572C0 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C577A4 Offset: 0x2C577A4 VA: 0x2C577A4 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C57908 Offset: 0x2C57908 VA: 0x2C57908
	private void OnOpenStateChanged(bool b) { }

	// RVA: 0x2C57978 Offset: 0x2C57978 VA: 0x2C57978
	private void OnPlaySpeedChanged(float v) { }

	// RVA: 0x2C58100 Offset: 0x2C58100 VA: 0x2C58100
	private void OnColorChanged(int v) { }

	// RVA: 0x2C57ED4 Offset: 0x2C57ED4 VA: 0x2C57ED4
	private void ApplyColor() { }

	// RVA: 0x2C581B8 Offset: 0x2C581B8 VA: 0x2C581B8
	public void .ctor() { }

	// RVA: 0x2C5830C Offset: 0x2C5830C VA: 0x2C5830C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C58314 Offset: 0x2C58314 VA: 0x2C58314
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C58318 Offset: 0x2C58318 VA: 0x2C58318
	public void <>iFixBaseProxy_DestroyEntity() { }
}
