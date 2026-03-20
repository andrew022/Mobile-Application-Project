using AppProject.DTOs;
using AppProject.Services;
using CommunityToolkit.Maui.Views;
using GroupHub.DTOs;
using GroupHub.Services;

namespace GroupHub.Popups;

public partial class GroupCreate : Popup
{
    private readonly AuthService _auth = new AuthService();
    private readonly GroupService _group = new GroupService();
    public GroupCreate()
	{
		InitializeComponent();
		
	}
	private async void OnCancelBtnClicked(object sender, EventArgs e)
	{
		await this.CloseAsync();
	}

	private async void OnCreateBtnClicked(object sender, EventArgs e)
	{
        if (String.IsNullOrWhiteSpace(TitleEntry.Text) || String.IsNullOrWhiteSpace(DescriptionEntry.Text) || String.IsNullOrWhiteSpace(MaxMembersEntry.Text) ||
            GamePicker.SelectedItem == null || RegionPicker.SelectedItem == null || PlatformPicker.SelectedItem == null)
        {
            FieldsErrorLabel.IsVisible = true;
            return;
        }
        bool convert = int.TryParse(MaxMembersEntry.Text, out _);
        if (!convert)
        {
            NumberErrorLabel.IsVisible = true;
            return;
        }
		try
		{
            var user = await _auth.GetSavedUserAsync();
            var dto = new GroupDto
            {
                createUserId = user.id,
                createdBy = user.userName,
                title = TitleEntry.Text,
                game = GamePicker.SelectedItem.ToString(),
                description = DescriptionEntry.Text,
                maxMembers = int.Parse(MaxMembersEntry.Text),
                region = RegionPicker.SelectedItem.ToString(),
                platform = PlatformPicker.SelectedItem.ToString()
            };

            var (group, error) = await _group.CreateGroupAsync(dto);

            if (error != null) return;
            await this.CloseAsync(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
	}
}