from models import ScrapedJob


class LeverParser:

    def __init__(self, client):
        self.client = client

    async def parse(self, company):

        url = f"https://api.lever.co/v0/postings/{company.ats_slug}?mode=json"

        data = await self.client.get_json(url)

        # Sometimes Lever returns a dict with "data"
        if isinstance(data, dict):
            data = data.get("data", [])

        jobs = []

        for job in data:
            if not isinstance(job, dict):
                continue

            jobs.append(
                ScrapedJob(
                    title=job.get("text"),
                    company=company.name,
                    url=job.get("hostedUrl"),
                    city=job.get("categories", {}).get("location"),
                )
            )

        return jobs