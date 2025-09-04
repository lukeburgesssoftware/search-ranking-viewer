<script setup lang="ts">
defineProps<{
  label: string,
  disabled: boolean
}>()

const model = defineModel()
</script>

<template>
  <div class="text-box">
    <h3 class="label">
      {{ label }}
    </h3>
    <input :disabled="disabled" v-model="model" />
  </div>
</template>

<style scoped>
.text-box {
  padding: 15px;
}

.label {
  padding: 5px;
  padding-left: 20px;
}
</style>
