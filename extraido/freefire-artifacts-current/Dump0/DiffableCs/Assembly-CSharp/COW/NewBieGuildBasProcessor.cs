// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewBieGuildBasProcessor // TypeDefIndex: 27562
{

	// Fields
	protected NewbieGuideId m_newbieid; // 0x10
	public uint m_LobbyPrority; // 0x14
	protected string m_newbieguidekey; // 0x18
	protected NewBieGuildBasProcessor.NewBieGuideCondition m_Condition; // 0x20
	public UICommonGuideController m_NewbieGuideCtrl; // 0x28
	public UITutorialIndicatorHandController m_NewbieGuideHandCtrl; // 0x30
	public UIBaseController m_NotCommonGuideCtrl; // 0x38
	public UIWidget m_HandPoint; // 0x40
	public Transform m_OpenTransform; // 0x48
	public UIButton m_Button; // 0x50
	protected bool m_OpenToNewBie; // 0x58
	protected bool m_IsOpen; // 0x59
	protected bool m_IsForceClickFinish; // 0x5A
	protected bool m_IsShowWithMask; // 0x5B
	protected bool m_IsUseBackendFlag; // 0x5C
	protected bool m_IsShowWhenTakePhotoState; // 0x5D
	protected uint[] NextGuidIds; // 0x60
	public Func<UIWidget> m_HandPointDelegate; // 0x68
	public UICommonGuideData CommonGuideData; // 0x70
	public bool UncloseIfShowNewGuide; // 0x78

	// Methods

	// RVA: 0x4E48D38 Offset: 0x4E48D38 VA: 0x4E48D38
	public void .ctor() { }

	// RVA: 0x4E4DF94 Offset: 0x4E4DF94 VA: 0x4E4DF94
	public void .ctor(NewbieGuideId guideId) { }

	// RVA: 0x4E4DFE0 Offset: 0x4E4DFE0 VA: 0x4E4DFE0
	public NewBieGuildBasProcessor SetHandWidgetAndButton(UIWidget handPoint, Func<UIWidget> handPointDelegate, UIButton showButton, Transform openTransForm) { }

	// RVA: 0x4E4C4D0 Offset: 0x4E4C4D0 VA: 0x4E4C4D0
	public NewBieGuildBasProcessor SetGuideData(UICommonGuideData commonGuideData, Transform openTransForm) { }

	// RVA: 0x4E4E0B8 Offset: 0x4E4E0B8 VA: 0x4E4E0B8
	public void ClearHandWidget() { }

	// RVA: 0x4E4CBA4 Offset: 0x4E4CBA4 VA: 0x4E4CBA4
	public NewbieGuideId GetNewBieGuideId() { }

	// RVA: 0x4E4E120 Offset: 0x4E4E120 VA: 0x4E4E120
	public string GetGuideKey() { }

	// RVA: 0x4E4E180 Offset: 0x4E4E180 VA: 0x4E4E180
	public bool IsForceClickFinish() { }

	// RVA: 0x4E4CC5C Offset: 0x4E4CC5C VA: 0x4E4CC5C
	public bool IsShowWithMask() { }

	// RVA: 0x4E4CBFC Offset: 0x4E4CBFC VA: 0x4E4CBFC
	protected bool IsShowInLobby() { }

	// RVA: 0x4E4E1D8 Offset: 0x4E4E1D8 VA: 0x4E4E1D8 Slot: 4
	public virtual void InitNewBieGuide() { }

	// RVA: 0x4E4E5F4 Offset: 0x4E4E5F4 VA: 0x4E4E5F4
	private bool CheckIsTakePhotoState() { }

	// RVA: 0x4E4CDC4 Offset: 0x4E4CDC4 VA: 0x4E4CDC4 Slot: 5
	public virtual bool CheckCanGuide() { }

	// RVA: 0x4E4EA30 Offset: 0x4E4EA30 VA: 0x4E4EA30
	private bool CheckAllStepShowed() { }

	// RVA: 0x4E4EC90 Offset: 0x4E4EC90 VA: 0x4E4EC90
	public void FinishForceClickFinishGuide() { }

	// RVA: 0x4E48F88 Offset: 0x4E48F88 VA: 0x4E48F88 Slot: 6
	public virtual void DoGuild() { }

	// RVA: 0x4E4908C Offset: 0x4E4908C VA: 0x4E4908C Slot: 7
	public virtual void CloseGuild() { }

	// RVA: 0x4E4B370 Offset: 0x4E4B370 VA: 0x4E4B370
	protected void SetBackendOrPlayerPrefFlag() { }

	// RVA: 0x4E4E808 Offset: 0x4E4E808 VA: 0x4E4E808
	private bool CheckGuideCondition(int condinum, int valuenum) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NewBieGuideCondition // TypeDefIndex: 27561
{

	// Fields
	public int precdt1; // 0x10
	public int value1; // 0x14
	public int precdt2; // 0x18
	public int value2; // 0x1C
	public int precdt3; // 0x20
	public int value3; // 0x24
	public int precdt4; // 0x28
	public int value4; // 0x2C

	// Methods

	// RVA: 0x4E4E524 Offset: 0x4E4E524 VA: 0x4E4E524
	public void SetGuideVal(int pre1, int val1, int pre2, int val2, int pre3, int val3, int pre4, int val4) { }

	// RVA: 0x4E4E43C Offset: 0x4E4E43C VA: 0x4E4E43C
	public void .ctor() { }
}
