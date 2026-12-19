// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TrainingWeaponTip : MonoBehaviour // TypeDefIndex: 13655
{

	// Fields
	public UITable attrTable; // 0x20
	public UISprite tipBg; // 0x28
	public UILabel weaponName; // 0x30
	public GameObject tipItem; // 0x38
	private Queue<GameObject> m_items; // 0x40
	private Queue<GameObject> m_itemCaches; // 0x48
	private int m_defaultHeight; // 0x50

	// Methods

	// RVA: 0x64DB980 Offset: 0x64DB980 VA: 0x64DB980
	private void Awake() { }

	// RVA: 0x64DBA14 Offset: 0x64DBA14 VA: 0x64DBA14
	public void Show(string name, Dictionary<int, int> adjustmentInfos) { }

	// RVA: 0x64DC104 Offset: 0x64DC104 VA: 0x64DC104
	public void Hide() { }

	// RVA: 0x64DC250 Offset: 0x64DC250 VA: 0x64DC250
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 13654
{

	// Fields
	public KeyValuePair<int, int> info; // 0x10

	// Methods

	// RVA: 0x64DC0FC Offset: 0x64DC0FC VA: 0x64DC0FC
	public void .ctor() { }

	// RVA: 0x64DC300 Offset: 0x64DC300 VA: 0x64DC300
	internal bool <Show>b__0(WeaponScoreName v) { }
}
