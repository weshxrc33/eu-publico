// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class AdditiveInfo // TypeDefIndex: 1078
{

	// Fields
	public EAdditiveTargetSlot TargetSlot; // 0x10
	public byte SlotIndex; // 0x11
	public byte OverlayOrder; // 0x12
	public EAdditiveMethod Method; // 0x13
	public EAdditiveOrderType OrderType; // 0x14

	// Properties
	public EWardrobeSlot TargetWardrobeSlot { get; }

	// Methods

	// RVA: 0x18B1AF8 Offset: 0x18B1AF8 VA: 0x18B1AF8
	public EWardrobeSlot get_TargetWardrobeSlot() { }

	// RVA: 0x18B1B14 Offset: 0x18B1B14 VA: 0x18B1B14
	public static AdditiveInfo DeserializeFromByte(byte b) { }

	// RVA: 0x18B1BB0 Offset: 0x18B1BB0 VA: 0x18B1BB0
	public static bool NotNullOrEmpty(AdditiveInfo info) { }

	// RVA: 0x18B1BC4 Offset: 0x18B1BC4 VA: 0x18B1BC4
	public static bool IsNullOrEmpty(AdditiveInfo info) { }

	// RVA: 0x18B1BA8 Offset: 0x18B1BA8 VA: 0x18B1BA8
	public void .ctor() { }
}
