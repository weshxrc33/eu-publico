// Dll : Assembly-CSharp.dll
// Namespace: UMA
public abstract class UmaAvatarWithSlots<T> : UMAAvatarBase, IUmaAvatarWithSlots, IUmaAvatarBase // TypeDefIndex: 1071
{

	// Fields
	protected Dictionary<string, T> _wardrobeRecipes; // 0x0

	// Properties
	public Dictionary<string, T> WardrobeRecipes { get; }

	// Methods

	// RVA: -1 Offset: -1
	public Dictionary<string, T> get_WardrobeRecipes() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86631B4 Offset: 0x86631B4 VA: 0x86631B4
	|-UmaAvatarWithSlots<object>.get_WardrobeRecipes
	|
	|-RVA: 0x8663B88 Offset: 0x8663B88 VA: 0x8663B88
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.get_WardrobeRecipes
	*/

	//  Slot: 40
	protected abstract T FindSlotRecipe(int recipe);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.FindSlotRecipe
	*/

	//  Slot: 41
	protected abstract string GetRecipeSlot(T recipe);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.GetRecipeSlot
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public void SetSlot(int recipe) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86631BC Offset: 0x86631BC VA: 0x86631BC
	|-UmaAvatarWithSlots<object>.SetSlot
	|
	|-RVA: 0x8663B90 Offset: 0x8663B90 VA: 0x8663B90
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.SetSlot
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public void SetSlot(int recipe, uint id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86632EC Offset: 0x86632EC VA: 0x86632EC
	|-UmaAvatarWithSlots<object>.SetSlot
	|
	|-RVA: 0x8663E1C Offset: 0x8663E1C VA: 0x8663E1C
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.SetSlot
	*/

	// RVA: -1 Offset: -1 Slot: 42
	public virtual void SetSlot(string slot, T utr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86634AC Offset: 0x86634AC VA: 0x86634AC
	|-UmaAvatarWithSlots<object>.SetSlot
	|
	|-RVA: 0x86641A4 Offset: 0x86641A4 VA: 0x86641A4
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.SetSlot
	*/

	// RVA: -1 Offset: -1 Slot: 35
	public void ClearSlot(string ws) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866351C Offset: 0x866351C VA: 0x866351C
	|-UmaAvatarWithSlots<object>.ClearSlot
	|
	|-RVA: 0x86643C0 Offset: 0x86643C0 VA: 0x86643C0
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.ClearSlot
	*/

	// RVA: -1 Offset: -1 Slot: 36
	public void ClearSlots() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86635BC Offset: 0x86635BC VA: 0x86635BC
	|-UmaAvatarWithSlots<object>.ClearSlots
	|
	|-RVA: 0x8664510 Offset: 0x8664510 VA: 0x8664510
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.ClearSlots
	*/

	// RVA: -1 Offset: -1 Slot: 43
	public virtual bool IsSlotVisible(string slot) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8663620 Offset: 0x8663620 VA: 0x8663620
	|-UmaAvatarWithSlots<object>.IsSlotVisible
	|
	|-RVA: 0x86645F0 Offset: 0x86645F0 VA: 0x86645F0
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.IsSlotVisible
	*/

	// RVA: -1 Offset: -1 Slot: 38
	public bool HasSlot(string slot) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86636B4 Offset: 0x86636B4 VA: 0x86636B4
	|-UmaAvatarWithSlots<object>.HasSlot
	|
	|-RVA: 0x86647C0 Offset: 0x86647C0 VA: 0x86647C0
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.HasSlot
	*/

	// RVA: -1 Offset: -1 Slot: 39
	public List<uint> GetIds() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8663748 Offset: 0x8663748 VA: 0x8663748
	|-UmaAvatarWithSlots<object>.GetIds
	|
	|-RVA: 0x8664990 Offset: 0x8664990 VA: 0x8664990
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>.GetIds
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8663AC4 Offset: 0x8663AC4 VA: 0x8663AC4
	|-UmaAvatarWithSlots<object>..ctor
	|
	|-RVA: 0x86650C0 Offset: 0x86650C0 VA: 0x86650C0
	|-UmaAvatarWithSlots<__Il2CppFullySharedGenericType>..ctor
	*/
}
