// YearSemesterStartService.cs
using Model.Entitys;
using SqlSugar;
using System;
using System.Threading.Tasks;

namespace Service
{
    public class YearSemesterStartService : IYearSemesterStartService
    {
        private readonly ISqlSugarClient _db;

        public YearSemesterStartService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<DateTime?> GetSemesterStartDate(string year, string semester)
        {
            var startDate = await _db.Queryable<YearSemesterStartTime>()
                .Where(ys => ys.Year == year && ys.Semester == semester)
                .Select(ys => ys.StartTime)
                .FirstAsync();
            return startDate == default ? null : (DateTime?)startDate;
        }

        public async Task<YearSemesterStartTime> GetCurrentSemesterInfo(DateTime currentDate)
        {
            return await _db.Queryable<YearSemesterStartTime>()
                .Where(ys => ys.StartTime <= currentDate)
                .OrderBy(ys => ys.Year, OrderByType.Desc)
                .OrderBy(ys => ys.Semester, OrderByType.Desc)
                .FirstAsync();
        }

        public async Task<int> CalculateCurrentWeek(DateTime currentDate, string year, string semester)
        {
            var startDate = await GetSemesterStartDate(year, semester);
            if (!startDate.HasValue) return 0;

            var daysDiff = (currentDate - startDate.Value).TotalDays;
            return (int)Math.Floor(daysDiff / 7) + 1;
        }
    }
}