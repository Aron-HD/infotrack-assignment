export interface SearchRequest {
    searchPhrase: string
    targetUrl: string
}

export interface SearchResult {
    searchPhrase: string
    targetUrl: string
    positions: string
    searchDate: string
    totalResultsProcessed: number
    isSuccess: boolean
    errorMessage?: string
}

export interface SearchHistory {
    id: number
    searchPhrase: string
    targetUrl: string
    positions: string
    searchDate: string
    resultCount: number
    isSuccess: boolean
    errorMessage?: string
}

