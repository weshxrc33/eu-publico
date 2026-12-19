// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonReplaySocialItemController : UIBaseController // TypeDefIndex: 23435
{

	// Fields
	private UISeasonReplaySocialItemView m_View; // 0xB0
	private SeasonReplayFriendData m_Data; // 0xB8
	private UIModelProfile m_ModelProfile; // 0xC0
	private int m_Index; // 0xC8
	private bool m_IsBR; // 0xCC
	private bool m_IsLoneWolf; // 0xCD
	private bool m_IsSelected; // 0xCE

	// Methods

	// RVA: 0x3F8904C Offset: 0x3F8904C VA: 0x3F8904C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F890F8 Offset: 0x3F890F8 VA: 0x3F890F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F892F0 Offset: 0x3F892F0 VA: 0x3F892F0
	public UIWidget GetSelectWidget() { }

	// RVA: 0x3F89358 Offset: 0x3F89358 VA: 0x3F89358
	public void SetData(SeasonReplayFriendData data, int index, bool isBR, bool IsLoneWolf, int posIndex) { }

	// RVA: 0x3F897F0 Offset: 0x3F897F0 VA: 0x3F897F0
	private void OnAddFriendBtnClick() { }

	// RVA: 0x3F88F58 Offset: 0x3F88F58 VA: 0x3F88F58
	public void Selected() { }

	// RVA: 0x3F89A10 Offset: 0x3F89A10 VA: 0x3F89A10
	public void UnSelect() { }

	// RVA: 0x3F89AB4 Offset: 0x3F89AB4 VA: 0x3F89AB4
	public void .ctor() { }

	// RVA: 0x3F89B3C Offset: 0x3F89B3C VA: 0x3F89B3C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 23434
{

	// Fields
	public SeasonReplayFriendData data; // 0x10

	// Methods

	// RVA: 0x3F897E8 Offset: 0x3F897E8 VA: 0x3F897E8
	public void .ctor() { }

	// RVA: 0x3F89B44 Offset: 0x3F89B44 VA: 0x3F89B44
	internal bool <SetData>b__0(ulong id) { }
}
