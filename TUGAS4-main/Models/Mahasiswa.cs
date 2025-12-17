namespace tugas4pvl.Models;

public class Mahasiswa
{
    public int Id { get; set; }
    public string NIM { get; set; } = string.Empty;
    public string NamaDepan { get; set; } = string.Empty;
    public string NamaBelakang { get; set; } = string.Empty;
    public int Angkatan { get; set; } = DateTime.Now.Year;
    public int Semester { get; set; } = 1;
    
    // Property computed untuk display
    public string NamaLengkap => $"{NamaDepan} {NamaBelakang}";
}
