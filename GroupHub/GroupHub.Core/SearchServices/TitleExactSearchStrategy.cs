using GroupHub.Core.SearchServices;
using GroupHub.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.Core.Searchservices
{
    public class TitleExactSearchStrategy : ISearchStrategy
    {
        public List<GroupDto> Search(List<GroupDto> groups, string query)
        {
            groups ??= new List<GroupDto>();
            query = (query ?? "").Trim();

            if (string.IsNullOrWhiteSpace(query)) return groups;

            return groups
                .Where(g => g != null && string.Equals(g.title?.Trim(), query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
