<script setup lang="ts">
import { ref, computed } from 'vue'
import TextInput from './TextInput.vue'

defineProps<{ title: string }>()

const apiUrl = "http://localhost:5089" // TODO: move this URL into a config file
const searchTerms = ref('')
const url = ref('')
const results = ref('')
const hideText = ref(true)
const hideNotFoundText = ref(true)
const disableInputs = ref(false)
const disableBtn = computed(() => !(searchTerms.value && url.value) || disableInputs.value)

const sendRequest = async () => {
  // hide results text and disable inputs whilst waiting for response
  hideText.value = true
  hideNotFoundText.value = true
  disableInputs.value = true

  const params = new URLSearchParams({
    query: searchTerms.value,
    url: url.value
  })
  const response = await fetch(`${apiUrl}/pageranks?${params.toString()}`)
  results.value = await response.text()

  // show text and enable inputs
  if (results.value === "0") {
    hideNotFoundText.value = false
  } else {
    hideText.value = false
  }
  disableInputs.value = false
}
</script>

<template>
  <div class="heading">
    <h1 class="green">{{ title }}</h1>
  </div>
  <TextInput label="Search Term:" :disabled="disableInputs" v-model="searchTerms" />
  <TextInput label="Url:" :disabled="disableInputs" v-model="url" />
  <div class="search-button">
    <button :disabled="disableBtn" @click="sendRequest">Search</button>
  </div>
  <div class="results" :hidden="hideText">
    <div class="results-text">this website is ranked at:</div>
    <div>{{ results }}</div>
  </div>
  <div class="results" :hidden="hideNotFoundText">
    <div class="results-text">website not found in the first 100 results</div>
  </div>
</template>

<style scoped>
h1 {
  font-weight: 500;
  font-size: 2.6rem;
  top: -10px;
}

.heading {
  text-align: center;
  margin-bottom: -20px;
}

.results {
  text-align: center;
  padding: 30px;
  font-weight: 500;
  font-size: 2.6rem;
}

.results-text {
  font-size: 1.8rem;
}

.search-button {
  text-align: center;
  padding-top: 15px;
}
</style>
