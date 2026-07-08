using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderManagement.Api.Migrations
{
    public partial class AddReportFunctions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION get_birthday_completed_orders()
                RETURNS TABLE (
                    "ClientId" integer,
                    "FirstName" text,
                    "LastName" text,
                    "TotalAmount" numeric
                )
                LANGUAGE sql
                AS $$
                    SELECT
                        c."Id" AS "ClientId",
                        c."FirstName"::text AS "FirstName",
                        c."LastName"::text AS "LastName",
                        COALESCE(SUM(o."Amount"), 0) AS "TotalAmount"
                    FROM "Clients" c
                    JOIN "Orders" o ON o."ClientId" = c."Id"
                    WHERE o."Status" = 2
                      AND EXTRACT(MONTH FROM o."OrderDateTime") = EXTRACT(MONTH FROM c."BirthDate")
                      AND EXTRACT(DAY FROM o."OrderDateTime") = EXTRACT(DAY FROM c."BirthDate")
                    GROUP BY c."Id", c."FirstName", c."LastName";
                $$;
            """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION get_hourly_average_check()
                RETURNS TABLE (
                    "Hour" integer,
                    "AverageCheck" numeric
                )
                LANGUAGE sql
                AS $$
                    SELECT
                        h.hour AS "Hour",
                        COALESCE(AVG(o."Amount"), 0) AS "AverageCheck"
                    FROM generate_series(0, 23) AS h(hour)
                    LEFT JOIN "Orders" o
                        ON EXTRACT(HOUR FROM o."OrderDateTime") = h.hour
                       AND o."Status" = 2
                    GROUP BY h.hour
                    ORDER BY h.hour DESC;
                $$;
            """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS get_birthday_completed_orders();
            """);

            migrationBuilder.Sql("""
                DROP FUNCTION IF EXISTS get_hourly_average_check();
            """);
        }
    }
}