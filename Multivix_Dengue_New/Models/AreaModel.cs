using Multivix_Dengue_New.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multivix_Dengue_New.Models
{
    public class AreaModel : BaseViewModel
    {
        private string _nome;
        public string Nome 
        {
            get => _nome;
            set => SetProperty(ref _nome, value);
        }
        private ObservableCollection<CheckItem> _checkList;
        public ObservableCollection<CheckItem> CheckList
        {
            get => _checkList;
            set
            {
                if (_checkList == value)
                    return;

                UnsubscribeFromCheckList(_checkList);
                SetProperty(ref _checkList, value);
                SubscribeToCheckList(_checkList);
                UpdateProgresso();
            }
        }

        public AreaModel(string nome)
        {
            Nome = nome;
            CheckList = new ObservableCollection<CheckItem>
            {
                new CheckItem { Titulo = "Vasos de Plantas" },
                new CheckItem { Titulo = "Lixeiras" },
                new CheckItem { Titulo = "Area das Lixeiras" },
                new CheckItem { Titulo = "Piscina Adulta" },
                new CheckItem { Titulo = "Piscina Infantil" },
                new CheckItem { Titulo = "Ralo Chuveiro Piscina" },
                new CheckItem { Titulo = "Entrada dos blocos" }
            };

            SubscribeToCheckList(CheckList);
            UpdateProgresso();
        }

        private double _progresso;
        public double Progresso
        {
            get => _progresso;
            set => SetProperty(ref _progresso, value);
        }

        private void SubscribeToCheckList(ObservableCollection<CheckItem> list)
        {
            if (list == null)
                return;

            list.CollectionChanged += CheckList_CollectionChanged;

            foreach (var item in list)
            {
                item.PropertyChanged += CheckItem_PropertyChanged;
            }
        }

        private void UnsubscribeFromCheckList(ObservableCollection<CheckItem> list)
        {
            if (list == null)
                return;

            list.CollectionChanged -= CheckList_CollectionChanged;

            foreach (var item in list)
            {
                item.PropertyChanged -= CheckItem_PropertyChanged;
            }
        }

        private void CheckList_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (CheckItem oldItem in e.OldItems)
                {
                    oldItem.PropertyChanged -= CheckItem_PropertyChanged;
                }
            }

            if (e.NewItems != null)
            {
                foreach (CheckItem newItem in e.NewItems)
                {
                    newItem.PropertyChanged += CheckItem_PropertyChanged;
                }
            }

            UpdateProgresso();
        }

        private void CheckItem_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "isChecked")
            {
                UpdateProgresso();
            }
        }

        private void UpdateProgresso()
        {
            if (CheckList == null || CheckList.Count == 0)
            {
                Progresso = 0;
                return;
            }

            var total = CheckList.Count;
            var checkedCount = CheckList.Count(c => c.isChecked);
            Progresso = (double)checkedCount / total;
        }
    }
}
