using BusinessLayer.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityLayer.Concrete;
using DataAccessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Concrete
{
    public class DailyLogManager : IDailyLogService
    {
        private readonly IDailyLogDal _dailyLogDal;
        public DailyLogManager(IDailyLogDal dailyLogDal)
        {
            _dailyLogDal = dailyLogDal;
        }
        public DailyLog? GetByDate(int userId, DateTime date)
        {
            return _dailyLogDal.Get(d => d.UserId == userId && d.LogDate.Date == date.Date);
        }

        public void AddOrUpdate(DailyLog log)
        {
            // O güne ait bir kayıt var mı diye kontrol et
            var existingLog = _dailyLogDal.Get(d => d.UserId == log.UserId && d.LogDate.Date == log.LogDate.Date);
            if (existingLog != null)
            {
                // Varsa, güncelle
                existingLog.Brushed = log.Brushed;
                existingLog.Flossed = log.Flossed;
                existingLog.Rinsed = log.Rinsed;
                _dailyLogDal.Update(existingLog);
            }
            else
            {
                // Yoksa, yeni kayıt olarak ekle
                _dailyLogDal.Add(log);
            }
            _dailyLogDal.SaveChanges();
        }

        public List<DailyLog> GetLast7Days(int userId)
        {
            var today = DateTime.Today;
            var sevenDaysAgo = today.AddDays(-6);
            return _dailyLogDal.GetAll(d => d.UserId == userId && d.LogDate.Date >= sevenDaysAgo && d.LogDate.Date <= today);
        }
    }
}
