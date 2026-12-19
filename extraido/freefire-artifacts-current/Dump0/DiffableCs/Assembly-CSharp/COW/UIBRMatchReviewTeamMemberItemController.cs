// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewTeamMemberItemController : UIBaseController // TypeDefIndex: 16079
{

	// Fields
	private UIBRMatchReviewTeamMemberItemView m_View; // 0xB0
	private KFEKHDCHDGH m_PlayerInfo; // 0xB8
	private int m_PositionIndex; // 0xC0
	private bool m_IsVisible; // 0xC4
	private bool m_IsLocalPlayer; // 0xC5
	private Color m_DefaultPlayerNameColor; // 0xC8
	private const uint SELF_PLAYER_NAME_COLOR = 285147322;

	// Properties
	public uint PlayerId { get; }
	public bool IsVisible { get; }
	private UIBRMatchReviewTeammatePanelController PanelCtrl { get; }

	// Methods

	// RVA: 0x1C19DC8 Offset: 0x1C19DC8 VA: 0x1C19DC8
	public uint get_PlayerId() { }

	// RVA: 0x1C19E38 Offset: 0x1C19E38 VA: 0x1C19E38
	public bool get_IsVisible() { }

	// RVA: 0x1C19E90 Offset: 0x1C19E90 VA: 0x1C19E90
	private UIBRMatchReviewTeammatePanelController get_PanelCtrl() { }

	// RVA: 0x1C19F50 Offset: 0x1C19F50 VA: 0x1C19F50
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C19FFC Offset: 0x1C19FFC VA: 0x1C19FFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C1A29C Offset: 0x1C1A29C VA: 0x1C1A29C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C1A2F8 Offset: 0x1C1A2F8 VA: 0x1C1A2F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C1A370 Offset: 0x1C1A370 VA: 0x1C1A370 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C19788 Offset: 0x1C19788 VA: 0x1C19788
	public void SetData(KFEKHDCHDGH playerInfo, int positionIndex, uint localPlayerID) { }

	// RVA: 0x1C1A66C Offset: 0x1C1A66C VA: 0x1C1A66C
	private void OnMemberClicked() { }

	// RVA: 0x1C1AA3C Offset: 0x1C1AA3C VA: 0x1C1AA3C
	private bool IsLastVisibleMember() { }

	// RVA: 0x1C1A4E8 Offset: 0x1C1A4E8 VA: 0x1C1A4E8
	private void RefreshView() { }

	// RVA: 0x1C1AD14 Offset: 0x1C1AD14 VA: 0x1C1AD14
	private void LogTeamMemberClick() { }

	// RVA: 0x1C1AEB4 Offset: 0x1C1AEB4 VA: 0x1C1AEB4
	public void .ctor() { }

	// RVA: 0x1C1AF40 Offset: 0x1C1AF40 VA: 0x1C1AF40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C1AF48 Offset: 0x1C1AF48 VA: 0x1C1AF48
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C1AF50 Offset: 0x1C1AF50 VA: 0x1C1AF50
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C1AF58 Offset: 0x1C1AF58 VA: 0x1C1AF58
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
