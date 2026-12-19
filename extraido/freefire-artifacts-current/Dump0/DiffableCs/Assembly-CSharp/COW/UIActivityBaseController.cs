// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIActivityBaseController : UIBaseController // TypeDefIndex: 15300
{

	// Methods

	// RVA: 0x192A91C Offset: 0x192A91C VA: 0x192A91C
	public void SetLeftTabCdnSkin(string selectBgUrl, string unselectBgUrl) { }

	// RVA: 0x192AB60 Offset: 0x192AB60 VA: 0x192AB60
	public void SetLeftTabMaskActive(bool active) { }

	// RVA: 0x192A62C Offset: 0x192A62C VA: 0x192A62C Slot: 56
	public virtual uint GetCurrentSelectedGroupId() { }

	// RVA: 0x192AD98 Offset: 0x192AD98 VA: 0x192AD98 Slot: 39
	public override void Show() { }

	// RVA: 0x192A7BC Offset: 0x192A7BC VA: 0x192A7BC Slot: 57
	public virtual void SetData(object data) { }

	// RVA: 0x192A6F0 Offset: 0x192A6F0 VA: 0x192A6F0 Slot: 58
	public virtual void SelectItem(uint id, bool needScroll = true) { }

	// RVA: 0x192B15C Offset: 0x192B15C VA: 0x192B15C Slot: 59
	public virtual void OnPanelDepthChanged() { }

	// RVA: 0x192B1B0 Offset: 0x192B1B0 VA: 0x192B1B0 Slot: 60
	public virtual void Reload() { }

	// RVA: 0x192B204 Offset: 0x192B204 VA: 0x192B204 Slot: 61
	public virtual void RefreshLeftTabData(object data) { }

	// RVA: 0x192AE54 Offset: 0x192AE54 VA: 0x192AE54
	protected void FixPanelDepth(GameObject target, int baseDepth) { }

	// RVA: 0x192B260 Offset: 0x192B260 VA: 0x192B260 Slot: 62
	public virtual void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x192B2BC Offset: 0x192B2BC VA: 0x192B2BC Slot: 63
	public virtual void OnVisibilityChange(bool isVisible) { }

	// RVA: 0x192A508 Offset: 0x192A508 VA: 0x192A508
	protected void .ctor() { }

	// RVA: 0x192B318 Offset: 0x192B318 VA: 0x192B318
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15299
{

	// Fields
	public static readonly UIActivityBaseController.<>c <>9; // 0x0
	public static Func<UIPanel, int> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x192B320 Offset: 0x192B320 VA: 0x192B320
	private static void .cctor() { }

	// RVA: 0x192B384 Offset: 0x192B384 VA: 0x192B384
	public void .ctor() { }

	// RVA: 0x192B38C Offset: 0x192B38C VA: 0x192B38C
	internal int <FixPanelDepth>b__9_0(UIPanel e) { }
}
