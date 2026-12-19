// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGameMissionEffectController : UIBaseController // TypeDefIndex: 21403
{

	// Fields
	private UIHudGameMissionEffectView m_View; // 0xB0
	private float m_HideTime; // 0xB8
	private int m_HideCunstomId; // 0xBC
	private string m_TextureRes; // 0xC0
	private Vector2 m_TextureUV; // 0xC8
	private bool m_UseMaterialEffect; // 0xD0
	private bool m_CacheUpBool; // 0xD1
	private Vector3 m_InitPos; // 0xD4
	private int m_InitDepth; // 0xE0
	private VisualInstanceHolder m_GameMissionVfxHolder; // 0xE8

	// Methods

	// RVA: 0x3568C9C Offset: 0x3568C9C VA: 0x3568C9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3568D48 Offset: 0x3568D48 VA: 0x3568D48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3568F30 Offset: 0x3568F30 VA: 0x3568F30 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x356905C Offset: 0x356905C VA: 0x356905C
	private void Update() { }

	// RVA: 0x35691B8 Offset: 0x35691B8 VA: 0x35691B8
	public void SetViewData(ResourceID effectRes, string texRes, int customID, float duration, bool upShow = false, bool newEffect = false, float uvx = 0, float uvy = 0) { }

	// RVA: 0x356952C Offset: 0x356952C VA: 0x356952C
	public void SetGameMissionEffectBG(GameObject instance) { }

	// RVA: 0x35698CC Offset: 0x35698CC VA: 0x35698CC
	public Vector3 GetGlobalMissionPos() { }

	// RVA: 0x3568FE0 Offset: 0x3568FE0 VA: 0x3568FE0
	private void TryReleaseVfxHolder() { }

	// RVA: 0x3569940 Offset: 0x3569940 VA: 0x3569940
	public void .ctor() { }

	// RVA: 0x35699FC Offset: 0x35699FC VA: 0x35699FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3569A04 Offset: 0x3569A04 VA: 0x3569A04
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
