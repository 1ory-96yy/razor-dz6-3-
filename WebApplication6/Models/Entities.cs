using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{
    public class LibBook
    {   
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string Title { get; set; }
        [Required, StringLength(13), RegularExpression(@"^\d{13}$")]
        public string ISBN { get; set; }
        [Range(1500, 2100)] 
        public int PublishYear { get; set; }
        public int LibAuthorId { get; set; }
        public LibAuthor Author { get; set; }
        public ICollection<LibBookGenre> LibBookGenres { get; set; }
    }

    public class LibAuthor
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public ICollection<LibBook> Books { get; set; }
    }

    public class LibGenre
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public ICollection<LibBookGenre> LibBookGenres { get; set; }
    }

    public class LibBookGenre
    {
        public int LibBookId { get; set; }
        public LibBook LibBook { get; set; }
        public int LibGenreId { get; set; }
        public LibGenre LibGenre { get; set; }
    }

    public class ShopCustomer
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, StringLength(15, MinimumLength = 10)]
        public string Phone { get; set; }
        public ICollection<ShopOrder> Orders { get; set; }
    }

    public class ShopProduct
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }
        public ICollection<ShopOrderItem> OrderItems { get; set; }
    }

    public class ShopOrder
    {
        public int Id { get; set; }
        public int ShopCustomerId { get; set; }
        public ShopCustomer Customer { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public ICollection<ShopOrderItem> OrderItems { get; set; }
    }

    public class ShopOrderItem
    {
        public int Id { get; set; }
        public int ShopOrderId { get; set; }
        public ShopOrder Order { get; set; }
        public int ShopProductId { get; set; }
        public ShopProduct Product { get; set; }
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }

    public class AcadStudent
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public ICollection<AcadEnrollment> Enrollments { get; set; }
    }

    public class AcadCourse
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Range(1, 10)]
        public int Credits { get; set; }
        public int AcadTeacherId { get; set; }
        public AcadTeacher Teacher { get; set; }
        public ICollection<AcadEnrollment> Enrollments { get; set; }
    }

    public class AcadEnrollment
    {
        public int Id { get; set; }
        public int AcadStudentId { get; set; }
        public AcadStudent Student { get; set; }
        public int AcadCourseId { get; set; }
        public AcadCourse Course { get; set; }
        [Range(0, 100)]
        public int Grade { get; set; }
    }

    public class AcadTeacher
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public ICollection<AcadCourse> Courses { get; set; }
    }

    public class MedPatient
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        [Required, RegularExpression(@"^\d{3}-\d{3}-\d{3}$")]
        public string InsuranceNumber { get; set; }
        public ICollection<MedAppointment> Appointments { get; set; }
    }

    public class MedDoctor
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Specialty { get; set; }
        public ICollection<MedAppointment> Appointments { get; set; }
    }

    public class MedAppointment
    {
        public int Id { get; set; }
        public int MedPatientId { get; set; }
        public MedPatient Patient { get; set; }
        public int MedDoctorId { get; set; }
        public MedDoctor Doctor { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public ICollection<MedPrescription> Prescriptions { get; set; }
    }

    public class MedPrescription
    {
        public int Id { get; set; }
        public int MedAppointmentId { get; set; }
        public MedAppointment Appointment { get; set; }
        [Required]
        public string MedicineName { get; set; }
        [Required, RegularExpression(@"^\d+mg \d+ рази на день$")]
        public string Dosage { get; set; }
    }
}
