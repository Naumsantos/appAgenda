import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/authStore'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/contacts' },
    { path: '/login', name: 'login', component: () => import('../views/LoginView.vue') },
    { path: '/register', name: 'register', component: () => import('../views/RegisterView.vue') },
    {
      path: '/contacts/new',
      name: 'contact-create',
      component: () => import('../views/NewContactView.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/contacts/deleted',
      name: 'contacts-deleted',
      component: () => import('../views/DeletedContactsView.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/contacts/:contactId/edit',
      name: 'contact-edit',
      component: () => import('../views/EditContactView.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/contacts',
      name: 'contacts',
      component: () => import('../views/ContactListView.vue'),
      meta: { requiresAuth: true },
    },
    { path: '/:pathMatch(.*)*', redirect: '/contacts' },
  ],
})

router.beforeEach((to) => {
  const authStore = useAuthStore()
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }
  if ((to.name === 'login' || to.name === 'register') && authStore.isAuthenticated) {
    return { name: 'contacts' }
  }
})

export default router
