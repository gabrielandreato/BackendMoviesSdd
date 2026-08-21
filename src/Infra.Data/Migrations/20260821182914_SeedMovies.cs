using System;
using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedMovies : Migration
    {
        private static readonly Guid[] MovieIds =
        [
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000001"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000002"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000003"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000004"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000005"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000006"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000007"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000008"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000009"),
            Guid.Parse("9e2f6f2a-2f3b-4b1a-9f0a-000000000010"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Movies",
                columns: ["Id", "Title", "Synopsis", "ReleaseYear", "DurationInMinutes", "Genre"],
                values: new object[,]
                {
                    { MovieIds[0], "Gladiator", "A betrayed Roman general fights his way back to avenge his family.", 2000, 155, (int)Domain.Enums.MovieGenre.Action },
                    { MovieIds[1], "The Shawshank Redemption", "Two imprisoned men bond over years, finding solace and redemption.", 1994, 142, (int)Domain.Enums.MovieGenre.Drama },
                    { MovieIds[2], "Toy Story", "A cowboy doll feels threatened when a new spaceman toy arrives.", 1995, 81, (int)Domain.Enums.MovieGenre.Animation },
                    { MovieIds[3], "The Hangover", "Three friends wake up with no memory of the night before a wedding.", 2009, 100, (int)Domain.Enums.MovieGenre.Comedy },
                    { MovieIds[4], "Se7en", "Two detectives hunt a serial killer who uses the seven deadly sins.", 1995, 127, (int)Domain.Enums.MovieGenre.Crime },
                    { MovieIds[5], "March of the Penguins", "A documentary following the yearly journey of emperor penguins.", 2005, 80, (int)Domain.Enums.MovieGenre.Documentary },
                    { MovieIds[6], "Interstellar", "A team of explorers travels through a wormhole to save humanity.", 2014, 169, (int)Domain.Enums.MovieGenre.ScienceFiction },
                    { MovieIds[7], "It", "A group of children face a shape-shifting evil in their town.", 2017, 135, (int)Domain.Enums.MovieGenre.Horror },
                    { MovieIds[8], "The Notebook", "A poor man falls in love with a rich woman in the 1940s.", 2004, 123, (int)Domain.Enums.MovieGenre.Romance },
                    { MovieIds[9], "Mad Max: Fury Road", "A woman rebels against a tyrant in a post-apocalyptic wasteland.", 2015, 120, (int)Domain.Enums.MovieGenre.Action },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValues: MovieIds.Cast<object>().ToArray());
        }
    }
}
