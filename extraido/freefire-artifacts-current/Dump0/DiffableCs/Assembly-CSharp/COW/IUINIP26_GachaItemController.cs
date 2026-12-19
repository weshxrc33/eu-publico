// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IUINIP26_GachaItemController // TypeDefIndex: 22886
{

	// Properties
	public abstract BaseItemInfo Info { get; }

	// Methods

	//  Slot: 0
	public abstract BaseItemInfo get_Info();

	//  Slot: 1
	public abstract void InitOnClickFunc(Action<int> onClick);

	//  Slot: 2
	public abstract void SetCDNReady(bool cndReady);

	//  Slot: 3
	public abstract void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false);

	//  Slot: 4
	public abstract void Show();

	//  Slot: 5
	public abstract void Hide();

	//  Slot: 6
	public abstract void ShowNIP26View(UINIP26_GachaItemController.ViewStage stage, float alpha = 1, bool silent = false, bool suppressSelectVfx = false);

	//  Slot: 7
	public abstract void PlayBigRewardSwitchAnimation(bool isSelected);
}
