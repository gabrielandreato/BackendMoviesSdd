# Movie Catalog — Backend PRD

Backend of a web application that lets users search for movies and view detailed information about a selected movie.
Scope: backend only. Frontend, styling, and client-side state are out of scope.

## Requirements

| ID | Requirement |
| --- | --- |
| R01 | The system must keep a catalog of movies. |
| R02 | Each movie must be associated with one or more actors. |
| R03 | Each movie must be associated with one or more genres. |
| R04 | The system must allow searching for movies by title. |
| R05 | The system must allow searching for movies by genre. |
| R06 | The system must allow searching for movies by actor name. |
| R07 | The system must accept one or more search criteria combined in a single search. |
| R08 | The system must return every movie that matches the criteria, and an empty result when none matches. |
| R09 | A search result must carry enough information to identify each movie in a list. |
| R10 | The system must return the detailed information of a single selected movie, including its actors and genres. |

## Definitions

| Term | Meaning |
| --- | --- |
| Movie | An entry in the catalog, identified by its title, associated with one or more actors and one or more genres. |
| Actor | A person who takes part in one or more movies. |
| Genre | The category a movie belongs to, such as drama or comedy. |
| Search criterion | A value informed by the user to filter the catalog: title, genre, or actor name. |
| Search | The act of filtering the catalog using one or more criteria at the same time. |
| Search result | The list of movies matching the informed criteria, possibly empty. |
| Movie detail | The complete information of one movie, returned when the user selects it from a search result. |
