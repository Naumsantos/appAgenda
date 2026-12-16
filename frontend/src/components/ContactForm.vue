<script setup lang="ts">
import { reactive, watch } from 'vue'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Message from 'primevue/message'
import type { ContactWriteRequest } from '../services/contactsApi'

const props = defineProps<{
  loading: boolean
  submitLabel: string
  error?: string
  initialValues?: ContactWriteRequest
}>()
const emit = defineEmits<{
  submit: [contact: ContactWriteRequest]
}>()
const form = reactive<ContactWriteRequest>({
  name: '',
  emails: [''],
  phones: [''],
})

watch(
  () => props.initialValues,
  (initialValues) => {
    form.name = initialValues?.name ?? ''
    form.emails = initialValues?.emails.length ? [...initialValues.emails] : ['']
    form.phones = initialValues?.phones.length ? [...initialValues.phones] : ['']
  },
  { immediate: true, deep: true },
)

function submit(): void {
  emit('submit', {
    name: form.name,
    emails: [...form.emails],
    phones: [...form.phones],
  })
}
</script>

<template>
  <form class="contact-form" @submit.prevent="submit">
    <Message v-if="error" severity="error" :closable="false">{{ error }}</Message>

    <label for="contact-name">Nome</label>
    <InputText id="contact-name" v-model="form.name" autocomplete="name" required />

    <fieldset>
      <legend>E-mails</legend>
      <div v-for="index in form.emails.length" :key="index" class="contact-value-row">
        <InputText
          v-model="form.emails[index - 1]"
          :id="`contact-email-${index - 1}`"
          :aria-label="`E-mail ${index}`"
          type="email"
          autocomplete="email"
        />
        <Button
          type="button"
          label="Remover"
          severity="secondary"
          @click="form.emails.splice(index, 1)"
        />
      </div>
      <Button
        type="button"
        label="Adicionar e-mail"
        severity="secondary"
        @click="form.emails.push('')"
      />
    </fieldset>

    <fieldset>
      <legend>Telefones</legend>
      <div v-for="index in form.phones.length" :key="index" class="contact-value-row">
        <InputText
          v-model="form.phones[index - 1]"
          :id="`contact-phone-${index - 1}`"
          :aria-label="`Telefone ${index}`"
          type="tel"
          autocomplete="tel"
        />
        <Button
          type="button"
          label="Remover"
          severity="secondary"
          @click="form.phones.splice(index, 1)"
        />
      </div>
      <Button
        type="button"
        label="Adicionar telefone"
        severity="secondary"
        @click="form.phones.push('')"
      />
    </fieldset>

    <Button type="submit" :label="submitLabel" :loading="loading" />
  </form>
</template>
