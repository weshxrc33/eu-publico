// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipAnimController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16130
{

	// Fields
	private UIChampionshipAnimView m_View; // 0xF0
	private UIModelChampionship m_ModelChampionship; // 0xF8
	private List<UIChampionshipAnimController.ChampionshipAnimBase> m_AnimList; // 0x100
	private uint m_Flag; // 0x108
	private Dictionary<uint, string> m_CupIconDict; // 0x110

	// Methods

	// RVA: 0x1C4E08C Offset: 0x1C4E08C VA: 0x1C4E08C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C4E130 Offset: 0x1C4E130 VA: 0x1C4E130 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C4E428 Offset: 0x1C4E428 VA: 0x1C4E428 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C4E498 Offset: 0x1C4E498 VA: 0x1C4E498 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C4E55C Offset: 0x1C4E55C VA: 0x1C4E55C
	public void RefreshView(List<UIChampionshipAnimController.CSAnimInfo> m_AnimTypeList) { }

	// RVA: 0x1C4E5EC Offset: 0x1C4E5EC VA: 0x1C4E5EC
	private void AnimCreateFactory(List<UIChampionshipAnimController.CSAnimInfo> m_AnimInfoList) { }

	// RVA: 0x1C4EB18 Offset: 0x1C4EB18 VA: 0x1C4EB18
	private void AnimListInit() { }

	// RVA: 0x1C4ECA4 Offset: 0x1C4ECA4 VA: 0x1C4ECA4
	private bool PlayAnim() { }

	// RVA: 0x1C4F010 Offset: 0x1C4F010 VA: 0x1C4F010
	public void SetSeasonInfo(uint championshipID, uint championshipType) { }

	// RVA: 0x1C4F260 Offset: 0x1C4F260 VA: 0x1C4F260
	public void SetAwardInfo(uint championshipID, uint championshipType) { }

	// RVA: 0x1C4F6E8 Offset: 0x1C4F6E8 VA: 0x1C4F6E8
	private void SetRankNum(AccountChampionshipInfo accountInfo, uint localSize) { }

	// RVA: 0x1C4F8E0 Offset: 0x1C4F8E0 VA: 0x1C4F8E0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C4F978 Offset: 0x1C4F978 VA: 0x1C4F978
	private void OnConfirmBtnClick() { }

	// RVA: 0x1C4F9EC Offset: 0x1C4F9EC VA: 0x1C4F9EC
	private void OnGotoMailBtnClick() { }

	// RVA: 0x1C4FB0C Offset: 0x1C4FB0C VA: 0x1C4FB0C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C4FD24 Offset: 0x1C4FD24 VA: 0x1C4FD24 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C4FDA8 Offset: 0x1C4FDA8 VA: 0x1C4FDA8
	public void .ctor() { }

	// RVA: 0x1C4FF24 Offset: 0x1C4FF24 VA: 0x1C4FF24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C4FF2C Offset: 0x1C4FF2C VA: 0x1C4FF2C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C4FF34 Offset: 0x1C4FF34 VA: 0x1C4FF34
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C4FF3C Offset: 0x1C4FF3C VA: 0x1C4FF3C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private abstract class ChampionshipAnimBase : IComparable<UIChampionshipAnimController.ChampionshipAnimBase> // TypeDefIndex: 16124
{

	// Fields
	public string m_AnimTrigger; // 0x10
	public uint m_NotifyFlag; // 0x18
	protected uint m_SortIndex; // 0x1C
	protected UIChampionshipAnimController m_Ctrl; // 0x20
	protected uint m_CurrentChampionshipID; // 0x28
	protected uint m_ChampionshipType; // 0x2C

	// Methods

	// RVA: 0x1C4FF44 Offset: 0x1C4FF44 VA: 0x1C4FF44 Slot: 5
	public virtual void InitAnimInfo() { }

	// RVA: 0x1C4FF98 Offset: 0x1C4FF98 VA: 0x1C4FF98 Slot: 6
	public virtual void SetAnimCSInfo() { }

	// RVA: 0x1C4FFEC Offset: 0x1C4FFEC VA: 0x1C4FFEC
	public void .ctor(UIChampionshipAnimController ctrl, uint championshipType) { }

	// RVA: 0x1C500AC Offset: 0x1C500AC VA: 0x1C500AC Slot: 4
	public int CompareTo(UIChampionshipAnimController.ChampionshipAnimBase other) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AwardAnim : UIChampionshipAnimController.ChampionshipAnimBase // TypeDefIndex: 16125
{

	// Fields
	private ChampionshipInfo championshipInfo; // 0x30

	// Methods

	// RVA: 0x1C4EE94 Offset: 0x1C4EE94 VA: 0x1C4EE94
	public void .ctor(UIChampionshipAnimController ctrl, uint championshipType) { }

	// RVA: 0x1C50118 Offset: 0x1C50118 VA: 0x1C50118 Slot: 5
	public override void InitAnimInfo() { }

	// RVA: 0x1C50170 Offset: 0x1C50170 VA: 0x1C50170
	private void RequestData() { }

	// RVA: 0x1C502B0 Offset: 0x1C502B0 VA: 0x1C502B0 Slot: 6
	public override void SetAnimCSInfo() { }

	// RVA: 0x1C50488 Offset: 0x1C50488 VA: 0x1C50488
	public void <>iFixBaseProxy_InitAnimInfo() { }

	// RVA: 0x1C504DC Offset: 0x1C504DC VA: 0x1C504DC
	public void <>iFixBaseProxy_SetAnimCSInfo() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AwardAnimNoPos : UIChampionshipAnimController.AwardAnim // TypeDefIndex: 16126
{

	// Methods

	// RVA: 0x1C4EF18 Offset: 0x1C4EF18 VA: 0x1C4EF18
	public void .ctor(UIChampionshipAnimController ctrl, uint championshipType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SeasonAnim : UIChampionshipAnimController.ChampionshipAnimBase // TypeDefIndex: 16127
{

	// Methods

	// RVA: 0x1C4EE10 Offset: 0x1C4EE10 VA: 0x1C4EE10
	public void .ctor(UIChampionshipAnimController ctrl, uint championshipType) { }

	// RVA: 0x1C50530 Offset: 0x1C50530 VA: 0x1C50530 Slot: 6
	public override void SetAnimCSInfo() { }

	// RVA: 0x1C50694 Offset: 0x1C50694 VA: 0x1C50694
	public void <>iFixBaseProxy_SetAnimCSInfo() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CSAnimType // TypeDefIndex: 16128
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipAnimController.CSAnimType Season = 0;
	public const UIChampionshipAnimController.CSAnimType Award = 1;
	public const UIChampionshipAnimController.CSAnimType AwardNoPos = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CSAnimInfo // TypeDefIndex: 16129
{

	// Fields
	public UIChampionshipAnimController.CSAnimType m_AnimType; // 0x10
	public uint m_ChampionshipType; // 0x14

	// Methods

	// RVA: 0x1C506E8 Offset: 0x1C506E8 VA: 0x1C506E8
	public void .ctor() { }
}
