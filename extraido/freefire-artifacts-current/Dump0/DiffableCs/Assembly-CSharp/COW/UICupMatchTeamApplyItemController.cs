// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamApplyItemController : UIEasyListItemController // TypeDefIndex: 16370
{

	// Fields
	private UICupMatchTeamApplyItemView m_View; // 0xC8
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xD0
	private UIModelCupMatch.AccountInfoBasicWithCupInfo m_ApplicantData; // 0xD8
	private UIModelCupMatch m_ModelCupMatch; // 0xE0
	public UICupMatchTeamApplyItemController.ViewType m_ViewType; // 0xE8
	private int m_CupMatchKey; // 0xEC

	// Methods

	// RVA: 0x1D6413C Offset: 0x1D6413C VA: 0x1D6413C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D641E0 Offset: 0x1D641E0 VA: 0x1D641E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D645EC Offset: 0x1D645EC VA: 0x1D645EC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1D64888 Offset: 0x1D64888 VA: 0x1D64888
	public void SetCupMatchType(int cupMatchKey) { }

	// RVA: 0x1D64914 Offset: 0x1D64914 VA: 0x1D64914
	private void View() { }

	// RVA: 0x1D64A9C Offset: 0x1D64A9C VA: 0x1D64A9C
	private void Reject() { }

	// RVA: 0x1D64CB8 Offset: 0x1D64CB8 VA: 0x1D64CB8
	private void Accept() { }

	// RVA: 0x1D65190 Offset: 0x1D65190 VA: 0x1D65190
	private void OnProfileClick() { }

	// RVA: 0x1D65270 Offset: 0x1D65270 VA: 0x1D65270
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D65278 Offset: 0x1D65278 VA: 0x1D65278
	private void <Accept>b__13_0() { }

	// RVA: 0x1D65310 Offset: 0x1D65310 VA: 0x1D65310
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewType // TypeDefIndex: 16369
{

	// Fields
	public int value__; // 0x0
	public const UICupMatchTeamApplyItemController.ViewType Apply = 0;
	public const UICupMatchTeamApplyItemController.ViewType Invite = 1;
}
