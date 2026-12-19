// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudSocialButtonWidget : UGCHudWidget // TypeDefIndex: 33594
{

	// Fields
	private Dictionary<int, Dictionary<int, UGCHudSocialButtonWidget.ShowTypeData>> m_showTypeMap; // 0x118
	private UIButton m_Btn; // 0x120
	private UISprite m_Icon; // 0x128
	private UGCHudSocialButtonWidget.EFuncBtnType m_FuncBtnType; // 0x130
	private UGCHudSocialButtonWidget.EShowType m_ShowType; // 0x134
	private bool m_AlreadyUsed; // 0x138

	// Properties
	public UIButton Btn { get; }
	public UISprite Icon { get; }
	public bool AlreadyUsed { get; set; }

	// Methods

	// RVA: 0x59E5CCC Offset: 0x59E5CCC VA: 0x59E5CCC
	public UIButton get_Btn() { }

	// RVA: 0x59E5E70 Offset: 0x59E5E70 VA: 0x59E5E70
	public UISprite get_Icon() { }

	// RVA: 0x59E6014 Offset: 0x59E6014 VA: 0x59E6014
	public bool get_AlreadyUsed() { }

	// RVA: 0x59E6074 Offset: 0x59E6074 VA: 0x59E6074
	public void set_AlreadyUsed(bool value) { }

	// RVA: 0x59E6254 Offset: 0x59E6254 VA: 0x59E6254
	public void InitShowTypeMap() { }

	// RVA: 0x59E6680 Offset: 0x59E6680 VA: 0x59E6680 Slot: 7
	public override void OnInternalInit() { }

	// RVA: 0x59E66EC Offset: 0x59E66EC VA: 0x59E66EC Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E674C Offset: 0x59E674C VA: 0x59E674C
	public UGCHudSocialButtonWidget.EFuncBtnType GetFuncBtnType() { }

	// RVA: 0x59E67AC Offset: 0x59E67AC VA: 0x59E67AC
	public void SetFuncBtnType(UGCHudSocialButtonWidget.EFuncBtnType type) { }

	// RVA: 0x59E6818 Offset: 0x59E6818 VA: 0x59E6818
	public void SetFuncBtnShowType(UGCHudSocialButtonWidget.EShowType type) { }

	// RVA: 0x59E60E0 Offset: 0x59E60E0 VA: 0x59E60E0
	private void RefreshShowType() { }

	// RVA: 0x59E6884 Offset: 0x59E6884 VA: 0x59E6884
	public void .ctor() { }

	// RVA: 0x59E6910 Offset: 0x59E6910 VA: 0x59E6910
	public void <>iFixBaseProxy_OnInternalInit() { }

	// RVA: 0x59E6918 Offset: 0x59E6918 VA: 0x59E6918
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFuncBtnType // TypeDefIndex: 33591
{

	// Fields
	public int value__; // 0x0
	public const UGCHudSocialButtonWidget.EFuncBtnType AddFriend = 0;
	public const UGCHudSocialButtonWidget.EFuncBtnType Report = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShowType // TypeDefIndex: 33592
{

	// Fields
	public int value__; // 0x0
	public const UGCHudSocialButtonWidget.EShowType Bright = 0;
	public const UGCHudSocialButtonWidget.EShowType Dark = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ShowTypeData // TypeDefIndex: 33593
{

	// Fields
	public string NormalSpriteName; // 0x10
	public string DisabledSpriteName; // 0x18

	// Methods

	// RVA: 0x59E6678 Offset: 0x59E6678 VA: 0x59E6678
	public void .ctor() { }
}
