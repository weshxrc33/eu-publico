// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IUIActivityTask // TypeDefIndex: 14927
{

	// Properties
	public abstract GameObject RootObject { get; }
	public abstract bool ShowModel { get; set; }
	public abstract uint ItemType { get; }

	// Methods

	//  Slot: 0
	public abstract GameObject get_RootObject();

	//  Slot: 1
	public abstract bool get_ShowModel();

	//  Slot: 2
	public abstract void set_ShowModel(bool value);

	//  Slot: 3
	public abstract uint get_ItemType();

	//  Slot: 4
	public abstract uint GetRewardActivityId();

	//  Slot: 5
	public abstract void ResetUI();

	//  Slot: 6
	public abstract void Close();

	//  Slot: 7
	public abstract void SetData(List<ClientActivityDesc> list, int index);

	//  Slot: 8
	public abstract void PlayShowAnimation(int index);

	//  Slot: 9
	public abstract void Reload();

	//  Slot: 10
	public abstract void Show();

	//  Slot: 11
	public abstract void Hide();

	//  Slot: 12
	public abstract void SetScrollView(UIScrollView scrollView);

	//  Slot: 13
	public abstract EActivity.State GetState();
}
