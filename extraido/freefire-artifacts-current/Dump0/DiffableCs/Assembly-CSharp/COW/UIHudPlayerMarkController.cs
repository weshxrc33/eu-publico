// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPlayerMarkController : UIBaseController // TypeDefIndex: 21791
{

	// Fields
	private UIHudPlayerMarkView m_View; // 0xB0
	private Vector3 m_pos; // 0xB8
	private HMGPJFPFGNN m_playerId; // 0xC8
	private uint m_posType; // 0xE0
	private int m_playerTeamIndex; // 0xE4
	private int m_PreDistance; // 0xE8
	private float m_showTime; // 0xEC
	private UIHudPlayerMarkWinterlandController m_WinterlandMarkCtrl; // 0xF0
	private uint m_ParachuteLeaderMarkEffect; // 0xF8
	private float m_DefaultInteractingIconX; // 0xFC
	private float m_DefaultInteractingIconY; // 0x100
	private const string MAP_LOCATION_FOR_REVIVAL_ICON_NAME = "UI_icon_Skyexits";
	private const string MAP_LOCATION_ICON_NAME = "UI_icon_minimap_coordinate";
	private bool m_IsMapLocationForRevival; // 0x104

	// Methods

	// RVA: 0x37B750C Offset: 0x37B750C VA: 0x37B750C
	public static ResourceID GetResourceID() { }

	// RVA: 0x37B75B8 Offset: 0x37B75B8 VA: 0x37B75B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37B7958 Offset: 0x37B7958 VA: 0x37B7958
	private void Update() { }

	// RVA: 0x37B7D38 Offset: 0x37B7D38 VA: 0x37B7D38 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37B7FE0 Offset: 0x37B7FE0 VA: 0x37B7FE0
	private void OnDisableBigMap() { }

	// RVA: 0x37B8158 Offset: 0x37B8158 VA: 0x37B8158 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37B8238 Offset: 0x37B8238 VA: 0x37B8238
	public void SetInfo(HMGPJFPFGNN playerId, int playerTeamIndex, uint posType, Vector3 realPos, EBigMapType bigMapType = 0) { }

	// RVA: 0x37B8CD4 Offset: 0x37B8CD4 VA: 0x37B8CD4
	private void SetInteractingIconPos(uint posType) { }

	// RVA: 0x37B9138 Offset: 0x37B9138 VA: 0x37B9138
	private void DelayPlayIconAnimation() { }

	// RVA: 0x37B91BC Offset: 0x37B91BC VA: 0x37B91BC
	public bool IsLineEffectPosType() { }

	// RVA: 0x37B7DD4 Offset: 0x37B7DD4 VA: 0x37B7DD4
	public void UpdatearachuteLeaderMarkEffect(bool b) { }

	// RVA: 0x37B9234 Offset: 0x37B9234 VA: 0x37B9234
	public void SetScale(float scale) { }

	// RVA: 0x37B79B8 Offset: 0x37B79B8 VA: 0x37B79B8
	public void UpdateDis() { }

	// RVA: 0x37B92BC Offset: 0x37B92BC VA: 0x37B92BC
	public bool CheckPositionInArea(Vector3 position) { }

	[IDTag(1)]
	// RVA: 0x37B95BC Offset: 0x37B95BC VA: 0x37B95BC
	private void ForceHide(byte data) { }

	[IDTag(0)]
	// RVA: 0x37B9624 Offset: 0x37B9624 VA: 0x37B9624
	private void ForceHide() { }

	// RVA: 0x37B9790 Offset: 0x37B9790 VA: 0x37B9790
	private void OnMarkObjectStateChanged(UiHudObjectmarkStateChangeContext data) { }

	// RVA: 0x37B98D4 Offset: 0x37B98D4 VA: 0x37B98D4
	private void ResetPlayerMeteoriteAirdropPointUI() { }

	// RVA: 0x37B9A84 Offset: 0x37B9A84 VA: 0x37B9A84
	private void ResetPointUI() { }

	// RVA: 0x37B9BD4 Offset: 0x37B9BD4 VA: 0x37B9BD4
	private void OnEnable() { }

	// RVA: 0x37B9CE0 Offset: 0x37B9CE0 VA: 0x37B9CE0
	private void OnDisable() { }

	// RVA: 0x37B9D70 Offset: 0x37B9D70 VA: 0x37B9D70
	public void .ctor() { }

	// RVA: 0x37B9E38 Offset: 0x37B9E38 VA: 0x37B9E38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37B9E40 Offset: 0x37B9E40 VA: 0x37B9E40
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x37B9E48 Offset: 0x37B9E48 VA: 0x37B9E48
	public void <>iFixBaseProxy_OnUIDestory() { }
}
