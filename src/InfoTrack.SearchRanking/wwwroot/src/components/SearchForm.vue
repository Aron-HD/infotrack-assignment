<template>
    <div class="card p-6">
        <h2 class="text-xl font-semibold text-gray-900 mb-6">Search Ranking</h2>

        <form @submit.prevent="onSubmit" class="space-y-4">
            <div>
                <label for="searchPhrase" class="block text-sm font-medium text-gray-700 mb-2">
                    Search Phrase
                </label>
                <input id="searchPhrase" v-model="form.searchPhrase" type="text"
                    placeholder="e.g., land registry searches" class="input" :disabled="loading" required />
                <p class="mt-1 text-sm text-gray-500">
                    Enter the search term you want to track
                </p>
            </div>

            <div>
                <label for="targetUrl" class="block text-sm font-medium text-gray-700 mb-2">
                    Target URL
                </label>
                <input id="targetUrl" v-model="form.targetUrl" type="url" placeholder="e.g., www.infotrack.co.uk"
                    class="input" :disabled="loading" required />
                <p class="mt-1 text-sm text-gray-500">
                    The website URL to find in search results
                </p>
            </div>

            <button type="submit" :disabled="loading || !isFormValid"
                class="w-full btn-primary disabled:opacity-50 disabled:cursor-not-allowed">
                <span v-if="loading" class="flex items-center justify-center">
                    <svg class="animate-spin -ml-1 mr-3 h-5 w-5 text-white" fill="none" viewBox="0 0 24 24">
                        <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
                        <path class="opacity-75" fill="currentColor"
                            d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z" />
                    </svg>
                    Searching Google...
                </span>
                <span v-else>
                    🔍 Search Google Rankings
                </span>
            </button>
        </form>

        <!-- Quick presets -->
        <div class="mt-6 pt-6 border-t border-gray-200">
            <h3 class="text-sm font-medium text-gray-700 mb-3">Quick Presets</h3>
            <div class="space-y-2">
                <button @click="loadPreset('land registry searches', 'https://www.infotrack.co.uk')"
                    class="w-full text-left px-3 py-2 text-sm bg-gray-50 hover:bg-gray-100 rounded-md transition-colors"
                    :disabled="loading">
                    <div class="font-medium">Land Registry Searches</div>
                    <div class="text-gray-500">InfoTrack UK</div>
                </button>
                <button @click="loadPreset('land registry searches', 'https://www.gov.uk')"
                    class="w-full text-left px-3 py-2 text-sm bg-gray-50 hover:bg-gray-100 rounded-md transition-colors"
                    :disabled="loading">
                    <div class="font-medium">Land Registry Searches</div>
                    <div class="text-gray-500">InfoTrack UK</div>
                </button>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'


const emit = defineEmits<{
    search: [data: { searchPhrase: string; targetUrl: string; }]
}>()

const props = defineProps<{
    loading: boolean
}>()

const form = ref({
    searchPhrase: '',
    targetUrl: ''
})

const isFormValid = computed(() => {
    return form.value.searchPhrase.trim().length > 0 &&
        form.value.targetUrl.trim().length > 0 &&
        form.value.targetUrl.includes('.')
})

const onSubmit = () => {
    if (!isFormValid.value || props.loading) return

    emit('search', {
        searchPhrase: form.value.searchPhrase.trim(),
        targetUrl: form.value.targetUrl.trim()
    })
}

const loadPreset = (searchPhrase: string, targetUrl: string) => {
    form.value.searchPhrase = searchPhrase
    form.value.targetUrl = targetUrl
}

onMounted(() => {
    // Load default values
    form.value.searchPhrase = 'land registry searches'
    form.value.targetUrl = 'https://www.infotrack.co.uk'
})
</script>
