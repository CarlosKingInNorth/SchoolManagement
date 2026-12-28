using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using SchoolManagement.Components;
using SchoolManagement.DataServices.AcademicYear;
using SchoolManagement.DataServices.Role;
using SchoolManagement.DataServices.SchoolClass;
using SchoolManagement.DataServices.Section;
using SchoolManagement.DataServices.Term;
using SchoolManagement.Services.Announcement;
using SchoolManagement.Services.Assessment;
using SchoolManagement.Services.Exam;
using SchoolManagement.Services.FeeStructure;
using SchoolManagement.Services.Guardian;
using SchoolManagement.Services.Login;
using SchoolManagement.Services.Mark;
using SchoolManagement.Services.Room;
using SchoolManagement.Services.SchoolProfiles;
using SchoolManagement.Services.StaffAttendances;
using SchoolManagement.Services.Staffs;
using SchoolManagement.Services.Student;
using SchoolManagement.Services.StudentAttendances;
using SchoolManagement.Services.StudentInvoice;
using SchoolManagement.Services.Subject;
using SchoolManagement.Services.Timetables;
using SchoolManagement.Services.User;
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

string ApiURL = "http://localhost:5014/";


IConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
configurationBuilder.AddJsonFile("AppSettings.json");
IConfiguration configuration = configurationBuilder.Build();



builder.Services.AddHttpClient<IUserLogin, UserLoginService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<ISchoolProfile, SchoolProfileService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IAcademicYears, AcademicYearsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<ITerms, TermsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IClasses, ClassesService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<ISections, SectionsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IRoles, RolesService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IUsers, UsersService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IStaff, StaffService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IGuardians, GuardiansService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IStudentGuardians, StudentGuardiansService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IStudents, StudentsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IFeeStructures, FeeStructuresService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IFeeDiscounts, FeeDiscountsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IInvoiceLines, InvoiceLinesService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IFeePayments, FeePaymentsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IStudentInvoices, StudentInvoicesService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IStudentAttendance, StudentAttendanceService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IStaffAttendance, StaffAttendanceService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<ITimetable, TimetableService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IExams, ExamsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IAssessments, AssessmentsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<ISubjects, SubjectsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IRooms, RoomsService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IMarks, MarksService>(t => { t.BaseAddress = new Uri(ApiURL); });
builder.Services.AddHttpClient<IAnnouncements, AnnouncementsService>(t => { t.BaseAddress = new Uri(ApiURL); });






builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<ProtectedSessionStorage>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
