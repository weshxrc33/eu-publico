// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbyLWBannerNoticeController : UIBaseController // TypeDefIndex: 17433
{

	// Fields
	private UIHudLobbyLWBannerNoticeView m_View; // 0xB0
	private string m_Title; // 0xB8
	private string m_Desc; // 0xC0
	private ulong m_EndTime; // 0xC8
	private OnFinished m_OnFinished; // 0xD0
	private bool m_IsCountingDown; // 0xD8
	private int m_FrameCounter; // 0xDC

	// Methods

	// RVA: 0x2255FE8 Offset: 0x2255FE8 VA: 0x2255FE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x225609C Offset: 0x225609C VA: 0x225609C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2256238 Offset: 0x2256238 VA: 0x2256238
	public void SetCountDown(string title, string desc, ulong endTime, OnFinished onFinished) { }

	// RVA: 0x2256528 Offset: 0x2256528 VA: 0x2256528
	public void CancelCountDown() { }

	// RVA: 0x225658C Offset: 0x225658C VA: 0x225658C
	private void Update() { }

	// RVA: 0x2256374 Offset: 0x2256374 VA: 0x2256374
	private void UpdateLabel() { }

	// RVA: 0x22566BC Offset: 0x22566BC VA: 0x22566BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2256774 Offset: 0x2256774 VA: 0x2256774
	public void .ctor() { }

	// RVA: 0x2256834 Offset: 0x2256834 VA: 0x2256834
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225683C Offset: 0x225683C VA: 0x225683C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
