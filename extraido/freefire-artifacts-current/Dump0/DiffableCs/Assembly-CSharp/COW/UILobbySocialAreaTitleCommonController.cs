// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbySocialAreaTitleCommonController : UIBaseController // TypeDefIndex: 22571
{

	// Fields
	private UILobbySocialAreaTitleCommonView m_View; // 0xB0
	private Vector3 m_TitleLabelPosDefault; // 0xB8
	private VisualInstanceHolder m_VFXHolder; // 0xC8
	private ESocialHall.TitleType m_CurrentTitleType; // 0xD0
	private HMGPJFPFGNN m_VFXPlayerID; // 0xD8

	// Methods

	// RVA: 0x3B69FD8 Offset: 0x3B69FD8 VA: 0x3B69FD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B6A08C Offset: 0x3B6A08C VA: 0x3B6A08C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B6A4DC Offset: 0x3B6A4DC VA: 0x3B6A4DC Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x3B6A604 Offset: 0x3B6A604 VA: 0x3B6A604
	public void SetViewData(uint id, HMGPJFPFGNN vfxPlayerID) { }

	[IDTag(0)]
	// RVA: 0x3B6A720 Offset: 0x3B6A720 VA: 0x3B6A720
	private void SetViewData(SocialLobbyTitleData data, HMGPJFPFGNN vfxPlayerID) { }

	// RVA: 0x3B6A304 Offset: 0x3B6A304 VA: 0x3B6A304
	public void ClearTitle() { }

	// RVA: 0x3B6AAA0 Offset: 0x3B6AAA0 VA: 0x3B6AAA0
	private void PlayVFX() { }

	// RVA: 0x3B6AE8C Offset: 0x3B6AE8C VA: 0x3B6AE8C
	private ResourceID GetLobbyLWTitleVFXResourceID(UIModelLobbySocial modelLobbySocial) { }

	// RVA: 0x3B6B0B8 Offset: 0x3B6B0B8 VA: 0x3B6B0B8
	private void OnSocialHallTitleUpdate(uint type) { }

	// RVA: 0x3B6AE10 Offset: 0x3B6AE10 VA: 0x3B6AE10
	private void ReleaseVFX() { }

	// RVA: 0x3B6B160 Offset: 0x3B6B160 VA: 0x3B6B160
	public void .ctor() { }

	// RVA: 0x3B6B218 Offset: 0x3B6B218 VA: 0x3B6B218
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B6B220 Offset: 0x3B6B220 VA: 0x3B6B220
	public void <>iFixBaseProxy_OnUIDestory() { }
}
