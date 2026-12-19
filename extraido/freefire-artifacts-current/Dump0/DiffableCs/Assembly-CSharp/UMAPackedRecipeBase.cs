// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class UMAPackedRecipeBase : UMARecipeBase // TypeDefIndex: 668
{

	// Methods

	// RVA: 0x62AABAC Offset: 0x62AABAC VA: 0x62AABAC Slot: 4
	public override void Load(UMAData.UMARecipe umaRecipe, UMAContext context) { }

	// RVA: 0x62AB660 Offset: 0x62AB660 VA: 0x62AB660 Slot: 5
	public override void Save(UMAData.UMARecipe umaRecipe, UMAContext context) { }

	//  Slot: 6
	public abstract UMAPackedRecipeBase.UMAPackRecipe PackedLoad(UMAContext context);

	//  Slot: 7
	public abstract void PackedSave(UMAPackedRecipeBase.UMAPackRecipe packedRecipe, UMAContext context);

	// RVA: 0x62AB6C8 Offset: 0x62AB6C8 VA: 0x62AB6C8
	public static UMAPackedRecipeBase.UMAPackRecipe PackRecipeV2(UMAData.UMARecipe umaRecipe) { }

	// RVA: 0x62B4C08 Offset: 0x62B4C08 VA: 0x62B4C08
	public static UMAData.UMARecipe UnpackRecipeVersion2(UMAPackedRecipeBase.UMAPackRecipe umaPackRecipe, UMAContext context) { }

	// RVA: 0x62B4320 Offset: 0x62B4320 VA: 0x62B4320
	public static void UnpackRecipeVersion2(UMAData.UMARecipe umaRecipe, UMAPackedRecipeBase.UMAPackRecipe umaPackRecipe, UMAContext context) { }

	// RVA: 0x62B4C80 Offset: 0x62B4C80 VA: 0x62B4C80
	private static OverlayData InstantiateOverlay(UMAContext context, SlotData tempSlotData, string id) { }

	// RVA: 0x62AD958 Offset: 0x62AD958 VA: 0x62AD958
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class packedSlotData // TypeDefIndex: 661
{

	// Fields
	public string slotID; // 0x10
	public int overlayScale; // 0x18
	public int copyOverlayIndex; // 0x1C
	public UMAPackedRecipeBase.packedOverlayData[] OverlayDataList; // 0x20

	// Methods

	// RVA: 0x62B4E60 Offset: 0x62B4E60 VA: 0x62B4E60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class packedOverlayData // TypeDefIndex: 662
{

	// Fields
	public string overlayID; // 0x10
	public int[] colorList; // 0x18
	public int[][] channelMaskList; // 0x20
	public int[][] channelAdditiveMaskList; // 0x28
	public int[] rectList; // 0x30

	// Methods

	// RVA: 0x62B4E74 Offset: 0x62B4E74 VA: 0x62B4E74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PackedSlotDataV2 // TypeDefIndex: 663
{

	// Fields
	public string id; // 0x10
	public int scale; // 0x18
	public int copyIdx; // 0x1C
	public UMAPackedRecipeBase.PackedOverlayDataV2[] overlays; // 0x20

	// Methods

	// RVA: 0x62ACC2C Offset: 0x62ACC2C VA: 0x62ACC2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PackedOverlayDataV2 // TypeDefIndex: 664
{

	// Fields
	public string id; // 0x10
	public int colorIdx; // 0x18
	public int[] rect; // 0x20

	// Methods

	// RVA: 0x62ACDB4 Offset: 0x62ACDB4 VA: 0x62ACDB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PackedOverlayColorDataV2 // TypeDefIndex: 665
{

	// Fields
	public string name; // 0x10
	public byte[] color; // 0x18
	public byte[][] masks; // 0x20
	public byte[][] addMasks; // 0x28

	// Methods

	// RVA: 0x62B4E7C Offset: 0x62B4E7C VA: 0x62B4E7C
	public void .ctor() { }

	// RVA: 0x62AEC54 Offset: 0x62AEC54 VA: 0x62AEC54
	public void SetOverlayColorData(OverlayColorData overlayColorData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PackedOverlayColorDataV3 // TypeDefIndex: 666
{

	// Fields
	public string name; // 0x10
	public short[] colors; // 0x18

	// Methods

	// RVA: 0x62ACDC8 Offset: 0x62ACDC8 VA: 0x62ACDC8
	public void .ctor() { }

	// RVA: 0x62AE2EC Offset: 0x62AE2EC VA: 0x62AE2EC
	public void .ctor(OverlayColorData colorData) { }

	// RVA: 0x62ADC68 Offset: 0x62ADC68 VA: 0x62ADC68
	public void SetOverlayColorData(OverlayColorData overlayColorData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class UMAPackRecipe // TypeDefIndex: 667
{

	// Fields
	public int version; // 0x10
	public UMAPackedRecipeBase.packedSlotData[] packedSlotDataList; // 0x18
	public UMAPackedRecipeBase.PackedSlotDataV2[] slotsV2; // 0x20
	public UMAPackedRecipeBase.PackedOverlayColorDataV2[] colors; // 0x28
	public UMAPackedRecipeBase.PackedOverlayColorDataV3[] fColors; // 0x30
	public int sharedColorCount; // 0x38
	public string race; // 0x40
	public bool hasSharedVerts; // 0x48

	// Methods

	// RVA: 0x62B4AC0 Offset: 0x62B4AC0 VA: 0x62B4AC0
	public static bool ArrayHasData(Array array) { }

	// RVA: 0x62B4AE4 Offset: 0x62B4AE4 VA: 0x62B4AE4
	public static bool SlotIsValid(SlotData slotData) { }

	// RVA: 0x62B4BA4 Offset: 0x62B4BA4 VA: 0x62B4BA4
	public static bool SlotIsValid(UMAPackedRecipeBase.PackedSlotDataV2 packedSlot) { }

	// RVA: 0x62B4D98 Offset: 0x62B4D98 VA: 0x62B4D98
	public static bool MaterialIsValid(UMAMaterial material) { }

	// RVA: 0x62B4A08 Offset: 0x62B4A08 VA: 0x62B4A08
	public static bool RaceIsValid(RaceData raceData) { }

	// RVA: 0x62AC8F8 Offset: 0x62AC8F8 VA: 0x62AC8F8
	public void .ctor() { }
}
