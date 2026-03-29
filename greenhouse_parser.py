from models import ScrapedJob


class GreenhouseParser:

    def __init__(self, client):
        self.client = client

    async def parse(self, company):

        url = f"https://boards-api.greenhouse.io/v1/boards/{company.ats_slug}/jobs"

        data = await self.client.get_json(url)

        jobs = []

        for job in data.get("jobs", []):
            jobs.append(
                ScrapedJob(
                    title=job["title"],
                    company=company.name,
                    url=job["absolute_url"],
                    city=job["location"]["name"] if job.get("location") else None
                )
            )

        return jobs