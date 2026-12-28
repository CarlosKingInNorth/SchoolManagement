using SchoolManagement.API.DataIntImplem.AcademicYear;
using SchoolManagement.API.DataIntImplem.Role;
using SchoolManagement.API.DataIntImplem.SchoolClass;
using SchoolManagement.API.DataIntImplem.Section;
using SchoolManagement.API.DataIntImplem.Term;
using SchoolManagementApi.Implem.Announcement;
using SchoolManagementApi.Implem.Assessment;
using SchoolManagementApi.Implem.Exam;
using SchoolManagementApi.Implem.FeeStructure;
using SchoolManagementApi.Implem.Guardian;
using SchoolManagementApi.Implem.Login;
using SchoolManagementApi.Implem.Mark;
using SchoolManagementApi.Implem.Room;
using SchoolManagementApi.Implem.SchoolProfiles;
using SchoolManagementApi.Implem.StaffAttendances;
using SchoolManagementApi.Implem.Staffs;
using SchoolManagementApi.Implem.Student;
using SchoolManagementApi.Implem.StudentAttendances;
using SchoolManagementApi.Implem.StudentInvoice;
using SchoolManagementApi.Implem.Subject;
using SchoolManagementApi.Implem.Timetables;
using SchoolManagementApi.Implem.User;
using SchoolManagementLib.AcademicYear;
using SchoolManagementLib.Announcement;
using SchoolManagementLib.Assessment;
using SchoolManagementLib.Exam;
using SchoolManagementLib.FeeStructure;
using SchoolManagementLib.Guardian;
using SchoolManagementLib.Login;
using SchoolManagementLib.Mark;
using SchoolManagementLib.Role;
using SchoolManagementLib.Room;
using SchoolManagementLib.SchoolClass;
using SchoolManagementLib.SchoolProfiles;
using SchoolManagementLib.Section;
using SchoolManagementLib.StaffAttendances;
using SchoolManagementLib.Staffs;
using SchoolManagementLib.Student;
using SchoolManagementLib.StudentAttendances;
using SchoolManagementLib.StudentInvoice;
using SchoolManagementLib.Subject;
using SchoolManagementLib.Term;
using SchoolManagementLib.Timetables;
using SchoolManagementLib.User;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddScoped<IUserLogin, UserLoginImpl>();
builder.Services.AddScoped<ISchoolProfile, SchoolProfileImpl>();
builder.Services.AddScoped<IAcademicYears, AcademicYearsImpl>();
builder.Services.AddScoped<ITerms, TermsImpl>();
builder.Services.AddScoped<IClasses, ClassesImpl>();
builder.Services.AddScoped<ISections, SectionsImpl>();
builder.Services.AddScoped<IUsers, UsersImpl>();
builder.Services.AddScoped<IRoles, RolesImpl>();
builder.Services.AddScoped<IStaff, StaffImpl>();
builder.Services.AddScoped<IGuardians, GuardiansImpl>();
builder.Services.AddScoped<IStudentGuardians, StudentGuardiansImpl>();
builder.Services.AddScoped<IStudents, StudentsImpl>();
builder.Services.AddScoped<IFeeStructures, FeeStructuresImpl>();
builder.Services.AddScoped<IFeeDiscounts, FeeDiscountsImpl>();
builder.Services.AddScoped<IInvoiceLines, InvoiceLinesImpl>();
builder.Services.AddScoped<IFeePayments, FeePaymentsImpl>();
builder.Services.AddScoped<IStudentInvoices, StudentInvoicesImpl>();
builder.Services.AddScoped<IStudentAttendance, StudentAttendanceImpl>();
builder.Services.AddScoped<IStaffAttendance, StaffAttendanceImpl>();
builder.Services.AddScoped<ITimetable, TimetableImpl>();
builder.Services.AddScoped<IExams, ExamsImpl>();
builder.Services.AddScoped<IAssessments, AssessmentsImpl>();
builder.Services.AddScoped<ISubjects, SubjectsImpl>();
builder.Services.AddScoped<IRooms, RoomsImpl>();
builder.Services.AddScoped<IMarks, MarksImpl>();
builder.Services.AddScoped<IAnnouncements, AnnouncementsImpl>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
