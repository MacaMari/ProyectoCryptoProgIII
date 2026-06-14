# Crypto Frontend

Frontend minimal en Vue 3 (Composition API + `<script setup>`) listo para conectar con la API local en `https://localhost:7104/transactions`.

Archivos principales:

- `src/services/api.js` — define `API_URL` y funciones `getAllTransactions`, `getTransactionById`, `createTransaction`, `patchTransaction`, `deleteTransaction`, `getStatus`.
- `src/components/TransactionForm.vue` — formulario para alta de compra/venta.
- `src/components/TransactionsList.vue` — listado con Ver/Editar/Borrar.
- `src/components/TransactionModal.vue` — modal para ver/editar.
- `src/components/StatusView.vue` — vista de estado actual.

Instalación y ejecución (en Windows PowerShell):

```powershell
npm install
npm run dev
```

Notas:
- El backend debe estar corriendo en `https://localhost:7104` con los endpoints descritos.
- Tailwind ya está configurado; si no instalas dependencias, los estilos no se aplicarán.
