// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapBomberMakerBtnController : UIBaseController // TypeDefIndex: 17385
{

	// Fields
	private UIHudMapBomberMakerBtnView m_View; // 0xB0
	private Action m_onChoosePositionClick; // 0xB8
	private bool m_Enable; // 0xC0
	private List<uint> m_ItemIds; // 0xC8

	// Methods

	// RVA: 0x222FEC4 Offset: 0x222FEC4 VA: 0x222FEC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x222FF78 Offset: 0x222FF78 VA: 0x222FF78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2230204 Offset: 0x2230204 VA: 0x2230204 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2230268 Offset: 0x2230268 VA: 0x2230268
	public void SetData(Action onChoosePositionClick, List<uint> itemIds) { }

	// RVA: 0x223068C Offset: 0x223068C VA: 0x223068C
	public void SetBomberMakerCount(int bomberMakerCount) { }

	// RVA: 0x2230788 Offset: 0x2230788 VA: 0x2230788
	private void OnBtnClick() { }

	// RVA: 0x22302FC Offset: 0x22302FC VA: 0x22302FC
	private void OnBomberMakerCountChange() { }

	// RVA: 0x22309DC Offset: 0x22309DC VA: 0x22309DC
	public void .ctor() { }

	// RVA: 0x2230A9C Offset: 0x2230A9C VA: 0x2230A9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2230AA4 Offset: 0x2230AA4 VA: 0x2230AA4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
