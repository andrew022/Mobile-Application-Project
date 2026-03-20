using GroupHub.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.Core.Helpers
{
    public class ReportsCalculator
    {
        public record Result(int TotalGroups, int PC, int Xbox, int PlayStation);
        public static Result Calculate(List<GroupDto> groups)
        {
            if (groups == null) return new Result(0, 0, 0, 0);
            int pc = 0;
            int xbox = 0;
            int playStation = 0;

            for (int i=0; i < groups.Count; i++)
            {
                var group = groups[i];
                if (group == null) continue;
                if (group.platform.Equals("PC", StringComparison.OrdinalIgnoreCase)) pc++;
                else if (group.platform.Equals("Xbox", StringComparison.OrdinalIgnoreCase)) xbox++;
                else if (group.platform.Equals("PlayStation", StringComparison.OrdinalIgnoreCase)) playStation++;
            }
            return new Result(groups.Count, pc, xbox, playStation);
        }
    }
}
