// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_SocialButtonWidgetController : UIHUDUGC_WidgetBaseController // TypeDefIndex: 19672
{

	// Fields
	public UGCHudSocialButtonWidget m_SocialButtonWidget; // 0xB0
	private UGCHUDSocialButtonWidgetRepItem m_SocialButtonWidgetRep; // 0xB8
	private static Dictionary<ulong, float> s_AddFriendRequestCDList; // 0x0

	// Methods

	// RVA: 0x2CB5BD0 Offset: 0x2CB5BD0 VA: 0x2CB5BD0 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2CB5DDC Offset: 0x2CB5DDC VA: 0x2CB5DDC Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2CB6008 Offset: 0x2CB6008 VA: 0x2CB6008 Slot: 9
	public override void DestroyEntity() { }

	// RVA: 0x2CB65D4 Offset: 0x2CB65D4 VA: 0x2CB65D4 Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2CB6984 Offset: 0x2CB6984 VA: 0x2CB6984 Slot: 30
	public override void BindWidget(UGCHudWidget widget) { }

	// RVA: 0x2CB6C8C Offset: 0x2CB6C8C VA: 0x2CB6C8C Slot: 25
	public override void RefreshAlpha() { }

	// RVA: 0x2CB6D90 Offset: 0x2CB6D90 VA: 0x2CB6D90
	private void OnFriendRelationChange() { }

	// RVA: 0x2CB6E88 Offset: 0x2CB6E88 VA: 0x2CB6E88
	private void OnReportSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x2CB66AC Offset: 0x2CB66AC VA: 0x2CB66AC
	protected void OnTargetPlayerChangeEvent(string targetPlayer) { }

	// RVA: 0x2CB6794 Offset: 0x2CB6794 VA: 0x2CB6794
	protected void OnBtnTypeChangeEvent(int btnType) { }

	// RVA: 0x2CB6890 Offset: 0x2CB6890 VA: 0x2CB6890
	protected void OnShowTypeChangeEvent(int showType) { }

	// RVA: 0x2CB6EF0 Offset: 0x2CB6EF0 VA: 0x2CB6EF0
	private void OnBtnClick() { }

	// RVA: 0x2CB79F8 Offset: 0x2CB79F8 VA: 0x2CB79F8
	private void CheckAddFriendState() { }

	// RVA: 0x2CB6FE0 Offset: 0x2CB6FE0 VA: 0x2CB6FE0
	private void AddFriendRequest() { }

	// RVA: 0x2CB7C58 Offset: 0x2CB7C58 VA: 0x2CB7C58
	private void CheckReportState() { }

	// RVA: 0x2CB7664 Offset: 0x2CB7664 VA: 0x2CB7664
	private void OpenReportUIReq() { }

	// RVA: 0x2CB6DF0 Offset: 0x2CB6DF0 VA: 0x2CB6DF0
	private void CheckState() { }

	// RVA: 0x2CB7ED8 Offset: 0x2CB7ED8 VA: 0x2CB7ED8
	public void .ctor() { }

	// RVA: 0x2CB7EE0 Offset: 0x2CB7EE0 VA: 0x2CB7EE0
	private static void .cctor() { }

	// RVA: 0x2CB7F74 Offset: 0x2CB7F74 VA: 0x2CB7F74
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2CB7F7C Offset: 0x2CB7F7C VA: 0x2CB7F7C
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2CB7F84 Offset: 0x2CB7F84 VA: 0x2CB7F84
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }

	// RVA: 0x2CB7F8C Offset: 0x2CB7F8C VA: 0x2CB7F8C
	public void <>iFixBaseProxy_BindWidget(UGCHudWidget P0) { }

	// RVA: 0x2CB7F94 Offset: 0x2CB7F94 VA: 0x2CB7F94
	public void <>iFixBaseProxy_RefreshAlpha() { }
}
