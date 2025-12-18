using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FInalProject
{
    // Static helper for importing data and performing DB operations
    public static class DataImporter
    {
        // ------------------------------------------------------------------
        // 1. GLOBALS
        // ------------------------------------------------------------------

        // Shared connection string – used everywhere in this class
        private static readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\grant\OneDrive\Documents\CST450 Programing for App Development\FInalProject\FInalProject\SSS-FINAL-PROJECT.mdf"";Integrated Security=True";

        // The CSV file name expected to sit next to the EXE for raw course data
        private const string RawCsvFileName = "RAW DATA CORRECTED.csv";

        // Default birthday used when CSV has invalid date
        public static readonly DateTime DEFAULT_BIRTHDAY = new DateTime(1900, 1, 1);

        // ------------------------------------------------------------------
        // 2. USER IMPORT FROM CSV (if you ever want to bulk-load Users)
        // ------------------------------------------------------------------

        public static void ImportUsersFromCsv(string filePath)
        {
            string tableName = "Users";
            string sql = $@"INSERT INTO {tableName} 
                    (LastName, FirstName, MiddleInitial, MiddleName, Birthday, Email, PasswordHash, URole) 
                    VALUES (@lName, @fName, @mInitial, @mName, @bDay, @email, @pHash, @role)";

            try
            {
                string[] lines = File.ReadAllLines(filePath).Skip(1).ToArray();
                int recordsImported = 0;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (string line in lines)
                    {
                        string[] fields = line.Split(',');
                        if (fields.Length != 8) continue;

                        using (SqlCommand command = new SqlCommand(sql, connection))
                        {
                            object GetDbValue(string value) =>
                                string.IsNullOrWhiteSpace(value) ? DBNull.Value : (object)value;

                            command.Parameters.AddWithValue("@lName", fields[0].Trim());
                            command.Parameters.AddWithValue("@fName", fields[1].Trim());
                            command.Parameters.AddWithValue("@mInitial", GetDbValue(fields[2].Trim()));
                            command.Parameters.AddWithValue("@mName", GetDbValue(fields[3].Trim()));

                            if (DateTime.TryParse(fields[4].Trim(), out DateTime birthday))
                            {
                                command.Parameters.AddWithValue("@bDay", birthday);
                            }
                            else
                            {
                                command.Parameters.AddWithValue("@bDay", DEFAULT_BIRTHDAY);
                                MessageBox.Show(
                                    $"Using default date for row with invalid date: {line}",
                                    "Date Correction",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                            }

                            command.Parameters.AddWithValue("@email", fields[5].Trim());

                            string rawPassword = fields[6].Trim();
                            string passwordHash = PasswordHasher.HashPassword(rawPassword);
                            command.Parameters.AddWithValue("@pHash", passwordHash);

                            command.Parameters.AddWithValue("@role", fields[7].Trim());

                            command.ExecuteNonQuery();
                            recordsImported++;
                        }
                    }
                }

                MessageBox.Show(
                    $"Import complete! {recordsImported} records added to {tableName}.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred during import: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------
        // 3. AUTHENTICATION (used by Form1 login)
        // ------------------------------------------------------------------

        public static (bool IsAuthenticated, int UserID, string StoredRole, DateTime StoredBirthday, string StoredPasswordHash)
     AuthenticateUser(string email, string rawPassword)
        {
            string selectSql = "SELECT UserID, URole, Birthday, PasswordHash FROM Users WHERE Email = @Email";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand selectCommand = new SqlCommand(selectSql, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                return (false, 0, string.Empty, DateTime.MinValue, string.Empty);
                            }

                            int userID = reader.GetInt32(0);
                            string storedRole = reader.GetString(1);
                            DateTime storedBirthday = reader.GetDateTime(2);
                            string storedHash = reader.GetString(3);

                            bool isAuthenticated = PasswordHasher.VerifyPassword(rawPassword, storedHash);

                            if (isAuthenticated)
                            {
                                return (true, userID, storedRole, storedBirthday, storedHash);
                            }

                            return (false, 0, string.Empty, DateTime.MinValue, string.Empty);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error during login: {ex.Message}", "Fatal Error");
                    return (false, 0, string.Empty, DateTime.MinValue, string.Empty);
                }
            }

        }


        // ------------------------------------------------------------------
        // 4. COMPLETE USER SETUP (change default password + birthday)
        // ------------------------------------------------------------------

        public static bool CompleteUserSetup(string userEmail, string newPassword, DateTime actualBirthday)
        {
            string newPasswordHash = PasswordHasher.HashPassword(newPassword);

            string updateSql = @"UPDATE Users 
                                 SET PasswordHash = @NewHash, 
                                     Birthday = @ActualBirthday 
                                 WHERE Email = @Email";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@NewHash", newPasswordHash);
                        updateCommand.Parameters.AddWithValue("@ActualBirthday", actualBirthday.Date);
                        updateCommand.Parameters.AddWithValue("@Email", userEmail);

                        int rowsAffected = updateCommand.ExecuteNonQuery();
                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database update failed: {ex.Message}", "Database Error");
                return false;
            }
        }

        // ------------------------------------------------------------------
        // 5. USERS CRUD (unchanged logic, but now all use shared connectionString)
        // ------------------------------------------------------------------

        public static bool CreateUser(string lastName, string firstName, string middleInitial,
                                     string middleName, DateTime birthday, string email,
                                     string password, string role)
        {
            string insertSql = @"INSERT INTO Users 
                        (LastName, FirstName, MiddleInitial, MiddleName, Birthday, Email, PasswordHash, URole) 
                        VALUES (@lName, @fName, @mInitial, @mName, @bDay, @email, @pHash, @role)";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(insertSql, connection))
                    {
                        object GetDbValue(string value) =>
                            string.IsNullOrWhiteSpace(value) ? DBNull.Value : (object)value;

                        command.Parameters.AddWithValue("@lName", lastName);
                        command.Parameters.AddWithValue("@fName", firstName);
                        command.Parameters.AddWithValue("@mInitial", GetDbValue(middleInitial));
                        command.Parameters.AddWithValue("@mName", GetDbValue(middleName));
                        command.Parameters.AddWithValue("@bDay", birthday);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@pHash", PasswordHasher.HashPassword(password));
                        command.Parameters.AddWithValue("@role", role);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user: {ex.Message}", "Error");
                return false;
            }
        }

        public static DataTable GetAllUsers()
        {
            string selectSql = "SELECT UserID, LastName, FirstName, MiddleInitial, MiddleName, Birthday, Email, URole FROM Users";
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(selectSql, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error");
            }

            return dataTable;
        }

        public static (bool Found, int UserID, string LastName, string FirstName, string MiddleInitial,
                       string MiddleName, DateTime Birthday, string Email, string Role)
            GetUserByEmail(string email)
        {
            string selectSql = @"SELECT UserID, LastName, FirstName, MiddleInitial, MiddleName, Birthday, Email, URole 
                                 FROM Users WHERE Email = @Email";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(selectSql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return (
                                    true,
                                    reader.GetInt32(0),
                                    reader.GetString(1),
                                    reader.GetString(2),
                                    reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    reader.GetDateTime(5),
                                    reader.GetString(6),
                                    reader.GetString(7)
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error finding user: {ex.Message}", "Error");
            }

            return (false, 0, "", "", "", "", DateTime.MinValue, "", "");
        }

        public static bool UpdateUser(int userID, string lastName, string firstName, string middleInitial,
                                      string middleName, DateTime birthday, string email, string role)
        {
            string updateSql = @"UPDATE Users 
                        SET LastName = @lName, 
                            FirstName = @fName, 
                            MiddleInitial = @mInitial, 
                            MiddleName = @mName, 
                            Birthday = @bDay, 
                            Email = @email, 
                            URole = @role 
                        WHERE UserID = @userID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(updateSql, connection))
                    {
                        object GetDbValue(string value) =>
                            string.IsNullOrWhiteSpace(value) ? DBNull.Value : (object)value;

                        command.Parameters.AddWithValue("@userID", userID);
                        command.Parameters.AddWithValue("@lName", lastName);
                        command.Parameters.AddWithValue("@fName", firstName);
                        command.Parameters.AddWithValue("@mInitial", GetDbValue(middleInitial));
                        command.Parameters.AddWithValue("@mName", GetDbValue(middleName));
                        command.Parameters.AddWithValue("@bDay", birthday);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@role", role);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error");
                return false;
            }
        }

        public static bool ResetUserPassword(string email, string newPassword)
        {
            string updateSql = "UPDATE Users SET PasswordHash = @pHash WHERE Email = @email";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(updateSql, connection))
                    {
                        command.Parameters.AddWithValue("@pHash", PasswordHasher.HashPassword(newPassword));
                        command.Parameters.AddWithValue("@email", email);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting password: {ex.Message}", "Error");
                return false;
            }
        }

        public static bool DeleteUser(int userID)
        {
            string deleteSql = "DELETE FROM Users WHERE UserID = @userID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(deleteSql, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userID);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error");
                return false;
            }
        }

        public static void ClearAllUsers()
        {
            string deleteSql = "DELETE FROM Users";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(deleteSql, connection))
                    {
                        int rowsDeleted = command.ExecuteNonQuery();
                        MessageBox.Show($"Deleted {rowsDeleted} users from database.", "Clear Complete");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing database: {ex.Message}", "Error");
            }
        }

        // ------------------------------------------------------------------
        // 6. RAW COURSE DATA IMPORT (RAW DATA.csv -> RawCourseData table)
        // ------------------------------------------------------------------

        public static void ImportRawCourseData()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RawCsvFileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    $"CSV file not found:\n{RawCsvFileName}\nPlace it next to the .exe.");

            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] row = line.Split(',');

                if (row.Length < 26)
                    continue; // ignore incomplete rows

                InsertRawRow(row);
            }
        }

        private static void InsertRawRow(string[] row)
        {
            string query = @"
            INSERT INTO RawCourseData (
                Program, AcademicYTS, AcademicYear, AcademicTerm, AcademicSession,
                Course, Section, [Class Name], Credits, Day, [Start Time], [End Time],
                Location, [Instructor Last Name], [Instructor First Name],
                [Open Seats], [Max Participants], Adds, WaitList, Drops, MoodleName,
                MATFEE, AMOUNT, LABFEE, AMOUNT_1, College
            )
            VALUES (
                @Program, @AcademicYTS, @AcademicYear, @AcademicTerm, @AcademicSession,
                @Course, @Section, @ClassName, @Credits, @Day, @StartTime, @EndTime,
                @Location, @InstructorLast, @InstructorFirst,
                @OpenSeats, @MaxParticipants, @Adds, @WaitList, @Drops, @MoodleName,
                @MATFEE, @AMOUNT, @LABFEE, @AMOUNT_1, @College
            );";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();

                cmd.Parameters.AddWithValue("@Program", row[0]);
                cmd.Parameters.AddWithValue("@AcademicYTS", row[1]);
                cmd.Parameters.AddWithValue("@AcademicYear", ParseInt(row[2]));
                cmd.Parameters.AddWithValue("@AcademicTerm", row[3]);
                cmd.Parameters.AddWithValue("@AcademicSession", row[4]);
                cmd.Parameters.AddWithValue("@Course", row[5]);
                cmd.Parameters.AddWithValue("@Section", row[6]);
                cmd.Parameters.AddWithValue("@ClassName", row[7]);
                cmd.Parameters.AddWithValue("@Credits", ParseInt(row[8]));
                cmd.Parameters.AddWithValue("@Day", row[9]);
                cmd.Parameters.AddWithValue("@StartTime", row[10]);
                cmd.Parameters.AddWithValue("@EndTime", row[11]);
                cmd.Parameters.AddWithValue("@Location", row[12]);
                cmd.Parameters.AddWithValue("@InstructorLast", row[13]);
                cmd.Parameters.AddWithValue("@InstructorFirst", row[14]);
                cmd.Parameters.AddWithValue("@OpenSeats", ParseInt(row[15]));
                cmd.Parameters.AddWithValue("@MaxParticipants", ParseInt(row[16]));
                cmd.Parameters.AddWithValue("@Adds", ParseInt(row[17]));
                cmd.Parameters.AddWithValue("@WaitList", ParseInt(row[18]));
                cmd.Parameters.AddWithValue("@Drops", ParseInt(row[19]));
                cmd.Parameters.AddWithValue("@MoodleName", row[20]);
                cmd.Parameters.AddWithValue("@MATFEE", ParseDecimal(row[21]));
                cmd.Parameters.AddWithValue("@AMOUNT", ParseDecimal(row[22]));
                cmd.Parameters.AddWithValue("@LABFEE", ParseDecimal(row[23]));
                cmd.Parameters.AddWithValue("@AMOUNT_1", ParseDecimal(row[24]));
                cmd.Parameters.AddWithValue("@College", row[25]);

                cmd.ExecuteNonQuery();
            }
        }

        private static object ParseInt(string value)
        {
            if (int.TryParse(value, out int result))
                return result;

            return DBNull.Value;
        }

        private static object ParseDecimal(string value)
        {
            if (decimal.TryParse(value, out decimal result))
                return result;

            return DBNull.Value;
        }

        private static DataTable LoadRaw()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM RawCourseData", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private static string[] GetDistinct(string column)
        {
            DataTable raw = LoadRaw();

            return raw.AsEnumerable()
                      .Select(r => r[column]?.ToString().Trim())
                      .Where(s => !string.IsNullOrWhiteSpace(s))
                      .Distinct()
                      .ToArray();
        }

        private static int LookupID(SqlConnection conn, string table, string column, string value)
        {
            string sql = $"SELECT {table}ID FROM {table} WHERE {column} = @v";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@v", value);

                object result = cmd.ExecuteScalar();

                if (result == null)
                    throw new Exception($"LookupID FAILED: {table}.{column} = '{value}' not found.");

                return Convert.ToInt32(result);
            }
        }

        private static int LookupClassroom(SqlConnection conn, string building, string room)
        {
            string sql = "SELECT ClassroomID FROM Classroom WHERE Building = @b AND RoomNumber = @r";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@b", building);
                cmd.Parameters.AddWithValue("@r", room);

                object result = cmd.ExecuteScalar();

                if (result == null)
                    throw new Exception($"Classroom not found: {building} - {room}");

                return Convert.ToInt32(result);
            }
        }

        private static int LookupInstructor(SqlConnection conn, string rawFirst, string rawLast)
        {
            string first = rawFirst?.Trim() ?? "";
            string last = rawLast?.Trim() ?? "";

            // Strip middle initial if present: "Andrew R." → "Andrew"
            if (first.Contains(" "))
                first = first.Split(' ')[0];

            string sql = @"
                SELECT UserID 
                FROM Users 
                WHERE FirstName LIKE @fn AND LastName LIKE @ln";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fn", first + "%");
                cmd.Parameters.AddWithValue("@ln", last + "%");

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    throw new Exception(
                        $"Instructor lookup failed: '{rawFirst} {rawLast}'.\n" +
                        $"Cleaned: '{first} {last}'.\n" +
                        "Make sure the Users table contains this instructor."
                    );
                }

                return Convert.ToInt32(result);
            }
        }

        // ------------------------------------------------------------------
        // 7. POPULATE NORMALIZED TABLES FROM RawCourseData
        // ------------------------------------------------------------------

        public static void PopulateAllTables()
        {
            try
            {
                PopulatePrograms();
                PopulateAcademicYears();
                PopulateTerms();
                PopulateSessions();
                PopulateCourses();
                PopulateClassrooms();
                PopulateCourseSections();

                MessageBox.Show("All tables populated successfully!", "SUCCESS");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Population Error:\n" + ex.Message, "ERROR");
            }
        }

        private static void PopulatePrograms()
        {
            string insert = "IF NOT EXISTS (SELECT 1 FROM Program WHERE ProgramName = @p) " +
                             "INSERT INTO Program (ProgramName) VALUES (@p)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insert, conn))
            {
                conn.Open();

                foreach (string p in GetDistinct("Program"))
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@p", p);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void PopulateAcademicYears()
        {
            string insert = "IF NOT EXISTS (SELECT 1 FROM AcademicYear WHERE AcademicYear = @y) " +
                            "INSERT INTO AcademicYear (AcademicYear) VALUES (@y)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insert, conn))
            {
                conn.Open();

                foreach (string y in GetDistinct("AcademicYear"))
                {
                    if (int.TryParse(y, out int year))
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@y", year);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static void PopulateTerms()
        {
            string insert = "IF NOT EXISTS (SELECT 1 FROM AcademicTerm WHERE TermName = @t) " +
                            "INSERT INTO AcademicTerm (TermName) VALUES (@t)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insert, conn))
            {
                conn.Open();

                foreach (string term in GetDistinct("AcademicTerm"))
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@t", term);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void PopulateSessions()
        {
            string insert = "IF NOT EXISTS (SELECT 1 FROM AcademicSession WHERE SessionName = @s) " +
                            "INSERT INTO AcademicSession (SessionName) VALUES (@s)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insert, conn))
            {
                conn.Open();

                foreach (string session in GetDistinct("AcademicSession"))
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@s", session);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void PopulateCourses()
        {
            string insert = @"
                IF NOT EXISTS (SELECT 1 FROM Course WHERE CourseCode = @code)
                INSERT INTO Course (CourseCode, CourseName, Credits)
                VALUES (@code, @name, @credits)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insert, conn))
            {
                conn.Open();

                DataTable raw = LoadRaw();

                foreach (DataRow r in raw.Rows)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@code", r["Course"].ToString());
                    cmd.Parameters.AddWithValue("@name", r["Class Name"].ToString());
                    cmd.Parameters.AddWithValue("@credits", ParseInt(r["Credits"].ToString()));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void PopulateClassrooms()
        {
            string insert = @"
                IF NOT EXISTS (SELECT 1 FROM Classroom WHERE Building = @b AND RoomNumber = @r)
                INSERT INTO Classroom (Building, RoomNumber) VALUES (@b, @r)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insert, conn))
            {
                conn.Open();

                foreach (string loc in GetDistinct("Location"))
                {
                    if (string.IsNullOrWhiteSpace(loc)) continue;
                    if (loc.Trim() == "-") continue;

                    string[] parts = loc.Split('-');
                    string building = parts[0].Trim();
                    string room = parts.Length > 1 ? parts[1].Trim() : "";

                    if (string.IsNullOrWhiteSpace(building) || string.IsNullOrWhiteSpace(room))
                        continue;

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@b", building);
                    cmd.Parameters.AddWithValue("@r", room);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void PopulateCourseSections()
        {
            DataTable raw = LoadRaw();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (DataRow r in raw.Rows)
                {
                    // Lookup CourseID
                    int courseID = LookupID(conn, "Course", "CourseCode", r["Course"].ToString());

                    // InstructorID (must already exist in Users)
                    int instructorID = LookupInstructor(conn,
                        r["Instructor First Name"].ToString(),
                        r["Instructor Last Name"].ToString());

                    // Year
                    int yearID = LookupID(conn, "AcademicYear", "AcademicYear", r["AcademicYear"].ToString());

                    // Term
                    int termID = LookupID(conn, "AcademicTerm", "TermName", r["AcademicTerm"].ToString());

                    // Session
                    int sessionID = LookupID(conn, "AcademicSession", "SessionName", r["AcademicSession"].ToString());

                    // Classroom (nullable)
                    string loc = r["Location"]?.ToString() ?? "";
                    int? classroomID = null;

                    if (!string.IsNullOrWhiteSpace(loc) && loc.Trim() != "-")
                    {
                        string[] parts = loc.Split('-');
                        string building = parts[0].Trim();
                        string room = parts.Length > 1 ? parts[1].Trim() : "";

                        if (!string.IsNullOrWhiteSpace(building) && !string.IsNullOrWhiteSpace(room))
                        {
                            classroomID = LookupClassroom(conn, building, room);
                        }
                    }

                    string insert = @"
                        INSERT INTO CourseSection
                        (CourseID, InstructorID, AcademicYearID, AcademicTermID, AcademicSessionID,
                         ClassroomID, SectionNumber, Day, StartTime, EndTime,
                         OpenSeats, MaxSeats, Adds, Drops, WaitList,
                         MoodleName, MaterialFee, MaterialFeeAmount, BookFee, BookFeeAmount)
                        VALUES
                        (@cid, @iid, @yid, @tid, @sid, @classid,
                         @sec, @day, @start, @end,
                         @opens, @max, @adds, @drops, @wait,
                         @moodle, @mf, @mfa, @bf, @bfa)";

                    using (SqlCommand cmd = new SqlCommand(insert, conn))
                    {
                        cmd.Parameters.AddWithValue("@cid", courseID);
                        cmd.Parameters.AddWithValue("@iid", instructorID);
                        cmd.Parameters.AddWithValue("@yid", yearID);
                        cmd.Parameters.AddWithValue("@tid", termID);
                        cmd.Parameters.AddWithValue("@sid", sessionID);
                        cmd.Parameters.AddWithValue("@classid", (object)classroomID ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@sec", r["Section"].ToString());
                        cmd.Parameters.AddWithValue("@day", r["Day"].ToString());
                        cmd.Parameters.AddWithValue("@start", r["Start Time"].ToString());
                        cmd.Parameters.AddWithValue("@end", r["End Time"].ToString());
                        cmd.Parameters.AddWithValue("@opens", ParseInt(r["Open Seats"].ToString()));
                        cmd.Parameters.AddWithValue("@max", ParseInt(r["Max Participants"].ToString()));
                        cmd.Parameters.AddWithValue("@adds", ParseInt(r["Adds"].ToString()));
                        cmd.Parameters.AddWithValue("@drops", ParseInt(r["Drops"].ToString()));
                        cmd.Parameters.AddWithValue("@wait", ParseInt(r["WaitList"].ToString()));
                        cmd.Parameters.AddWithValue("@moodle", r["MoodleName"].ToString());

                        // Fee descriptions: nullable string
                        string matFeeDesc = r["MATFEE"]?.ToString();
                        string labFeeDesc = r["LABFEE"]?.ToString();
                        cmd.Parameters.AddWithValue("@mf",
                            string.IsNullOrWhiteSpace(matFeeDesc) ? (object)DBNull.Value : matFeeDesc);
                        cmd.Parameters.AddWithValue("@bf",
                            string.IsNullOrWhiteSpace(labFeeDesc) ? (object)DBNull.Value : labFeeDesc);

                        // Fee amounts: decimals or NULL
                        cmd.Parameters.AddWithValue("@mfa", ParseDecimal(r["AMOUNT"].ToString()));
                        cmd.Parameters.AddWithValue("@bfa", ParseDecimal(r["AMOUNT_1"].ToString()));

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static DataTable GetAllCourses()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Course", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static int AddCourse(string code, string name, int credits)
        {
            string sql = @"
        INSERT INTO Course (CourseCode, CourseName, Credits)
        OUTPUT INSERTED.CourseID
        VALUES (@code, @name, @credits);
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@code", code);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@credits", credits);

                int newID = (int)cmd.ExecuteScalar();
                return newID;
            }
        }

        public static void UpdateCourse(int courseID, string code, string name, int credits)
        {
            string sql = @"UPDATE Course
                   SET CourseCode = @c, CourseName = @n, Credits = @cr
                   WHERE CourseID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", courseID);
                cmd.Parameters.AddWithValue("@c", code);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@cr", credits);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static void DeleteCourse(int courseID)
        {
            string sql = @"DELETE FROM Course WHERE CourseID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", courseID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static DataTable SearchCourses(string searchTerm)
        {
            string sql = @"SELECT * FROM Course 
                   WHERE CourseName LIKE @search";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public static DataTable GetAllPrograms()
        {
            string sql = "SELECT ProgramID, ProgramName FROM Program ORDER BY ProgramName";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static int AddProgram(string name)
        {
            string sql = @"
        INSERT INTO Program (ProgramName)
        OUTPUT INSERTED.ProgramID
        VALUES (@name);";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", name);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public static void UpdateProgram(int id, string name)
        {
            string sql = "UPDATE Program SET ProgramName = @name WHERE ProgramID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static void DeleteProgram(int id)
        {
            string sql = "DELETE FROM Program WHERE ProgramID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static DataTable SearchPrograms(string term)
        {
            string sql = "SELECT ProgramID, ProgramName FROM Program WHERE ProgramName LIKE @term";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@term", "%" + term + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetAllClassrooms()
        {
            string sql = "SELECT ClassroomID, Building, RoomNumber FROM Classroom ORDER BY Building, RoomNumber";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int AddClassroom(string building, string room)
        {
            string sql = @"
        INSERT INTO Classroom (Building, RoomNumber)
        OUTPUT INSERTED.ClassroomID
        VALUES (@b, @r);";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@b", building);
                cmd.Parameters.AddWithValue("@r", room);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public static void UpdateClassroom(int id, string building, string room)
        {
            string sql = "UPDATE Classroom SET Building = @b, RoomNumber = @r WHERE ClassroomID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@b", building);
                cmd.Parameters.AddWithValue("@r", room);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteClassroom(int id)
        {
            string sql = "DELETE FROM Classroom WHERE ClassroomID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable SearchClassrooms(string term)
        {
            string sql = @"
        SELECT ClassroomID, Building, RoomNumber
        FROM Classroom
        WHERE Building LIKE @term OR RoomNumber LIKE @term
        ORDER BY Building, RoomNumber;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@term", "%" + term + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetAllSections()
        {
            string sql = @"
    SELECT 
        cs.SectionID,
        cs.SectionNumber,
        cs.Day,
        cs.StartTime,
        cs.EndTime,
        cs.OpenSeats,
        cs.MaxSeats,
        cs.Adds,
        cs.Drops,
        cs.WaitList,
        cs.MoodleName,
        cs.MaterialFee,
        cs.MaterialFeeAmount,
        cs.BookFee,
        cs.BookFeeAmount,

        c.CourseID,
        c.CourseCode + ' - ' + c.CourseName AS CourseName,

        u.UserID AS InstructorID,
        u.LastName + ', ' + u.FirstName AS InstructorName,

        ay.AcademicYearID,
        ay.AcademicYear,

        t.AcademicTermID,
        t.TermName,

        s.AcademicSessionID,
        s.SessionName,

        cl.ClassroomID,
        cl.Building + ' - ' + cl.RoomNumber AS RoomLabel

    FROM CourseSection cs
    INNER JOIN Course c ON cs.CourseID = c.CourseID
    INNER JOIN Users u ON cs.InstructorID = u.UserID
    INNER JOIN AcademicYear ay ON cs.AcademicYearID = ay.AcademicYearID
    INNER JOIN AcademicTerm t ON cs.AcademicTermID = t.AcademicTermID
    INNER JOIN AcademicSession s ON cs.AcademicSessionID = s.AcademicSessionID
    LEFT JOIN Classroom cl ON cs.ClassroomID = cl.ClassroomID
    ORDER BY c.CourseCode, cs.SectionNumber;
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int AddSection(
    int courseID, int instructorID, int yearID, int termID, int sessionID,
    int? classroomID, string sectionNumber, string day,
    TimeSpan startTime, TimeSpan endTime,
    int openSeats, int maxSeats, int adds, int drops, int waitlist,
    string moodleName, string materialFee, decimal? materialFeeAmount,
    string bookFee, decimal? bookFeeAmount)
        {
            string sql = @"
    INSERT INTO CourseSection
    (
        CourseID, InstructorID, AcademicYearID, AcademicTermID, AcademicSessionID,
        ClassroomID, SectionNumber, Day, StartTime, EndTime,
        OpenSeats, MaxSeats, Adds, Drops, WaitList,
        MoodleName, MaterialFee, MaterialFeeAmount, BookFee, BookFeeAmount
    )
    OUTPUT INSERTED.SectionID
    VALUES
    (
        @CourseID, @InstructorID, @YearID, @TermID, @SessionID,
        @ClassroomID, @SectionNumber, @Day, @StartTime, @EndTime,
        @OpenSeats, @MaxSeats, @Adds, @Drops, @WaitList,
        @MoodleName, @MaterialFee, @MaterialFeeAmount, @BookFee, @BookFeeAmount
    );";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CourseID", courseID);
                cmd.Parameters.AddWithValue("@InstructorID", instructorID);
                cmd.Parameters.AddWithValue("@YearID", yearID);
                cmd.Parameters.AddWithValue("@TermID", termID);
                cmd.Parameters.AddWithValue("@SessionID", sessionID);

                cmd.Parameters.AddWithValue("@ClassroomID", (object)classroomID ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@SectionNumber", sectionNumber);
                cmd.Parameters.AddWithValue("@Day", day);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);

                cmd.Parameters.AddWithValue("@OpenSeats", openSeats);
                cmd.Parameters.AddWithValue("@MaxSeats", maxSeats);
                cmd.Parameters.AddWithValue("@Adds", adds);
                cmd.Parameters.AddWithValue("@Drops", drops);
                cmd.Parameters.AddWithValue("@WaitList", waitlist);

                cmd.Parameters.AddWithValue("@MoodleName", (object)moodleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaterialFee", (object)materialFee ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaterialFeeAmount", (object)materialFeeAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BookFee", (object)bookFee ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BookFeeAmount", (object)bookFeeAmount ?? DBNull.Value);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void UpdateSection(
    int sectionID, int courseID, int instructorID, int yearID, int termID, int sessionID,
    int? classroomID, string sectionNumber, string day,
    TimeSpan startTime, TimeSpan endTime,
    int openSeats, int maxSeats, int adds, int drops, int waitlist,
    string moodleName, string materialFee, decimal? materialFeeAmount,
    string bookFee, decimal? bookFeeAmount)
        {
            string sql = @"
    UPDATE CourseSection
    SET CourseID=@CourseID, InstructorID=@InstructorID, AcademicYearID=@YearID,
        AcademicTermID=@TermID, AcademicSessionID=@SessionID,
        ClassroomID=@ClassroomID, SectionNumber=@SectionNumber, Day=@Day,
        StartTime=@StartTime, EndTime=@EndTime,
        OpenSeats=@OpenSeats, MaxSeats=@MaxSeats,
        Adds=@Adds, Drops=@Drops, WaitList=@WaitList,
        MoodleName=@MoodleName, MaterialFee=@MaterialFee, MaterialFeeAmount=@MaterialFeeAmount,
        BookFee=@BookFee, BookFeeAmount=@BookFeeAmount
    WHERE SectionID=@SectionID;
    ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@SectionID", sectionID);
                cmd.Parameters.AddWithValue("@CourseID", courseID);
                cmd.Parameters.AddWithValue("@InstructorID", instructorID);
                cmd.Parameters.AddWithValue("@YearID", yearID);
                cmd.Parameters.AddWithValue("@TermID", termID);
                cmd.Parameters.AddWithValue("@SessionID", sessionID);
                cmd.Parameters.AddWithValue("@ClassroomID", (object)classroomID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SectionNumber", sectionNumber);
                cmd.Parameters.AddWithValue("@Day", day);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);
                cmd.Parameters.AddWithValue("@OpenSeats", openSeats);
                cmd.Parameters.AddWithValue("@MaxSeats", maxSeats);
                cmd.Parameters.AddWithValue("@Adds", adds);
                cmd.Parameters.AddWithValue("@Drops", drops);
                cmd.Parameters.AddWithValue("@WaitList", waitlist);
                cmd.Parameters.AddWithValue("@MoodleName", (object)moodleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaterialFee", (object)materialFee ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaterialFeeAmount", (object)materialFeeAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BookFee", (object)bookFee ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BookFeeAmount", (object)bookFeeAmount ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteSection(int sectionID)
        {
            string sql = "DELETE FROM CourseSection WHERE SectionID=@SectionID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@SectionID", sectionID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===================== SECTION LOOKUP METHODS =====================

        public static DataTable GetCourses()
        {
            string sql = @"
        SELECT 
            CourseID,
            CourseCode + ' - ' + CourseName AS CourseName
        FROM Course
        ORDER BY CourseCode;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetInstructors()
        {
            string sql = @"
        SELECT 
            UserID,
            LastName + ', ' + FirstName AS FullName
        FROM Users
        WHERE URole = 'PRO'
        ORDER BY LastName, FirstName;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetYears()
        {
            string sql = @"
        SELECT 
            AcademicYearID,
            AcademicYear
        FROM AcademicYear
        ORDER BY AcademicYear DESC;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetTerms()
        {
            string sql = @"
        SELECT 
            AcademicTermID,
            TermName
        FROM AcademicTerm
        ORDER BY TermName;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetSessions()
        {
            string sql = @"
        SELECT 
            AcademicSessionID,
            SessionName
        FROM AcademicSession
        ORDER BY SessionName;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetClassrooms()
        {
            string sql = @"
        SELECT 
            ClassroomID,
            Building + ' - ' + RoomNumber AS RoomLabel
        FROM Classroom
        ORDER BY Building, RoomNumber;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable SearchCourseSectionsByMoodle(string moodleTerm)
        {
            string sql = @"
        SELECT 
            cs.SectionID,
            c.CourseCode,
            u.LastName + ', ' + u.FirstName AS Instructor,
            ay.AcademicYear,
            at.TermName,
            ase.SessionName,
            cr.Building + ' - ' + cr.RoomNumber AS Room,
            cs.SectionNumber,
            cs.Day,
            cs.StartTime,
            cs.EndTime,
            cs.MoodleName,
            cs.OpenSeats,
            cs.MaxSeats
        FROM CourseSection cs
        JOIN Course c ON cs.CourseID = c.CourseID
        JOIN Users u ON cs.InstructorID = u.UserID
        JOIN AcademicYear ay ON cs.AcademicYearID = ay.AcademicYearID
        JOIN AcademicTerm at ON cs.AcademicTermID = at.AcademicTermID
        JOIN AcademicSession ase ON cs.AcademicSessionID = ase.AcademicSessionID
        LEFT JOIN Classroom cr ON cs.ClassroomID = cr.ClassroomID
        WHERE cs.MoodleName LIKE @term
    ";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@term", "%" + moodleTerm + "%");

                conn.Open();
                da.Fill(dt);
            }

            return dt;
        }

        public static DataTable GetAllStudents()
        {
            string sql = @"
        SELECT UserID, 
               (FirstName + ' ' + LastName) AS FullName
        FROM Users
        WHERE URole = 'STD'
        ORDER BY LastName";

            return ExecuteDataTable(sql);
        }

        public static DataTable GetAllCourseSections()
        {
            string sql = @"
        SELECT 
            cs.SectionID,
            cs.CourseID,
            (c.CourseCode + ' - ' + cs.SectionNumber) AS SectionDisplay
        FROM CourseSection cs
        JOIN Course c ON cs.CourseID = c.CourseID
        ORDER BY c.CourseCode, cs.SectionNumber";

            return ExecuteDataTable(sql);
        }


        public static DataTable GetAllEnrollments()
        {
            string sql = @"
        SELECT 
            e.EnrollmentID,
            e.StudentID,
            e.SectionID,
            u.FirstName + ' ' + u.LastName AS Student,
            c.CourseCode,
            cs.SectionNumber,
            cs.MoodleName
        FROM Enrollment e
        JOIN Users u ON e.StudentID = u.UserID
        JOIN CourseSection cs ON e.SectionID = cs.SectionID
        JOIN Course c ON cs.CourseID = c.CourseID
        ORDER BY Student";

            return ExecuteDataTable(sql);
        }

        public static string AddEnrollment(int studentID, int sectionID)
        {
            string checkDuplicate = @"
        SELECT COUNT(*) FROM Enrollment 
        WHERE StudentID = @StudentID AND SectionID = @SectionID";

            string checkCapacity = @"
        SELECT 
            (SELECT COUNT(*) FROM Enrollment WHERE SectionID = @SectionID) AS Used,
            MaxSeats
        FROM CourseSection
        WHERE SectionID = @SectionID";

            string insertSql = @"
        INSERT INTO Enrollment (StudentID, SectionID)
        VALUES (@StudentID, @SectionID)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Duplicate Check
                using (SqlCommand cmd = new SqlCommand(checkDuplicate, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    cmd.Parameters.AddWithValue("@SectionID", sectionID);

                    if ((int)cmd.ExecuteScalar() > 0)
                        return "Student is already enrolled in this section.";
                }

                // Capacity Check
                using (SqlCommand cmd = new SqlCommand(checkCapacity, conn))
                {
                    cmd.Parameters.AddWithValue("@SectionID", sectionID);

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            int used = r.GetInt32(0);
                            int max = r.GetInt32(1);

                            if (used >= max)
                                return "Section is full.";
                        }
                    }
                }

                // Insert Enrollment
                using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    cmd.Parameters.AddWithValue("@SectionID", sectionID);
                    cmd.ExecuteNonQuery();
                }
            }

            return "Enrollment added successfully!";
        }

        public static void DeleteEnrollment(int enrollmentID)
        {
            string sql = "DELETE FROM Enrollment WHERE EnrollmentID = @ID";

            ExecuteNonQuery(sql, new SqlParameter("@ID", enrollmentID));
        }

        public static DataTable SearchEnrollments(string keyword)
        {
            string sql = @"
        SELECT 
            e.EnrollmentID,
            u.FirstName + ' ' + u.LastName AS Student,
            c.CourseCode,
            cs.SectionNumber,
            cs.MoodleName
        FROM Enrollment e
        JOIN Users u ON e.StudentID = u.UserID
        JOIN CourseSection cs ON e.SectionID = cs.SectionID
        JOIN Course c ON cs.CourseID = c.CourseID
        WHERE 
            u.FirstName LIKE '%' + @key + '%' OR
            u.LastName LIKE '%' + @key + '%' OR
            c.CourseCode LIKE '%' + @key + '%' OR
            cs.MoodleName LIKE '%' + @key + '%'
        ORDER BY Student";

            return ExecuteDataTable(sql, new SqlParameter("@key", keyword));
        }
        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private static void ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateEnrollment(int enrollmentID, int studentID, int sectionID)
        {
            string sql = @"UPDATE Enrollment
                   SET StudentID = @stu, SectionID = @sec
                   WHERE EnrollmentID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@stu", studentID);
                cmd.Parameters.AddWithValue("@sec", sectionID);
                cmd.Parameters.AddWithValue("@id", enrollmentID);
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetAllPrerequisites()
        {
            string sql = @"
        SELECT 
            c.CourseCode      AS Course,
            c.CourseName      AS CourseName,
            rc.CourseCode     AS RequiredCourse,
            rc.CourseName     AS RequiredCourseName
        FROM Prerequisite p
        JOIN Course c  ON p.CourseID        = c.CourseID
        JOIN Course rc ON p.RequiredCourseID = rc.CourseID
        ORDER BY c.CourseCode;
    ";

            return ExecuteDataTable(sql);
        }


        public static void AddPrerequisite(int courseID, int requiredID)
        {
            string sql = @"
        INSERT INTO Prerequisite (CourseID, RequiredCourseID)
        VALUES (@c, @r)
    ";

            ExecuteNonQuery(sql,
                new SqlParameter("@c", courseID),
                new SqlParameter("@r", requiredID));
        }

        public static void UpdatePrerequisite(int prereqID, int courseID, int requiredID)
        {
            string sql = @"
        UPDATE Prerequisite
        SET CourseID = @c, RequiredCourseID = @r
        WHERE PrerequisiteID = @id
    ";

            ExecuteNonQuery(sql,
                new SqlParameter("@id", prereqID),
                new SqlParameter("@c", courseID),
                new SqlParameter("@r", requiredID));
        }

        public static void DeletePrerequisite(int prereqID)
        {
            string sql = "DELETE FROM Prerequisite WHERE PrerequisiteID = @id";

            ExecuteNonQuery(sql,
                new SqlParameter("@id", prereqID));
        }


        public static DataTable SearchPrerequisites(string term)
        {
            string sql = @"
        SELECT 
            p.PrerequisiteID,
            p.CourseID,
            c.CourseCode + ' - ' + c.CourseName AS CourseName,
            p.RequiredCourseID,
            rc.CourseCode + ' - ' + rc.CourseName AS RequiredCourseName
        FROM Prerequisite p
        JOIN Course c ON p.CourseID = c.CourseID
        JOIN Course rc ON p.RequiredCourseID = rc.CourseID
        WHERE 
            c.CourseCode LIKE '%' + @term + '%' OR
            c.CourseName LIKE '%' + @term + '%' OR
            rc.CourseCode LIKE '%' + @term + '%' OR
            rc.CourseName LIKE '%' + @term + '%'
        ORDER BY c.CourseCode, rc.CourseCode
    ";

            return ExecuteDataTable(sql, new SqlParameter("@term", term));
        }

        public static DataTable GetSectionsForInstructor(int instructorID)
        {
            string sql = @"
        SELECT 
            cs.SectionID,
            cs.SectionNumber,
            cs.Day,
            cs.StartTime,
            cs.EndTime,
            c.CourseCode,
            c.CourseName,
            cl.Building + ' - ' + cl.RoomNumber AS RoomLabel
        FROM CourseSection cs
        JOIN Course c ON cs.CourseID = c.CourseID
        LEFT JOIN Classroom cl ON cs.ClassroomID = cl.ClassroomID
        WHERE cs.InstructorID = @InstructorID
        ORDER BY c.CourseCode, cs.SectionNumber";

            return ExecuteDataTable(sql, new SqlParameter("@InstructorID", instructorID));
        }


        public static DataTable GetEnrolledStudentsBySection(int sectionID)
        {
            string sql = @"
        SELECT 
            u.UserID,
            (u.FirstName + ' ' + u.LastName) AS StudentName,
            u.Email
        FROM Enrollment e
        JOIN Users u ON e.StudentID = u.UserID
        WHERE e.SectionID = @SectionID
        ORDER BY u.LastName, u.FirstName";

            return ExecuteDataTable(sql, new SqlParameter("@SectionID", sectionID));
        }

        public static DataTable GetStudentSchedule(int studentID)
        {
            string sql = @"
        SELECT 
            c.CourseCode,
            c.CourseName,
            cs.SectionNumber,
            cs.Day,
            cs.StartTime,
            cs.EndTime,
            cr.Building + ' - ' + cr.RoomNumber AS Room
        FROM Enrollment e
        JOIN CourseSection cs ON e.SectionID = cs.SectionID
        JOIN Course c ON cs.CourseID = c.CourseID
        LEFT JOIN Classroom cr ON cs.ClassroomID = cr.ClassroomID
        WHERE e.StudentID = @sid
        ORDER BY cs.Day, cs.StartTime;
    ";

            return ExecuteDataTable(sql, new SqlParameter("@sid", studentID));
        }


        public static int GetUserIDByEmail(string email)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserID FROM Users WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return -1;

                    return Convert.ToInt32(result);
                }
            }
        }


        public static string GetUserRoleByEmail(string email)
        {
            string sql = "SELECT URole FROM Users WHERE Email = @Email";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "";
            }
        }


    }
}
