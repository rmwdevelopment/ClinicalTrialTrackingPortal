namespace ClinicalTrialTrackingPortal.Data
{
    // Dropdown options for trials and statuses
    public static class PatientStore
    {
        public static readonly string[] Trials = { "Diabetes Study", "Asthma Study", "Migraine Study" };
        public static readonly string[] Statuses = { "Screening", "Eligible", "Enrolled", "Withdrawn" };
    }
}