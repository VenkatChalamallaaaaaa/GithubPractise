import aiohttp


class ScraperClient:

    def __init__(self):
        self.session = aiohttp.ClientSession()

    async def get_json(self, url: str):
        async with self.session.get(url) as response:
            return await response.json()

    async def close(self):
        await self.session.close()