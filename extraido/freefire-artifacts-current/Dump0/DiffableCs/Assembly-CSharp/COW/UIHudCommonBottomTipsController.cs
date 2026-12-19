// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCommonBottomTipsController : UIBaseController // TypeDefIndex: 21243
{

	// Fields
	private UIHudCommonBottomTipsView m_View; // 0xB0
	private uint m_DelayHideTicket; // 0xB8
	public const uint VISIBILITY_STATE_KillCam_Hide = 268435456;
	public const uint VISIBILITY_STATE_Hide_All = 268435456;
	public const uint VISIBILITY_STATE_MatchEnd_Hide = 268435456;

	// Methods

	// RVA: 0x347B3C4 Offset: 0x347B3C4 VA: 0x347B3C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x347B470 Offset: 0x347B470 VA: 0x347B470 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x347B60C Offset: 0x347B60C VA: 0x347B60C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x347B6D4 Offset: 0x347B6D4 VA: 0x347B6D4
	public void ShowTips(UIHudCommonBottomTipsController.HudCommonBottomTipsParams tipsParam) { }

	// RVA: 0x347B894 Offset: 0x347B894 VA: 0x347B894
	private void DelayHide(float delayTime) { }

	// RVA: 0x347B9C4 Offset: 0x347B9C4 VA: 0x347B9C4 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x347BB1C Offset: 0x347BB1C VA: 0x347BB1C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x347BBA4 Offset: 0x347BBA4 VA: 0x347BBA4
	private void <DelayHide>b__10_0() { }

	// RVA: 0x347BBDC Offset: 0x347BBDC VA: 0x347BBDC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x347BBE4 Offset: 0x347BBE4 VA: 0x347BBE4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x347BBEC Offset: 0x347BBEC VA: 0x347BBEC
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HudCommonBottomTipsParams : GEvent // TypeDefIndex: 21242
{

	// Fields
	public string TipsLabel; // 0x10
	public ResourceID IconResID; // 0x18
	public float ShowDuration; // 0x1C

	// Methods

	// RVA: 0x347BBF4 Offset: 0x347BBF4 VA: 0x347BBF4
	public void .ctor() { }
}
