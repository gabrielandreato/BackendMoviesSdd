# Movie Catalog

## Objective
Allow a user to find movies in the catalog by title or genre and to see the full information of the movie they select.

## Functional Requirements
- The system must allow searching for movies by title, matching any movie whose title contains the informed text. *(PRD R04)*
- The system must allow searching for movies by genre. *(PRD R05)*
- The system must accept the two criteria informed together, returning only the movies that satisfy both. *(PRD R07)*
- The system must return every movie that matches the informed criteria, and an empty result when none matches. *(PRD R08)*
- The system must return the search result in pages, informing the total number of matching movies.
- The system must return the whole catalog, paged, when no criterion is informed.
- The system must identify each movie in the result with enough information for the user to recognize it and select it. *(PRD R09)*
- The system must return the complete information of a single movie selected by the user. *(PRD R10)*
- The system must inform the user when the selected movie does not exist in the catalog.

## Constraints
- Every movie has a title and at least one genre. *(PRD R01, R03)*
- A genre is always one of the catalog's known genres; the user cannot inform an arbitrary genre.
- Known genres: Action, Adventure, Animation, Comedy, Crime, Documentary, Drama, Family, Fantasy, Horror, Mystery, Romance, Science Fiction, Thriller, War, Western.
- Searching is case-insensitive and ignores leading and trailing blank space in the informed text.
- A movie is always identified by a value that never changes and is never reused.

## Acceptance Criteria
- Given a catalog containing "Gladiator", when the user searches by a partial text of the title such as `Glad`, then "Gladiator" is returned in the result.
- Given a catalog with movies, when the user searches by a genre, then only the movies of that genre are returned.
- Given a catalog with movies, when the user informs title and genre together, then only the movies satisfying both criteria are returned.
- Given a catalog with movies, when the user searches by a criterion no movie satisfies, then an empty result is returned and no error is reported.
- Given a search text in a different letter case from the stored title, when the user searches, then the matching movies are returned.
- Given more matching movies than fit in one page, when the user searches, then only one page of movies is returned together with the total number of matches.
- Given no criterion informed, when the user searches, then the first page of the whole catalog is returned.
- Given a genre value outside the known genres, when the user searches, then the system reports the criterion as invalid.
- Given a movie present in the catalog, when the user selects it, then its complete information is returned.
- Given an identifier that is not in the catalog, when the user selects it, then the system reports that the movie was not found.

## Out of Scope
- Actors and searching by actor name — delivered in the next feature (**Actors**), which will extend this one. *(PRD R02, R06)*
- Creating, updating, and deleting movies.
- Populating the catalog with initial data — no seed is delivered in this feature.
- Sorting and result ranking.
- Frontend, screens, and result presentation.

## Open Questions
- None open. Paging behavior (page size, defaults, limits) is a technical decision deferred to the DESIGN phase.
