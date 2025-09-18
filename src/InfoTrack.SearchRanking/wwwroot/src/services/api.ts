import axios from 'axios';
import type { SearchResult, SearchHistory } from '@/types/api';

// TODO: put this in an environment variable
const API_BASE_URL = 'https://localhost:5001/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const searchApi = {
    async search(
        searchPhrase: string,
        targetUrl: string
    ): Promise<SearchResult> {
        const response = await api.post<SearchResult>("/search", {
            searchPhrase,
            targetUrl,
        });
        return response.data;
    },

    async getHistory(
        searchPhrase?: string,
        targetUrl?: string,
        days: number = 30
    ): Promise<SearchHistory[]> {
        const response = await api.get<SearchHistory[]>("/search/history", {
            params: { searchPhrase, targetUrl, days },
        });
        return response.data;
    },

    async getRecentSearches(count: number = 10): Promise<SearchHistory[]> {
        const response = await api.get<SearchHistory[]>("/search/recent", {
            params: { count },
        });
        return response.data;
    },

  async healthCheck(): Promise<{ status: string; timestamp: string }> {
    const response = await api.get('/search/health');
    return response.data;
  },
};

