<template>
    <div id="app" class="min-h-screen bg-gray-50">
        <header class="bg-white shadow-sm border-b">

            <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                <div class="flex justify-between items-center py-6">
                    <div class="flex items-center">
                        <h1 class="text-2xl font-bold text-gray-900">InfoTrack Search Ranking</h1>
                        <span class="ml-2 text-sm text-gray-500">Google Position Tracker</span>
                    </div>
                    <div class="text-sm text-gray-600">
                        Track your website's position in Google search results
                    </div>
                </div>
            </div>
        </header>

        <main class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <!-- Tab Navigation -->
            <div class="mb-8">
                <nav class="flex space-x-8">
                    <button @click="activeTab = 'search'"
                        :class="{ 'border-blue-500 text-blue-600': activeTab === 'search', 'border-transparent text-gray-500': activeTab !== 'search' }"
                        class="py-2 px-1 border-b-2 font-medium text-sm hover:text-gray-700 hover:border-gray-300">
                        Search Ranking
                    </button>
                </nav>
            </div>

            <!-- Search Tab Content -->
            <div v-if="activeTab === 'search'" class="grid grid-cols-1 lg:grid-cols-3 gap-8">
                <!-- Search Form -->
                <div class="lg:col-span-1">
                    <SearchForm @search="handleSearch" :loading="searching" />
                </div>

                <!-- Results and Dashboard -->
                <div class="lg:col-span-2 space-y-8">
                    <!-- Current Search Result -->
                    <SearchResult v-if="currentResult" :result="currentResult" />

                    <!-- Search History Dashboard -->
                    <SearchDashboard :history="searchHistory" :loading="loadingHistory" @refresh="loadSearchHistory" />
                </div>
            </div>

            <!-- JA3 Manager Tab Content -->
            <div v-if="activeTab === 'ja3'">
                <JA3Manager />
            </div>
        </main>
    </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import SearchForm from '@/components/SearchForm.vue'
import SearchResult from '@/components/SearchResult.vue'
import SearchDashboard from '@/components/SearchDashboard.vue'
import { searchApi } from '@/services/api'
import type { SearchResult as SearchResultType, SearchHistory } from '@/types/api'

const activeTab = ref('search')
const searching = ref(false)
const loadingHistory = ref(false)
const currentResult = ref<SearchResultType | null>(null)
const searchHistory = ref<SearchHistory[]>([])

const extractingCookies = ref(false)

const windowSessionStorage = ref(window.sessionStorage)

console.log(windowSessionStorage.value)


const handleSearch = async (searchData: { searchPhrase: string; targetUrl: string; fingerprint?: any; useBrowserFetch?: boolean }) => {
    try {
        searching.value = true
        currentResult.value = null

        const result = await searchApi.search(searchData.searchPhrase, searchData.targetUrl)
        currentResult.value = result

        // Refresh history after search
        await loadSearchHistory()
    } catch (error) {
        console.error('Search failed:', error)
        // Handle error - you might want to show a toast or error message
    } finally {
        searching.value = false
    }
}

const loadSearchHistory = async () => {
    try {
        loadingHistory.value = true
        const history = await searchApi.getHistory()
        searchHistory.value = history
    } catch (error) {
        console.error('Failed to load search history:', error)
    } finally {
        loadingHistory.value = false
    }
}

onMounted(() => {
    loadSearchHistory()
})
</script>