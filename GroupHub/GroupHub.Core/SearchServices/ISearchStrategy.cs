using GroupHub.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.Core.SearchServices
{
    public interface ISearchStrategy
    {
        List<GroupDto> Search(List<GroupDto> groups, string query);
    }
}
