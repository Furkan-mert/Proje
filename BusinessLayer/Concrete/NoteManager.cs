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
    public class NoteManager : INoteService
    {
        private readonly INoteDal _noteDal;
        public NoteManager(INoteDal noteDal)
        {
            _noteDal = noteDal;
        }

        public Note? GetByDate(int userId ,DateTime date)
        {
            return _noteDal.Get(d => d.UserId == userId && d.CreatedDate.Date == date.Date);
        }

        public void AddOrUpdate(Note log)
        {
            var existingLog = _noteDal.Get(d => d.UserId == log.UserId && d.CreatedDate.Date == log.CreatedDate.Date);

            if (existingLog != null)
            {
                existingLog.NoteText = log.NoteText;
                existingLog.ImagePath = log.ImagePath;
                _noteDal.Update(existingLog);
            }
            else
            {
                _noteDal.Add(log);
            }
            _noteDal.SaveChanges();
        }

        public List<Note> GetLast7Days(int userId)
        {
            var today = DateTime.Today;
            var sevenDaysAgo = today.AddDays(-6);
            return _noteDal.GetAll(d => d.UserId == userId && d.CreatedDate.Date >= sevenDaysAgo && d.CreatedDate.Date <= today);
        }

    }
}
