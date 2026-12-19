// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCSettingController : UISettingContentBase // TypeDefIndex: 19136
{

	// Fields
	private UIUGCSettingView m_View; // 0xC0
	private List<UICommonSettingContentController> m_CtrlList; // 0xC8
	private SwitchDesc m_AgreementSwitchDesc; // 0xD0

	// Methods

	// RVA: 0x2A52F38 Offset: 0x2A52F38 VA: 0x2A52F38
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A52FE4 Offset: 0x2A52FE4 VA: 0x2A52FE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A539C4 Offset: 0x2A539C4 VA: 0x2A539C4
	private void SetAgreementActive() { }

	// RVA: 0x2A53A4C Offset: 0x2A53A4C VA: 0x2A53A4C
	private void OnClickUserAgreementBtn() { }

	// RVA: 0x2A53890 Offset: 0x2A53890 VA: 0x2A53890
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A53B14 Offset: 0x2A53B14 VA: 0x2A53B14
	private void Start() { }

	// RVA: 0x2A53B88 Offset: 0x2A53B88 VA: 0x2A53B88 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A53668 Offset: 0x2A53668 VA: 0x2A53668
	private CommonSettingContentData CreateCameraBlockData() { }

	// RVA: 0x2A53D70 Offset: 0x2A53D70 VA: 0x2A53D70
	private CommonSettingItemDataSlider CreateCameraMoveSpeedData() { }

	// RVA: 0x2A5377C Offset: 0x2A5377C VA: 0x2A5377C
	private CommonSettingContentData CreateNotificationBlockData() { }

	// RVA: 0x2A53F5C Offset: 0x2A53F5C VA: 0x2A53F5C
	private CommonSettingItemDataToggleBtns CreateFriendMessageData() { }

	// RVA: 0x2A5432C Offset: 0x2A5432C VA: 0x2A5432C
	private void OnFriendMessageOn() { }

	// RVA: 0x2A543DC Offset: 0x2A543DC VA: 0x2A543DC
	private void OnFriendMessageOff() { }

	// RVA: 0x2A5448C Offset: 0x2A5448C VA: 0x2A5448C
	private void OnClickResetDefaultBtn() { }

	// RVA: 0x2A54768 Offset: 0x2A54768 VA: 0x2A54768
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A54868 Offset: 0x2A54868 VA: 0x2A54868
	private void <OnClickResetDefaultBtn>b__17_0() { }

	// RVA: 0x2A549BC Offset: 0x2A549BC VA: 0x2A549BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A549C0 Offset: 0x2A549C0 VA: 0x2A549C0
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UGCSettingKey // TypeDefIndex: 19133
{

	// Fields
	public int value__; // 0x0
	public const UIUGCSettingController.UGCSettingKey CameraMoveSpeed = 0;
	public const UIUGCSettingController.UGCSettingKey FriendMessage = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19134
{

	// Fields
	public static readonly UIUGCSettingController.<>c <>9; // 0x0
	public static Func<int> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x2A54A2C Offset: 0x2A54A2C VA: 0x2A54A2C
	private static void .cctor() { }

	// RVA: 0x2A54A90 Offset: 0x2A54A90 VA: 0x2A54A90
	public void .ctor() { }

	// RVA: 0x2A54A98 Offset: 0x2A54A98 VA: 0x2A54A98
	internal int <CreateFriendMessageData>b__14_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 19135
{

	// Fields
	public float length; // 0x10

	// Methods

	// RVA: 0x2A53F54 Offset: 0x2A53F54 VA: 0x2A53F54
	public void .ctor() { }

	// RVA: 0x2A54B18 Offset: 0x2A54B18 VA: 0x2A54B18
	internal void <CreateCameraMoveSpeedData>b__0(float value) { }

	// RVA: 0x2A54C9C Offset: 0x2A54C9C VA: 0x2A54C9C
	internal float <CreateCameraMoveSpeedData>b__1() { }
}
