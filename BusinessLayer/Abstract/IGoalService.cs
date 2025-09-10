using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BusinessLayer.Abstract
{

    public interface IGoalService
    {
        //void Goal(int id);

        void Add(Goal goal);

        void Delete(int goalId, int userId);

        List<Goal> GetGoalsByUserId(int userId);

        




    }

}
