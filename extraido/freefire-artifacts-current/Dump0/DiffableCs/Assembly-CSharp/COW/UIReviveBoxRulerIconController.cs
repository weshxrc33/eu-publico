// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIReviveBoxRulerIconController : UIBaseController // TypeDefIndex: 23276
{

	// Fields
	[CompilerGenerated]
	private uint <ReviveBoxID>k__BackingField; // 0xAC
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0xB0
	[CompilerGenerated]
	private float <MarkPosY>k__BackingField; // 0xBC
	private UIReviveBoxRulerIconView m_View; // 0xC0
	private VisualInstanceHolder m_UIFXHolder; // 0xC8
	private bool m_HasTeammateInfo; // 0xD0

	// Properties
	public uint ReviveBoxID { get; set; }
	public Vector3 Position { get; set; }
	public float MarkPosY { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3EF3A90 Offset: 0x3EF3A90 VA: 0x3EF3A90
	public uint get_ReviveBoxID() { }

	[CompilerGenerated]
	// RVA: 0x3EF3A98 Offset: 0x3EF3A98 VA: 0x3EF3A98
	private void set_ReviveBoxID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x3EF3AA0 Offset: 0x3EF3AA0 VA: 0x3EF3AA0
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x3EF3AAC Offset: 0x3EF3AAC VA: 0x3EF3AAC
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x3EF3AB8 Offset: 0x3EF3AB8 VA: 0x3EF3AB8
	public float get_MarkPosY() { }

	[CompilerGenerated]
	// RVA: 0x3EF3AC0 Offset: 0x3EF3AC0 VA: 0x3EF3AC0
	private void set_MarkPosY(float value) { }

	// RVA: 0x3EF3AC8 Offset: 0x3EF3AC8 VA: 0x3EF3AC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EF3B74 Offset: 0x3EF3B74 VA: 0x3EF3B74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EF3D48 Offset: 0x3EF3D48 VA: 0x3EF3D48 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EF3E9C Offset: 0x3EF3E9C VA: 0x3EF3E9C
	public void Bind(LevelReviveBox reviveBox, float markPosY) { }

	// RVA: 0x3EF3FBC Offset: 0x3EF3FBC VA: 0x3EF3FBC
	public void RefreshTeammateInfo(LevelReviveBox reviveBox) { }

	// RVA: 0x3EF42E4 Offset: 0x3EF42E4 VA: 0x3EF42E4
	public void Release() { }

	// RVA: 0x3EF43FC Offset: 0x3EF43FC VA: 0x3EF43FC
	public void SetUIFXVisible(bool visible) { }

	// RVA: 0x3EF44FC Offset: 0x3EF44FC VA: 0x3EF44FC
	private void StartUIFX() { }

	// RVA: 0x3EF3E18 Offset: 0x3EF3E18 VA: 0x3EF3E18
	private void ReleaseUIFX() { }

	// RVA: 0x3EF47C0 Offset: 0x3EF47C0 VA: 0x3EF47C0
	public void .ctor() { }

	// RVA: 0x3EF4848 Offset: 0x3EF4848 VA: 0x3EF4848
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EF4850 Offset: 0x3EF4850 VA: 0x3EF4850
	public void <>iFixBaseProxy_OnUIDestory() { }
}
