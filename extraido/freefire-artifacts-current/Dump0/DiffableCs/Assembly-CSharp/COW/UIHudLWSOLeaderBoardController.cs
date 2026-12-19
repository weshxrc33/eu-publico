// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLWSOLeaderBoardController : UIBaseController // TypeDefIndex: 17632
{

	// Fields
	private UIHudLWSOLeaderBoardView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private OOIAPDCANGF m_Game; // 0xC0
	private uint m_CloseUIDelayCallID; // 0xC8
	private uint m_RandomIconDelayCallID; // 0xCC
	private int m_CurrRound; // 0xD0
	private UIHudLWSOLeaderBoardItemController m_SelfItemCtrl; // 0xD8
	private List<UIHudLWSOLeaderBoardItemController> m_ItemCtrlList; // 0xE0
	private UIHudLWSOLeaderBoardItemController m_TempCtrl; // 0xE8
	private List<NDMBFNHPDMG> m_LWSOTeamInfoList; // 0xF0
	private List<UISprite> m_SelfInfoHPList; // 0xF8

	// Methods

	// RVA: 0x2396448 Offset: 0x2396448 VA: 0x2396448
	public static ResourceID GetResourceID() { }

	// RVA: 0x23964F4 Offset: 0x23964F4 VA: 0x23964F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2396C24 Offset: 0x2396C24 VA: 0x2396C24
	public void ShowLeaderBoard(bool matchMaking, bool canWaitMatchEnd) { }

	// RVA: 0x2397190 Offset: 0x2397190 VA: 0x2397190
	private void RefreshItem(bool matchMaking) { }

	// RVA: 0x2399208 Offset: 0x2399208 VA: 0x2399208
	private void ChangeItemData() { }

	// RVA: 0x2398450 Offset: 0x2398450 VA: 0x2398450
	private void RefreshSelfInfo(NDMBFNHPDMG m_Data, bool matchMaking, bool changeData) { }

	// RVA: 0x239964C Offset: 0x239964C VA: 0x239964C
	private void ShowZoneIconInfo(int zone, int Identity) { }

	// RVA: 0x2398FC0 Offset: 0x2398FC0 VA: 0x2398FC0
	private void ScrollViewOnDarg() { }

	// RVA: 0x23998AC Offset: 0x23998AC VA: 0x23998AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23999B4 Offset: 0x23999B4 VA: 0x23999B4
	public void .ctor() { }

	// RVA: 0x2399B14 Offset: 0x2399B14 VA: 0x2399B14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2399B1C Offset: 0x2399B1C VA: 0x2399B1C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17629
{

	// Fields
	public static readonly UIHudLWSOLeaderBoardController.<>c <>9; // 0x0
	public static Comparison<NDMBFNHPDMG> <>9__14_0; // 0x8
	public static Comparison<NDMBFNHPDMG> <>9__14_1; // 0x10
	public static Comparison<NDMBFNHPDMG> <>9__15_0; // 0x18

	// Methods

	// RVA: 0x2399B24 Offset: 0x2399B24 VA: 0x2399B24
	private static void .cctor() { }

	// RVA: 0x2399B88 Offset: 0x2399B88 VA: 0x2399B88
	public void .ctor() { }

	// RVA: 0x2399B90 Offset: 0x2399B90 VA: 0x2399B90
	internal int <RefreshItem>b__14_0(NDMBFNHPDMG a, NDMBFNHPDMG b) { }

	// RVA: 0x2399BB8 Offset: 0x2399BB8 VA: 0x2399BB8
	internal int <RefreshItem>b__14_1(NDMBFNHPDMG a, NDMBFNHPDMG b) { }

	// RVA: 0x2399BE0 Offset: 0x2399BE0 VA: 0x2399BE0
	internal int <ChangeItemData>b__15_0(NDMBFNHPDMG a, NDMBFNHPDMG b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 17630
{

	// Fields
	public UIHudLWSOLeaderBoardController <>4__this; // 0x10
	public bool canWaitMatchEnd; // 0x18
	public int delayTime; // 0x1C
	public int phaseEndTime; // 0x20

	// Methods

	// RVA: 0x2397188 Offset: 0x2397188 VA: 0x2397188
	public void .ctor() { }

	// RVA: 0x2399C08 Offset: 0x2399C08 VA: 0x2399C08
	internal void <ShowLeaderBoard>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 17631
{

	// Fields
	public NDMBFNHPDMG m_Data; // 0x10
	public UIHudLWSOLeaderBoardController <>4__this; // 0x18
	public int randomCount; // 0x20

	// Methods

	// RVA: 0x2399644 Offset: 0x2399644 VA: 0x2399644
	public void .ctor() { }

	// RVA: 0x2399DA4 Offset: 0x2399DA4 VA: 0x2399DA4
	internal void <RefreshSelfInfo>b__0() { }
}
