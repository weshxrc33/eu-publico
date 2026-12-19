// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudWaitingThumbUpController : UIBaseController // TypeDefIndex: 22268
{

	// Fields
	private int m_ThumbUpIndexBit; // 0xAC
	private int m_ThumbUpNum; // 0xB0
	private UIHudWaitingThumbUpView m_View; // 0xB8
	private uint m_HideDelayCall; // 0xC0
	private float HIDE_NORMAL_DELAYCALL; // 0xC4
	private float HIDE_LAST_DELAYCALL; // 0xC8
	private uint VOICE_ID; // 0xCC
	private bool m_ReachMax; // 0xD0
	private List<UISprite> m_ListTeamIndexIconList; // 0xD8
	private List<UILabel> m_ListTeamIndexTextList; // 0xE0
	private HashSet<int> m_HashSetVFX; // 0xE8
	private Dictionary<int, string> m_DicVFXTypeToResName; // 0xF0
	private Dictionary<int, Transform> m_DicVFXTypeToTransForm; // 0xF8
	private Dictionary<uint, int> m_DicAsyncResultTicketToVFXType; // 0x100

	// Properties
	private float GetDelayHideTime { get; }
	private bool CanShowWaitingThumb { get; }

	// Methods

	// RVA: 0x39FFBD4 Offset: 0x39FFBD4 VA: 0x39FFBD4
	private float get_GetDelayHideTime() { }

	// RVA: 0x39FFDF0 Offset: 0x39FFDF0 VA: 0x39FFDF0
	private bool get_CanShowWaitingThumb() { }

	// RVA: 0x39FFF34 Offset: 0x39FFF34 VA: 0x39FFF34
	public static ResourceID GetResourceID() { }

	// RVA: 0x39FFFE0 Offset: 0x39FFFE0 VA: 0x39FFFE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A00A38 Offset: 0x3A00A38 VA: 0x3A00A38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A00A9C Offset: 0x3A00A9C VA: 0x3A00A9C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3A00B00 Offset: 0x3A00B00 VA: 0x3A00B00 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3A0028C Offset: 0x3A0028C VA: 0x3A0028C
	private void InitUIData() { }

	// RVA: 0x3A00DD8 Offset: 0x3A00DD8 VA: 0x3A00DD8
	private void OnThumbUpBtnClick() { }

	// RVA: 0x3A00E98 Offset: 0x3A00E98 VA: 0x3A00E98
	public void PushThumbUpPlayerData(int curThumbUpIndexBit) { }

	// RVA: 0x3A01B78 Offset: 0x3A01B78 VA: 0x3A01B78
	private void CreateVFX(UIHudWaitingThumbUpController.EVFXType vfxType) { }

	// RVA: 0x3A01DEC Offset: 0x3A01DEC VA: 0x3A01DEC
	private void OnVFXLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x3A02144 Offset: 0x3A02144 VA: 0x3A02144
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A02268 Offset: 0x3A02268 VA: 0x3A02268
	private void <PushThumbUpPlayerData>b__26_0() { }

	// RVA: 0x3A022AC Offset: 0x3A022AC VA: 0x3A022AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A022B4 Offset: 0x3A022B4 VA: 0x3A022B4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3A022BC Offset: 0x3A022BC VA: 0x3A022BC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3A022C4 Offset: 0x3A022C4 VA: 0x3A022C4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EVFXType // TypeDefIndex: 22267
{

	// Fields
	public int value__; // 0x0
	public const UIHudWaitingThumbUpController.EVFXType None = 0;
	public const UIHudWaitingThumbUpController.EVFXType VFX1234 = 1;
	public const UIHudWaitingThumbUpController.EVFXType VFX2 = 2;
	public const UIHudWaitingThumbUpController.EVFXType VFX234 = 3;
	public const UIHudWaitingThumbUpController.EVFXType VFX3 = 4;
	public const UIHudWaitingThumbUpController.EVFXType VFX34 = 5;
	public const UIHudWaitingThumbUpController.EVFXType VFX4 = 6;
	public const UIHudWaitingThumbUpController.EVFXType VFX5 = 7;
}
