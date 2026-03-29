from pydantic import BaseModel
from typing import Optional


class Company(BaseModel):
    name: str
    ats_type: str
    ats_slug: str
    career_url: Optional[str] = None


class ScrapedJob(BaseModel):
    title: str
    company: str
    url: str
    city: Optional[str] = None