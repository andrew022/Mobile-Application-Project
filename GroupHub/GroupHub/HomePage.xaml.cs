using GroupHub.Services;
using GroupHub.Popups;
using CommunityToolkit.Maui.Views;
using GroupHub.DTOs;
using System.Collections.ObjectModel;
using GroupHub.Core.SearchServices;
using GroupHub.Core.Searchservices;
using GroupHub.Core.Helpers;

namespace GroupHub;

public partial class HomePage : ContentPage
{
    private async Task DisplayGroupCreatePopup()
    {
        var popup = new GroupCreate(); // create popup instance of GroupCreate page
        var result = await this.ShowPopupAsync(popup);
        
        if (result is true) await LoadGroupsAsync();
    }

    private ISearchStrategy _searchStrategy = new LinearSearchStrategy();
    private readonly PaginationHelper _paginationHelper = new PaginationHelper(5);
    private readonly ISearchStrategy _linearStrategy = new LinearSearchStrategy();
    private readonly ISearchStrategy _titleExactStrategy = new TitleExactSearchStrategy();
    private readonly GroupService _groupService = new GroupService();
    private List<GroupDto> _allGroups = new List<GroupDto>();
    private List<GroupDto> _searchList = new();
    private ObservableCollection<GroupDto> _shownGroups = new ObservableCollection<GroupDto>();
    private Dictionary <int, GroupDto> _groupDictionary = new Dictionary<int, GroupDto>();

    public HomePage()
	{
		InitializeComponent();
	}
	protected override async void OnAppearing()
	{
		base.OnAppearing();
        await LoadGroupsAsync();

    }
    private async Task LoadGroupsAsync()
    {
        try
        {
            var groups = await _groupService.GetGroupsAsync();
            if (groups == null) return;
            _allGroups = groups ?? new List<GroupDto>();
            _searchList = new List<GroupDto>(_allGroups);
            BuildGroupIndexes(_allGroups);

            _paginationHelper.SetList(_searchList);

            if (GroupsView.ItemsSource == null) GroupsView.ItemsSource = _shownGroups;

            RenderPage();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error loading groups", ex.Message, "OK");
        }
    }
    private void RenderPage()
    {
        _shownGroups.Clear();
        var page = _paginationHelper.GetPage();
        for (int i = 0; i < page.Count; i++)
        {
            _shownGroups.Add(page[i]);
        }

        UpdatePagesBtns();
    }

    private void UpdatePagesBtns()
    {
        PrevBtn.IsEnabled = _paginationHelper.CanGoPrev();
        NextBtn.IsEnabled = _paginationHelper.CanGoNext();
    }
    private void BuildGroupIndexes(List<GroupDto> groups)
    {
        _groupDictionary.Clear();
        if (groups == null) return;

        for (int i = 0; i < groups.Count; i++)
        {
            var group = groups[i];
            if (group == null) continue;

            if (!_groupDictionary.ContainsKey(group.groupId)) _groupDictionary.Add(group.groupId, group);
        }
    }
    private async void OnGroupRefreshTapped(object sender, EventArgs e)
    {
		await LoadGroupsAsync();
    }
    private async void OnGroupPostTapped(object sender, EventArgs e)
    {
        await DisplayGroupCreatePopup(); // disaply popup for creating a groupS
    }
    private async void OnGroupTapped(object sender, TappedEventArgs e)
    {
        var selectedGroup = e.Parameter as GroupDto;
        if (selectedGroup == null) return;

        var popup = new ViewGroup(selectedGroup);
        var result = await this.ShowPopupAsync(popup);

        if (result is true) await LoadGroupsAsync();
    }
    private void OnPrevBtnClicked(object sender, EventArgs e)
    {
        _paginationHelper.Prev();
        RenderPage();
    }
    private void OnNextBtnClicked(object sender, EventArgs e)
    {
        _paginationHelper.Next();
        RenderPage();
    }
    private async void OnSearchBtnClicked (object sender, EventArgs e)
    {
        var query = GroupSearchEntry.Text;

        if (string.IsNullOrWhiteSpace(query))
        {
            _searchList = new List<GroupDto>(_allGroups);
        }
        else
        {
            if (SearchModePicker.SelectedIndex == 0)
            {
                _searchStrategy = _titleExactStrategy;
            }
            else
            {
                _searchStrategy = _linearStrategy;
            }
            _searchList = _searchStrategy.Search(_allGroups, query);
        }
        _paginationHelper.SetList(_searchList);
        RenderPage();
    }

    private async void OnReportBtnClicked(object sender, EventArgs e)
    {
        var stats = ReportsCalculator.Calculate(_allGroups);
        var popup = new Report(stats.TotalGroups, stats.PC, stats.Xbox, stats.PlayStation);
        var result = await this.ShowPopupAsync(popup);
        if (result is true) await LoadGroupsAsync();
    }
}