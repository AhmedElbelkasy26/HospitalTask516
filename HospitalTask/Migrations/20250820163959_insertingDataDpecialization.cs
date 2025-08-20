using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalTask.Migrations
{
    /// <inheritdoc />
    public partial class insertingDataDpecialization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Specializations (Name) VALUES('Cardiology'),  \r\n  ('Dermatology'),('Neurology'),('Pediatrics'), \r\n  ('Orthopedics'),('General Surgery'),('Ophthalmology'),\r\n   ('Psychiatry'),('Oncology'),('Endocrinology'),  \r\n ('Gastroenterology'),('Pulmonology'),('Urology'),  \r\n ('Rheumatology'),('Nephrology');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("truncate table Specializations");
        }
    }
}
