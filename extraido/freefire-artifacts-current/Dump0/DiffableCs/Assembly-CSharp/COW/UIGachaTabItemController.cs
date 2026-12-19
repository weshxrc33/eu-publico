// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaTabItemController : UIBaseController // TypeDefIndex: 20797
{

	// Fields
	private UIGachaTabItemView m_View; // 0xB0
	private GachaDesc m_Desc; // 0xB8
	private GameObject m_RoyalVFX; // 0xC0
	private GameObject m_NewBieVFX; // 0xC8
	[HideInInspector]
	public ulong startTime; // 0xD0
	[HideInInspector]
	public int pageDetentionTime; // 0xD8
	private int m_Idx; // 0xDC
	private bool m_IsSelected; // 0xE0
	private UIModelGacha m_ModelGacha; // 0xE8
	private UIModelIchis m_ModelIchis; // 0xF0

	// Methods

	// RVA: 0x32752A8 Offset: 0x32752A8 VA: 0x32752A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3275354 Offset: 0x3275354 VA: 0x3275354 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3275618 Offset: 0x3275618 VA: 0x3275618 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3275850 Offset: 0x3275850 VA: 0x3275850 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x32758CC Offset: 0x32758CC VA: 0x32758CC
	public void OnUIGachaShow() { }

	// RVA: 0x3275978 Offset: 0x3275978 VA: 0x3275978
	public void OnUIGachaHide() { }

	// RVA: 0x3275A80 Offset: 0x3275A80 VA: 0x3275A80
	public void SetViewData(int curGachaIdx) { }

	// RVA: 0x3275F0C Offset: 0x3275F0C VA: 0x3275F0C
	private void RefreshPrimeState() { }

	// RVA: 0x32760B4 Offset: 0x32760B4 VA: 0x32760B4
	private void RefreshDiscountTag() { }

	// RVA: 0x32766C8 Offset: 0x32766C8 VA: 0x32766C8
	private void RefreshIchisDiscountTag() { }

	// RVA: 0x3276B3C Offset: 0x3276B3C VA: 0x3276B3C
	public void RefreshUI() { }

	// RVA: 0x3276C60 Offset: 0x3276C60 VA: 0x3276C60
	private void OnGachaTabItemBtnClick() { }

	// RVA: 0x3276DA8 Offset: 0x3276DA8 VA: 0x3276DA8
	public void SetSelecetState(bool isSelected, bool forceRefresh = false) { }

	// RVA: 0x3275BC4 Offset: 0x3275BC4 VA: 0x3275BC4
	private void InitCDNTex() { }

	// RVA: 0x3276BA4 Offset: 0x3276BA4 VA: 0x3276BA4
	private void RefreshNewTip() { }

	// RVA: 0x3277220 Offset: 0x3277220 VA: 0x3277220
	public void EnableRoyaleVFX() { }

	// RVA: 0x32773A8 Offset: 0x32773A8 VA: 0x32773A8
	public void EnableLuckySpinVFX() { }

	// RVA: 0x32774F8 Offset: 0x32774F8 VA: 0x32774F8
	public void EnableNewBieVFX() { }

	// RVA: 0x3277680 Offset: 0x3277680 VA: 0x3277680
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3277708 Offset: 0x3277708 VA: 0x3277708
	private void <InitCDNTex>b__23_0() { }

	// RVA: 0x32777A0 Offset: 0x32777A0 VA: 0x32777A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32777A8 Offset: 0x32777A8 VA: 0x32777A8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32777B0 Offset: 0x32777B0 VA: 0x32777B0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
