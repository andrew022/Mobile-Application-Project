

using GroupHub.Core.Helpers;
using GroupHub.Core.Searchservices;
using GroupHub.Core.SearchServices;
using GroupHub.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace GroupHub.Tests
{
    public class LinearSearchTests
    {
        private readonly ISearchStrategy _searchStrategy = new LinearSearchStrategy();
        private List<GroupDto> SampleGroups() => new()
        {
            new GroupDto { groupId = 1, game = "ARC Raiders", title = "ARC Group max 3", region = "NA", platform = "PC" },
            new GroupDto { groupId = 2, game = "ARC Raiders", title = "ARC Group max 5", region = "NA", platform = "PC" },
            new GroupDto { groupId = 3, game = "Minecraft", title = "bedwars need 4", region = "NA", platform = "PC" },
            new GroupDto { groupId = 4, game = "Minecraft", title = "survival need 2", region = "NA", platform = "PC" },
            new GroupDto { groupId = 5, game = "Other", title = "looking to play minecraft", region = "NA", platform = "PC"}
        };


        [Fact]
        public void Search_ReturnRelevantGroups_Arc()
        {
            var results = _searchStrategy.Search(SampleGroups(), "arc");
            Assert.Equal(2, results.Count);
        }
        [Fact]
        public void Search_ReturnRelevantGroups_MC()
        {
            var results = _searchStrategy.Search(SampleGroups(), "minecraft");
            Assert.Equal(3, results.Count);
        }
        [Fact]
        public void Search_ReturnEmptyList()
        {
            var results = _searchStrategy.Search(SampleGroups(), "fortnite");
            Assert.Empty(results);
        }
        [Fact]
        public void Search_IsNotCaseSensitive()
        {
            var results = _searchStrategy.Search(SampleGroups(), "MINECRAFT");
            Assert.Equal(3, results.Count);
        }
    }

    public class TitleExactSearchTests
    {
        private readonly ISearchStrategy _searchStrategy = new TitleExactSearchStrategy();
        private List<GroupDto> SampleGroups() => new()
        {
            new GroupDto { groupId = 1, game = "ARC Raiders", title = "ARC Group max 3", region = "NA", platform = "PC" },
            new GroupDto { groupId = 2, game = "Halo Infinite", title = "Halo fun time", region = "NA", platform = "PC" }
        };

        [Fact]
        public void Search_ExactTitle_ReturnMatch()
        {
            var result = _searchStrategy.Search(SampleGroups(), "Halo fun time");
            Assert.Single(result);
            Assert.Equal(2, result[0].groupId);
            Assert.Equal("Halo fun time", result[0].title);
        }
        [Fact]
        public void Search_PartialTitle_NoMatch()
        {
            var result = _searchStrategy.Search(SampleGroups(), "ARC");
            Assert.Empty(result);
        }
        [Fact]
        public void Search_NoMatch_ReturnEmpty()
        {
            var result = _searchStrategy.Search(SampleGroups(), "Fortnite");
            Assert.Empty(result);
        }
    }

    public class PaginationHelperTests
    {
        private List<GroupDto> SampleGroups(int count)
        {
            var groups = new List<GroupDto>();
            for (int i = 1; i <= count; i++)
            {
                groups.Add(new GroupDto { groupId = i, game = "Game " + i }); ;
            }
            return groups;
        }
        [Fact]
        public void Pagination_ResetCurrentPage()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(10));
            results.Next();
            Assert.Equal(1, results.CurrentPage);

            results.SetList(SampleGroups(10));
            Assert.Equal(0, results.CurrentPage);
        }
        [Fact]
        public void Pagination_GetTotalPages()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(12));
            Assert.Equal(3, results.GetTotalPages());
        }
        [Fact]
        public void Pagination_GetPageSize()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(12));
            Assert.Equal(5, results.PageSize);
        }
        [Fact]
        public void Pagination_CantGoPrev()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(12));
            Assert.False(results.CanGoPrev());
        }
        [Fact]
        public void Pagination_CantGoNext()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(4));
            Assert.False(results.CanGoNext());
        }
        [Fact]
        public void Pagination_CanGoPrev()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(12));
            results.Next();
            Assert.True(results.CanGoPrev());
        }
        [Fact]
        public void Pagination_CanGoNext()
        {
            var results = new PaginationHelper(5);
            results.SetList(SampleGroups(12));
            Assert.True(results.CanGoNext());
        }
    }
    public class ReportCalculatorTests
    {
        private List<GroupDto> MixedPlatformGroups()
        {
            return new List<GroupDto>
            {
                new GroupDto { groupId = 1, platform = "PC" },
                new GroupDto { groupId = 2, platform = "Xbox" },
                new GroupDto { groupId = 3, platform = "PlayStation" },
                new GroupDto { groupId = 4, platform = "PC" },
                new GroupDto { groupId = 5, platform = "Xbox" }
            };
        }
        [Fact]
        public void Reports_TotalCount()
        {
            var results = ReportsCalculator.Calculate(MixedPlatformGroups());
            Assert.Equal(5, results.TotalGroups);
        }
        [Fact]
        public void Reports_PCCount()
        {
            var results = ReportsCalculator.Calculate(MixedPlatformGroups());
            Assert.Equal(2, results.PC);
        }
        [Fact]
        public void Reports_XboxCount()
        {
            var results = ReportsCalculator.Calculate(MixedPlatformGroups());
            Assert.Equal(2, results.Xbox);
        }
        [Fact]
        public void Reports_PlayStationCount()
        {
            var results = ReportsCalculator.Calculate(MixedPlatformGroups());
            Assert.Equal(1, results.PlayStation);
        }
        [Fact]
        public void Reports_EmptyList()
        {
            var results = ReportsCalculator.Calculate(new List<GroupDto>());
            Assert.Equal(0, results.TotalGroups);
            Assert.Equal(0, results.PC);
            Assert.Equal(0, results.Xbox);
            Assert.Equal(0, results.PlayStation);
        }
    }
}
