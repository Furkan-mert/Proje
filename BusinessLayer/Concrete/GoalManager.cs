using BusinessLayer.Abstract;   
using DataAccessLayer.Abstract; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityLayer.Concrete;



namespace BusinessLayer.Concrete    
{
    public class GoalManager : IGoalService
    {
        private readonly IGoalDal _goalDal;

        public GoalManager(IGoalDal goalDal)
        {
            _goalDal = goalDal;
        }

        public void Delete(int goalId, int userId)
        {
            var goalToDelete = _goalDal.Get(g => g.Id == goalId && g.UserId == userId);
            if (goalToDelete != null)
            {
                _goalDal.Delete(goalToDelete);
                _goalDal.SaveChanges(); 
            }
        }

        public void Add(Goal goal)
        {
            _goalDal.Add(goal);
            _goalDal.SaveChanges();
        }

        
        public List<Goal> GetGoalsByUserId(int userId)
        {
            
            return _goalDal.GetAll(g => g.UserId == userId);
        }
    }
}
