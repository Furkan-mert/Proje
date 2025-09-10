using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Abstract;
using DataAccessLayer.Repositories;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace DataAccessLayer.Concrete.EntityFramework
{
    public class EfGoalDal : GenericRepository<Goal>, IGoalDal
    {
        public EfGoalDal(ApplicationDbContext context) : base(context) { }

    }
}
