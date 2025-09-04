# Search Ranking Viewer

## Prerequisits

- [.NET 8.0](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [node](https://nodejs.org/en/download) version 20.19.0 or greater
- [Google Chrome](https://www.google.com/intl/en_uk/chrome/) web browser

## Project Overview

This project consists of two main directories: `client` and `server`. The `client` directory contains a Vue.js web app. The `server` directory contains an ASP.NET WebAPI application, as well as a unit test project.

The client is a simple single-page-application.

The server uses selenium to automate Google Chrome to get the search page and scrape it for the given URL.

## Back-End Project Setup

In a terminal run the following commands:
```sh
cd server/SearchScraper
dotnet build
```

### Run the server

```sh
dotnet run
```
This will start a server at `http://localhost:5089`.

### Run tests

```sh
dotnet test
```

## Front-End Project Setup

In a separate terminal, run the following commands:
```sh
cd client/SearchResultsViewer
npm install
```

### Compile and Hot-Reload for Development

```sh
npm run dev
```
Then open a browser at `http://localhost:5173` to view the application.

### Type-Check, Compile and Minify for Production

```sh
npm run build
```

### Lint with [ESLint](https://eslint.org/)

```sh
npm run lint
```