// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIUGC_WardrobeConfig : ScriptableObject // TypeDefIndex: 19701
{

	// Fields
	[SerializeField]
	public List<UIUGC_WardrobeConfig.CustomClothCfg> FootBallShirtList; // 0x18

	// Methods

	// RVA: 0x2CF8EB0 Offset: 0x2CF8EB0 VA: 0x2CF8EB0
	public UIUGC_WardrobeConfig.CustomClothCfg GetClothByType(BCGALKMJJNN eType) { }

	// RVA: 0x2CF8FE0 Offset: 0x2CF8FE0 VA: 0x2CF8FE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CustomClothCfg // TypeDefIndex: 19700
{

	// Fields
	public string Name; // 0x10
	public BCGALKMJJNN Style; // 0x18
	public Color MainColor1; // 0x1C
	public Color MainColor2; // 0x2C
	public Color PantsColor; // 0x3C
	public List<uint> ClothIdList; // 0x50

	// Methods

	// RVA: 0x2CF8FD8 Offset: 0x2CF8FD8 VA: 0x2CF8FD8
	public void .ctor() { }
}
