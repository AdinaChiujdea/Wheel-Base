using System;
using System.Data.SqlClient;

namespace Atestat
{
    internal static class Db
    {
        private const string DatabaseName = "CarRentaldb";

        private const string ServerPart =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;";

        private const string SchemaSql = @"
IF OBJECT_ID(N'dbo.CarTbl', N'U') IS NULL
CREATE TABLE dbo.CarTbl (
    RegNum    VARCHAR(50) NOT NULL PRIMARY KEY,
    Brand     VARCHAR(50) NOT NULL,
    Model     VARCHAR(50) NOT NULL,
    Available VARCHAR(3)  NOT NULL,
    Price     INT         NOT NULL
);

IF OBJECT_ID(N'dbo.CustomerTbl', N'U') IS NULL
CREATE TABLE dbo.CustomerTbl (
    CustId   INT          NOT NULL PRIMARY KEY,
    CustName VARCHAR(50)  NOT NULL,
    CustAdd  VARCHAR(100) NOT NULL,
    Phone    VARCHAR(20)  NOT NULL
);

IF OBJECT_ID(N'dbo.RentalTbl', N'U') IS NULL
CREATE TABLE dbo.RentalTbl (
    RentId     INT         NOT NULL PRIMARY KEY,
    CarReg     VARCHAR(50) NOT NULL,
    CustName   VARCHAR(50) NOT NULL,
    RentDate   DATETIME    NOT NULL,
    ReturnDate DATETIME    NOT NULL,
    RentFee    INT         NOT NULL
);

IF OBJECT_ID(N'dbo.ReturnTbl', N'U') IS NULL
CREATE TABLE dbo.ReturnTbl (
    ReturnId   INT         NOT NULL PRIMARY KEY,
    CarReg     VARCHAR(50) NOT NULL,
    CustName   VARCHAR(50) NOT NULL,
    ReturnDate DATETIME    NOT NULL,
    Delay      INT         NOT NULL,
    Fees       INT         NOT NULL
);

IF OBJECT_ID(N'dbo.UserTbl', N'U') IS NULL
CREATE TABLE dbo.UserTbl (
    Id    INT          NOT NULL PRIMARY KEY,
    Uname VARCHAR(50)  NOT NULL UNIQUE,
    Upass VARCHAR(200) NOT NULL
);";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ServerPart + "Initial Catalog=" + DatabaseName + ";");
        }

        // Creeaza baza de date, tabelele si un utilizator implicit (admin / admin123), daca nu exista.
        public static void EnsureCreated()
        {
            using (SqlConnection master = new SqlConnection(ServerPart + "Initial Catalog=master;"))
            {
                master.Open();
                string createDb = "IF DB_ID('" + DatabaseName + "') IS NULL CREATE DATABASE [" + DatabaseName + "]";
                using (SqlCommand cmd = new SqlCommand(createDb, master))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            using (SqlConnection con = CreateConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(SchemaSql, con))
                {
                    cmd.ExecuteNonQuery();
                }

                int users;
                using (SqlCommand count = new SqlCommand("SELECT COUNT(*) FROM UserTbl", con))
                {
                    users = (int)count.ExecuteScalar();
                }

                if (users == 0)
                {
                    using (SqlCommand insert = new SqlCommand(
                        "INSERT INTO UserTbl (Id, Uname, Upass) VALUES (@Id, @Uname, @Upass)", con))
                    {
                        insert.Parameters.AddWithValue("@Id", 1);
                        insert.Parameters.AddWithValue("@Uname", "admin");
                        insert.Parameters.AddWithValue("@Upass", PasswordHasher.Hash("admin123"));
                        insert.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
