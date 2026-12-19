// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISparkPetBubbleController : UIBaseController // TypeDefIndex: 19170
{

	// Fields
	private UISparkPetBubbleView m_View; // 0xB0
	private Action<Vector3> m_CallBack; // 0xB8
	private Action m_SendBubbleClickCallback; // 0xC0
	private uint m_AutoCloseDelayCall; // 0xC8
	private UIModelSparkPet m_ModelSparkPet; // 0xD0
	private UIModelSparkPetTest m_ModelSparkPetTest; // 0xD8

	// Methods

	// RVA: 0x2A7DA58 Offset: 0x2A7DA58 VA: 0x2A7DA58
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A7DB0C Offset: 0x2A7DB0C VA: 0x2A7DB0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A7DEB0 Offset: 0x2A7DEB0 VA: 0x2A7DEB0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A7DF14 Offset: 0x2A7DF14 VA: 0x2A7DF14 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A7E070 Offset: 0x2A7E070 VA: 0x2A7E070 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A7E0DC Offset: 0x2A7E0DC VA: 0x2A7E0DC
	public void SetViewData(uint[] m_NeedToClaimAwards, ESparkPetBubbleType bubbleType = 0, int inviteCount = 0) { }

	// RVA: 0x2A7E7B8 Offset: 0x2A7E7B8 VA: 0x2A7E7B8
	private void PlayRandomEmotion() { }

	// RVA: 0x2A7E950 Offset: 0x2A7E950 VA: 0x2A7E950
	public void SetPos(UISparkPetAvatar sparkPet, Camera uiCamera, float screenToUIRatio) { }

	// RVA: 0x2A7EAA0 Offset: 0x2A7EAA0 VA: 0x2A7EAA0
	private UIWidget GetActiveBubbleWidget() { }

	// RVA: 0x2A7EEA4 Offset: 0x2A7EEA4 VA: 0x2A7EEA4
	public void SetCloseCallBack(Action<Vector3> callback) { }

	// RVA: 0x2A7EF0C Offset: 0x2A7EF0C VA: 0x2A7EF0C
	public void SetSendBubbleClickCallback(Action callback) { }

	// RVA: 0x2A7EF74 Offset: 0x2A7EF74 VA: 0x2A7EF74
	public void SetAutoCloseDelay(float seconds) { }

	// RVA: 0x2A7DFBC Offset: 0x2A7DFBC VA: 0x2A7DFBC
	private void CancelAutoClose() { }

	// RVA: 0x2A7F0FC Offset: 0x2A7F0FC VA: 0x2A7F0FC
	public UIWidget GetBubbleWidget() { }

	// RVA: 0x2A7F15C Offset: 0x2A7F15C VA: 0x2A7F15C
	private void OnBubbleBtnClick() { }

	// RVA: 0x2A7F1C0 Offset: 0x2A7F1C0 VA: 0x2A7F1C0
	private void OnSendBubbleBtnClick() { }

	// RVA: 0x2A7F36C Offset: 0x2A7F36C VA: 0x2A7F36C
	public void .ctor() { }

	// RVA: 0x2A7F3F4 Offset: 0x2A7F3F4 VA: 0x2A7F3F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A7F3FC Offset: 0x2A7F3FC VA: 0x2A7F3FC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A7F404 Offset: 0x2A7F404 VA: 0x2A7F404
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A7F40C Offset: 0x2A7F40C VA: 0x2A7F40C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 19169
{

	// Fields
	public UISparkPetBubbleController <>4__this; // 0x10
	public float seconds; // 0x18

	// Methods

	// RVA: 0x2A7F0F4 Offset: 0x2A7F0F4 VA: 0x2A7F0F4
	public void .ctor() { }

	// RVA: 0x2A7F414 Offset: 0x2A7F414 VA: 0x2A7F414
	internal void <SetAutoCloseDelay>b__0() { }
}
