using Multivix_Dengue_New.Models;
using Multivix_Dengue_New.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.IO;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;
using Microsoft.Maui.Controls;
using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.Maui.ApplicationModel;

namespace Multivix_Dengue_New.ViewModels
{
    internal class MainPageViewModel : BaseViewModel
    {
        private Page _page;

        private ICommand _GerenciarAreasCommand;
        public ICommand GerenciarAreasCommand
        {
            get => _GerenciarAreasCommand;
            set => SetProperty(ref _GerenciarAreasCommand, value);
        }

        private ObservableCollection<AreaModel> _areas;
        public ObservableCollection<AreaModel> Areas
        {
            get => _areas;
            set => SetProperty(ref _areas, value);
        }

        private ICommand _preencherCheckListCommand;
        public ICommand PreencherCheckListCommand
        {
            get => _preencherCheckListCommand;
            set => SetProperty(ref _preencherCheckListCommand, value);
        }

        // All images (including resolved)
        private ObservableCollection<ImageModel> _images = new ObservableCollection<ImageModel>();
        public ObservableCollection<ImageModel> Images
        {
            get => _images;
            set
            {
                if (_images == value) return;

                if (_images != null)
                {
                    _images.CollectionChanged -= Images_CollectionChanged;
                    foreach (var i in _images) i.PropertyChanged -= Image_PropertyChanged;
                }

                SetProperty(ref _images, value);

                if (_images != null)
                {
                    _images.CollectionChanged += Images_CollectionChanged;
                    foreach (var i in _images) i.PropertyChanged += Image_PropertyChanged;
                }

                UpdateUnresolvedList();
            }
        }

        // Exposed collection containing only images not resolved
        private ObservableCollection<ImageModel> _unresolvedImages = new ObservableCollection<ImageModel>();
        public ObservableCollection<ImageModel> UnresolvedImages
        {
            get => _unresolvedImages;
            set => SetProperty(ref _unresolvedImages, value);
        }

        private ICommand _registrarFocoCommand;
        public ICommand RegistrarFocoCommand
        {
            get => _registrarFocoCommand;
            set => SetProperty(ref _registrarFocoCommand, value);
        }

        // Delete image command
        private ICommand _deleteImageCommand;
        public ICommand DeleteImageCommand
        {
            get => _deleteImageCommand;
            set => SetProperty(ref _deleteImageCommand, value);
        }

        // Edit comment command
        private ICommand _editCommentCommand;
        public ICommand EditCommentCommand
        {
            get => _editCommentCommand;
            set => SetProperty(ref _editCommentCommand, value);
        }

        // Mark resolved command (from carousel item)
        private ICommand _markResolvedCommand;
        public ICommand MarkResolvedCommand
        {
            get => _markResolvedCommand;
            set => SetProperty(ref _markResolvedCommand, value);
        }

        // Open resolved page command
        private ICommand _openResolvedCommand;
        public ICommand OpenResolvedCommand
        {
            get => _openResolvedCommand;
            set => SetProperty(ref _openResolvedCommand, value);
        }

        public MainPageViewModel(ContentPage page)
        {
            CarregarChecklist();
            _page = page;
            GerenciarAreasCommand = new Command(GerenciarAreasCallback);
            PreencherCheckListCommand = new Command<AreaModel>(PreencherCheckListCallback);
            RegistrarFocoCommand = new Command(RegistrarFocoCallback);

            DeleteImageCommand = new Command<string>(DeleteImageCallback);
            EditCommentCommand = new Command<string>(EditCommentCallback);
            MarkResolvedCommand = new Command<string>(MarkResolvedCallback);
            OpenResolvedCommand = new Command(OpenResolvedCallback);

            Images = new ObservableCollection<ImageModel>();
            LoadImages();

            // Subscribe to messages from ImageDetailPage when an image is unmarked
            try
            {
                MessagingCenter.Subscribe<ImageDetailPage, ImageModel>(this, "ImageUnmarked", (sender, img) =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        try
                        {
                            var existing = Images.FirstOrDefault(i => i.Path == img.Path);
                            if (existing != null)
                            {
                                existing.IsResolved = false; // triggers Image_PropertyChanged -> UpdateUnresolvedList & SaveMetadata
                            }
                            else
                            {
                                // add new image instance if not present
                                Images.Add(img);
                                SaveMetadata();
                            }

                            UpdateUnresolvedList();
                        }
                        catch { }
                    });
                });
            }
            catch { }
        }

        private void Images_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (ImageModel oldItem in e.OldItems)
                {
                    oldItem.PropertyChanged -= Image_PropertyChanged;
                }
            }
            if (e.NewItems != null)
            {
                foreach (ImageModel newItem in e.NewItems)
                {
                    newItem.PropertyChanged += Image_PropertyChanged;
                }
            }

            UpdateUnresolvedList();
        }

        private void Image_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImageModel.IsResolved) || e.PropertyName == nameof(ImageModel.Comment))
            {
                UpdateUnresolvedList();
                if (e.PropertyName == nameof(ImageModel.Comment) || e.PropertyName == nameof(ImageModel.IsResolved))
                    SaveMetadata();
            }
        }

        private void UpdateUnresolvedList()
        {
            try
            {
                var list = Images.Where(i => !i.IsResolved).ToList();
                UnresolvedImages = new ObservableCollection<ImageModel>(list);
            }
            catch { }
        }

        private void CarregarChecklist()
        {
            string baseDir = FileSystem.AppDataDirectory;
            DateTime hoje = DateTime.Now;

            string checkListDir = Path.Combine(baseDir, "Checklists", hoje.ToString("yyyy"), hoje.ToString("MM"), hoje.ToString("dd"));
            Directory.CreateDirectory(checkListDir);
            checkListDir = Path.Combine(checkListDir, "CheckList.json");
            if (File.Exists(checkListDir))
            {
                string content = File.ReadAllText(checkListDir);
                List<AreaModel> contentArea = JsonConvert.DeserializeObject<List<AreaModel>>(content);

                Areas = new ObservableCollection<AreaModel>(contentArea);
            }
            else
            {
                List<AreaModel> defaultAreas = new List<AreaModel>();
                defaultAreas.Add(new AreaModel("Areas Comuns"));
                Areas = new ObservableCollection<AreaModel>(defaultAreas);
            }

            Salvar();
        }

        private async void GerenciarAreasCallback()
        {
            GerenciarAreasPage pagina = new GerenciarAreasPage(Areas.ToList());
            await _page.Navigation.PushAsync(pagina);
            List<AreaModel> resultado = await pagina.Resultado;
            Areas = new ObservableCollection<AreaModel>(resultado);

            Salvar();
        }

        private async void PreencherCheckListCallback(AreaModel area)
        {
            PreencherCheckListPage pagina = new PreencherCheckListPage(area.CheckList.ToList());
            await _page.Navigation.PushAsync(pagina);
            List<CheckItem> resultado = await pagina.Resultado;

            Areas.Where(w => w.Nome.EndsWith(area.Nome)).First().CheckList = new ObservableCollection<CheckItem>(resultado);

            Salvar();
        }

        private async void RegistrarFocoCallback()
        {
            try
            {
                var result = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions { Title = "Registrar Foco de Dengue" });
                if (result == null) return;

                using var stream = await result.OpenReadAsync();

                string baseDir = FileSystem.AppDataDirectory;
                string imagesDir = Path.Combine(baseDir, "Images", "Focos");
                Directory.CreateDirectory(imagesDir);

                string ext = Path.GetExtension(result.FileName);
                if (string.IsNullOrEmpty(ext)) ext = ".jpg";
                string fileName = $"foco_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N").Substring(0,6)}{ext}";
                string filePath = Path.Combine(imagesDir, fileName);

                using (var fs = File.OpenWrite(filePath))
                {
                    await stream.CopyToAsync(fs);
                }

                var img = new ImageModel { Path = filePath, Comment = string.Empty, IsResolved = false };
                Images.Add(img);

                // persist metadata
                SaveMetadata();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao registrar foco: {ex.Message}");
            }
        }

        private void LoadImages()
        {
            try
            {
                string baseDir = FileSystem.AppDataDirectory;
                string imagesDir = Path.Combine(baseDir, "Images", "Focos");

                if (Directory.Exists(imagesDir))
                {
                    var files = Directory.GetFiles(imagesDir)
                        .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    // Load metadata if present
                    string metaFile = Path.Combine(imagesDir, "metadata.json");
                    Dictionary<string, ImageMetadata> metadata = new Dictionary<string, ImageMetadata>();
                    if (File.Exists(metaFile))
                    {
                        try
                        {
                            var json = File.ReadAllText(metaFile);
                            metadata = JsonConvert.DeserializeObject<Dictionary<string, ImageMetadata>>(json) ?? new Dictionary<string, ImageMetadata>();
                        }
                        catch { }
                    }

                    foreach (var f in files)
                    {
                        metadata.TryGetValue(Path.GetFileName(f), out ImageMetadata meta);
                        var img = new ImageModel { Path = f, Comment = meta?.Comment ?? string.Empty, IsResolved = meta?.IsResolved ?? false };
                        Images.Add(img);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar imagens: {ex.Message}");
            }
        }

        private async void DeleteImageCallback(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath)) return;

                bool confirm = await _page.DisplayAlert("Confirmar", "Deseja excluir esta foto?", "Sim", "Não");
                if (!confirm) return;

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                var existing = Images.FirstOrDefault(i => i.Path == filePath);
                if (existing != null)
                {
                    Images.Remove(existing);
                }

                // remove metadata
                try
                {
                    string baseDir = FileSystem.AppDataDirectory;
                    string imagesDir = Path.Combine(baseDir, "Images", "Focos");
                    string metaFile = Path.Combine(imagesDir, "metadata.json");
                    if (File.Exists(metaFile))
                    {
                        var json = File.ReadAllText(metaFile);
                        var dict = JsonConvert.DeserializeObject<Dictionary<string, ImageMetadata>>(json) ?? new Dictionary<string, ImageMetadata>();
                        dict.Remove(Path.GetFileName(filePath));
                        File.WriteAllText(metaFile, JsonConvert.SerializeObject(dict));
                    }
                }
                catch { }

                UpdateUnresolvedList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao excluir imagem: {ex.Message}");
            }
        }

        private async void EditCommentCallback(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath)) return;

                var img = Images.FirstOrDefault(i => i.Path == filePath);
                if (img == null) return;

                string result = await _page.DisplayPromptAsync("Editar comentário", "Digite o comentário para esta foto:", initialValue: img.Comment, maxLength:1000, keyboard: Keyboard.Text);
                if (result == null) return; // cancel

                img.Comment = result;

                // save metadata
                SaveMetadata();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao editar comentário: {ex.Message}");
            }
        }

        private async void MarkResolvedCallback(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath)) return;

                var img = Images.FirstOrDefault(i => i.Path == filePath);
                if (img == null) return;

                bool confirm = await _page.DisplayAlert("Marcar como resolvido", "Deseja marcar este registro como resolvido?", "Sim", "Não");
                if (!confirm) return;

                img.IsResolved = true;
                SaveMetadata();
                UpdateUnresolvedList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao marcar como resolvido: {ex.Message}");
            }
        }

        private async void OpenResolvedCallback()
        {
            try
            {
                var resolved = Images.Where(i => i.IsResolved).ToList();
                var page = new ResolvedPage(resolved);
                await _page.Navigation.PushAsync(page);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao abrir resolvidos: {ex.Message}");
            }
        }

        private void SaveMetadata()
        {
            try
            {
                string baseDir = FileSystem.AppDataDirectory;
                string imagesDir = Path.Combine(baseDir, "Images", "Focos");
                Directory.CreateDirectory(imagesDir);
                string metaFile = Path.Combine(imagesDir, "metadata.json");

                var dict = Images.ToDictionary(i => Path.GetFileName(i.Path), i => new ImageMetadata { Comment = i.Comment ?? string.Empty, IsResolved = i.IsResolved });
                File.WriteAllText(metaFile, JsonConvert.SerializeObject(dict));
            }
            catch { }
        }

        private void Salvar()
        {
            string baseDir = FileSystem.AppDataDirectory;
            DateTime hoje = DateTime.Now;

            string checkListDir = Path.Combine(baseDir, "Checklists", hoje.ToString("yyyy"), hoje.ToString("MM"), hoje.ToString("dd"));
            Directory.CreateDirectory(checkListDir);
            checkListDir = Path.Combine(checkListDir, "CheckList.json");

            string content = JsonConvert.SerializeObject(Areas);

            File.WriteAllText(checkListDir, content);
        }

        // helper type for metadata serialization
        private class ImageMetadata
        {
            public string Comment { get; set; }
            public bool IsResolved { get; set; }
        }
    }
}
