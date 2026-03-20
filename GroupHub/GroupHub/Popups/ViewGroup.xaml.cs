using AppProject.Services;
using CommunityToolkit.Maui.Views;
using GroupHub.DTOs;
using GroupHub.Services;
using System.Collections.ObjectModel;

namespace GroupHub.Popups;

public partial class ViewGroup : Popup
{
    private readonly AuthService _auth = new AuthService();
    private readonly GroupService _group = new GroupService();
	private readonly ObservableCollection<GroupMembersDto> _members = new();

	private int _groupId;
    public ViewGroup(GroupDto selectedGroup)
	{
		InitializeComponent();
        _groupId = selectedGroup.groupId;

		MembersView.ItemsSource = _members;

        GroupGameLabel.Text = selectedGroup.game;
		GroupTitleLabel.Text = selectedGroup.title;
		GroupDescriptionLabel.Text = selectedGroup.description;
		GroupRegionLabel.Text = selectedGroup.region;
		GroupPlatformLabel.Text = selectedGroup.platform;
		GroupMaxMembersLabel.Text = selectedGroup.maxMembers.ToString();
		GroupCurrentMembersLabel.Text = selectedGroup.currentMembers.ToString();
		LoadMembers();
		ButtonCheck(selectedGroup);
    }

	private async Task ButtonCheck(GroupDto selectedGroup)
	{
		var user = await _auth.GetSavedUserAsync();
		if (user.id != selectedGroup.createUserId)
		{
			EditBtn.IsVisible = false;
			JoinBtn.IsVisible = true;
		}
	}
	private async Task LoadMembers()
	{
		try
		{
			var members = await _group.GetGroupMembersAsync(_groupId);
			_members.Clear();
			foreach (var m in members) _members.Add(m);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

	private async void OnSaveBtnClicked(object sender, EventArgs e)
	{
		if (String.IsNullOrWhiteSpace(TitleEntry.Text) || String.IsNullOrWhiteSpace(DescriptionEntry.Text)) return;
		try
		{
			var dto = new UpdateGroupDto
			{
				title = TitleEntry.Text,
				description = DescriptionEntry.Text,
				game = GroupGameLabel.Text,
				region = GroupRegionLabel.Text,
				platform = GroupPlatformLabel.Text,
				maxMembers = int.Parse(GroupMaxMembersLabel.Text),
				active = true,
				updateDate = DateTime.UtcNow
			};
			var (group, error) = await _group.UpdateGroupAsync(_groupId, dto);

			if (error != null) return;
			await this.CloseAsync(true);
		}
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

	private async void OnJoinBtnClicked(object sender, EventArgs e)
	{
        var user = await _auth.GetSavedUserAsync();
        try
		{
			var (updatedGroup, error) = await _group.JoinGroupAsync(_groupId);
            if (error != null) return;
			await LoadMembers();
			if (updatedGroup != null) GroupCurrentMembersLabel.Text = updatedGroup.currentMembers.ToString();
			await this.CloseAsync(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
	private async void OnEditBtnClicked(object sender, EventArgs e)
	{
		SaveBtn.IsVisible = true;
		CloseBtn.Text = "Cancel";
		DescriptionEntry.IsVisible = true;
		TitleEntry.IsVisible = true;
	}
	private async void OnCloseBtnClicked(object sender, EventArgs e)
	{
		if (SaveBtn.IsVisible == true)
		{
			SaveBtn.IsVisible = false;
			DescriptionEntry.IsVisible = false;
			TitleEntry.IsVisible = false;
			CloseBtn.Text = "Close";
		}
		else
		{
			await this.CloseAsync(true);
		}
	}
}