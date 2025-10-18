using System.Linq;
using Lab05.DAL.Entities;
using System.Collections.Generic;

namespace Lab05.BUS
{
    public class MajorService
    {
        public List<Major> GetAllByFaculty(int facultyID)
        {
            StudentModel context = new StudentModel();
            return context.Majors.Where(p => p.FacultyID == facultyID).ToList();
        }
    }
}
