# ETicketingSystem Frontend (React JSX)

This project is a Vite + React (JSX) frontend for the E-Ticketing backend.

## Features

- Display available ticket types from API
- Select ticket, quantity, and payment method
- Submit checkout request
- Show success transaction details
- Show API error messages

## Prerequisites

- Node.js 18+ (or latest LTS)
- Backend API running (`ETicketingSystem.API`)

## API URL

The frontend currently points to:

- `https://localhost:7018`

If your API runs on a different URL/port, update `API_BASE_URL` in `src/App.jsx`.

## Run locally

```bash
cd ETicketingSystem.Frontend
npm install
npm run dev
```

Open the URL shown in terminal (usually `http://localhost:5173`).

## Build

```bash
npm run build
```

## Notes

- Ensure backend CORS allows frontend origin (`http://localhost:5173`).
- If checkout fails with enum conversion error, confirm API is restarted after enum JSON converter changes.
# React + Vite

This template provides a minimal setup to get React working in Vite with HMR and some ESLint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and [`typescript-eslint`](https://typescript-eslint.io) in your project.
