// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudPetAnimOpenPanelController : UIBaseController // TypeDefIndex: 21762
{

	// Fields
	private const string m_PetAnimPanelClickLogLabel = "MatchPetEmoteClick";
	private UIHudPetAnimOpenPanelView m_View; // 0xB0
	private static readonly int PetPanelTotalCount; // 0x0
	private GameObject[] m_Desgars; // 0xB8
	private NetworkPet m_Pet; // 0xC0
	private bool m_NeedDownload; // 0xC8

	// Methods

	// RVA: 0x378520C Offset: 0x378520C VA: 0x378520C
	public static ResourceID GetResourceID() { }

	// RVA: 0x37852B8 Offset: 0x37852B8 VA: 0x37852B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x378575C Offset: 0x378575C VA: 0x378575C
	private void InitBtns(List<PetActionData> anims) { }

	// RVA: 0x3785FE8 Offset: 0x3785FE8 VA: 0x3785FE8
	private void InitBtn(UIButton btn, UISprite sprite, PetActionData d, int slotId) { }

	// RVA: 0x3785F50 Offset: 0x3785F50 VA: 0x3785F50
	private void UpdateCenterIcons(bool isHidden) { }

	// RVA: 0x37864EC Offset: 0x37864EC VA: 0x37864EC
	private void OnClickAnim(PetActionData d, int slotId) { }

	// RVA: 0x3786A3C Offset: 0x3786A3C VA: 0x3786A3C
	private void OnClickCenterBtn() { }

	// RVA: 0x3786978 Offset: 0x3786978 VA: 0x3786978
	private void HidePanel() { }

	// RVA: 0x3786880 Offset: 0x3786880 VA: 0x3786880
	private void ShowKey(string key) { }

	// RVA: 0x3785E38 Offset: 0x3785E38 VA: 0x3785E38
	private static bool IsPetHiddenByLocalPlayer() { }

	// RVA: 0x3786DE0 Offset: 0x3786DE0 VA: 0x3786DE0
	private static void SetPetHiddenByLocalPlayer(bool value) { }

	// RVA: 0x3786F10 Offset: 0x3786F10 VA: 0x3786F10
	public void .ctor() { }

	// RVA: 0x3786F98 Offset: 0x3786F98 VA: 0x3786F98
	private static void .cctor() { }

	// RVA: 0x3786FE8 Offset: 0x3786FE8 VA: 0x3786FE8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 21761
{

	// Fields
	public UIHudPetAnimOpenPanelController <>4__this; // 0x10
	public PetActionData d; // 0x18
	public int slotId; // 0x20

	// Methods

	// RVA: 0x3786430 Offset: 0x3786430 VA: 0x3786430
	public void .ctor() { }

	// RVA: 0x3786FF0 Offset: 0x3786FF0 VA: 0x3786FF0
	internal void <InitBtn>b__0() { }
}
