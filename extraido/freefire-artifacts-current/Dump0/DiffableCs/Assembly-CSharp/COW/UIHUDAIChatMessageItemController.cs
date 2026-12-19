// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDAIChatMessageItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 15839
{

	// Fields
	private UIHUDAIChatMessageItemView m_View; // 0xB0
	private AIMessageInfo m_AIMessageInfo; // 0xB8
	private int BannerOffset; // 0xC0
	private List<UIHUDAIChatUGCSetParamItemController> m_UIHUDAIChatUGCSetParamItems; // 0xC8
	private const int m_PopupMenuDepth = 859;

	// Properties
	public Bounds bounds { get; }

	// Methods

	// RVA: 0x1B03774 Offset: 0x1B03774 VA: 0x1B03774
	public Bounds get_bounds() { }

	// RVA: 0x1B037E8 Offset: 0x1B037E8 VA: 0x1B037E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B0388C Offset: 0x1B0388C VA: 0x1B0388C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B03CA8 Offset: 0x1B03CA8 VA: 0x1B03CA8
	public void SetUIData(AIMessageInfo info, bool isTemp) { }

	// RVA: 0x1B0424C Offset: 0x1B0424C VA: 0x1B0424C
	private void RefreshFastChatView() { }

	// RVA: 0x1B043B4 Offset: 0x1B043B4 VA: 0x1B043B4
	private void RefreshFastChatContent() { }

	// RVA: 0x1B04800 Offset: 0x1B04800 VA: 0x1B04800
	private void RefreshFastChatTable2Layout() { }

	// RVA: 0x1B0404C Offset: 0x1B0404C VA: 0x1B0404C
	private void InitView() { }

	// RVA: 0x1B04930 Offset: 0x1B04930 VA: 0x1B04930
	private void RefreshLayoutView(bool isSelf) { }

	// RVA: 0x1B049E8 Offset: 0x1B049E8 VA: 0x1B049E8
	private void RefreshUGCContentView(AIMessageInfo info, bool isTemp) { }

	// RVA: 0x1B05628 Offset: 0x1B05628 VA: 0x1B05628
	private void ExcuteParamsModify() { }

	// RVA: 0x1B05154 Offset: 0x1B05154 VA: 0x1B05154
	private void RefreshContentView(AIMessageInfo info, bool isSelf, bool isLoading) { }

	// RVA: 0x1B05004 Offset: 0x1B05004 VA: 0x1B05004
	private void RefreshVoteView(bool isSelf, bool showVoteButton, bool isLike, bool isDisLike) { }

	// RVA: 0x1B06338 Offset: 0x1B06338 VA: 0x1B06338
	private void OnNoLikeIconClick() { }

	// RVA: 0x1B06560 Offset: 0x1B06560 VA: 0x1B06560
	private void OnNoDislikeIconClick() { }

	// RVA: 0x1B06398 Offset: 0x1B06398 VA: 0x1B06398
	private void RefreshLikeState(bool isLike, bool isDislike) { }

	// RVA: 0x1B05354 Offset: 0x1B05354 VA: 0x1B05354
	private void AdjustChatTable2Layout(GameObject view, bool isSelf) { }

	// RVA: 0x1B06830 Offset: 0x1B06830 VA: 0x1B06830
	private void OnBannerClick() { }

	// RVA: 0x1B06B7C Offset: 0x1B06B7C VA: 0x1B06B7C
	private void OnFastChat1Click() { }

	// RVA: 0x1B06CE8 Offset: 0x1B06CE8 VA: 0x1B06CE8
	private void OnFastChat2Click() { }

	// RVA: 0x1B06E54 Offset: 0x1B06E54 VA: 0x1B06E54
	private void OnExcuteClick() { }

	// RVA: 0x1B06EF0 Offset: 0x1B06EF0 VA: 0x1B06EF0
	private void CopyToClipBoard(object content) { }

	// RVA: 0x1B07118 Offset: 0x1B07118 VA: 0x1B07118 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1B07210 Offset: 0x1B07210 VA: 0x1B07210 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1B072A0 Offset: 0x1B072A0 VA: 0x1B072A0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1B07390 Offset: 0x1B07390 VA: 0x1B07390
	public void .ctor() { }

	// RVA: 0x1B07450 Offset: 0x1B07450 VA: 0x1B07450
	public void <>iFixBaseProxy_OnUIInit() { }
}
