<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import ContactForm from '../components/ContactForm.vue'
import { createContact, type ContactWriteRequest } from '../services/contactsApi'

const router = useRouter()
const loading = ref(false)
const error = ref('')

async function save(contact: ContactWriteRequest): Promise<void> {
  loading.value = true
  error.value = ''

  try {
    await createContact(contact)
    await router.replace('/contacts')
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível salvar o contato.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="page-content">
    <h1>Novo contato</h1>
    <ContactForm
      class="contact-form"
      submit-label="Salvar contato"
      :loading="loading"
      :error="error"
      @submit="save"
    />
  </main>
</template>
