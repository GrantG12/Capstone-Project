using System;
using System.Windows.Forms;

namespace FInalProject
{
    internal static class NavigationClass
    {
        public static void NavigateTo(Form currentForm, string pageName, int userID = 0)
        {
            Form newForm = null;

            switch (pageName)
            {
                // ---------------------------
                // ENTRY FORMS
                // ---------------------------
                case "Form1":
                    newForm = new Form1();
                    break;

                // ---------------------------
                // LOGIN FORMS
                // ---------------------------
                case "AdminLogin":
                    newForm = new AdminLogin();
                    break;

                case "StudentLogin":
                    newForm = new StudentLogin(userID);      // now supports parameter
                    break;


                // ---------------------------
                // ADMIN FORMS
                // ---------------------------
                case "AdminUserMan":
                    newForm = new AUCNlb();
                    break;

                case "AdminProgramManagement":
                    newForm = new AdminProgramManagement();
                    break;

                case "AdminCourseMan":
                    newForm = new AdminCourseMan();
                    break;

                case "AdminPrerequisitesManagement":
                    newForm = new AdminPrerequisitesManagement();
                    break;

                case "AdminClassroomManagement":
                    newForm = new AdminClassroomManagement();
                    break;

                case "AdminCourseSectionManagement":
                    newForm = new AdminCourseSectionManagement();
                    break;

                case "AdminEnrollmentManagement":
                    newForm = new AdminEnrollmentManagement();
                    break;


                // ---------------------------
                // INSTRUCTOR FORMS
                // ---------------------------
                case "InstructorViewSchedule":
                    newForm = new InstructorViewSchedule();
                    break;

                case "InstructorEnrolledStudents":
                    newForm = new InstructorEnrolledStudents();
                    break;


                // ---------------------------
                // STUDENT FORMS
                // ---------------------------
              

                case "StudentViewPrerequisites":
                    newForm = new StudentVIewPrerequisites();
                    break;

               



                // ---------------------------
                // UNKNOWN PAGE
                // ---------------------------
                default:
                    MessageBox.Show(
                        $"Page '{pageName}' not found.\n" +
                        "Check the NavigationClass switch statement.",
                        "Navigation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
            }


            // ---------------------------
            // OPEN NEW FORM
            // ---------------------------
            if (currentForm != null)
                currentForm.Hide();

            newForm.Show();
        }
    }
}
