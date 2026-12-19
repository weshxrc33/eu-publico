// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditOfflineModeMainController : UIPopupWindowController // TypeDefIndex: 18596
{

	// Fields
	private UIHudSceneEditOfflineModeMainView m_View; // 0xF0
	private SceneEditSlotInfo m_TrainingGroundInfo; // 0xF8
	private List<UIUGCMapItemController> m_OfflineModes; // 0x100
	private UINavigationUtil.UINavigationFrom m_From; // 0x108

	// Methods

	// RVA: 0x282056C Offset: 0x282056C VA: 0x282056C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2820620 Offset: 0x2820620 VA: 0x2820620 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2820680 Offset: 0x2820680 VA: 0x2820680 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2821210 Offset: 0x2821210 VA: 0x2821210
	public void SetFrom(UINavigationUtil.UINavigationFrom from) { }

	// RVA: 0x2821478 Offset: 0x2821478 VA: 0x2821478 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x28214E0 Offset: 0x28214E0 VA: 0x28214E0
	private void OnCloseButtonClick() { }

	// RVA: 0x2821944 Offset: 0x2821944 VA: 0x2821944
	private void OnMoreButtonClick() { }

	// RVA: 0x2821A5C Offset: 0x2821A5C VA: 0x2821A5C
	private void OnHelpButtonClick() { }

	// RVA: 0x2821D78 Offset: 0x2821D78 VA: 0x2821D78
	private void OnTrainingGroundButtonClick() { }

	[IDTag(1)]
	// RVA: 0x2821F20 Offset: 0x2821F20 VA: 0x2821F20
	private void OnGroupChangeNtf(GroupJoinNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x2821F88 Offset: 0x2821F88 VA: 0x2821F88
	private void OnGroupChangeNtf() { }

	// RVA: 0x2820A90 Offset: 0x2820A90 VA: 0x2820A90
	private void InitOfflineModes() { }

	// RVA: 0x2822054 Offset: 0x2822054 VA: 0x2822054
	private void InitTrainingGroundMode(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2822140 Offset: 0x2822140 VA: 0x2822140
	private void RefreshMapNameTxt(string name) { }

	// RVA: 0x28221BC Offset: 0x28221BC VA: 0x28221BC
	private void RefreshMapModeTxt(SceneEditSlotInfo info) { }

	// RVA: 0x28222F4 Offset: 0x28222F4 VA: 0x28222F4
	private void RefreshLikeLabel(ulong likeCount, ulong dislikeCount, float likeRate) { }

	// RVA: 0x28223A8 Offset: 0x28223A8 VA: 0x28223A8
	private void RefreshLabelSubscribeCount(SceneEditSlotInfo info) { }

	// RVA: 0x28224AC Offset: 0x28224AC VA: 0x28224AC
	private void RefreshCDNMapIcon(string url) { }

	// RVA: 0x2822644 Offset: 0x2822644 VA: 0x2822644
	private void ReSizeMapSize() { }

	// RVA: 0x2822910 Offset: 0x2822910 VA: 0x2822910
	private void RedepthMiniMapPanel() { }

	// RVA: 0x282104C Offset: 0x282104C VA: 0x282104C
	public void CreataAge18UI() { }

	// RVA: 0x28229CC Offset: 0x28229CC VA: 0x28229CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2822A58 Offset: 0x2822A58 VA: 0x2822A58
	private void <RefreshCDNMapIcon>b__21_0() { }

	// RVA: 0x2822B4C Offset: 0x2822B4C VA: 0x2822B4C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2822B54 Offset: 0x2822B54 VA: 0x2822B54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2822B5C Offset: 0x2822B5C VA: 0x2822B5C
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18595
{

	// Fields
	public static readonly UIHudSceneEditOfflineModeMainController.<>c <>9; // 0x0
	public static Action <>9__9_0; // 0x8
	public static Func<KeyValuePair<string, SceneEditSlotInfo>, bool> <>9__15_0; // 0x10

	// Methods

	// RVA: 0x2822B64 Offset: 0x2822B64 VA: 0x2822B64
	private static void .cctor() { }

	// RVA: 0x2822BC8 Offset: 0x2822BC8 VA: 0x2822BC8
	public void .ctor() { }

	// RVA: 0x2822BD0 Offset: 0x2822BD0 VA: 0x2822BD0
	internal void <OnCloseButtonClick>b__9_0() { }

	// RVA: 0x2822C40 Offset: 0x2822C40 VA: 0x2822C40
	internal bool <InitOfflineModes>b__15_0(KeyValuePair<string, SceneEditSlotInfo> x) { }
}
