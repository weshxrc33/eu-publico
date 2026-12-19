// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class SparkPetPositionHelper // TypeDefIndex: 19161
{

	// Methods

	// RVA: 0x2A63270 Offset: 0x2A63270 VA: 0x2A63270
	public static Vector3 CalculateBuddyPosition(UISparkPetAvatar mainSparkPet, UISparkPetAvatar buddySparkPet, SparkPetDisplaySettings settings, bool placeOnRight, UIRoot uiRoot, bool calSpacing) { }

	// RVA: 0x2A63778 Offset: 0x2A63778 VA: 0x2A63778
	public static Vector3 CalculateMainPositionFromBuddy(UISparkPetAvatar mainSparkPet, UISparkPetAvatar buddySparkPet, SparkPetDisplaySettings settings, bool buddyIsOnRight = true, UIRoot uiRoot) { }

	// RVA: 0x2A63384 Offset: 0x2A63384 VA: 0x2A63384
	public static float GetWorldSpaceSpacing(SparkPetDisplaySettings settings, UIRoot uiRoot) { }

	// RVA: 0x2A63554 Offset: 0x2A63554 VA: 0x2A63554
	private static Vector3 CalculateRelativePosition(UISparkPetAvatar mainSparkPet, UISparkPetAvatar buddySparkPet, float spacing, bool buddyOnRight, bool isReverse) { }

	// RVA: 0x2A63820 Offset: 0x2A63820 VA: 0x2A63820
	public static float GetSparkPetHalfWidth(UISparkPetAvatar sparkPet) { }

	// RVA: 0x2A63B78 Offset: 0x2A63B78 VA: 0x2A63B78
	public static SparkPetPositionHelper.SparkPetScreenOffsets CalculateScreenOffsets(UISparkPetAvatar sparkPet, Camera camera, float screenToUIRatio) { }

	// RVA: 0x2A63E00 Offset: 0x2A63E00 VA: 0x2A63E00
	public static float CalculateSparkPetHeightInUI(Bounds totalBounds, Camera camera, float screenToUIRatio) { }

	// RVA: 0x2A63F5C Offset: 0x2A63F5C VA: 0x2A63F5C
	public static float CalculateSparkPetWidthInUI(Bounds totalBounds, Camera camera, float screenToUIRatio) { }

	// RVA: 0x2A640B4 Offset: 0x2A640B4 VA: 0x2A640B4
	public static void ChangeMaskWidgetPos(UIWidget widget, Vector3 sparkPetScreenPos, Camera camera, float screenToUIRatio) { }

	// RVA: 0x2A64224 Offset: 0x2A64224 VA: 0x2A64224
	public static ESparkPetDialoguePosition GetSparkPetDialoguePosition(UISparkPetAvatar sparkPet, Camera uiCamera, UIWidget dialogueWidget, Transform dialogueTransform, float screenToUIRatio, SparkPetDisplaySettings settings) { }

	// RVA: 0x2A649C8 Offset: 0x2A649C8 VA: 0x2A649C8
	private static bool HasSpaceAbove(Vector3 worldPosition, UIWidget widget, Camera uiCamera, float screenToUIRatio) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct SparkPetScreenOffsets // TypeDefIndex: 19160
{

	// Fields
	public float leftOffset; // 0x0
	public float rightOffset; // 0x4
	public float bottomOffset; // 0x8
	public float topOffset; // 0xC
}
