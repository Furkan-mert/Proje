using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EntityLayer.Concrete;

namespace Proje.Models
{
    public class AgizVeDisSagligiViewModel
    {

        public DailyLogViewModel LogEntry { get; set; } = new DailyLogViewModel();

        public GoalViewModel NewGoal { get; set; } = new GoalViewModel();

        public List<Goal> ExistingGoals { get; set; } = new List<Goal>();
        public List<Note> Last7DaysNotes { get; internal set; } = new List<Note>();
        public NoteViewModel NoteEntry { get; set; } = new NoteViewModel();
    }
}
