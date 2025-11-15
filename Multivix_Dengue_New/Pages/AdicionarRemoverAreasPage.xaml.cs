using Multivix_Dengue_New.Helpers;
using Multivix_Dengue_New.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Multivix_Dengue_New.Pages;

public partial class GerenciarAreasPage : ContentPage
{
	private TaskCompletionSource<List<AreaModel>> _tcs = new TaskCompletionSource<List<AreaModel>>();
	public Task<List<AreaModel>> Resultado => _tcs.Task;

	public ObservableCollection<AreaModel> Items { get; } = new ObservableCollection<AreaModel>();

	public GerenciarAreasPage(List<AreaModel> areas)
	{
		InitializeComponent();
		Items = new ObservableCollection<AreaModel>(areas);
		BindingContext = this;
	}

	private void OnAddClick(object sender, EventArgs e)
	{
		var text = AreaEntry?.Text?.Trim();
		if (string.IsNullOrWhiteSpace(text))
			return;

		text = text.Trim().ToTitleCaseInvariant();

		AreaModel existe = Items.Where(w => w.Nome.Equals(text)).FirstOrDefault();
		if (existe != null)
		{
			DisplayAlert("Item existente", "Já existe um item com este nome", "OK");
			return;
		}

		Items.Add(new AreaModel(text));

		AreaEntry.Text = string.Empty;
		AreaEntry.Focus();
	}

	private async void OnRemoveItemClick(object sender, EventArgs e)
	{
		if (sender is Button btn && btn.CommandParameter is string item)
		{
            bool confirmar = await DisplayAlert("Confirmar ação?", $"Tem certeza que deseja remover \"{item}\"?", "Confirmar", "Cancelar");
			if (confirmar == false)
			{
				return;
			}

            AreaModel area = Items.Where(w => w.Nome.Equals(item)).First();
			if (area != null)
			{
				Items.Remove(area);
			}
		}
	}

	private async void OnSaveClick(object sender, EventArgs e)
	{
		_tcs.SetResult(Items.ToList());
		await Navigation.PopAsync();
	}

    private async void OnEditItemClick(object sender, EventArgs e)
    {
		if (sender is Button btn && btn.CommandParameter is AreaModel area)
		{
			string item = area.Nome;
			var result = await DisplayPromptAsync("Editar área", "Digite o novo nome da área:", initialValue: item, maxLength:200, keyboard: Keyboard.Text);
			if (string.IsNullOrWhiteSpace(result))
				return;

			var newText = result.Trim();
			if (newText == item)
				return;

            AreaModel oldArea = Items.Where(w => w.Nome.Equals(area.Nome)).First();
            if (area != null)
            {
                int index = Items.IndexOf(area);
                Items[index].Nome = newText;
            }
		}
    }
}