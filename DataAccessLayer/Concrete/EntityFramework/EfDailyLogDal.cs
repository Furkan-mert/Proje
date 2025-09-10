using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Repositories;


namespace DataAccessLayer.Concrete.EntityFramework
{
    public class EfDailyLogDal : GenericRepository<DailyLog>, IDailyLogDal
    {
        public EfDailyLogDal(ApplicationDbContext context) : base(context) { }
    }
}
