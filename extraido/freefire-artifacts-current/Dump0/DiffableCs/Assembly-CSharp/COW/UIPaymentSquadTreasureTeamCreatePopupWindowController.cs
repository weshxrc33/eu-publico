// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureTeamCreatePopupWindowController : UIPopupWindowController // TypeDefIndex: 16822
{

	// Fields
	private UIPaymentSquadTreasureTeamCreatePopupWindowView m_View; // 0xF0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xF8
	private ESquadTreasureTeamState m_SelectedTeamState; // 0x100
	private bool m_IsCreate; // 0x104
	private uint m_SelectedSeconds; // 0x108
	private List<UIPaymentSquadTreasureTeamCreatePopupWindowToggleItemController> m_ToggleListItems; // 0x110
	private List<UIPaymentSquadTreasureTeamCreatePopupWindowTypeItemController> m_TypeListItems; // 0x118
	private string m_CreateColorStr; // 0x120
	private string m_ChangeColorStr; // 0x128
	private const float m_ToggleItemWidth = 136.3;
	private const float m_ToggleItemWidthOffset = 5;
	private UICountDownController m_TeamCreateCDCountDownCtrl; // 0x130

	// Methods

	// RVA: 0x1F52E24 Offset: 0x1F52E24 VA: 0x1F52E24
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F52ED8 Offset: 0x1F52ED8 VA: 0x1F52ED8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F4933C Offset: 0x1F4933C VA: 0x1F4933C
	public void SetViewData(bool isCreate) { }

	// RVA: 0x1F53380 Offset: 0x1F53380 VA: 0x1F53380
	private void InitToggleGroup() { }

	// RVA: 0x1F54194 Offset: 0x1F54194 VA: 0x1F54194
	private void OnToggleItemClick(uint id) { }

	// RVA: 0x1F53964 Offset: 0x1F53964 VA: 0x1F53964
	private void InitTypeGroup() { }

	// RVA: 0x1F544A8 Offset: 0x1F544A8 VA: 0x1F544A8
	private void OnTypeItemClick(int value) { }

	// RVA: 0x1F542C4 Offset: 0x1F542C4 VA: 0x1F542C4
	private void RefreshTypeSelection() { }

	// RVA: 0x1F53BBC Offset: 0x1F53BBC VA: 0x1F53BBC
	private void InitTeamState(bool isCreate) { }

	// RVA: 0x1F54660 Offset: 0x1F54660 VA: 0x1F54660
	private void RefreshCreateStateByCD() { }

	// RVA: 0x1F54AAC Offset: 0x1F54AAC VA: 0x1F54AAC
	private void OnCancelBtnClick() { }

	// RVA: 0x1F54B10 Offset: 0x1F54B10 VA: 0x1F54B10
	private void OnConfirmBtnClick() { }

	// RVA: 0x1F54BCC Offset: 0x1F54BCC VA: 0x1F54BCC
	private void OnCloseBtnClick() { }

	// RVA: 0x1F54C30 Offset: 0x1F54C30 VA: 0x1F54C30
	private void OnLeaveBtnClick() { }

	// RVA: 0x1F55000 Offset: 0x1F55000 VA: 0x1F55000
	private void OnSaveBtnClick() { }

	// RVA: 0x1F550B0 Offset: 0x1F550B0 VA: 0x1F550B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F551E8 Offset: 0x1F551E8 VA: 0x1F551E8
	private void <RefreshCreateStateByCD>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x1F551EC Offset: 0x1F551EC VA: 0x1F551EC
	private void <OnLeaveBtnClick>b__25_0() { }

	// RVA: 0x1F55238 Offset: 0x1F55238 VA: 0x1F55238
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16820
{

	// Fields
	public static readonly UIPaymentSquadTreasureTeamCreatePopupWindowController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x1F55240 Offset: 0x1F55240 VA: 0x1F55240
	private static void .cctor() { }

	// RVA: 0x1F552A4 Offset: 0x1F552A4 VA: 0x1F552A4
	public void .ctor() { }

	// RVA: 0x1F552AC Offset: 0x1F552AC VA: 0x1F552AC
	internal int <InitToggleGroup>b__15_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 16821
{

	// Fields
	public uint defaultSeconds; // 0x10

	// Methods

	// RVA: 0x1F54010 Offset: 0x1F54010 VA: 0x1F54010
	public void .ctor() { }

	// RVA: 0x1F552D8 Offset: 0x1F552D8 VA: 0x1F552D8
	internal bool <InitToggleGroup>b__1(uint seconds) { }
}
