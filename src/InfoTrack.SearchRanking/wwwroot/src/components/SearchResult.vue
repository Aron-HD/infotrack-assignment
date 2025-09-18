<template>
  <div class="card p-6">
    <div class="flex items-start justify-between mb-4">
      <h2 class="text-xl font-semibold text-gray-900">Search Results</h2>
      <div class="flex items-center space-x-2">
        <span v-if="result.isSuccess" class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
          ✓ Success
        </span>
        <span v-else class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-800">
          ✗ Failed
        </span>
      </div>
    </div>

    <!-- Search Query Info -->
    <div class="bg-gray-50 rounded-lg p-4 mb-6">
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
        <div>
          <div class="text-sm font-medium text-gray-500">Search Phrase</div>
          <div class="text-lg font-semibold text-gray-900">"{{ result.searchPhrase }}"</div>
        </div>
        <div>
          <div class="text-sm font-medium text-gray-500">Target URL</div>
          <div class="text-lg font-semibold text-gray-900">{{ result.targetUrl }}</div>
        </div>
      </div>
    </div>

    <!-- Results -->
    <div v-if="result.isSuccess">
      <!-- Positions Found -->
      <div class="mb-6">
        <h3 class="text-lg font-medium text-gray-900 mb-3">Positions Found</h3>
        <div v-if="positionsList.length > 0" class="space-y-3">
          <div class="flex items-center space-x-4">
            <div class="text-3xl font-bold text-green-600">
              {{ positionsList.length }} 
              <span class="text-sm font-normal text-gray-500">
                {{ positionsList.length === 1 ? 'position' : 'positions' }}
              </span>
            </div>
          </div>
          
          <div class="flex flex-wrap gap-2">
            <span 
              v-for="position in positionsList" 
              :key="position"
              :class="getPositionBadgeClass(position)"
              class="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium"
            >
              #{{ position }}
            </span>
          </div>

          <!-- Best Position Highlight -->
          <div v-if="bestPosition" class="bg-green-50 border border-green-200 rounded-lg p-4">
            <div class="flex items-center">
              <div class="flex-shrink-0">
                <svg class="h-5 w-5 text-green-400" fill="currentColor" viewBox="0 0 20 20">
                  <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd"/>
                </svg>
              </div>
              <div class="ml-3">
                <h4 class="text-sm font-medium text-green-800">
                  Best Position: #{{ bestPosition }}
                </h4>
                <p class="text-sm text-green-700">
                  {{ getBestPositionMessage(bestPosition) }}
                </p>
              </div>
            </div>
          </div>
        </div>
        
        <div v-else class="bg-yellow-50 border border-yellow-200 rounded-lg p-4">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <svg class="h-5 w-5 text-yellow-400" fill="currentColor" viewBox="0 0 20 20">
                <path fill-rule="evenodd" d="M8.257 3.099c.765-1.36 2.722-1.36 3.486 0l5.58 9.92c.75 1.334-.213 2.98-1.742 2.98H4.42c-1.53 0-2.493-1.646-1.743-2.98l5.58-9.92zM11 13a1 1 0 11-2 0 1 1 0 012 0zm-1-8a1 1 0 00-1 1v3a1 1 0 002 0V6a1 1 0 00-1-1z" clip-rule="evenodd"/>
              </svg>
            </div>
            <div class="ml-3">
              <h4 class="text-sm font-medium text-yellow-800">
                Not Found in Top 100
              </h4>
              <p class="text-sm text-yellow-700">
                The target URL was not found in the first 100 Google search results.
              </p>
            </div>
          </div>
        </div>
      </div>

      <!-- Search Stats -->
      <div class="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-6">
        <div class="bg-blue-50 rounded-lg p-4">
          <div class="text-2xl font-bold text-blue-600">{{ result.totalResultsProcessed }}</div>
          <div class="text-sm text-blue-800">Results Processed</div>
        </div>
        <div class="bg-purple-50 rounded-lg p-4">
          <div class="text-2xl font-bold text-purple-600">{{ formatDate(result.searchDate) }}</div>
          <div class="text-sm text-purple-800">Search Time</div>
        </div>
        <div class="bg-green-50 rounded-lg p-4">
          <div class="text-2xl font-bold text-green-600">{{ getSearchDuration() }}</div>
          <div class="text-sm text-green-800">Duration</div>
        </div>
      </div>
    </div>

    <!-- Error State -->
    <div v-else class="bg-red-50 border border-red-200 rounded-lg p-4">
      <div class="flex items-start">
        <div class="flex-shrink-0">
          <svg class="h-5 w-5 text-red-400" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clip-rule="evenodd"/>
          </svg>
        </div>
        <div class="ml-3">
          <h3 class="text-sm font-medium text-red-800">Search Failed</h3>
          <div class="mt-2 text-sm text-red-700">
            {{ result.errorMessage || 'An unexpected error occurred during the search.' }}
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { SearchResult } from '@/types/api'

const props = defineProps<{
  result: SearchResult
}>()

const positionsList = computed(() => {
  if (!props.result.positions || props.result.positions === '0') {
    return []
  }
  return props.result.positions.split(',').map(p => parseInt(p.trim())).filter(p => !isNaN(p) && p > 0)
})

const bestPosition = computed(() => {
  if (positionsList.value.length === 0) return null
  return Math.min(...positionsList.value)
})

const getPositionBadgeClass = (position: number) => {
  if (position <= 3) return 'bg-green-100 text-green-800'
  if (position <= 10) return 'bg-yellow-100 text-yellow-800'
  if (position <= 20) return 'bg-orange-100 text-orange-800'
  return 'bg-red-100 text-red-800'
}

const getBestPositionMessage = (position: number) => {
  if (position === 1) return 'Excellent! You\'re ranking #1 for this search term.'
  if (position <= 3) return 'Great! You\'re in the top 3 search results.'
  if (position <= 10) return 'Good! You\'re on the first page of Google.'
  if (position <= 20) return 'You\'re on the second page of Google.'
  return 'Consider improving your SEO to rank higher.'
}

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleTimeString()
}

const getSearchDuration = () => {
  // This is a placeholder - in a real implementation, you'd track actual duration
  return '2.3s'
}
</script>
