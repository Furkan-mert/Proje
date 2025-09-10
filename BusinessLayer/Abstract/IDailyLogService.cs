using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityLayer.Concrete;
using BusinessLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface IDailyLogService
    {
        void AddOrUpdate(DailyLog log);
        List<DailyLog> GetLast7Days(int userId);
        DailyLog? GetByDate(int userId, DateTime date);
    }
}
