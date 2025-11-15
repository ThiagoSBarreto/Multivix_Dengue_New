using Multivix_Dengue_New.Models;
using Microsoft.Maui.Controls;

namespace Multivix_Dengue_New.Pages
{
 public class ImageDetailPage : ContentPage
 {
 private ImageModel _image;
 public ImageDetailPage(ImageModel image)
 {
 _image = image;
 Title = "Foto";

 var img = new Image { Aspect = Aspect.AspectFit };
 img.SetBinding(Image.SourceProperty, new Binding("Path", source: _image));

 var comment = new Label { LineBreakMode = LineBreakMode.WordWrap };
 comment.SetBinding(Label.TextProperty, new Binding("Comment", source: _image));

 var btnUnmark = new Button { Text = "Marcar como não resolvida" };
 btnUnmark.Clicked += async (s, e) =>
 {
 _image.IsResolved = false;

 // notify viewmodels/pages that an image was unmarked so they can refresh collections and persist
 try
 {
 MessagingCenter.Send(this, "ImageUnmarked", _image);
 }
 catch { }

 await Navigation.PopAsync();
 };

 var stack = new VerticalStackLayout { Padding =12, Spacing =12 };
 stack.Add(img);
 stack.Add(comment);
 stack.Add(btnUnmark);

 Content = new ScrollView { Content = stack };
 }
 }
}
