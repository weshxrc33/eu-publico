// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLoadoutFeedBackTipsController : UIBaseController, EEKHNALAGEO // TypeDefIndex: 21601
{

	// Fields
	private UIHudLoadoutFeedBackTipsView m_View; // 0xB0
	private UISprite[] m_BgSprites; // 0xB8
	private Queue<UIHudLoadoutFeedBackTipsController.FeedBackData> m_FeedBackDataQueue; // 0xC0
	private uint m_HideDelayCallID; // 0xC8

	// Methods

	// RVA: 0x36AB8F0 Offset: 0x36AB8F0 VA: 0x36AB8F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x36AB9A4 Offset: 0x36AB9A4 VA: 0x36AB9A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36ABD40 Offset: 0x36ABD40 VA: 0x36ABD40 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x36ABE5C Offset: 0x36ABE5C VA: 0x36ABE5C
	public void SetViewData(ELoadoutShowType showType, uint playerID, object[] extraParams) { }

	// RVA: 0x36ABF74 Offset: 0x36ABF74 VA: 0x36ABF74
	public void CheckAndPlay() { }

	// RVA: 0x36AC04C Offset: 0x36AC04C VA: 0x36AC04C
	private void StartShowData(UIHudLoadoutFeedBackTipsController.FeedBackData data) { }

	// RVA: 0x36AC8AC Offset: 0x36AC8AC VA: 0x36AC8AC Slot: 59
	public void OnHintShow() { }

	// RVA: 0x36AC90C Offset: 0x36AC90C VA: 0x36AC90C Slot: 60
	public void OnHintHide() { }

	// RVA: 0x36ACA08 Offset: 0x36ACA08 VA: 0x36ACA08 Slot: 56
	public uint GetHintType() { }

	// RVA: 0x36ACA68 Offset: 0x36ACA68 VA: 0x36ACA68 Slot: 57
	public float GetHintPriority() { }

	// RVA: 0x36ACAC8 Offset: 0x36ACAC8 VA: 0x36ACAC8 Slot: 58
	public bool IsHintShowing() { }

	// RVA: 0x36ACB70 Offset: 0x36ACB70 VA: 0x36ACB70
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36ACC28 Offset: 0x36ACC28 VA: 0x36ACC28
	private void <StartShowData>b__10_0() { }

	// RVA: 0x36ACC30 Offset: 0x36ACC30 VA: 0x36ACC30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36ACC38 Offset: 0x36ACC38 VA: 0x36ACC38
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FeedBackData // TypeDefIndex: 21600
{

	// Fields
	public ELoadoutShowType showType; // 0x10
	public uint playerID; // 0x14
	public object param1; // 0x18

	// Methods

	// RVA: 0x36ABF6C Offset: 0x36ABF6C VA: 0x36ABF6C
	public void .ctor() { }
}
