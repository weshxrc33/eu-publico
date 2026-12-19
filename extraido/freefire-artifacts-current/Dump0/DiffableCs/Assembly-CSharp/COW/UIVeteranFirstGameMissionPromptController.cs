// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVeteranFirstGameMissionPromptController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23963
{

	// Fields
	private const float UIFXDisplayDuration = 1;
	private const int MaxFirstGameRewardCount = 2;
	private const string TitleLocKey = "T_36_P_VETERAN";
	private const string DescriptionLocKey = "T_40_MF_VETERAN_PROTECT";
	private UIVeteranFirstGameMissionPromptView m_View; // 0xB0
	private UIModelVeteran m_ModelVeteran; // 0xB8
	private readonly List<UIStandardItemMiniController> m_GiftItemControllers; // 0xC0
	private uint m_UIFXHideDelayCall; // 0xC8
	private bool m_NeedPlayRefreshUIFX; // 0xCC

	// Methods

	// RVA: 0x4207144 Offset: 0x4207144 VA: 0x4207144
	public static ResourceID GetResourceID() { }

	// RVA: 0x42071F8 Offset: 0x42071F8 VA: 0x42071F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4207408 Offset: 0x4207408 VA: 0x4207408
	public void SetViewData() { }

	// RVA: 0x4207640 Offset: 0x4207640 VA: 0x4207640
	private void SetGiftItems(List<AwardDesc> rewardList) { }

	// RVA: 0x4207AF0 Offset: 0x4207AF0 VA: 0x4207AF0
	private UIStandardItemMiniController GetOrCreateGiftItemController(int index) { }

	// RVA: 0x4207988 Offset: 0x4207988 VA: 0x4207988
	private void PlayRefreshUIFX() { }

	// RVA: 0x4207D84 Offset: 0x4207D84 VA: 0x4207D84 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4207E88 Offset: 0x4207E88 VA: 0x4207E88 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4207F14 Offset: 0x4207F14 VA: 0x4207F14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4208018 Offset: 0x4208018 VA: 0x4208018
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x42080DC Offset: 0x42080DC VA: 0x42080DC
	private void <PlayRefreshUIFX>b__14_0() { }

	// RVA: 0x420810C Offset: 0x420810C VA: 0x420810C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4208114 Offset: 0x4208114 VA: 0x4208114
	public void <>iFixBaseProxy_OnUIDestory() { }
}
