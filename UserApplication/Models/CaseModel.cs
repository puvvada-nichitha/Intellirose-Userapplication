using System.Numerics;

namespace UserApplication.Models
{
    public class CaseModel
    {
        public int Caseid { get; set; }

        public string Firstname { get; set; }
        public string Middlename { get; set; }
        public string Lastname { get; set; }
        public DateTime? Dob { get; set; }
        public long Phoneno { get; set; }
        public string Email { get; set; }
        public string Street1 { get; set; }
        public string Street2 { get; set; }
        public string City { get; set; }
        public int Stateid { get; set; }
        public int Zipcode { get; set; }
        public int Sourceid { get; set; }
        public int Serviceid { get; set; }
        public  DateTime Recordcreationdate { get; set; }
    }
}
