namespace UserApplication.Models
{
    public class ReportModel
    {
       
            public int Caseid { get; set; }
            public string Fullname { get; set; }   // 👈 we will map this in SQL
            public string Phoneno { get; set; }    // keep as string to avoid BigInteger weirdness
            public string Email { get; set; }
            public string Address { get; set; }    // 👈 mapped from SQL concatenation
        

    }
}
