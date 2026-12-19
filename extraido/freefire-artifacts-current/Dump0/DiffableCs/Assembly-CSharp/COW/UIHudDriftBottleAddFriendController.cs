// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudDriftBottleAddFriendController : UIBaseController // TypeDefIndex: 21331
{

	// Fields
	private UIHudDriftBottleAddFriendView m_View; // 0xB0
	private UIModelFriends m_Model; // 0xB8
	private uint m_CloseDelayCallID; // 0xC0
	private uint m_TimeDelayCallID; // 0xC4
	private ulong m_BindUserID; // 0xC8
	private string m_LockRegion; // 0xD0

	// Methods

	// RVA: 0x34DB6F8 Offset: 0x34DB6F8 VA: 0x34DB6F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x34DB7A4 Offset: 0x34DB7A4 VA: 0x34DB7A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34DBA90 Offset: 0x34DBA90 VA: 0x34DBA90
	public void ShowMessage(ulong userID, string userName, string lockRegion) { }

	// RVA: 0x34DBE1C Offset: 0x34DBE1C VA: 0x34DBE1C
	private void OnOkBtnClick() { }

	// RVA: 0x34DBFA0 Offset: 0x34DBFA0 VA: 0x34DBFA0
	private void OnCloseBtnClick() { }

	// RVA: 0x34DC0B4 Offset: 0x34DC0B4 VA: 0x34DC0B4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x34DC1DC Offset: 0x34DC1DC VA: 0x34DC1DC
	public void .ctor() { }

	// RVA: 0x34DC264 Offset: 0x34DC264 VA: 0x34DC264
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34DC26C Offset: 0x34DC26C VA: 0x34DC26C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 21330
{

	// Fields
	public UIHudDriftBottleAddFriendController <>4__this; // 0x10
	public float closeTime; // 0x18

	// Methods

	// RVA: 0x34DBE14 Offset: 0x34DBE14 VA: 0x34DBE14
	public void .ctor() { }

	// RVA: 0x34DC274 Offset: 0x34DC274 VA: 0x34DC274
	internal void <ShowMessage>b__0() { }

	// RVA: 0x34DC2B0 Offset: 0x34DC2B0 VA: 0x34DC2B0
	internal void <ShowMessage>b__1() { }
}
