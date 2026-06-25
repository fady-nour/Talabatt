using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductParameters
    {
        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;
        public int? typeid { get; set; }
        public int? brandid { get; set; }
        public ProductSortingOptions sort { get; set; }
        public string? search {  get; set; }
        public int PageIndex { get; set; } = 1;
        private int _PageSize;

        public int PageSize
        {
            get { return _PageSize; }
            set { _PageSize = value >MaxPageSize?MaxPageSize:value; }
        }



    }
}
