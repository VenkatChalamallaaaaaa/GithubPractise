import asyncio
import logging
from typing import Optional

import httpx

from job_scraper.config import settings

logger = logging.getLogger(__name__)


class ScraperClient:
    """Wrapper around ScrapingBee / Bright Data for fetching pages."""

    def __init__(self) -> None:
        self._client = httpx.AsyncClient(timeout=60.0)
        self._rate_limit = settings.rate_limit_seconds

    async def close(self) -> None:
        await self._client.aclose()

    async def fetch_page(
        self, url: str, render_js: bool = False
    ) -> Optional[str]:
        await asyncio.sleep(self._rate_limit)

        if settings.scraping_service == "scrapingbee":
            return await self._fetch_scrapingbee(url, render_js)
        elif settings.scraping_service == "brightdata":
            return await self._fetch_brightdata(url, render_js)
        else:
            return await self._fetch_direct(url)

    async def fetch_json(self, url: str) -> Optional[dict | list]:
        """Direct JSON fetch — no scraping service needed for public APIs."""
        try:
            resp = await self._client.get(
                url, headers={"Accept": "application/json"}
            )
            resp.raise_for_status()
            return resp.json()
        except Exception:
            logger.exception("Failed to fetch JSON from %s", url)
            return None

    async def _fetch_scrapingbee(
        self, url: str, render_js: bool
    ) -> Optional[str]:
        params = {
            "api_key": settings.scraping_api_key,
            "url": url,
            "render_js": str(render_js).lower(),
        }
        try:
            resp = await self._client.get(
                "https://app.scrapingbee.com/api/v1/", params=params
            )
            resp.raise_for_status()
            return resp.text
        except Exception:
            logger.exception("ScrapingBee fetch failed for %s", url)
            return None

    async def _fetch_brightdata(
        self, url: str, render_js: bool
    ) -> Optional[str]:
        headers = {"Authorization": f"Bearer {settings.scraping_api_key}"}
        payload = {"url": url, "render_js": render_js}
        try:
            resp = await self._client.post(
                "https://api.brightdata.com/request",
                json=payload,
                headers=headers,
            )
            resp.raise_for_status()
            return resp.text
        except Exception:
            logger.exception("Bright Data fetch failed for %s", url)
            return None

    async def _fetch_direct(self, url: str) -> Optional[str]:
        """Direct fetch without a scraping service (for testing / public APIs)."""
        try:
            resp = await self._client.get(url)
            resp.raise_for_status()
            return resp.text
        except Exception:
            logger.exception("Direct fetch failed for %s", url)
            return None
