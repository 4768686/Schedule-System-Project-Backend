// IYearSemesterStartService.cs
using Model.Entitys;
using System;
using System.Threading.Tasks;

namespace Service
{
    public interface IYearSemesterStartService
    {
        Task<DateTime?> GetSemesterStartDate(string year, string semester);
        Task<YearSemesterStartTime> GetCurrentSemesterInfo(DateTime currentDate);
        Task<int> CalculateCurrentWeek(DateTime currentDate, string year, string semester);
    }
}