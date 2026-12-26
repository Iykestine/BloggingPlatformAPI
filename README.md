# \# Blogging Platform API

# 

# A RESTful API for managing blog posts through basic CRUD (Create, Read, Update, and Delete) operations, with support for searching posts by title, content, or category.

# 

# This project is based on the \[Personal Blogging Platform API](https://roadmap.sh/projects/blogging-platform-api) project idea from \[roadmap.sh](https://roadmap.sh/).

# 

# \## Project Overview

# 

# Built with ASP.NET Core Web API, the application follows a \*\*Monolithic Architecture\*\* and uses the \*\*Controller-Service-Repository Pattern\*\* to separate request handling, business logic, and data access.

# 

# \## Technologies Used

# 

# \- \*\*Programming Language:\*\* \[C#](https://learn.microsoft.com/en-us/dotnet/csharp/)

# \- \*\*Framework:\*\* \[ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/)

# \- \*\*Architecture:\*\* Monolithic Architecture

# \- \*\*Design Pattern:\*\* Controller-Service-Repository Pattern

# \- \*\*API Documentation:\*\* Swagger / OpenAPI

# \- \*\*Data Validation:\*\* ASP.NET Core Model Validation

# 

# \## Features

# 

# \- Create, retrieve, update, and delete blog posts.

# \- Retrieve all blog posts or a single post by ID.

# \- Search posts by title, content, or category using an optional search term.

# \- Validate incoming requests and handle errors appropriately.

# \- Return appropriate HTTP status codes.

# 

# \## API Endpoints

# 

# | Method | Endpoint | Description |

# |---|---|---|

# | POST | `/api/BloggingPlatform/blogPosts` | Create a blog post |

# | PUT | `/api/BloggingPlatform/{blogPostId}` | Update a blog post |

# | DELETE | `/api/BloggingPlatform/{blogPostId}` | Delete a blog post |

# | GET | `/api/BloggingPlatform/{blogPostId}` | Retrieve a blog post by ID |

# | GET | `/api/BloggingPlatform/blogPosts` | Retrieve all blog posts or filter by search term |

# 

# \### Search Blog Posts

# 

# The GET-all endpoint accepts an optional `term` query parameter.

# 

# \- Omit the parameter to retrieve all blog posts.

# \- Supply a search term to perform a case-insensitive wildcard (contains) search across the title, content, and category fields.

# \- Search terms must not exceed 100 characters.

# \- Returns an empty list if no matching posts are found.

# 

# \*\*Example:\*\*

# 

# ```http

# GET /api/BloggingPlatform/blogPosts?term=tech

# ```

# 

# \## Getting Started

# 

# \### Prerequisites

# 

# \- \[.NET SDK](https://dotnet.microsoft.com/download) (version compatible with the project).

# \- A database supported by the application's data-access implementation.

# 

# \### Setup

# 

# 1\. Clone the repository:

# 

# &#x20;  ```bash

# &#x20;  git clone https://github.com/Iykestine/BloggingPlatformAPI.git

# &#x20;  cd BloggingPlatformAPI

# &#x20;  ```

# 

# 2\. Configure your database connection in `appsettings.json`.

# 

# 3\. Restore dependencies:

# 

# &#x20;  ```bash

# &#x20;  dotnet restore

# &#x20;  ```

# 

# 4\. Run the application:

# 

# &#x20;  ```bash

# &#x20;  dotnet run

# &#x20;  ```

# 

# 5\. Access Swagger UI:

# 

# &#x20;  ```text

# &#x20;  https://localhost:7019/swagger/index.html

# &#x20;  ```

# 

# &#x20;  \*Replace the port if your application uses a different one.\*

# 

# \## Contribution

# 

# If you find any issues or have suggestions for improvement, feel free to open an issue or submit a pull request.

# 

# \## License

# 

# This project is licensed under the \[MIT License](./LICENSE).

