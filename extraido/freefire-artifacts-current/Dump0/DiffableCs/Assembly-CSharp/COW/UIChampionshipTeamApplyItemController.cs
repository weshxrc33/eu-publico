// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamApplyItemController : UIEasyListItemController // TypeDefIndex: 16166
{

	// Fields
	private UIChampionshipTeamApplyItemView m_View; // 0xC8
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xD0
	private AccountInfoBasic m_ApplicantData; // 0xD8
	private UIModelChampionship m_ModelChampionship; // 0xE0
	public UIChampionshipTeamApplyItemController.ViewType m_ViewType; // 0xE8
	private uint m_ChampionshipType; // 0xEC

	// Methods

	// RVA: 0x1C693A4 Offset: 0x1C693A4 VA: 0x1C693A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C69448 Offset: 0x1C69448 VA: 0x1C69448 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C69808 Offset: 0x1C69808 VA: 0x1C69808 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1C64268 Offset: 0x1C64268 VA: 0x1C64268
	public void SetChampionshipType(uint championshipType) { }

	// RVA: 0x1C699B4 Offset: 0x1C699B4 VA: 0x1C699B4
	private void View() { }

	// RVA: 0x1C69A98 Offset: 0x1C69A98 VA: 0x1C69A98
	private void Reject() { }

	// RVA: 0x1C69BC8 Offset: 0x1C69BC8 VA: 0x1C69BC8
	private void Accept() { }

	// RVA: 0x1C6A010 Offset: 0x1C6A010 VA: 0x1C6A010
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C6A018 Offset: 0x1C6A018 VA: 0x1C6A018
	private void <Accept>b__13_0() { }

	// RVA: 0x1C6A098 Offset: 0x1C6A098 VA: 0x1C6A098
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewType // TypeDefIndex: 16165
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipTeamApplyItemController.ViewType Apply = 0;
	public const UIChampionshipTeamApplyItemController.ViewType Invite = 1;
}
