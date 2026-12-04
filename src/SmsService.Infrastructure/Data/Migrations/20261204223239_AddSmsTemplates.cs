using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmsService.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSmsTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SmsTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsTemplates", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SmsTemplates",
                columns: new[] { "Id", "Name", "Body" },
                values: new object[,]
                {
                    {
                        new Guid("725ced01-ab97-43bc-9ec8-9218ee1146e4"),
                        "Erinnerung",
                        "Guten Tag {Name}, bitte zahlen Sie bis zum {dueDate} den Betrag von {amount} für den Kredit {Creditnumber}. Freundliche Grüße, Vexcash"
                    },
                    {
                        new Guid("725ced02-ab97-43bc-9ec8-9218ee1146e4"),
                        "Mahnung",
                        "Guten Tag {Name}, für den Kredit {Creditnumber} sind noch {amount} offen. Bitte begleichen Sie den Betrag bis zum {dueDate}. Freundliche Grüße, Vexcash"
                    },
                    {
                        new Guid("725ced03-ab97-43bc-9ec8-9218ee1146e4"),
                        "Kündigung",
                        "Guten Tag {Name}, zu Ihrem Kredit {Creditnumber} liegt eine Kündigung vor. Bitte prüfen Sie das Schreiben und melden Sie sich bei uns. Freundliche Grüße, Vexcash"
                    }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SmsTemplates");
        }
    }
}
