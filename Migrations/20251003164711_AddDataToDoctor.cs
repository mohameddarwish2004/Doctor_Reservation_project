using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCproject.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToDoctor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Doctors (Name, SpecializationId, Image) values ('Stefanie Hunter', 'Cardiologist', 'Doctor1.jpg');insert into Doctors (Name, SpecializationId, Image) values ('Allegra Bambridge', 'Neurologist', 'Doctor2.jpg');insert into Doctors (Name, SpecializationId, Image) values ('Cleveland Shirer', 'Dermatologist', 'Doctor3.jpg');insert into Doctors (Name, SpecializationId, Image) values ('Kathleen Brodeau', 'Pediatrician', 'Doctor4.jpg');insert into Doctors (Name, SpecializationId, Image) values ('Jeane Jovis', 'Neurologist', 'Doctor5.jpg');insert into Doctors (Name, SpecializationId, Image) values ('Normie O''Hone', 'Orthopedic Surgeon', 'Doctor6.jpg');");

        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Doctors");

        }
    }
}
