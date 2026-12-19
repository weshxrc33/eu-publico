// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCrosshairsOBController : UIBaseController // TypeDefIndex: 21285
{

	// Fields
	private UIHudCrosshairsOBView m_View; // 0xB0
	private uint m_BreakAnimDelayID; // 0xB8
	private uint m_BreakSoundDelayID; // 0xBC
	private const float BreakAnimTime = 1.5;

	// Methods

	// RVA: 0x34A55DC Offset: 0x34A55DC VA: 0x34A55DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x34A5688 Offset: 0x34A5688 VA: 0x34A5688 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x34A56E8 Offset: 0x34A56E8 VA: 0x34A56E8
	public static bool DontDestroy() { }

	// RVA: 0x34A5734 Offset: 0x34A5734 VA: 0x34A5734 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34A58D0 Offset: 0x34A58D0 VA: 0x34A58D0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x34A59C0 Offset: 0x34A59C0 VA: 0x34A59C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34A5A9C Offset: 0x34A5A9C VA: 0x34A5A9C
	private void OnPersonaBreak(GEvent evt) { }

	// RVA: 0x34A5CD4 Offset: 0x34A5CD4 VA: 0x34A5CD4
	private void PlayerArmorBreak(uint armorInvType) { }

	// RVA: 0x34A5FFC Offset: 0x34A5FFC VA: 0x34A5FFC
	private void PlayShieldBreak() { }

	// RVA: 0x34A62B0 Offset: 0x34A62B0 VA: 0x34A62B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34A6338 Offset: 0x34A6338 VA: 0x34A6338
	private void <PlayerArmorBreak>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x34A6378 Offset: 0x34A6378 VA: 0x34A6378
	private void <PlayerArmorBreak>b__11_1() { }

	[CompilerGenerated]
	// RVA: 0x34A63B8 Offset: 0x34A63B8 VA: 0x34A63B8
	private void <PlayerArmorBreak>b__11_2() { }

	[CompilerGenerated]
	// RVA: 0x34A64B0 Offset: 0x34A64B0 VA: 0x34A64B0
	private void <PlayShieldBreak>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x34A64F0 Offset: 0x34A64F0 VA: 0x34A64F0
	private void <PlayShieldBreak>b__12_1() { }

	// RVA: 0x34A65E8 Offset: 0x34A65E8 VA: 0x34A65E8
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x34A65F0 Offset: 0x34A65F0 VA: 0x34A65F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34A65F8 Offset: 0x34A65F8 VA: 0x34A65F8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x34A6600 Offset: 0x34A6600 VA: 0x34A6600
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
