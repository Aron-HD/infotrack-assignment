
<template>
  <div class="space-y-6">
    <!-- Dashboard Header -->
    <div class="flex items-center justify-between">
      <h2 class="text-xl font-semibold text-gray-900">Search History & Trends</h2>
      <button
        @click="$emit('refresh')"
        :disabled="loading"
        class="btn-secondary"
      >
        <svg v-if="loading" class="animate-spin h-4 w-4 mr-2" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"/>
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"/>
        </svg>
        <svg v-else class="h-4 w-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"/>
        </svg>
        Refresh
      </button>
    </div>

    <!-- Quick Stats -->
    <div class="grid grid-cols-1 sm:grid-cols-4 gap-4">
      <div class="card p-4">
        <div class="text-2xl font-bold text-blue-600">{{ totalSearches }}</div>
        <div class="text-sm text-gray-600">Total Searches</div>
      </div>
      <div class="card p-4">
        <div class="text-2xl font-bold text-green-600">{{ successfulSearches }}</div>
        <div class="text-sm text-gray-600">Successful</div>
      </div>
      <div class="card p-4">
        <div class="text-2xl font-bold text-purple-600">{{ averagePosition }}</div>
        <div class="text-sm text-gray-600">Avg Position</div>
      </div>
      <div class="card p-4">
        <div class="text-2xl font-bold text-orange-600">{{ topThreeCount }}</div>
        <div class="text-sm text-gray-600">Top 3 Results</div>
      </div>
    </div>

    <!-- Recent Searches -->
    <div class="card">
      <div class="px-6 py-4 border-b border-gray-200">
        <h3 class="text-lg font-medium text-gray-900">Recent Searches</h3>
      </div>
      
      <div v-if="loading" class="p-6">
        <div class="animate-pulse space-y-4">
          <div v-for="i in 3" :key="i" class="flex space-x-4">
            <div class="rounded-full bg-gray-200 h-10 w-10"></div>
            <div class="flex-1 space-y-2">
              <div class="h-4 bg-gray-200 rounded w-3/4"></div>
              <div class="h-4 bg-gray-200 rounded w-1/2"></div>
            </div>
          </div>
        </div>
      </div>

      <div v-else-if="recentHistory.length === 0" class="p-6 text-center text-gray-500">
        No search history yet. Perform a search to see results here.
      </div>

      <div v-else class="divide-y divide-gray-200">
        <div 
          v-for="item in recentHistory" 
          :key="item.id"
          class="px-6 py-4 hover:bg-gray-50 transition-colors"
        >
          <div class="flex items-center justify-between">
            <div class="flex-1 min-w-0">
              <div class="flex items-center space-x-3">
                <div 
                  :class="item.isSuccess ? 'bg-green-100 text-green-600' : 'bg-red-100 text-red-600'"
                  class="flex-shrink-0 w-8 h-8 rounded-full flex items-center justify-center text-sm font-medium"
                >
                  {{ item.isSuccess ? '✓' : '✗' }}
                </div>
                <div class="flex-1 min-w-0">
                  <p class="text-sm font-medium text-gray-900 truncate">
                    "{{ item.searchPhrase }}" → {{ item.targetUrl }}
                  </p>
                  <p class="text-sm text-gray-500">
                    {{ formatDate(item.searchDate) }}
                  </p>
                </div>
              </div>
            </div>
            <div class="flex-shrink-0 ml-4">
              <div v-if="item.isSuccess && item.positions !== '0'" class="text-right">
                <div class="text-sm font-medium text-gray-900">
                  Positions: {{ item.positions }}
                </div>
                <div class="text-xs text-gray-500">
                  Best: #{{ getBestPosition(item.positions) }}
                </div>
              </div>
              <div v-else class="text-sm text-gray-500">
                Not found
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Trends Chart (simplified visualization) -->
    <div class="card" v-if="trendsData.length > 0">
      <div class="px-6 py-4 border-b border-gray-200">
        <h3 class="text-lg font-medium text-gray-900">Position Trends</h3>
        <p class="text-sm text-gray-500">
          Showing position trends for "land registry searches" → www.infotrack.co.uk
        </p>
      </div>
      
      <div class="p-6">
        <div class="space-y-3">
          <div 
            v-for="(trend, index) in trendsData" 
            :key="index"
            class="flex items-center justify-between py-2 border-b border-gray-100 last:border-b-0"
          >
            <div class="text-sm text-gray-600">
              {{ formatTrendDate(trend.searchDate) }}
            </div>
            <div class="flex items-center space-x-2">
              <div 
                v-if="trend.positions !== '0'"
                :class="getPositionTrendClass(getBestPosition(trend.positions))"
                class="px-2 py-1 rounded-full text-xs font-medium"
              >
                #{{ getBestPosition(trend.positions) }}
              </div>
              <div v-else class="px-2 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-600">
                Not found
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { SearchHistory } from '@/types/api'

const props = defineProps<{
  history: SearchHistory[]
  loading: boolean
}>()

defineEmits<{
  refresh: []
}>()

const recentHistory = computed(() => {
  return props.history.slice(0, 10)
})

const totalSearches = computed(() => props.history.length)

const successfulSearches = computed(() => {
  return props.history.filter(h => h.isSuccess).length
})

const averagePosition = computed(() => {
  const validPositions = props.history
    .filter(h => h.isSuccess && h.positions !== '0')
    .map(h => getBestPosition(h.positions))
    .filter(p => p > 0)
  
  if (validPositions.length === 0) return 'N/A'
  
  const avg = validPositions.reduce((sum, pos) => sum + pos, 0) / validPositions.length
  return Math.round(avg)
})

const topThreeCount = computed(() => {
  return props.history
    .filter(h => h.isSuccess && h.positions !== '0')
    .filter(h => getBestPosition(h.positions) <= 3)
    .length
})

const trendsData = computed(() => {
  // Filter for InfoTrack land registry searches to show trends
  return props.history
    .filter(h => 
      h.searchPhrase.toLowerCase().includes('land registry') && 
      h.targetUrl.includes('infotrack')
    )
    .slice(0, 7)
    .reverse()
})

const getBestPosition = (positions: string): number => {
  if (!positions || positions === '0') return 0
  const posArray = positions.split(',').map(p => parseInt(p.trim())).filter(p => !isNaN(p) && p > 0)
  return posArray.length > 0 ? Math.min(...posArray) : 0
}

const getPositionTrendClass = (position: number) => {
  if (position <= 3) return 'bg-green-100 text-green-800'
  if (position <= 10) return 'bg-yellow-100 text-yellow-800'
  if (position <= 20) return 'bg-orange-100 text-orange-800'
  return 'bg-red-100 text-red-800'
}

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleString()
}

const formatTrendDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}
</script>
