using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface INoteService
    {
        void AddOrUpdate(Note log);

        List<Note> GetLast7Days(int userId);
        Note? GetByDate(int userId, DateTime date);
    }
}
