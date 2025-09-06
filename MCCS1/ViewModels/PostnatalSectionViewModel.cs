using System;
using System.Collections.Generic;

namespace MCCS1.ViewModels
{
    public class PostnatalSectionViewModel
    {
        public int? MotherId { get; set; }

        public int HealthProfileId { get; set; }

        // Birth and Newborns (written once)
        public BirthInfo Birth { get; set; }
        public List<NewbornInfo> Newborns { get; set; }

        // List of all visits and one selected visit
        public List<PostnatalVisitListItem> VisitList { get; set; }
        public PostnatalVisitDetail? SelectedVisit { get; set; }
    }

    public class BirthInfo
    {
        public string TypeOfBirth { get; set; }
        public bool FolicAcid { get; set; }
        public string? Result { get; set; }
        public string PlaceOfBirth { get; set; }
        public DateTime DateOfBirth { get; set; }
    }

    public class NewbornInfo
    {
        public int NumberOfBirths { get; set; }
        public int AgeAtBirth { get; set; }
        public double Weights { get; set; }
        public double Height { get; set; }
        public string BirthResult { get; set; }
        public string? Nutrition { get; set; }
    }

    public class PostnatalVisitListItem
    {
        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
    }

    public class PostnatalVisitDetail
    {
        public DateTime VisitDate { get; set; }
        public int PreviousVisits { get; set; }
        public double? MUAC { get; set; }
        public double? Hemoglobin { get; set; }
        public List<string> Interventions { get; set; }
        public List<string> Complications { get; set; }

        
    }
}
