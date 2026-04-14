This is a minimal React app that calls the Products API.
To run: create a React app with `npx create-react-app frontend` and replace src/App.js with the example.

Example fetch:
fetch('/api/products/health')
fetch('/api/products', { headers: { 'X-Api-Key': 'my-secret-key' } })
