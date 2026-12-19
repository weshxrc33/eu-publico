// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class OverlayData : IEquatable<OverlayData> // TypeDefIndex: 1090
{

	// Fields
	public OverlayDataAsset asset; // 0x10
	public Rect rect; // 0x18
	public OverlayColorData colorData; // 0x28
	public byte additiveOrder; // 0x30
	public int refCount; // 0x34

	// Properties
	public string overlayName { get; }

	// Methods

	// RVA: 0x18B96D4 Offset: 0x18B96D4 VA: 0x18B96D4
	public string get_overlayName() { }

	// RVA: 0x18B96F0 Offset: 0x18B96F0 VA: 0x18B96F0
	public OverlayData Duplicate() { }

	// RVA: 0x18B97C0 Offset: 0x18B97C0 VA: 0x18B97C0
	public void .ctor() { }

	// RVA: 0x18B9790 Offset: 0x18B9790 VA: 0x18B9790
	public void .ctor(OverlayDataAsset asset) { }

	// RVA: 0x18B97C8 Offset: 0x18B97C8 VA: 0x18B97C8
	public void SetAsset(OverlayDataAsset asset) { }

	// RVA: 0x18B9CD0 Offset: 0x18B9CD0 VA: 0x18B9CD0
	private void CreateOrResetColorData(int channels) { }

	// RVA: 0x18B9DA0 Offset: 0x18B9DA0 VA: 0x18B9DA0
	public void Reset() { }

	// RVA: 0x18B9D5C Offset: 0x18B9D5C VA: 0x18B9D5C
	public void InitMaskColor(OverlayColorData colorData) { }

	// RVA: 0x18B9DE4 Offset: 0x18B9DE4 VA: 0x18B9DE4
	public void CopyColors(OverlayData overlay) { }

	// RVA: 0x18B9E20 Offset: 0x18B9E20 VA: 0x18B9E20
	public void EnsureChannels(int channels, bool createNewColor) { }

	// RVA: 0x18B9E98 Offset: 0x18B9E98 VA: 0x18B9E98
	public static bool Equivalent(OverlayData overlay1, OverlayData overlay2) { }

	// RVA: 0x18BA160 Offset: 0x18BA160 VA: 0x18BA160
	public static bool EquivalentAssetAndUse(OverlayData overlay1, OverlayData overlay2) { }

	// RVA: 0x18BA0D0 Offset: 0x18BA0D0 VA: 0x18BA0D0
	public static bool op_Implicit(OverlayData obj) { }

	// RVA: 0x18BA3C4 Offset: 0x18BA3C4 VA: 0x18BA3C4 Slot: 4
	public bool Equals(OverlayData other) { }

	// RVA: 0x18BA3C8 Offset: 0x18BA3C8 VA: 0x18BA3C8 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x18B4160 Offset: 0x18B4160 VA: 0x18B4160
	public static bool op_Equality(OverlayData overlay, OverlayData obj) { }

	// RVA: 0x18B45DC Offset: 0x18B45DC VA: 0x18B45DC
	public static bool op_Inequality(OverlayData overlay, OverlayData obj) { }

	// RVA: 0x18BA464 Offset: 0x18BA464 VA: 0x18BA464 Slot: 2
	public override int GetHashCode() { }
}
