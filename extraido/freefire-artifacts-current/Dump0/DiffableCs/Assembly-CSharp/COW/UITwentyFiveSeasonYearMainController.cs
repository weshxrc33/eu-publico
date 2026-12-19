// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentyFiveSeasonYearMainController : UISeasonYearMainBaseController // TypeDefIndex: 19018
{

	// Fields
	private UITwentyFiveSeasonYearMainView m_View; // 0x100
	private uint m_MainAnimDelayCall; // 0x108
	private uint m_AfterPopAnimDelayCall; // 0x10C
	private uint m_AfterHarkAnimDelayCall; // 0x110
	private Animation m_UifxBgAnim; // 0x118

	// Methods

	// RVA: 0x29D73A8 Offset: 0x29D73A8 VA: 0x29D73A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x29D7454 Offset: 0x29D7454 VA: 0x29D7454 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29D7778 Offset: 0x29D7778 VA: 0x29D7778 Slot: 67
	protected override uint GetSeasonYearId() { }

	// RVA: 0x29D77D8 Offset: 0x29D77D8 VA: 0x29D77D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29D7920 Offset: 0x29D7920 VA: 0x29D7920 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x29D7A84 Offset: 0x29D7A84 VA: 0x29D7A84 Slot: 58
	protected override void OnPlayStartAnim(UiSeasonyearPlaystartanimContext ctx) { }

	// RVA: 0x29D7C54 Offset: 0x29D7C54 VA: 0x29D7C54 Slot: 59
	protected override void OnPlaySwitchAnim(uint seasonYearId) { }

	// RVA: 0x29D7CE8 Offset: 0x29D7CE8 VA: 0x29D7CE8 Slot: 61
	protected override void InitProgressDict() { }

	// RVA: 0x29D76C4 Offset: 0x29D76C4 VA: 0x29D76C4
	private void InitView() { }

	// RVA: 0x29D7F50 Offset: 0x29D7F50 VA: 0x29D7F50
	private void SetCDN() { }

	// RVA: 0x29D8178 Offset: 0x29D8178 VA: 0x29D8178 Slot: 63
	protected override void SetHeroicCntAndProgressView() { }

	// RVA: 0x29D84DC Offset: 0x29D84DC VA: 0x29D84DC Slot: 66
	protected override void SetRewardView() { }

	// RVA: 0x29D8850 Offset: 0x29D8850 VA: 0x29D8850 Slot: 60
	protected override void SetPointView() { }

	// RVA: 0x29D88E0 Offset: 0x29D88E0 VA: 0x29D88E0 Slot: 64
	protected override void SetBRHeroicPointsView() { }

	// RVA: 0x29D8E08 Offset: 0x29D8E08 VA: 0x29D8E08 Slot: 65
	protected override void SetCSHeroicPointsView() { }

	// RVA: 0x29D94B0 Offset: 0x29D94B0 VA: 0x29D94B0 Slot: 62
	public override void PlayMainAnim(int animType) { }

	// RVA: 0x29D9558 Offset: 0x29D9558 VA: 0x29D9558
	private void PlayPageAndHawkAnim() { }

	// RVA: 0x29D9C94 Offset: 0x29D9C94 VA: 0x29D9C94
	private void OnHeroicCntClick() { }

	// RVA: 0x29D9DC0 Offset: 0x29D9DC0 VA: 0x29D9DC0
	private void ShowSwitchYearGuide() { }

	// RVA: 0x29D9EA0 Offset: 0x29D9EA0 VA: 0x29D9EA0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29D9EA4 Offset: 0x29D9EA4 VA: 0x29D9EA4
	private void <PlayPageAndHawkAnim>b__21_0() { }

	// RVA: 0x29D9F58 Offset: 0x29D9F58 VA: 0x29D9F58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29D9F5C Offset: 0x29D9F5C VA: 0x29D9F5C
	public uint <>iFixBaseProxy_GetSeasonYearId() { }

	// RVA: 0x29D9FC4 Offset: 0x29D9FC4 VA: 0x29D9FC4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x29D9FCC Offset: 0x29D9FCC VA: 0x29D9FCC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x29D9FD0 Offset: 0x29D9FD0 VA: 0x29D9FD0
	public void <>iFixBaseProxy_OnPlayStartAnim(UiSeasonyearPlaystartanimContext P0) { }

	// RVA: 0x29DA034 Offset: 0x29DA034 VA: 0x29DA034
	public void <>iFixBaseProxy_OnPlaySwitchAnim(uint P0) { }

	// RVA: 0x29DA098 Offset: 0x29DA098 VA: 0x29DA098
	public void <>iFixBaseProxy_InitProgressDict() { }

	// RVA: 0x29DA0F4 Offset: 0x29DA0F4 VA: 0x29DA0F4
	public void <>iFixBaseProxy_SetHeroicCntAndProgressView() { }

	// RVA: 0x29DA150 Offset: 0x29DA150 VA: 0x29DA150
	public void <>iFixBaseProxy_SetRewardView() { }

	// RVA: 0x29DA1AC Offset: 0x29DA1AC VA: 0x29DA1AC
	public void <>iFixBaseProxy_SetPointView() { }

	// RVA: 0x29DA208 Offset: 0x29DA208 VA: 0x29DA208
	public void <>iFixBaseProxy_SetBRHeroicPointsView() { }

	// RVA: 0x29DA264 Offset: 0x29DA264 VA: 0x29DA264
	public void <>iFixBaseProxy_SetCSHeroicPointsView() { }

	// RVA: 0x29DA2C0 Offset: 0x29DA2C0 VA: 0x29DA2C0
	public void <>iFixBaseProxy_PlayMainAnim(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 19017
{

	// Fields
	public UITwentyFiveSeasonYearMainController <>4__this; // 0x10
	public int animType; // 0x18

	// Methods

	// RVA: 0x29D7C4C Offset: 0x29D7C4C VA: 0x29D7C4C
	public void .ctor() { }

	// RVA: 0x29DA2C4 Offset: 0x29DA2C4 VA: 0x29DA2C4
	internal void <OnPlayStartAnim>b__0() { }
}
