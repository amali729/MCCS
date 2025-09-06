using System;
using System.Collections.Generic;

namespace MCCS1.ViewModels
{
    // Existing class - still used for vaccination record rows
    public class ChildVaccinationDetail
    {
        public string VaccineName { get; set; }
        public string AgeCategory { get; set; }
        public DateTime DoseDate { get; set; }
        public DateTime DateOfBack { get; set; }
        public string NameOfFacility { get; set; }
        public string DoctorName { get; set; }
    }

    // New class to hold child info for the left menu
    public class ChildInfoViewModel
    {
        public int ChildId { get; set; }
        public string FullName { get; set; }
    }

    // New class to hold selected child’s profile info
    public class SelectedChildDetailViewModel
    {
        public int ChildId { get; set; }
        public string FullName { get; set; }
        public string Sex { get; set; }
        public int? Age { get; set; }
        public DateTime DateOfBirth { get; set; }
    }

    public class ChildVaccinationViewModel
    {
        public int? MotherId { get; set; }

        public int HealthProfileId { get; set; }

        // List of all children under the mother
        public List<ChildInfoViewModel> Children { get; set; }

        // Selected child's info (right panel)
        public SelectedChildDetailViewModel SelectedChild { get; set; }

        // Vaccination records for the selected child
        public List<ChildVaccinationDetail> VaccinationRecords { get; set; }

        // Optional: to help highlight in the left menu
        public int? SelectedChildId => SelectedChild?.ChildId;
    }


}
