using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Models;

public class StockReportFilterVm
{
        public Guid? SelectedProductId { get; set; }
        public Guid? SelectedCategoryId { get; set; }

        public SelectList ProductList { get; set; }
        public SelectList CategoryList { get; set; }

        public List<StockReportVm> ReportItems { get; set; }
    
}