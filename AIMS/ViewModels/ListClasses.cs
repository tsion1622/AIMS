using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AIMS.Models
{
    public class TreeViewNode
    {
        public string id { get; set; }
        public string parent { get; set; }
        public string text { get; set; }
    }

    public class AssignedBatches
    {
        public int Id { get; set; }
        //public string Name { get; set; }
        //public string other { get; set; }
        //public string BatchType { get; set; }
        //public string Year { get; set; }
        public int DepartmentId { get; set; }
        //public int CampusId { get; set; }
        //public int NoOfStudents { get; set; }
        //public string AdmissionTypeProgram { get; set; }

    }   
}