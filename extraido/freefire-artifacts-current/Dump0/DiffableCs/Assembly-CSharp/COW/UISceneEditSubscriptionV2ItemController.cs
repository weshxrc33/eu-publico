// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditSubscriptionV2ItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 18873
{

	// Fields
	private UISceneEditSubscriptionV2ItemView m_View; // 0xC8
	private UIModelSceneEdit m_ModelSceneEdit; // 0xD0
	protected SceneEditSlotInfo m_SlotInfo; // 0xD8
	private List<UIWorkshopModeTagController> m_Tags; // 0xE0
	private UIUGCHotIndicatorController m_IndicatorController; // 0xE8
	private UIUGCLikeIndicatorController m_LikeIndicatorController; // 0xF0

	// Methods

	// RVA: 0x29298E0 Offset: 0x29298E0 VA: 0x29298E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x292998C Offset: 0x292998C VA: 0x292998C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2929D38 Offset: 0x2929D38 VA: 0x2929D38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2929E4C Offset: 0x2929E4C VA: 0x2929E4C Slot: 66
	protected virtual void OnBtnClick() { }

	// RVA: 0x2929FEC Offset: 0x2929FEC VA: 0x2929FEC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x29280A0 Offset: 0x29280A0 VA: 0x29280A0
	public void SetUIData(UISceneEditSubscriptionV2Item info, EMAP_Type type, ESceneEditUGCCenterTabIndex index) { }

	// RVA: 0x292A0D8 Offset: 0x292A0D8 VA: 0x292A0D8
	private void SetShowEmpty() { }

	// RVA: 0x292B230 Offset: 0x292B230 VA: 0x292B230
	private void RefreshSpecialState(SceneEditSlotInfo info, bool isNormal = false) { }

	[IDTag(1)]
	// RVA: 0x292A8B8 Offset: 0x292A8B8 VA: 0x292A8B8
	private void RefreshCDNMapIcon(string url) { }

	// RVA: 0x292B4A8 Offset: 0x292B4A8 VA: 0x292B4A8
	private void ReSizeMapSize() { }

	[IDTag(0)]
	// RVA: 0x292A368 Offset: 0x292A368 VA: 0x292A368
	private void RefreshCDNMapIcon(SceneEditSlotInfo info) { }

	// RVA: 0x292B774 Offset: 0x292B774 VA: 0x292B774
	private bool NeedSkipTag(string tagKey) { }

	// RVA: 0x292AA84 Offset: 0x292AA84 VA: 0x292AA84
	private void RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x292B860 Offset: 0x292B860 VA: 0x292B860 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x292B9D8 Offset: 0x292B9D8 VA: 0x292B9D8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x292BA64 Offset: 0x292BA64 VA: 0x292BA64
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x292BA6C Offset: 0x292BA6C VA: 0x292BA6C
	private void <RefreshCDNMapIcon>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x292BB60 Offset: 0x292BB60 VA: 0x292BB60
	private void <RefreshCDNMapIcon>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x292BC54 Offset: 0x292BC54 VA: 0x292BC54
	private void <RefreshCDNMapIcon>b__16_1() { }

	// RVA: 0x292BD48 Offset: 0x292BD48 VA: 0x292BD48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x292BD50 Offset: 0x292BD50 VA: 0x292BD50
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
