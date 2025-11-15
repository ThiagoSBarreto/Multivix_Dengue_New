using Multivix_Dengue_New.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Multivix_Dengue_New.Pages
{
    public partial class ResolvedPage : ContentPage
    {
        public ObservableCollection<ImageModel> ResolvedImages { get; set; } = new ObservableCollection<ImageModel>();

        public ResolvedPage(List<ImageModel> resolved)
        {
            // InitializeComponent(); // removed to avoid XAML-generated partial dependency
            ResolvedImages = new ObservableCollection<ImageModel>(resolved);
            BindingContext = this;

            Title = "Resolvidos";

            // subscribe to collection and item changes so UI updates when IsResolved changes
            ResolvedImages.CollectionChanged += ResolvedImages_CollectionChanged;
            foreach (var item in ResolvedImages)
            {
                item.PropertyChanged += Image_PropertyChanged;
            }

            // also listen for unmark messages from detail page to ensure removal even if instances differ
            try
            {
                MessagingCenter.Subscribe<ImageDetailPage, ImageModel>(this, "ImageUnmarked", (sender, img) =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        try
                        {
                            var existing = ResolvedImages.FirstOrDefault(i => i.Path == img.Path);
                            if (existing != null)
                            {
                                ResolvedImages.Remove(existing);
                            }
                        }
                        catch { }
                    });
                });
            }
            catch { }

            var collection = new CollectionView
            {
                ItemsSource = ResolvedImages,
                SelectionMode = SelectionMode.Single,
                ItemTemplate = new DataTemplate(() =>
                {
                    var layout = new VerticalStackLayout { Padding = 8 };
                    var img = new Image { Aspect = Aspect.AspectFill, HeightRequest = 200 };
                    img.SetBinding(Image.SourceProperty, "Path");
                    var lbl = new Label { LineBreakMode = LineBreakMode.TailTruncation, MaxLines = 3 };
                    lbl.SetBinding(Label.TextProperty, "Comment");
                    layout.Add(img);
                    layout.Add(lbl);
                    return layout;
                })
            };

            collection.SelectionChanged += Collection_SelectionChanged;

            Content = collection;
        }

        private void ResolvedImages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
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
        }

        private void Image_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImageModel.IsResolved))
            {
                if (sender is ImageModel img && img.IsResolved == false)
                {
                    // remove from resolved list on UI thread
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (ResolvedImages.Contains(img))
                            ResolvedImages.Remove(img);
                    });
                }
            }
        }

        private async void Collection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
                return;

            if (e.CurrentSelection[0] is ImageModel img)
            {
                // Open fullscreen detail page
                var page = new ImageDetailPage(img);
                await Navigation.PushAsync(page);
            }

            // clear selection
            if (sender is CollectionView cv)
                cv.SelectedItem = null;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // unsubscribe handlers
            ResolvedImages.CollectionChanged -= ResolvedImages_CollectionChanged;
            foreach (var item in ResolvedImages)
            {
                item.PropertyChanged -= Image_PropertyChanged;
            }

            try
            {
                MessagingCenter.Unsubscribe<ImageDetailPage, ImageModel>(this, "ImageUnmarked");
            }
            catch { }
        }
    }
}
