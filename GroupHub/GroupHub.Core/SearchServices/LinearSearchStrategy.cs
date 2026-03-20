using GroupHub.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.Core.SearchServices
{
    public class LinearSearchStrategy : ISearchStrategy
    {
        public List<GroupDto> Search(List<GroupDto> groups, string query)
        {
            groups ??= new List<GroupDto>();
            query = (query ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(query)) return groups;

            var results = new List<GroupDto>();

            for (int i=0; i<groups.Count; i++)
            {
                var g = groups[i];
                if (g == null) continue;
                string combined = $"{g.game} {g.title} {g.description} {g.region} {g.platform}".ToLowerInvariant();
                if (combined.Contains(query)) results.Add(g);
            }
            return results;
        }
    }
}
