using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceLayer.DatabaseServices.Concrete
{
    public class BookInfoJson
    {
        public string title { get; set; } = null!;

        public List<string>? authors { get; set; }

        public string? publisher { get; set; }

        public string publishedDate { get; set; } = null!;

        public string description { get; set; } = null!;

        public int pageCount { get; set; }

        public List<string>? categories { get; set; }

        public double? averageRating { get; set; }

        public int? ratingsCount { get; set; }

        public string? imageLinksThumbnail { get; set; }

        public string? saleInfoCountry { get; set; }

        public bool? saleInfoForSale { get; set; }

        public string? saleInfoBuyLink { get; set; }

        public double? saleInfoListPriceAmount { get; set; }

        public string? saleInfoListPriceCurrencyCode { get; set; }
    }
}
