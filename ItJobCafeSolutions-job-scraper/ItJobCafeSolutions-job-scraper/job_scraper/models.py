from pydantic import BaseModel, Field
from datetime import datetime
from typing import Optional


class ScrapedJob(BaseModel):
    title: str
    company: str
    brief_info: str = ""
    city: str = ""
    state: str = ""
    zip_code: str = ""
    url: str
    job_reference: str
    posted_at: Optional[datetime] = None
    description: str = ""
    salary: str = ""
    job_type: str = "fulltime"

    def __hash__(self) -> int:
        return hash(self.job_reference)

    def __eq__(self, other: object) -> bool:
        if not isinstance(other, ScrapedJob):
            return NotImplemented
        return self.job_reference == other.job_reference


class Company(BaseModel):
    name: str
    career_url: str = ""
    ats_type: str = ""  # greenhouse, lever, workday, generic
    ats_slug: str = ""  # company slug on the ATS platform
    job_count: int = 0
    enabled: bool = True
