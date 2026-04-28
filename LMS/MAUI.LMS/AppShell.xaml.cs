using MAUI.LMS.Pages;
using MAUI.LMS.Pages.Students;
using MAUI.LMS.Pages.Teacher;

namespace MAUI.LMS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Student routes
        Routing.RegisterRoute("student/select", typeof(StudentSelectionPage));
        Routing.RegisterRoute("student/courses", typeof(StudentCoursesPage));
        Routing.RegisterRoute("student/course", typeof(StudentCourseDetailPage));
        Routing.RegisterRoute("student/course/submit", typeof(SubmitAssignmentPage));
        Routing.RegisterRoute("student/course/grades", typeof(ViewGradesPage));
        Routing.RegisterRoute("student/course/modules", typeof(ViewModulesPage));

        // Teacher routes
        Routing.RegisterRoute("teacher/select", typeof(TeacherSelectionPage));
        Routing.RegisterRoute("teacher/main", typeof(TeacherMainPage));
        Routing.RegisterRoute("teacher/students", typeof(ManageStudentsPage));
        Routing.RegisterRoute("teacher/semesters", typeof(ManageSemestersPage));  // ISSUE-54
        Routing.RegisterRoute("teacher/course", typeof(TeacherCourseDetailPage));
        Routing.RegisterRoute("teacher/course/roster", typeof(ManageRosterPage));
        Routing.RegisterRoute("teacher/course/assignments", typeof(ManageAssignmentsPage));
        Routing.RegisterRoute("teacher/course/modules", typeof(ManageModulesPage));
        Routing.RegisterRoute("teacher/course/copy-assignments", typeof(CopyAssignmentsPage));
        Routing.RegisterRoute("teacher/course/roster-transfer", typeof(RosterTransferPage));
        Routing.RegisterRoute("teacher/course/announcements", typeof(ManageAnnouncementsPage));
        Routing.RegisterRoute("teacher/course/settings", typeof(CourseSettingsPage));
        Routing.RegisterRoute("teacher/course/assignment-transfer", typeof(AssignmentTransferPage));
        Routing.RegisterRoute("teacher/course/gradebook", typeof(ExportGradebookPage));
        Routing.RegisterRoute("teacher/course/grade-submissions", typeof(GradeSubmissionsPage));

        // Shared comment thread page — ISSUE-55
        Routing.RegisterRoute("comments", typeof(SubmissionCommentsPage));
    }
}
