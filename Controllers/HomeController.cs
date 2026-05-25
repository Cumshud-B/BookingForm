using Microsoft.AspNetCore.Mvc;
using BookingForm.Data;
using BookingForm.ViewModels;
using Microsoft.EntityFrameworkCore;


namespace BookingForm.Controllers;

public class HomeController : Controller
{

    private readonly AppDbContext _context;
    

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var homeVM = new HomeVM()
        {
            Cities = _context.Cities.ToList()
        };


        return View(homeVM);
    }



}
