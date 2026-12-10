using Mp4ToHls.ViewModels;

namespace Mp4ToHls.Views;

public partial class ConverterPage : ContentPage
{
	public ConverterPage(ConverterViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
