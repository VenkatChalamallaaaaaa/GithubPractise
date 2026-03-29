#Extract companies from database
#Load company list from YAML config
#Save company list to YAML

import logging
from pathlib import Path

import pyodbc
import yaml

from job_scraper.config import settings
from job_scraper.models import Company

logger = logging.getLogger(__name__)

AGENCIES_PATH = Path(__file__).parent / "agencies.yaml"

TOP_COMPANIES_SQL = """
SELECT TOP 100 Company, COUNT(*) as JobCount
FROM tbl_JobMaster
WHERE POSTED_AT > DATEADD(day, -30, GETDATE())
GROUP BY Company
ORDER BY COUNT(*) DESC
"""


def extract_companies_from_db() -> list[Company]:
    """Query the database for top employers by job count."""
    conn = pyodbc.connect(settings.db_connection_string)
    cursor = conn.cursor()
    cursor.execute(TOP_COMPANIES_SQL)

    companies = []
    for row in cursor.fetchall():
        companies.append(
            Company(name=row.Company, job_count=row.JobCount)
        )

    cursor.close()
    conn.close()

    logger.info("Extracted %d companies from database", len(companies))
    return companies


def load_agencies() -> list[Company]:
    """Load company configurations from agencies.yaml."""
    if not AGENCIES_PATH.exists():
        logger.warning("agencies.yaml not found at %s", AGENCIES_PATH)
        return []

    with open(AGENCIES_PATH, "r") as f:
        data = yaml.safe_load(f) or {}

    companies = []
    for entry in data.get("companies", []):
        companies.append(Company(**entry))

    logger.info("Loaded %d companies from agencies.yaml", len(companies))
    return companies


def save_agencies(companies: list[Company]) -> None:
    """Save company configurations to agencies.yaml."""
    data = {
        "companies": [c.model_dump() for c in companies]
    }
    with open(AGENCIES_PATH, "w") as f:
        yaml.dump(data, f, default_flow_style=False, sort_keys=False)

    logger.info("Saved %d companies to agencies.yaml", len(companies))
