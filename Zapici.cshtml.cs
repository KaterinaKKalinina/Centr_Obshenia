using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SeniorCenterWebApp.Data;
using SeniorCenterWebApp.Models; // Ваши модели
using System.Collections.Generic;
using System.Linq;

namespace SeniorCenterWebApp.Pages.Account
{
    public class ZapiciModel : PageModel
    {
        private readonly DataContext _context;

        public ZapiciModel(DataContext context)
        {
            _context = context;
        }

        // Для фильтрации
        [BindProperty(SupportsGet = true)]
        public string SelectedVenue { get; set; }

        public List<SelectListItem> VenueOptions { get; set; }

        public List<Activity> Activities { get; set; }

        public void OnGet()
        {
            // Получение всех уникальных мест
            var venuesQuery = _context.Activities
                .Select(a => a.Venue)
                .Distinct()
                .OrderBy(v => v)
                .ToList();

            VenueOptions = venuesQuery
                .Select(v => new SelectListItem { Value = v, Text = v })
                .ToList();

            // Фильтрация по выбранному месту
            var query = _context.Activities.AsQueryable();

            if (!string.IsNullOrEmpty(SelectedVenue))
            {
                query = query.Where(a => a.Venue == SelectedVenue);
            }

            Activities = query.ToList();
        }
    }
}



//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using SeniorCenterWebApp.Data;
//using SeniorCenterWebApp.Models;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace SeniorCenterWebApp.Pages.Account
//{
//    //[Authorize]
//    public class ZapiciModel : PageModel
//    {
//        //public void OnGet()
//        //{
//        //}

//        //private readonly SeniorCenterDbContext _context;

//        //public ZapiciModel(SeniorCenterDbContext context)
//        //{
//        //    _context = context;
//        //}

//        public List<Activity> Activities { get; set; }

//        public List<SelectListItem> VenueOptions { get; set; }

//        [BindProperty(SupportsGet = true)]
//        public string SelectedVenue { get; set; }

//        //public async Task OnGetAsync()
//        //{
//        //    // Получить уникальные места проведения
//        //    var venues = await _context.Activities
//        //        .Select(a => a.Venue)
//        //        .Distinct()
//        //        .ToListAsync();

//        //    VenueOptions = venues
//        //        .Select(v => new SelectListItem
//        //        {
//        //            Value = v,
//        //            Text = v,
//        //            Selected = v == SelectedVenue
//        //        })
//        //        .ToList();

//        //    // Получить список занятий, фильтр по месту
//        //    if (string.IsNullOrEmpty(SelectedVenue))
//        //    {
//        //        Activities = await _context.Activities.ToListAsync();
//        //    }
//        //    else
//        //    {
//        //        Activities = await _context.Activities
//        //            .Where(a => a.Venue == SelectedVenue)
//        //            .ToListAsync();
//        //    }
//        //}
//    }
//}
