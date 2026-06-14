import { createRouter, createWebHistory } from 'vue-router'
import NewTransactionView from '../views/NewTransactionView.vue'
import HistoryView from '../views/HistoryView.vue'
import StatusView from '../views/StatusView.vue'

const routes = [
  { path: '/', redirect: '/new' },
  { path: '/new', name: 'New', component: NewTransactionView },
  { path: '/history', name: 'History', component: HistoryView },
  { path: '/status', name: 'Status', component: StatusView },
]

const router = createRouter({ history: createWebHistory(), routes })

export default router
