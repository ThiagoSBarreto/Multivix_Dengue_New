using System;
using System.Collections.Generic;
using System.Linq;
using Multivix_Dengue_New.Models;
using Microsoft.Maui.Controls;

namespace Multivix_Dengue_New.Pages;

public partial class PreencherCheckListPage : ContentPage
{
    private TaskCompletionSource<List<CheckItem>> _tcs = new TaskCompletionSource<List<CheckItem>>();
    public Task<List<CheckItem>> Resultado => _tcs.Task;

    private List<CheckItem> CheckItems;

	public IList<CheckItem> Items { get; set; }

	public PreencherCheckListPage(List<CheckItem> items)
	{
		InitializeComponent();
		CheckItems = items ?? new List<CheckItem>();
		Items = CheckItems;
		BindingContext = this;
	}

	private async void SalvarClicked(object sender, EventArgs e)
	{
        _tcs.SetResult(Items.ToList());
        await Navigation.PopAsync();
    }

	private void OnItemTapped(object sender, EventArgs e)
	{
		// sender should be the layout that was tapped; get its BindingContext
		if (sender is VisualElement ve && ve.BindingContext is CheckItem item)
		{
			item.isChecked = !item.isChecked;
		}
	}
}