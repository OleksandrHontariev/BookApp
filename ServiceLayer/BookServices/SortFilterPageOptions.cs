using System;
using System.Collections.Generic;
using ServiceLayer.BookServices.QueryObjects;

namespace ServiceLayer.BookServices
{
    public class SortFilterPageOptions
    {
        public const int DefaultPageSize = 10;
        private int _pageNum = 1;

        private int _pageSize = DefaultPageSize;

        public int[] PageSizes = new[] { 5, DefaultPageSize, 20, 50, 100, 500, 1000 };
        public OrderByOptions OrderByOptions { get; set; }
        public BooksFilterBy FilterBy { get; set; }
        public string FilterValue { get; set; } = null!;

        public int PageNum
        {
            get { return _pageNum; }
            set { _pageNum = value; }
        }

        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = value; }
        }
        public int NumPages { get; private set; }
        public string PrevCheckState { get; set; } = null!;

        public void SetupRestOfDto<T> (IQueryable<T> query)
        {
            NumPages = (int)Math.Ceiling(
                (double)query.Count() / PageSize);
            PageNum = Math.Min(
                Math.Max(1, PageNum), NumPages);

            var newCheckStage = GenerageCheckState();
            if (PrevCheckState != newCheckStage)
                PageNum = 1;

            PrevCheckState = newCheckStage;
        }

        private string GenerageCheckState()
        {
            return $"{(int) FilterBy}, {FilterValue}, {PageSize}, {NumPages}";
        }
    }
}
