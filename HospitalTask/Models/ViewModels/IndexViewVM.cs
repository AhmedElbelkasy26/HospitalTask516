namespace HospitalTask.Models.ViewModels
{
    public class IndexViewVM
    {
        public List<Doctor> Doctors { get; set; }
        public List<Specialization> Specializations { get; set; }

        public int spcId { get; set; }  
        public string Name { get; set; }
        public int PageNumber{ get; set; }
        public int CurrentPage {  get; set; }
    }
}
