using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduHome.Migrations
{
    /// <inheritdoc />
    public partial class baseentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Tags");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Tags");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Hobbies");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Hobbies");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "CourseFeatures");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "CourseFeatures");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CrearAt",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Blogs");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Teachers",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Teachers",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Tags",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Tags",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Sliders",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Sliders",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Skills",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Skills",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Hobbies",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Hobbies",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Events",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Events",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Courses",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Courses",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "CourseFeatures",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "CourseFeatures",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Categories",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Categories",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "Blogs",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsDelete",
                table: "Blogs",
                newName: "IsDeleted");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Teachers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Teachers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Tags",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Tags",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Sliders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Sliders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Skills",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Skills",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Hobbies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Hobbies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Events",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Events",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Courses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Courses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "CourseFeatures",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "CourseFeatures",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Categories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Categories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Blogs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Blogs",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Tags");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Tags");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Hobbies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Hobbies");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "CourseFeatures");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "CourseFeatures");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Blogs");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Teachers",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Teachers",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Tags",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Tags",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Sliders",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Sliders",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Skills",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Skills",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Hobbies",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Hobbies",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Events",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Events",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Courses",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Courses",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "CourseFeatures",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "CourseFeatures",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Categories",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Categories",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Blogs",
                newName: "IsDelete");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Blogs",
                newName: "UpdateAt");

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Teachers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Teachers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Tags",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Tags",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Sliders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Sliders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Skills",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Skills",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Hobbies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Hobbies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Courses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Courses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "CourseFeatures",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "CourseFeatures",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Categories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Categories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CrearAt",
                table: "Blogs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Blogs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
