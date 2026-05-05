using System;
using System.Collections.Generic;

// ========== KELAS DASAR: Karyawan ==========
class Karyawan
{
    public string Nama { get; set; }
    public double Gaji { get; set; }

    public Karyawan(string nama, double gaji)
    {
        Nama = nama;
        Gaji = gaji;
    }

    public virtual void Kerja()
    {
        Console.WriteLine($"{Nama} sedang bekerja sebagai Karyawan.");
    }

    public virtual void InfoKaryawan()
    {
        Console.WriteLine($"Nama  : {Nama}");
        Console.WriteLine($"Gaji  : Rp {Gaji:N0}");
    }
}

// ========== KELAS Tetap (mewarisi Karyawan) ==========
class Tetap : Karyawan
{
    public double Tunjangan { get; set; }

    public Tetap(string nama, double gaji, double tunjangan)
        : base(nama, gaji)
    {
        Tunjangan = tunjangan;
    }

    public double HitungGajiTotal()
    {
        return Gaji + Tunjangan;
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Karyawan Tetap.");
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine($"Tunjangan : Rp {Tunjangan:N0}");
        Console.WriteLine($"Gaji Total: Rp {HitungGajiTotal():N0}");
    }
}

// ========== KELAS Kontrak (mewarisi Karyawan) ==========
class Kontrak : Karyawan
{
    public int Durasi { get; set; } // dalam bulan

    public Kontrak(string nama, double gaji, int durasi)
        : base(nama, gaji)
    {
        Durasi = durasi;
    }

    public void CekKontrak()
    {
        Console.WriteLine($"{Nama} memiliki kontrak selama {Durasi} bulan.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Karyawan Kontrak (Durasi: {Durasi} bulan).");
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine($"Durasi Kontrak: {Durasi} bulan");
    }
}

// ========== KELAS Manager (mewarisi Tetap) ==========
class Manager : Tetap
{
    public Manager(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan)
    {
    }

    public void Memimpin()
    {
        Console.WriteLine($"{Nama} sedang memimpin rapat dan mengarahkan tim.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Manager: merencanakan strategi dan mengawasi tim.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("=== INFO MANAGER ===");
        base.InfoKaryawan();
        Console.WriteLine("Jabatan   : Manager");
    }
}

// ========== KELAS Staff (mewarisi Tetap) ==========
class Staff : Tetap
{
    public Staff(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan)
    {
    }

    public void KerjakanTugas()
    {
        Console.WriteLine($"{Nama} sedang mengerjakan tugas harian yang diberikan oleh atasan.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Staff: menyelesaikan pekerjaan operasional.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("=== INFO STAFF ===");
        base.InfoKaryawan();
        Console.WriteLine("Jabatan   : Staff");
    }
}

// ========== KELAS Magang (mewarisi Kontrak) ==========
class Magang : Kontrak
{
    public Magang(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi)
    {
    }

    public void Belajar()
    {
        Console.WriteLine($"{Nama} sedang belajar dan mengembangkan skill selama masa magang.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Magang: membantu tim sambil belajar.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("=== INFO MAGANG ===");
        base.InfoKaryawan();
        Console.WriteLine("Status    : Magang");
    }
}

// ========== KELAS Freelancer (mewarisi Kontrak) ==========
class Freelancer : Kontrak
{
    public Freelancer(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi)
    {
    }

    public void AmbilProyek()
    {
        Console.WriteLine($"{Nama} sedang mengambil proyek baru sesuai keahliannya.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Freelancer: mengerjakan proyek secara mandiri.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("=== INFO FREELANCER ===");
        base.InfoKaryawan();
        Console.WriteLine("Status    : Freelancer");
    }
}

// ========== KELAS Perusahaan ==========
class Perusahaan
{
    private List<Karyawan> daftarKaryawan = new List<Karyawan>();

    public void TambahKaryawan(Karyawan karyawan)
    {
        daftarKaryawan.Add(karyawan);
        Console.WriteLine($"Karyawan '{karyawan.Nama}' berhasil ditambahkan.");
    }

    public void DaftarKaryawan()
    {
        Console.WriteLine("\n========== DAFTAR SELURUH KARYAWAN ==========");
        if (daftarKaryawan.Count == 0)
        {
            Console.WriteLine("Belum ada karyawan terdaftar.");
            return;
        }
        foreach (var k in daftarKaryawan)
        {
            k.InfoKaryawan();
            Console.WriteLine("---------------------------------------------");
        }
    }
}

// ========== MAIN ==========
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("============================================================");
        Console.WriteLine("         SISTEM MANAJEMEN KARYAWAN - PBO C#");
        Console.WriteLine("============================================================\n");

        // ---- Buat objek perusahaan ----
        Perusahaan perusahaan = new Perusahaan();

        // ---- Buat objek karyawan ----
        Manager manager = new Manager("Budi Santoso", 10_000_000, 3_000_000);
        Staff staff = new Staff("Ani Rahayu", 5_000_000, 1_000_000);
        Magang magang = new Magang("Citra Dewi", 1_500_000, 6);
        Freelancer freelancer = new Freelancer("Deni Kurnia", 3_000_000, 3);

        // ---- Tambahkan ke perusahaan ----
        Console.WriteLine("--- Menambahkan Karyawan ---");
        perusahaan.TambahKaryawan(manager);
        perusahaan.TambahKaryawan(staff);
        perusahaan.TambahKaryawan(magang);
        perusahaan.TambahKaryawan(freelancer);

        // ---- Tampilkan semua data ----
        perusahaan.DaftarKaryawan();

    }
}
