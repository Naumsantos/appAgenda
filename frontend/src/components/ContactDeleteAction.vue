<script setup lang="ts">
import { ref } from 'vue'
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import Message from 'primevue/message'
import { deleteContact } from '../services/contactsApi'

const props = defineProps<{
  contactId: string
}>()
const emit = defineEmits<{
  deleted: []
}>()
const visible = ref(false)
const loading = ref(false)
const error = ref('')

async function confirmDelete(): Promise<void> {
  loading.value = true
  error.value = ''
  try {
    await deleteContact(props.contactId)
    visible.value = false
    emit('deleted')
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Não foi possível excluir o contato.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <Button
    type="button"
    label="Excluir"
    severity="danger"
    @click="visible = true"
  />
  <Dialog v-model:visible="visible" modal header="Excluir contato">
    <p>Deseja excluir este contato? Ele poderá ser restaurado depois.</p>
    <Message v-if="error" severity="error" :closable="false">{{ error }}</Message>
    <div class="dialog-actions">
      <Button
        type="button"
        label="Cancelar"
        severity="secondary"
        @click="visible = false"
      />
      <Button
        type="button"
        label="Confirmar exclusão"
        severity="danger"
        :loading="loading"
        @click="confirmDelete"
      />
    </div>
  </Dialog>
</template>
