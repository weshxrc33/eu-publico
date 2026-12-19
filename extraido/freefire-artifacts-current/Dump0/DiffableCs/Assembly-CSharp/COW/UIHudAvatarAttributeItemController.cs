// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAvatarAttributeItemController : UIBaseController, IEventContext // TypeDefIndex: 17013
{

	// Fields
	private UIHudAvatarAttributeItemView m_View; // 0xB0
	private AvatarAttributesInfoData m_Data; // 0xB8
	private uint attributeId; // 0xC0
	private uint m_LevelUpId; // 0xC4
	private uint m_RandomNewId; // 0xC8

	// Properties
	public uint LevelUpID { get; }
	public uint RandomNewID { get; }

	// Methods

	// RVA: 0x204E4DC Offset: 0x204E4DC VA: 0x204E4DC
	public uint get_LevelUpID() { }

	// RVA: 0x204E53C Offset: 0x204E53C VA: 0x204E53C
	public uint get_RandomNewID() { }

	// RVA: 0x2050E9C Offset: 0x2050E9C VA: 0x2050E9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2050F48 Offset: 0x2050F48 VA: 0x2050F48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x204FC2C Offset: 0x204FC2C VA: 0x204FC2C
	public void SetView(uint _attributeId, bool has, bool isNeedReplayAnim = false) { }

	// RVA: 0x205117C Offset: 0x205117C VA: 0x205117C
	private void SetViewInternal() { }

	// RVA: 0x2051B38 Offset: 0x2051B38 VA: 0x2051B38
	private Color GetColorByType(uint attributeType) { }

	// RVA: 0x2051C2C Offset: 0x2051C2C VA: 0x2051C2C
	private void OnAttributeClick() { }

	// RVA: 0x204EA74 Offset: 0x204EA74 VA: 0x204EA74
	public void SetSelectState(bool isSelect) { }

	// RVA: 0x2051D2C Offset: 0x2051D2C VA: 0x2051D2C
	public void .ctor() { }

	// RVA: 0x2051DB4 Offset: 0x2051DB4 VA: 0x2051DB4
	public void <>iFixBaseProxy_OnUIInit() { }
}
