// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITutorialIndicatorHandController : UIBaseController // TypeDefIndex: 19347
{

	// Fields
	private UITutorialIndicatorHandView m_View; // 0xB0
	private uint DelayCallId; // 0xB8
	private Dictionary<int, string> m_HandAnimDict; // 0xC0

	// Methods

	// RVA: 0x2B82910 Offset: 0x2B82910 VA: 0x2B82910 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B82AAC Offset: 0x2B82AAC VA: 0x2B82AAC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2B82B74 Offset: 0x2B82B74 VA: 0x2B82B74
	public static ResourceID GetResourceID() { }

	[IDTag(0)]
	// RVA: 0x2B82C20 Offset: 0x2B82C20 VA: 0x2B82C20
	public void PlayAnim(TutorialUIType tutoType, float delayCloseTime = 0, float speed = 1) { }

	[IDTag(1)]
	// RVA: 0x2B82E08 Offset: 0x2B82E08 VA: 0x2B82E08
	public void PlayAnim(string name, float delayCloseTime = 0, float speed = 1) { }

	// RVA: 0x2B82FB8 Offset: 0x2B82FB8 VA: 0x2B82FB8
	public void .ctor() { }

	// RVA: 0x2B833A4 Offset: 0x2B833A4 VA: 0x2B833A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B833AC Offset: 0x2B833AC VA: 0x2B833AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
