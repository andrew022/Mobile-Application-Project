using CommunityToolkit.Maui.Views;

namespace GroupHub.Popups;

public partial class Report : Popup
{
    public Report(int totalGroups, int pcGroups, int xboxGroups, int playstationGroups)
	{
		InitializeComponent();

		TotalGroups.Text = totalGroups.ToString();
		PCGroups.Text = pcGroups.ToString();
		XBoxGroups.Text = xboxGroups.ToString();
		PlayStationGroups.Text = playstationGroups.ToString();
    }

	private async void OnCloseBtnClicked(object sender, EventArgs e)
	{
		this.Close(true);
	}
}