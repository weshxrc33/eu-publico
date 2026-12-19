// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPlayerMarkIcon : UIBaseController // TypeDefIndex: 18021
{

	// Fields
	public UISprite m_Icon; // 0xB0
	public UILabel m_PlayerTeamIndex; // 0xB8
	public GameObject m_EnemyIcon; // 0xC0
	public Transform m_ScaleRoot; // 0xC8
	public Animation m_InteractingIconAnimation; // 0xD0
	public UISprite m_InteractingIcon1; // 0xD8
	public UISprite m_InteractingIcon2; // 0xE0
	public UISprite m_InteractingIcon3; // 0xE8
	public UISprite m_InteractingIcon4; // 0xF0
	public UISprite m_InteractingAnimIcon; // 0xF8
	private Vector3 m_pos; // 0x100
	private float m_DefaultInteractingIconX; // 0x10C
	private float m_DefaultInteractingIconY; // 0x110
	private UIHudPlayerMarkWinterlandController m_WinterlandMarkCtrl; // 0x118
	private uint m_ParachuteLeaderMarkEffect; // 0x120
	private uint m_PosType; // 0x124

	// Methods

	// RVA: 0x26001E0 Offset: 0x26001E0 VA: 0x26001E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2600294 Offset: 0x2600294 VA: 0x2600294 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x26002F0 Offset: 0x26002F0 VA: 0x26002F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2600578 Offset: 0x2600578 VA: 0x2600578 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(0)]
	// RVA: 0x2600A20 Offset: 0x2600A20 VA: 0x2600A20
	private void ForceHide() { }

	[IDTag(1)]
	// RVA: 0x2600A94 Offset: 0x2600A94 VA: 0x2600A94
	private void ForceHide(byte data) { }

	// RVA: 0x2600AFC Offset: 0x2600AFC VA: 0x2600AFC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2600B94 Offset: 0x2600B94 VA: 0x2600B94
	public void ResetMarkVisualState() { }

	// RVA: 0x2600EF4 Offset: 0x2600EF4 VA: 0x2600EF4
	public void SetInfo(int playerTeamIndex, byte teamId, Vector3 realPos, uint posType = 0, float scale = 1) { }

	// RVA: 0x26015B4 Offset: 0x26015B4 VA: 0x26015B4
	private void SetInteractingIconPos(uint posType) { }

	// RVA: 0x2601534 Offset: 0x2601534 VA: 0x2601534
	private void SetScale(float scale) { }

	// RVA: 0x2601784 Offset: 0x2601784 VA: 0x2601784
	public bool IsLineEffectPosType() { }

	// RVA: 0x2601804 Offset: 0x2601804 VA: 0x2601804
	private void OnMarkObjectStateChanged(UiHudObjectmarkStateChangeContext data) { }

	// RVA: 0x260080C Offset: 0x260080C VA: 0x260080C
	public void UpdatearachuteLeaderMarkEffect(bool b) { }

	// RVA: 0x260192C Offset: 0x260192C VA: 0x260192C
	private void ResetPointUI() { }

	// RVA: 0x2601A44 Offset: 0x2601A44 VA: 0x2601A44
	public void .ctor() { }

	// RVA: 0x2601B00 Offset: 0x2601B00 VA: 0x2601B00
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2601B7C Offset: 0x2601B7C VA: 0x2601B7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2601B84 Offset: 0x2601B84 VA: 0x2601B84
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2601B8C Offset: 0x2601B8C VA: 0x2601B8C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
