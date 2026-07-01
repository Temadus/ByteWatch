# ByteWatch

ByteWatch is a cross-platform application built with .NET MAUI and ASP.NET Core that helps users keep track of their favorite movies, TV shows, anime, documentaries, and other watchable content.

The application allows users to record their watching progress, synchronize their data across devices, and share their progress with friends.

> **Project Status:** 🚧 In Development

---

## Features

### Current Goals

* Track movies
* Track TV shows
* Track episodes
* Save watching progress
* Support multiple devices
* Synchronize data through a Web API
* User accounts
* Friend system
* Statistics and analytics
* Search for community-created media
* Clean and modern user interface

---

## Planned Features

* Movie progress (minutes watched)
* Episode progress
* Season overview
* Favorites
* Watch history
* Recently watched
* Search and filtering
* Custom lists
* Ratings
* Reviews
* Notifications
* Dark and Light mode
* Offline support
* Cloud synchronization

---

## Technologies

### Frontend

* .NET MAUI
* C#
* MVVM
* CommunityToolkit.Mvvm

### Backend

* ASP.NET Core Web API
* Entity Framework Core
* SQL Database

### Development

* Visual Studio Code
* .NET SDK
* Git
* GitHub

---

## Project Structure

ByteWatch
│
├── ByteWatch
│   ├── App
│   ├── Api
│   └── Shared
│
├── tests
│
├── docs
│
├── assets
│
├── README.md
├── LICENSE
└── .gitignore
```

---

## Architecture

The solution consists of three projects:

### App

The cross-platform .NET MAUI application.

Responsible for:

* User Interface
* Navigation
* Local storage
* API communication

### Api

The ASP.NET Core Web API.

Responsible for:

* Authentication
* Database access
* User management
* Movie and series management
* Friend system
* Synchronization

### Shared

Contains classes shared between the application and the API.

Examples include:

* DTOs
* Enums
* Shared models
* Constants

---

## Contributing

This project is currently developed as a personal project.

Suggestions and feedback are always welcome.

---

## License

This project is licensed under the MIT License.

See the LICENSE file for more information.
