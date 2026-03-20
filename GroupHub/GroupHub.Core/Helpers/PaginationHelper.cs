using GroupHub.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroupHub.Core.Helpers
{
    public class PaginationHelper
    {
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }

        private List<GroupDto> _list = new List<GroupDto>();

        public PaginationHelper(int pageSize)
        {
            PageSize = pageSize;
        }

        public int GetTotalPages()
        {
            if (_list.Count == 0) return 0;
            return (int)Math.Ceiling(_list.Count / (double)PageSize);
        }

        public bool CanGoPrev()
        {
            return CurrentPage > 0;
        }

        public bool CanGoNext()
        {
            return (CurrentPage + 1) < GetTotalPages();
        }
        public void SetList(List<GroupDto> list)
        {
            if (list == null)
            {
                _list = new List<GroupDto>();
            }
            else
            {
                _list = list;
            }
            CurrentPage = 0;
        }

        public void Next()
        {
            if (CanGoNext()) CurrentPage++;
        }
        public void Prev()
        {
            if (CanGoPrev()) CurrentPage--;
        }

        public List<GroupDto> GetPage()
        {
            var page = new List<GroupDto>();
            if (_list.Count == 0) return page;
            int start = CurrentPage * PageSize;
            int end = Math.Min(start + PageSize, _list.Count);

            for (int i = start; i < end; i++)
            {
                page.Add(_list[i]);
            }
            return page;
        }
    }
}
