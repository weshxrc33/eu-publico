// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HudConfigItem // TypeDefIndex: 11563
{

	// Fields
	public double CoordinateX; // 0x10
	public double CoordinateY; // 0x18
	public EUIAnchor Anchor; // 0x20
	public double BtnScale; // 0x28
	public double BtnMaxScale; // 0x30
	public double BtnMinScale; // 0x38
	public double ShowAlpha; // 0x40
	public double MinAlpha; // 0x48
	public bool Locked; // 0x50
	public string HudName; // 0x58
	public bool Hidden; // 0x60
	public bool Separate; // 0x61
	public bool LeftAligned; // 0x62

	// Methods

	// RVA: 0x4B30B24 Offset: 0x4B30B24 VA: 0x4B30B24
	public void .ctor() { }

	// RVA: 0x4B30BA0 Offset: 0x4B30BA0 VA: 0x4B30BA0
	public void .ctor(HudConfigItem item) { }

	// RVA: 0x4B30C80 Offset: 0x4B30C80 VA: 0x4B30C80
	public void CopyFrom(HudConfigItem item) { }

	// RVA: 0x4B30D30 Offset: 0x4B30D30 VA: 0x4B30D30
	public float BtnScalePctToCfgValue(float pctValue) { }

	// RVA: 0x4B30DB0 Offset: 0x4B30DB0 VA: 0x4B30DB0
	public float GetBtnScalePctValue() { }

	// RVA: 0x4B30E60 Offset: 0x4B30E60 VA: 0x4B30E60
	public bool ValueEqualTo(HudConfigItem item) { }

	// RVA: 0x4B31150 Offset: 0x4B31150 VA: 0x4B31150
	public bool EqualTo(HudConfigItem item) { }
}
