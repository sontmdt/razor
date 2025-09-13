using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Razor9.Models;

namespace Razor9.Sercurity.Requirements
{
    public class ArticleUpdateRequirement : IAuthorizationRequirement
    {
        public ArticleUpdateRequirement(int year = 2021, int month = 6, int date = 30)
        {
            Year = year;
            Month = month;
            Date = date;
        }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Date { get; set; }
    }
}
