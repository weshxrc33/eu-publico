// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarProficiencyController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19765
{

	// Fields
	private UIAvatarProficiencyView m_View; // 0xF0
	private uint m_AvatarId; // 0xF8
	private AvatarProfile m_Profile; // 0x100
	private bool isClaiming; // 0x108
	private readonly List<UIStandardItemMiniController> m_AwardCtrlList; // 0x110
	private List<UILabel> m_LabelList; // 0x118
	private List<Transform> m_Transforms; // 0x120
	private List<UISprite> m_ReceivedSprites; // 0x128
	private List<UISprite> m_AvailableSprites; // 0x130
	private List<UISprite> m_InactivedSprites; // 0x138
	private List<UISprite> m_ProgressBars; // 0x140
	private List<GameObject> m_QuestionMark; // 0x148
	private List<AvatarProficiencyRewardDesc> m_AvatarAwardList; // 0x150
	private List<UIButton> m_QuestionMarkBtnList; // 0x158
	private AvatarProficiencyInfo m_ProficiencyInfo; // 0x160
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x168

	// Methods

	// RVA: 0x2D71DDC Offset: 0x2D71DDC VA: 0x2D71DDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D71E88 Offset: 0x2D71E88 VA: 0x2D71E88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D72094 Offset: 0x2D72094 VA: 0x2D72094
	private void InitCompnetList() { }

	// RVA: 0x2D734EC Offset: 0x2D734EC VA: 0x2D734EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D735E8 Offset: 0x2D735E8 VA: 0x2D735E8
	private void InitAwardList(int awardNum) { }

	// RVA: 0x2D73810 Offset: 0x2D73810 VA: 0x2D73810
	private void SetAwardList() { }

	// RVA: 0x2D74604 Offset: 0x2D74604 VA: 0x2D74604
	private void SetLabels() { }

	// RVA: 0x2D749AC Offset: 0x2D749AC VA: 0x2D749AC
	public void SetData(uint avatarId) { }

	// RVA: 0x2D74AE8 Offset: 0x2D74AE8 VA: 0x2D74AE8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D74BB0 Offset: 0x2D74BB0 VA: 0x2D74BB0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D74C3C Offset: 0x2D74C3C VA: 0x2D74C3C
	public void .ctor() { }

	// RVA: 0x2D74CC8 Offset: 0x2D74CC8 VA: 0x2D74CC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D74CD0 Offset: 0x2D74CD0 VA: 0x2D74CD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19763
{

	// Fields
	public static readonly UIAvatarProficiencyController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__18_0; // 0x8

	// Methods

	// RVA: 0x2D74CD8 Offset: 0x2D74CD8 VA: 0x2D74CD8
	private static void .cctor() { }

	// RVA: 0x2D74D3C Offset: 0x2D74D3C VA: 0x2D74D3C
	public void .ctor() { }

	// RVA: 0x2D74D44 Offset: 0x2D74D44 VA: 0x2D74D44
	internal void <InitCompnetList>b__18_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 19764
{

	// Fields
	public AvatarProficiencyRewardDesc item; // 0x10
	public UIAvatarProficiencyController <>4__this; // 0x18

	// Methods

	// RVA: 0x2D745BC Offset: 0x2D745BC VA: 0x2D745BC
	public void .ctor() { }

	// RVA: 0x2D74DF4 Offset: 0x2D74DF4 VA: 0x2D74DF4
	internal void <SetAwardList>b__0() { }
}
